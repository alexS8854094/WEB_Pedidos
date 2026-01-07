<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ClubCATV_P.Pages.Inicio" %>


<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <title>Club Tres Valles</title>
    <!-- Vincular el archivo CSS externo -->
   <link href="../Styles/inicio_Stylees.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="../Styles/inicio_Stylees.css">

    
</head>
<body>
    <!-- Barra de navegación -->
    <form id="form1" runat="server">
    <div class="navbar">
    <!-- Botón hamburguesa para dispositivos móviles -->
    <button class="hamburger-menu" onclick="toggleMenu()">☰</button>

    <!-- Contenedor de enlaces de navegación -->
    <div id="nav-links" class="nav-links">
        <asp:Button ID="btnMenuNav" runat="server" Text="Menú" OnClick="btnMenuNav_Click" CssClass="nav-button" />
        <asp:Button ID="btnOrdenarNav" runat="server" Text="Ordenar" OnClick="btnOrdenarNav_Click" CssClass="nav-button" />

    </div>
</div>


    <div class="content">
        <h1>Club <br />
            Tres Valles</h1>
        <p>Bienvenido al mejor lugar para disfrutar de los Tres Valles</p>

        <div class="buttons">
            <asp:Button ID="btnMenu" runat="server" Text="Menú" OnClick="btnMenu_Click" CssClass="action-button" />
            <asp:Button ID="btnOrdenar" runat="server" Text="Ordenar" OnClick="btnOrdenar_Click" CssClass="action-button" />
        </div>
    </div>
</form>

</body>
</html>
