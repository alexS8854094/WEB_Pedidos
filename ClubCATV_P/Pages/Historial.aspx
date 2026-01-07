<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Historial.aspx.cs" Inherits="ClubCATV_P.Pages.Historial" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Historial de Pedidos</title>
    <link rel="stylesheet" type="text/css" href="../Styles/Historial_Styles.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Historial de Pedidos</h2>

            <!-- Primer GridView para mostrar los pedidos -->
            <asp:GridView ID="gvPedidos" runat="server" AutoGenerateColumns="False" 
                OnRowCommand="gvPedidos_RowCommand" CssClass="table table-bordered" 
                DataKeyNames="PedidoId">
                <Columns>
                    <asp:BoundField DataField="PedidoId" HeaderText="Pedido ID" SortExpression="PedidoId" />
                    <asp:BoundField DataField="FechaPedido" HeaderText="Fecha Pedido" SortExpression="FechaPedido" />
                    <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />
                    <asp:ButtonField ButtonType="Button" Text="Ver Detalles" CommandName="VerDetalles" />
                </Columns>
            </asp:GridView>

            <!-- Segundo GridView (si se usa) para mostrar los detalles -->
            <asp:GridView ID="gvDetallePedido" runat="server" CssClass="table table-bordered">
                <Columns>
                    <asp:BoundField DataField="NombreProducto" HeaderText="NombreProducto" SortExpression="NombreProducto" />
                    <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" SortExpression="Cantidad" />
                    <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" SortExpression="Subtotal" />
                </Columns>
            </asp:GridView>

        </div>
    </form>
</body>
</html>


