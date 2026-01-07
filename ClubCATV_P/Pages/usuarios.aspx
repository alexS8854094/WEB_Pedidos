<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="usuarios.aspx.cs" Inherits="ClubCATV_P.Pages.usuarios" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Usuarios</title>
     <link rel="stylesheet" type="text/css" href="../Styles/Usuario_Styles.css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Asegúrate de que el nombre del GridView sea 'GridViewusuarios' -->
       
    <h2>Gestión de Usuarios</h2>

    <!-- Formulario para agregar usuarios -->
    <div>
        <asp:Label ID="lblNombreCompleto" runat="server" Text="Nombre Completo:"></asp:Label>
        <asp:TextBox ID="txtNombreCompleto" runat="server"></asp:TextBox>
        <br />

        <asp:Label ID="lblNombreUsuario" runat="server" Text="Nombre de Usuario:"></asp:Label>
        <asp:TextBox ID="txtNombreUsuario" runat="server"></asp:TextBox>
        <br />

        <asp:Label ID="lblContrasena" runat="server" Text="Contraseña:"></asp:Label>
        <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password"></asp:TextBox>
        <br />

        <!-- Dropdown para el Rol -->
        <asp:Label ID="lblRol" runat="server" Text="Rol:"></asp:Label>
        <asp:DropDownList ID="ddlRol" runat="server">
            <asp:ListItem Text="Seleccionar Rol" Value="" />
            <asp:ListItem Text="Admin" Value="Admin" />
            <asp:ListItem Text="Operador" Value="Operador" />
            <asp:ListItem Text="Usuario" Value="Usuario" />
        </asp:DropDownList>
     

        <asp:Button ID="btnAgregarUsuario" runat="server" Text="Agregar Usuario" OnClick="btnAgregarUsuario_Click" />
    </div>

    <!-- Botón para recargar usuarios -->
    <div>
        <asp:Button ID="btnCargarUsuarios" runat="server" Text="Recargar Usuarios" OnClick="btnCargarUsuarios_Click" />
    </div>

    <!-- GridView para mostrar usuarios -->
    <div>
        <asp:GridView ID="GridViewusuarios" runat="server" AutoGenerateColumns="true"></asp:GridView>
    </div>


    </form>
</body>
</html>


