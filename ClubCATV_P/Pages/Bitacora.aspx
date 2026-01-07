<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Bitacora.aspx.cs" Inherits="ClubCATV_P.Pages.Bitacora" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Bitácora</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" type="text/css" href="../Styles/Bitacora_Styles.css" />
    <style>
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        
        <!-- Barra de navegación -->
        <div class="navbar">
            <a href="inicio.aspx">Inicio</a>
            <a href="Tablas.aspx">Tablas</a>
            <a href="buscar_productos.aspx">Buscar Productos</a>
        </div>

        <!-- Contenedor principal -->
        <div class="container">
            <!-- GridView para los pedidos -->
            <asp:GridView ID="gvPedidos" runat="server" AutoGenerateColumns="false" OnRowCommand="gvPedidos_RowCommand" CssClass="gridview">
                <Columns>
                    <asp:BoundField DataField="PedidoID" HeaderText="ID del Pedido" />
                    <asp:BoundField DataField="NombreCliente" HeaderText="Nombre del Cliente" />
                    <asp:BoundField DataField="FechaPedido" HeaderText="Fecha del Pedido" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:C}" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="btnVerDetalles" runat="server" Text="Ver Detalles" CommandName="VerDetalles" CommandArgument='<%# Eval("PedidoID") %>' CssClass="gridview-button" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <!-- Modal para mostrar los detalles del pedido -->
        <div id="modalDetallePedido" class="modal">
            <div class="modal-content">
                <span class="close" onclick="cerrarModal()">&times;</span>
                <h2>Detalles del Pedido</h2>
                <asp:GridView ID="gvDetallePedido" runat="server" AutoGenerateColumns="false" CssClass="gridview">
                    <Columns>
                        <asp:BoundField DataField="NombreProducto" HeaderText="Producto" />
                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                        <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <script>
            // Mostrar el modal
            function mostrarModal() {
                document.getElementById("modalDetallePedido").style.display = "block";
            }

            // Cerrar el modal
            function cerrarModal() {
                document.getElementById("modalDetallePedido").style.display = "none";
            }

            // Cerrar el modal al hacer clic fuera del contenido
            window.onclick = function (event) {
                var modal = document.getElementById("modalDetallePedido");
                if (event.target == modal) {
                    modal.style.display = "none";
                }
            };
        </script>
    </form>
</body>
</html>
