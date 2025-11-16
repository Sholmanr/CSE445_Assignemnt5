<%@ Page Title="CookiesJar" Language="C#" AutoEventWireup="true" CodeBehind="CookiesJar.aspx.cs" Inherits="Assignemnt5_Web_App.CookiesJar" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Cookies Jar (Cookie Tester)</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>

                <h1>Cookies Tester</h1>
                <p>This is an example of how the cookies for our app will work</p>

                <hr />

                <div>
                    <div>
                        <h3>Enter You Infomration</h3>
                        <label>Name:</label>
                        <asp:TextBox ID="textName" runat="server" OnTextChanged="NameTextBox_TextChanged"></asp:TextBox>
                        <br />
                        <label>Email:</label>
                        <asp:TextBox ID="textEmail" runat="server" OnTextChanged="EmailTextBox_TextChanged"></asp:TextBox>
                        <br />
                        <label>Password:</label>
                        <asp:TextBox ID="textPassword" runat="server" OnTextChanged="PasswordTextBox_TextChanged"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Button ID="submit" runat="server" Text="Login" OnClick="submitButton_Click"></asp:Button>
                        <asp:Button ID="ClearCookiesBtn" runat="server" Height="26px" OnClick="ClearCookiesBtn_Click" Text="Empty Cookie Jar" />
                        <asp:Button ID="displayCookies" runat="server" OnClick="displayCookies_Click" Text="Display Cookies" />
                    </div>
                    <br />
                    <div>
                        <asp:Label ID="cookiesInfo" runat="server"></asp:Label>
                        <br /> 
                        <asp:Label ID="loginStatus" runat="server"></asp:Label>
                    </div>
                </div>
        
            </div>
        </div>
    </form>
</body>
</html>
