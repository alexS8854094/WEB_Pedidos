<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ClubCATV_P.Pages.Inicio" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Club Tres Valles</title>
    <!-- Vincular el archivo CSS externo -->
    <link href="../Styles/inicio_Stylees.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Barra de navegación -->
        <div class="navbar">
            <!-- Botón hamburguesa -->
            <button type="button" class="hamburger-menu" onclick="toggleMenu()">☰</button>

            <!-- Contenedor del usuario -->
            <div class="navbar-user-container">
                <asp:ImageButton 
                    ID="imgUsuario" 
                    runat="server" 
                    ImageUrl="~/Img/circle.png" 
                    CssClass="navbar-user-img" 
                    OnClientClick="mostrarModal(); return false;" />

                <asp:Label 
                    ID="lblUsuario" 
                    runat="server" 
                    CssClass="hidden-label" 
                    Style="display:none;">Juan Pérez</asp:Label>
            </div>

            <!-- Barra de navegación -->
            <div id="nav-links" class="nav-links">
                <asp:Button ID="btnMenuNav" runat="server" Text="Menú" OnClick="btnMenuNav_Click" CssClass="nav-button" />
                <asp:Button ID="btnOrdenarNav" runat="server" Text="Ordenar" OnClick="btnOrdenarNav_Click" CssClass="nav-button" />
                <asp:Button ID="btnHistorialNav" runat="server" Text="Historial" OnClick="btnHistorialNav_Click" CssClass="nav-button" />
                <asp:Button ID="Button1" runat="server" Text="Agregar Comida" OnClick="btnAgregarNav_Click" CssClass="nav-button" />
                <asp:Button ID="Button2" runat="server" Text="Buscar" OnClick="btnBuscarNav_Click" CssClass="nav-button" />
                <asp:Button ID="Button3" runat="server" Text="Pedidos" OnClick="btnTablasNav_Click" CssClass="nav-button" />
                <asp:Button ID="Button4" runat="server" Text="Usuarios" OnClick="btnUsuarioNav_Click" CssClass="nav-button" />
                <asp:Button ID="Button5" runat="server" Text="Bitacora" OnClick="btnBitacoraNav_Click" CssClass="nav-button" />
            </div>
        </div>

        <!-- Contenido principal -->
        <div class="content">
            <h1>Club <br /> Tres Valles</h1>
            <p>Bienvenido al mejor lugar para disfrutar de los Tres Valles</p>
            <div class="buttons">
                <asp:Button ID="btnMenu" runat="server" Text="Historial" OnClick="btnHistorialNav_Click" CssClass="action-button" />
                <asp:Button ID="btnOrdenar" runat="server" Text="Ordenar" OnClick="btnOrdenar_Click" CssClass="action-button" />
            </div>
        </div>

        <!-- Modal de usuario -->
        <div id="modalUsuario" class="modal" style="display:none;">
            <div class="modal-content">
                <span class="close" onclick="cerrarModal()">&times;</span>
                <p id="nombreUsuario"></p>
            </div>
        </div>

    </form>

    <!-- Scripts -->
    <script>
        // Alternar el menú de navegación
        function toggleMenu() {
            const navLinks = document.getElementById('nav-links');
            if (navLinks) {
                navLinks.classList.toggle('hidden'); // Alternar visibilidad del menú
            }
        }

        // Mostrar el modal con el nombre del usuario
        function mostrarModal() {
            const modal = document.getElementById("modalUsuario");
            const nombreUsuario = document.getElementById("nombreUsuario");
            const lblUsuario = document.getElementById("<%= lblUsuario.ClientID %>");

            if (modal && nombreUsuario && lblUsuario) {
                modal.style.display = "block"; // Mostrar el modal
                nombreUsuario.innerText = lblUsuario.innerText.trim(); // Asignar texto del nombre del usuario al modal
            }
        }

        // Cerrar el modal
        function cerrarModal() {
            const modal = document.getElementById("modalUsuario");
            if (modal) {
                modal.style.display = "none"; // Ocultar el modal
            }
        }
    </script>
</body>
</html>
