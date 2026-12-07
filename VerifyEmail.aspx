<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VerifyEmail.aspx.cs" Inherits="PlacementPrep.VerifyEmail" %>
<!DOCTYPE html>
<html><head runat="server"><title>Email verification</title></head><body>
<form id="form1" runat="server"><main><asp:Literal ID="litStatus" runat="server" /><asp:HiddenField ID="hfToken" runat="server" /><asp:Button ID="btnVerify" runat="server" Text="Verify email address" OnClick="btnVerify_Click" /><p><a href="<%= ResolveUrl("~/Login.aspx") %>">Return to sign in</a></p></main></form>
<script type="text/javascript">(function(){var m=window.location.hash.match(/(?:^#|&)token=([^&]*)/);if(m){document.getElementById('<%= hfToken.ClientID %>').value=decodeURIComponent(m[1]);}})();</script>
</body></html>
