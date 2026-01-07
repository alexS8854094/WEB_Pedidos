<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="usuarios.aspx.cs" Inherits="ClubCATV_P.Pages.usuarios" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Usuarios</title>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Asegúrate de que el nombre del GridView sea 'GridViewusuarios' -->
        <asp:GridView ID="GridViewusuarios" runat="server" AutoGenerateColumns="True">
        </asp:GridView>

        <asp:Button ID="btnCargarUsuarios" runat="server" Text="Cargar Usuarios" OnClick="btnCargarUsuarios_Click" />
    </form>
</body>
</html>


