<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AgregarUsuario.aspx.cs" Inherits="ClubCATV_P.Pages.AgregarUsuario" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Agregar Usuario</title>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Asegúrate de que el nombre del TextBox sea 'txtNombreUsuario' -->
        <label>Nombre de Usuario:</label>
        <asp:TextBox ID="txtNombreUsuario" runat="server"></asp:TextBox><br />
        
        <label>Contraseña:</label>
        <asp:TextBox ID="txtContrasena" runat="server"></asp:TextBox><br />
        
        <label>Rol:</label>
        <asp:TextBox ID="txtRol" runat="server"></asp:TextBox><br />
        
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
    </form>
</body>
</html>
