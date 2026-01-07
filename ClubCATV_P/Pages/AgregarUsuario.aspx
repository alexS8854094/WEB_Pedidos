<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AgregarUsuario.aspx.cs" Inherits="ClubCATV_P.Pages.AgregarUsuario" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Agregar Usuario</title>
       <meta name="viewport" content="width=device-width, initial-scale=1.0" />

        <link rel="stylesheet" type="text/css" href="../Styles/Agregar_Styles.css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Asegúrate de que el nombre del TextBox sea 'txtNombreUsuario' -->
        <label>Nombre de Usuario:</label>
        <asp:TextBox ID="txtNombreUsuario" runat="server"></asp:TextBox><br />
        
        <label>Contraseña:</label>
        <asp:TextBox ID="txtContrasena" runat="server"></asp:TextBox><br />
        
        <label>Nombre Completo:</label>
        
      
        <asp:TextBox ID="txtNombreCompleto" runat="server"></asp:TextBox>

        
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        <asp:Button ID="btnVolver" runat="server" Text="Volver" OnClick="btnVolver_Click" />
    </form>
</body>
</html>
