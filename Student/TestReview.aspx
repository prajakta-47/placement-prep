<%@ Page Title="Test Review" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="TestReview.aspx.cs"
    Inherits="PlacementPrep.TestReview" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Test Review | Placement Prep</title>
    <style>
        .palette-grid {
            display: grid;
            grid-template-columns: repeat(5, 1fr);
            gap: 8px;
            margin-top: 10px;
        }
        .palette-btn {
            height: 32px;
            border-radius: 6px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 11px;
            font-weight: 700;
            text-decoration: none;
            border: 1px solid transparent;
            cursor: pointer;
            transition: all 0.15s ease;
        }
        .palette-btn.correct {
            background: #ecfdf5;
            color: #065f46;
            border-color: #a7f3d0;
        }
        .palette-btn.incorrect {
            background: #fef2f2;
            color: #991b1b;
            border-color: #fecaca;
        }
        .palette-btn.unanswered {
            background: #f8fafc;
            color: #64748b;
            border-color: #e2e8f0;
        }
        .palette-btn.current {
            outline: 2px solid var(--stu-teal);
            font-weight: 900;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-review-container">
        
        <!-- Breadcrumb & Top Bar -->
        <div style="font-size:11px; color:#64748b; margin-bottom:12px; display:flex; justify-content:space-between; align-items:center;">
            <div>
                <a href="<%= ResolveUrl("~/Student/Quantitative.aspx") %>" style="color:#64748b; text-decoration:none;">Aptitude Practice</a> &rsaquo; 
                <a href="<%= ResolveUrl("~/Student/TestResults.aspx") %>" style="color:#64748b; text-decoration:none;">Test Results</a> &rsaquo; 
                <strong style="color:var(--stu-text);">Detailed Question Review</strong>
            </div>
            <a href="<%= ResolveUrl("~/Student/TestResults.aspx") %>" class="stu-btn-outline" style="font-size:10px; padding:4px 10px;">
                &larr; Back to Results Summary
            </a>
        </div>

        <!-- Filter Tabs -->
        <div class="student-review-filter-bar">
            <asp:LinkButton ID="btnFilterAll" runat="server" CssClass="student-filter-tab active" OnClick="Filter_Click" CommandArgument="All">
                All Questions (50)
            </asp:LinkButton>
            <asp:LinkButton ID="btnFilterIncorrect" runat="server" CssClass="student-filter-tab" OnClick="Filter_Click" CommandArgument="Incorrect">
                Incorrect (5)
            </asp:LinkButton>
            <asp:LinkButton ID="btnFilterCorrect" runat="server" CssClass="student-filter-tab" OnClick="Filter_Click" CommandArgument="Correct">
                Correct (42)
            </asp:LinkButton>
            <asp:LinkButton ID="btnFilterUnanswered" runat="server" CssClass="student-filter-tab" OnClick="Filter_Click" CommandArgument="Unanswered">
                Unanswered (3)
            </asp:LinkButton>
        </div>

        <!-- Review Grid -->
        <div class="student-review-grid">
            
            <!-- Left Pane: Question Card & Solution -->
            <div class="student-question-card">
                <div class="student-question-top">
                    <div style="display:flex; align-items:center; gap:8px;">
                        <span style="font-size:14px; font-weight:800; color:var(--stu-teal);">
                            <asp:Label ID="lblQuestionNumber" runat="server" Text="Question 34 of 50" />
                        </span>
                        <asp:Label ID="lblDifficulty" runat="server" CssClass="difficulty-badge medium" Text="Medium" />
                        <asp:Label ID="lblTopic" runat="server" style="font-size:10px; color:#64748b; font-weight:600;" Text="Topic: Time, Speed &amp; Distance" />
                    </div>
                    <div style="display:flex; align-items:center; gap:8px;">
                        <asp:Label ID="lblStatusBadge" runat="server" CssClass="student-badge-incorrect" Text="&#10007; Incorrect (Your Choice: B)" />
                        <asp:Button ID="btnBookmark" runat="server" CssClass="stu-btn-outline" style="font-size:10px; padding:3px 8px;" Text="&#9734; Bookmark" OnClick="btnBookmark_Click" />
                    </div>
                </div>

                <!-- Question Text -->
                <div class="student-question-text">
                    <asp:Literal ID="litQuestionText" runat="server" />
                </div>

                <!-- Options -->
                <asp:Literal ID="litOptionsList" runat="server" />

                <!-- Explanation Box -->
                <div class="student-explanation-box">
                    <strong style="color:var(--stu-text); font-size:11px; display:block; margin-bottom:6px;">Step-by-Step Explanation:</strong>
                    <asp:Literal ID="litExplanation" runat="server" />
                </div>

                <!-- Shortcut Tip -->
                <div class="student-shortcut-tip">
                    <asp:Literal ID="litShortcut" runat="server" />
                </div>

                <!-- Bottom Navigation within Questions -->
                <div class="student-question-nav">
                    <div style="display:flex; gap:6px;">
                        <asp:Button ID="btnPrevQuestion" runat="server" CssClass="stu-btn-outline" Text="&larr; Prev (LinkedList)" OnClick="btnPrevQuestion_Click" />
                        <asp:Button ID="btnBackVisited" runat="server" CssClass="stu-btn-outline" Text="&#8630; Back (Stack)" OnClick="btnBackVisited_Click" />
                    </div>
                    <span style="font-size:10px; color:#64748b;">
                        Time Spent: <strong style="color:var(--stu-text);"><asp:Label ID="lblTimeSpent" runat="server" Text="4m 32s" /></strong> 
                        (Benchmark: <asp:Label ID="lblBenchmarkTime" runat="server" Text="1m 15s" />)
                    </span>
                    <asp:Button ID="btnNextQuestion" runat="server" CssClass="stu-btn-primary" Text="Next (LinkedList) &rarr;" OnClick="btnNextQuestion_Click" />
                </div>
            </div>

            <!-- Right Pane: Question Palette & Performance Summary -->
            <div style="display:flex; flex-direction:column; gap:16px;">
                
                <!-- Palette Card -->
                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><rect x="3" y="3" width="7" height="7"/><rect x="14" y="3" width="7" height="7"/><rect x="14" y="14" width="7" height="7"/><rect x="3" y="14" width="7" height="7"/></svg>
                            <span>Question Palette</span>
                        </h3>
                        <span style="font-size:10px; color:#64748b;">50 Questions</span>
                    </div>

                    <div style="display:flex; gap:12px; font-size:9.5px; color:#64748b; margin-bottom:6px;">
                        <span><i class="breakdown-dot-correct"></i> 42 Correct</span>
                        <span><i class="breakdown-dot-incorrect"></i> 5 Incorrect</span>
                        <span><i class="breakdown-dot-unanswered"></i> 3 Skipped</span>
                    </div>

                    <!-- Question Numbers Grid (1 to 25 sample display) -->
                    <div class="palette-grid">
                        <asp:Repeater ID="rptQuestionPalette" runat="server">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkPaletteNum" runat="server" 
                                    CssClass='<%# "palette-btn " + Eval("StatusClass") + (Eval("IsCurrent").ToString() == "True" ? " current" : "") %>'
                                    CommandArgument='<%# Eval("Number") %>'
                                    OnClick="PaletteItem_Click">
                                    <%# Eval("Number") %>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <!-- Review Insights -->
                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="10"/><line x1="12" y1="16" x2="12" y2="12"/><line x1="12" y1="8" x2="12.01" y2="8"/></svg>
                            <span>Review Takeaway</span>
                        </h3>
                    </div>
                    <p style="font-size:10px; color:#556260; line-height:1.5; margin:0 0 10px;">
                        Your main reason for errors in this test was <strong>time over-allocation</strong> on multi-variable word problems. Applying alligation and ratio shortcuts will save ~10 minutes overall.
                    </p>
                    <a href="<%= ResolveUrl("~/Student/Quantitative.aspx") %>" class="stu-btn-outline" style="width:100%; text-align:center; box-sizing:border-box;">
                        Return to Practice Dashboard
                    </a>
                </div>

            </div>

        </div>

    </div>
</asp:Content>
