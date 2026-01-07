<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ordenar.aspx.cs" Inherits="ClubCATV_P.Pages.ordenar" %>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Ordenar</title>
    <link href="../Styles/ordenar_Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="formSeleccionar" method="post" runat="server" style="margin: 0; padding: 0;">
        <!-- Barra de navegación -->
        <div class="navbar">
            <div class="navbar-user-container">
               
                <asp:Label ID="lblUsuario" runat="server" CssClass="hidden-label"></asp:Label>
            </div>
            <div id="modalUsuario" class="modal">
                <div class="modal-content">
                    <span class="close" onclick="cerrarModal()">&times;</span>
                    <p id="nombreUsuario"></p>
                </div>
            </div>
            <button class="menu-toggle">☰</button>
            <div class="nav-links">
             <asp:Button ID="btnInicioNav" runat="server" Text="Inicio" OnClick="btnInicioNav_Click" CssClass="nav-button" />
             <asp:Button ID="btnHistorialNav" runat="server" Text="Historial" OnClick="btnHistorialNav_Click" CssClass="nav-button" />
           
            </div>
            <div class="cart-icon" onclick="toggleCart()">
                <span id="cart-count"><%= Application["Carrito"] != null ? ((List<CarritoItem>)Application["Carrito"]).Count : 0 %></span>
                <span>Carrito</span>
            </div>
        </div>
        <img src="/Img/rachel.jpg" alt="" class="imagen-ancha" />

        <!-- Ventana emergente del carrito -->
        <div id="cart-popup" class="cart-popup hidden">
            <div class="cart-popup-content">
                <span class="close-btn" onclick="toggleCart()">&times;</span>
                <h2>Tu Carrito de Compras</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Producto</th>
                            <th>Cantidad</th>
                            <th>Precio Unitario</th>
                            <th>Subtotal</th>
                            <th>Acción</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptCarrito" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("NombreProducto") %></td>
                                    <td><%# Eval("Cantidad") %></td>
                                    <td><%# Eval("Precio", "{0:N2}") %></td>
                                    <td>L<%# Eval("Subtotal", "{0:N2}") %></td>
                                    <td>
                                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CommandArgument='<%# Eval("NombreProducto") %>' OnClick="btnEliminar_Click" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:Button ID="btnConfirmar" runat="server" Text="Confirmar Carrito" OnClick="btnConfirmar_Click" />
            </div>
        </div>

        <!-- Contenido principal -->
        <h1>Ordenar</h1>
         <asp:Label ID="lblEstadoPedido" runat="server" CssClass="estado-pedido"></asp:Label>
        <div>
            <asp:Label ID="lblNombre" runat="server" Text="Carne" />
            <br />
            <asp:PlaceHolder ID="phCarnes" runat="server"></asp:PlaceHolder>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Complementos" />
            <br />
            <asp:PlaceHolder ID="phComplementos" runat="server"></asp:PlaceHolder>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Snacks" />
            <br />
            <asp:PlaceHolder ID="phSnacks" runat="server"></asp:PlaceHolder>
            <br />
            <asp:Label ID="Label3" runat="server" Text="Sopas" />
            <br />
            <asp:PlaceHolder ID="phSopas" runat="server"></asp:PlaceHolder>
        </div>

        <!-- Información dinámica -->
        <asp:Button ID="btnHidden" runat="server" Style="display:none;" OnClick="BtnProducto_Click" />

    </form>

    <script>
        function toggleCart() {
            const cartPopup = document.getElementById('cart-popup');
            cartPopup.classList.toggle('hidden');
        }

        document.querySelector('.menu-toggle').addEventListener('click', function (event) {
            event.preventDefault();
            const navLinks = document.querySelector('.nav-links');
            navLinks.classList.toggle('show');
        });

     

        function cerrarModal() {
            const modal = document.getElementById("modalUsuario");

            if (modal) {
                modal.style.display = "none";
            }
        }
    </script>
</body>
</html>
