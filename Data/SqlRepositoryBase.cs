using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace PlacementPrep.Data
{
    /// <summary>
    /// Abstract generic base class implementing IRepository&lt;T&gt; over ADO.NET (parameterised SQL).
    /// Derived stores only describe their table (columns, mapping); CRUD, events and validation are inherited.
    /// OOP concepts shown: abstraction, inheritance, generics, polymorphism (virtual/abstract members),
    /// events + custom delegates, multicast delegates, Predicate/Func/Action.
    /// </summary>
    public abstract class SqlRepositoryBase<T> : IRepository<T> where T : class
    {
        /// <summary>Raised after every successful create/update/delete of a T (shared by all instances).</summary>
        public static event EntityChangedHandler<T> Changed;

        private static ValidationRule<T> _rules;

        /// <summary>Registers a validation rule (adds it to the multicast delegate).</summary>
        public static void AddRule(ValidationRule<T> rule)
        {
            _rules += rule;
        }

        protected abstract string TableName { get; }
        protected abstract string KeyColumn { get; }
        protected abstract int GetKey(T entity);
        protected abstract void SetKey(T entity, int key);
        protected abstract T Map(IDataRecord record);

        /// <summary>Column name -> value for every non-key column.</summary>
        protected abstract IEnumerable<KeyValuePair<string, object>> ToColumns(T entity);

        /// <summary>Columns excluded from UPDATE (immutable ones like CreatedAt). Override to extend.</summary>
        protected virtual bool IsUpdatable(string column)
        {
            return !string.Equals(column, "CreatedAt", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>False when SQL Server is not reachable; callers fall back to in-memory behaviour.</summary>
        public static bool Enabled
        {
            get { return DatabaseInitializer.IsAvailable; }
        }

        // ---------------- READ ----------------

        public virtual IList<T> GetAll()
        {
            return Query("SELECT * FROM dbo." + TableName + " ORDER BY " + KeyColumn, null);
        }

        public virtual T GetById(int id)
        {
            var rows = Query("SELECT * FROM dbo." + TableName + " WHERE " + KeyColumn + " = @id",
                cmd => cmd.Parameters.AddWithValue("@id", id));
            return rows.FirstOrDefault();
        }

        public IList<T> Find(Predicate<T> match)
        {
            if (match == null) throw new ArgumentNullException(nameof(match));
            return GetAll().Where(e => match(e)).ToList();
        }

        public int Count()
        {
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo." + TableName, conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ---------------- CREATE ----------------

        public virtual int Add(T entity)
        {
            Validate(entity);
            var cols = ToColumns(entity).ToList();

            var sql = new StringBuilder();
            sql.Append("INSERT INTO dbo.").Append(TableName).Append(" (")
               .Append(string.Join(", ", cols.Select(c => c.Key))).Append(") VALUES (")
               .Append(string.Join(", ", cols.Select(c => "@" + c.Key))).Append("); ")
               .Append("SELECT CAST(SCOPE_IDENTITY() AS INT);");

            int id;
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql.ToString(), conn))
            {
                BindColumns(cmd, cols);
                conn.Open();
                id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            SetKey(entity, id);
            Raise(ChangeKind.Created, entity);
            return id;
        }

        /// <summary>
        /// Insert for entities whose unique code embeds the generated key (e.g. DRV-2026-007):
        /// inserts with a temporary code, then rewrites it once the key is known.
        /// </summary>
        public int AddWithGeneratedCode(T entity, string codeColumn, Func<T, string> getCode,
            Action<T, string> setCode, Func<T, int, string> makeCode)
        {
            var wantedCode = getCode(entity);
            var generate = string.IsNullOrWhiteSpace(wantedCode);
            if (generate) setCode(entity, "TMP-" + Guid.NewGuid().ToString("N").Substring(0, 12));

            var id = Add(entity);
            if (generate)
            {
                var code = makeCode(entity, id);
                setCode(entity, code);
                Execute("UPDATE dbo." + TableName + " SET " + codeColumn + " = @c WHERE " + KeyColumn + " = @id", cmd =>
                {
                    cmd.Parameters.AddWithValue("@c", code);
                    cmd.Parameters.AddWithValue("@id", id);
                });
            }
            return id;
        }

        // ---------------- UPDATE ----------------

        public virtual bool Update(T entity)
        {
            Validate(entity);
            var cols = ToColumns(entity).Where(c => IsUpdatable(c.Key)).ToList();

            var sql = "UPDATE dbo." + TableName + " SET " +
                      string.Join(", ", cols.Select(c => c.Key + " = @" + c.Key)) +
                      " WHERE " + KeyColumn + " = @__key";

            int affected;
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                BindColumns(cmd, cols);
                cmd.Parameters.AddWithValue("@__key", GetKey(entity));
                conn.Open();
                affected = cmd.ExecuteNonQuery();
            }

            if (affected > 0) Raise(ChangeKind.Updated, entity);
            return affected > 0;
        }

        // ---------------- DELETE ----------------

        public virtual bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            int affected;
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo." + TableName + " WHERE " + KeyColumn + " = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                affected = cmd.ExecuteNonQuery();
            }

            if (affected > 0) Raise(ChangeKind.Deleted, existing);
            return affected > 0;
        }

        // ---------------- SEEDING ----------------

        /// <summary>
        /// If the table is empty, inserts the given rows keeping their original keys (IDENTITY_INSERT).
        /// Returns true when seeding happened.
        /// </summary>
        public bool SeedIfEmpty(IEnumerable<T> rows)
        {
            if (rows == null || Count() > 0) return false;

            using (var conn = Db.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    foreach (var row in rows)
                    {
                        var cols = ToColumns(row).ToList();
                        var sql = "SET IDENTITY_INSERT dbo." + TableName + " ON; " +
                                  "INSERT INTO dbo." + TableName + " (" + KeyColumn + ", " +
                                  string.Join(", ", cols.Select(c => c.Key)) + ") VALUES (@__key, " +
                                  string.Join(", ", cols.Select(c => "@" + c.Key)) + "); " +
                                  "SET IDENTITY_INSERT dbo." + TableName + " OFF;";
                        using (var cmd = new SqlCommand(sql, conn, tx))
                        {
                            BindColumns(cmd, cols);
                            cmd.Parameters.AddWithValue("@__key", GetKey(row));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
            return true;
        }

        // ---------------- HELPERS ----------------

        protected List<T> Query(string sql, Action<SqlCommand> bind)
        {
            var list = new List<T>();
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (bind != null) bind(cmd);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) list.Add(Map(reader));
                }
            }
            return list;
        }

        protected static int Execute(string sql, Action<SqlCommand> bind)
        {
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (bind != null) bind(cmd);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        protected static void Raise(ChangeKind kind, T entity)
        {
            var handler = Changed;
            if (handler == null) return;

            // Invoke each subscriber separately so one failing subscriber cannot break the write.
            foreach (EntityChangedHandler<T> h in handler.GetInvocationList())
            {
                try { h(kind, entity); } catch { /* subscribers must never break persistence */ }
            }
        }

        private static void Validate(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (_rules == null) return;

            foreach (ValidationRule<T> rule in _rules.GetInvocationList())
            {
                var error = rule(entity);
                if (!string.IsNullOrEmpty(error)) throw new ValidationFailedException(error);
            }
        }

        private static void BindColumns(SqlCommand cmd, IEnumerable<KeyValuePair<string, object>> cols)
        {
            foreach (var c in cols)
            {
                cmd.Parameters.AddWithValue("@" + c.Key, c.Value ?? DBNull.Value);
            }
        }

        // Null-safe readers used by Map() implementations.
        protected static string Str(IDataRecord r, string col)
        {
            var v = r[col];
            return v == DBNull.Value ? null : Convert.ToString(v);
        }

        protected static int Int(IDataRecord r, string col)
        {
            var v = r[col];
            return v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        protected static double Dbl(IDataRecord r, string col)
        {
            var v = r[col];
            return v == DBNull.Value ? 0 : Convert.ToDouble(v);
        }

        protected static bool Bool(IDataRecord r, string col)
        {
            var v = r[col];
            return v != DBNull.Value && Convert.ToBoolean(v);
        }

        protected static DateTime Date(IDataRecord r, string col)
        {
            var v = r[col];
            return v == DBNull.Value ? DateTime.UtcNow : DateTime.SpecifyKind(Convert.ToDateTime(v), DateTimeKind.Utc);
        }

        protected static DateTime? DateN(IDataRecord r, string col)
        {
            var v = r[col];
            return v == DBNull.Value ? (DateTime?)null : DateTime.SpecifyKind(Convert.ToDateTime(v), DateTimeKind.Utc);
        }
    }
}
