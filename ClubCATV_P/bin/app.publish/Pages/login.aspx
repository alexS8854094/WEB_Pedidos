<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="ClubCATV_P.Pages.login" %>

<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Inicio de Sesión</title>
    <link rel="stylesheet" type="text/css" href="../Styles/login_Styles.css" />
</head>
<body>
    <div class="login-container">
        <form id="form1" runat="server" class="login-form">
            <h2>Inicio de Sesión</h2>
            <div class="form-group">
                <label for="txtUsuario">Usuario:</label>
                <asp:TextBox ID="txtUsuario" runat="server" class="input-field"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtContrasena">Contraseña:</label>
                <asp:TextBox ID="txtContrasena" TextMode="Password" runat="server" class="input-field"></asp:TextBox>
            </div>
            <asp:Button ID="btnLogin" Text="Iniciar Sesión" OnClick="btnLogin_Click" runat="server" class="btn-submit" />
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" class="error-message"></asp:Label>
            <div class="form-group">
                <asp:LinkButton ID="btnCrearUsu" runat="server" OnClick="btnCrearUsu_Click" CssClass="link-button">Crear cuenta</asp:LinkButton><br />
                 <asp:LinkButton ID="btnCambiUsu" runat="server" OnClick="btnCambiUsu_Click" CssClass="link-button">Cambiar Contraseña</asp:LinkButton>
            </div>
        </form>
    </div>
</body>
</html>
