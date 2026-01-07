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
           <button class="menu-toggle">☰</button>
            <div class="nav-links">
                <button class="nav-button">Inicio</button>
                <button class="nav-button">Productos</button>
                <button class="nav-button">Contacto</button>
            </div>

            <div class="cart-icon" onclick="toggleCart()">
                <span id="cart-count"><%= Session["Carrito"] != null ? ((List<CarritoItem>)Session["Carrito"]).Count : 0 %></span>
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
                        </tr>
                    </thead>
                    <tbody>
                        <% 
                            if (Session["Carrito"] != null)
                            {
                                var carrito = (List<CarritoItem>)Session["Carrito"];
                                if (carrito.Count > 0)
                                {
                                    foreach (var item in carrito)
                                    {
                                        Response.Write("<tr>");
                                        Response.Write("<td>" + item.NombreProducto + "</td>");
                                        Response.Write("<td>" + item.Cantidad + "</td>");
                                        Response.Write("<td>" + item.Precio.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-HN")) + "</td>");
                                        Response.Write("<td>L" + (item.Precio * item.Cantidad).ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-HN")) + "</td>");
                                        Response.Write("</tr>");
                                    }
                                }
                                else
                                {
                                    Response.Write("<tr><td colspan='4'>Tu carrito está vacío.</td></tr>");
                                }
                            }
                            else
                            {
                                Response.Write("<tr><td colspan='4'>Tu carrito está vacío.</td></tr>");
                            }
                        %>
                    </tbody>
                </table>
                <asp:Button ID="btnConfirmar" runat="server" Text="Confirmar Carrito" OnClick="btnConfirmar_Click" />
            </div>
        </div>

        <!-- Contenido principal -->
        <h1>Ordenar</h1>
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
       

        <!-- Botón oculto para manejo del servidor -->
        <asp:Button ID="btnHidden" runat="server" Style="display:none;" OnClick="BtnProducto_Click" />
<asp:Label ID="lblEstadoPedido" runat="server" CssClass="estado-pedido"></asp:Label>

    </form>

    <script>
        function toggleCart() {
            const cartPopup = document.getElementById('cart-popup');
            cartPopup.classList.toggle('hidden');
        }

        document.querySelector('.menu-toggle').addEventListener('click', function (event) {
            event.preventDefault(); // Evita comportamientos no deseados como recargas
            const navLinks = document.querySelector('.nav-links');
            navLinks.classList.toggle('show'); // Alterna la clase 'show' para abrir/cerrar el menú
        });


    </script>
</body>
</html>
