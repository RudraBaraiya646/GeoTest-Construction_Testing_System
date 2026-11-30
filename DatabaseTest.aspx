<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DatabaseTest.aspx.cs" Inherits="GeoTest.DatabaseTest" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>GeoTest Database Test</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>GeoTest Database Connection Test</h2>

        <asp:Button ID="btnTest"
            runat="server"
            Text="Test Database Connection"
            OnClick="btnTest_Click" />

        <br /><br />

        <asp:Label ID="lblResult"
            runat="server" />
    </form>
</body>
</html>