<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CambiarContrasena.aspx.cs" Inherits="ClubCATV_P.Pages.CambiarContrasena" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cambiar Contraseña</title>
      <link href="../Styles/Cambiar_Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Cambiar Contraseña</h2>
            
            <div class="form-group">
                <asp:Label ID="lblNombreUsuario" runat="server" Text="Nombre de Usuario:" CssClass="control-label"></asp:Label>
                <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="form-control" />
            </div>
            
            <div class="form-group">
                <asp:Label ID="lblNuevaContrasena" runat="server" Text="Nueva Contraseña:" CssClass="control-label"></asp:Label>
                <asp:TextBox ID="txtNuevaContrasena" runat="server" TextMode="Password" CssClass="form-control" />
            </div>
            
            <div class="form-group">
                <asp:Label ID="lblConfirmarContrasena" runat="server" Text="Confirmar Nueva Contraseña:" CssClass="control-label"></asp:Label>
                <asp:TextBox ID="txtConfirmarContrasena" runat="server" TextMode="Password" CssClass="form-control" />
            </div>
            
            <div class="form-group">
                <asp:Button ID="btnCambiarContrasena" runat="server" Text="Cambiar Contraseña" CssClass="btn btn-primary" OnClick="btnCambiarContrasena_Click" />
                 <asp:Button ID="btnVolver" runat="server" Text="Volver" OnClick="btnVolver_Click" />
            </div>
            
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" />
        </div>
    </form>
</body>
</html>
