using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using PlacementPrep.Helpers;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Base authorization attribute for role-based access control.
    /// Works with both MVC and Web API controllers.
    /// </summary>
    public abstract class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        protected string[] AllowedRoles { get; private set; }

        protected RoleAuthorizeAttribute(params string[] roles)
        {
            AllowedRoles = roles ?? new string[0];
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext == null || httpContext.Session == null)
                return false;

            var userRole = httpContext.Session["UserRole"] as string;
            if (string.IsNullOrEmpty(userRole))
                return false;

            // Check if user's role is in allowed roles
            foreach (var role in AllowedRoles)
            {
                if (string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.HttpContext.Response.StatusCode = 401;
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                filterContext.Result = new JsonResult
                {
                    Data = new { error = "Unauthorized", message = "Session expired or insufficient permissions." },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            else
            {
                var userRole = filterContext.HttpContext.Session["UserRole"] as string;
                if (string.IsNullOrEmpty(userRole))
                {
                    filterContext.Result = new RedirectResult("~/Login.aspx");
                }
                else
                {
                    // Redirect to user's authorized dashboard
                    var dashboardUrl = AuthHelper.GetDashboardUrl(userRole);
                    filterContext.Result = new RedirectResult(dashboardUrl);
                }
            }
        }
    }

    /// <summary>
    /// Authorize attribute for Admin-only access.
    /// </summary>
    public class AdminAuthorizeAttribute : RoleAuthorizeAttribute
    {
        public AdminAuthorizeAttribute() : base("Admin") { }
    }

    /// <summary>
    /// Authorize attribute for Faculty-only access.
    /// </summary>
    public class FacultyAuthorizeAttribute : RoleAuthorizeAttribute
    {
        public FacultyAuthorizeAttribute() : base("Faculty") { }
    }

    /// <summary>
    /// Authorize attribute for Student-only access.
    /// </summary>
    public class StudentAuthorizeAttribute : RoleAuthorizeAttribute
    {
        public StudentAuthorizeAttribute() : base("Student") { }
    }

    /// <summary>
    /// Authorize attribute for Admin or Faculty access.
    /// </summary>
    public class StaffAuthorizeAttribute : RoleAuthorizeAttribute
    {
        public StaffAuthorizeAttribute() : base("Admin", "Faculty") { }
    }

    /// <summary>
    /// Authorize attribute for any authenticated user.
    /// </summary>
    public class AuthenticatedAttribute : RoleAuthorizeAttribute
    {
        public AuthenticatedAttribute() : base("Admin", "Faculty", "Student") { }
    }
}

/// <summary>
/// Web API Authorization Filters
/// </summary>
namespace PlacementPrep.Helpers.Api
{
    /// <summary>
    /// Web API authorization filter for role-based access control.
    /// </summary>
    public class ApiRoleAuthorizeAttribute : AuthorizationFilterAttribute
    {
        private readonly string[] _allowedRoles;

        public ApiRoleAuthorizeAttribute(params string[] roles)
        {
            _allowedRoles = roles ?? new string[0];
        }

        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (actionContext == null || actionContext.RequestContext == null)
            {
                actionContext.Response = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized)
                {
                    Content = new System.Net.Http.StringContent("Unauthorized")
                };
                return;
            }

            // Get session from HTTP context
            var httpContext = HttpContext.Current;
            if (httpContext == null || httpContext.Session == null)
            {
                actionContext.Response = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized)
                {
                    Content = new System.Net.Http.StringContent("Session not available")
                };
                return;
            }

            var userRole = httpContext.Session["UserRole"] as string;
            if (string.IsNullOrEmpty(userRole))
            {
                actionContext.Response = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized)
                {
                    Content = new System.Net.Http.StringContent("Not authenticated")
                };
                return;
            }

            bool authorized = false;
            foreach (var role in _allowedRoles)
            {
                if (string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase))
                {
                    authorized = true;
                    break;
                }
            }

            if (!authorized)
            {
                actionContext.Response = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Forbidden)
                {
                    Content = new System.Net.Http.StringContent($"Insufficient permissions. Required: {string.Join(", ", _allowedRoles)}")
                };
                return;
            }

            base.OnAuthorization(actionContext);
        }
    }

    /// <summary>
    /// Web API Admin-only authorization.
    /// </summary>
    public class ApiAdminAuthorizeAttribute : ApiRoleAuthorizeAttribute
    {
        public ApiAdminAuthorizeAttribute() : base("Admin") { }
    }

    /// <summary>
    /// Web API Faculty-only authorization.
    /// </summary>
    public class ApiFacultyAuthorizeAttribute : ApiRoleAuthorizeAttribute
    {
        public ApiFacultyAuthorizeAttribute() : base("Faculty") { }
    }

    /// <summary>
    /// Web API Student-only authorization.
    /// </summary>
    public class ApiStudentAuthorizeAttribute : ApiRoleAuthorizeAttribute
    {
        public ApiStudentAuthorizeAttribute() : base("Student") { }
    }

    /// <summary>
    /// Web API Staff (Admin/Faculty) authorization.
    /// </summary>
    public class ApiStaffAuthorizeAttribute : ApiRoleAuthorizeAttribute
    {
        public ApiStaffAuthorizeAttribute() : base("Admin", "Faculty") { }
    }

    /// <summary>
    /// Web API Any authenticated user authorization.
    /// </summary>
    public class ApiAuthenticatedAttribute : ApiRoleAuthorizeAttribute
    {
        public ApiAuthenticatedAttribute() : base("Admin", "Faculty", "Student") { }
    }
}