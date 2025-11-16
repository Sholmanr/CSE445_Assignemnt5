<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CaptchaPage.aspx.cs" Inherits="Assignemnt5_Web_App.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <img id-="captchaImg" src="CaptchaHandler.ashx" alt="Captcha" />
            <br />
            <asp:TextBox ID="textCaptcha" runat="server" OnTextChanged="textCaptcha_TextChanged"></asp:TextBox>
            <asp:Button ID="captchaVerifyBtn" runat="server" Text="Submit" OnClick="captchaVerifyBtn_Click"/> 
            <br /> 
            <asp:Label ID="captchaStatus" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
