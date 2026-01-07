<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tablas.aspx.cs" Inherits="ClubCATV_P.Pages.Tablas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Styles/tablas_Styles.css" rel="stylesheet" type="text/css" />
    <title>Gestión del Carrito</title>
</head>

<body>
    <form id="form1" runat="server">
        
                <div class="navbar">
    <!-- Contenedor de enlaces de navegación -->
    <div id="nav-links" class="nav-links">
        <asp:Button ID="btnMenuNav" runat="server" Text="Menú" OnClick="btnMenuNav_Click"  />
        <asp:Button ID="btnOrdenarNav" runat="server" Text="Ordenar" OnClick="btnBuscarNav_Click"  />

    </div>
</div>
            <h1>Gestión del Carrito</h1>

          <div class="repeater-wrapper">
        <!-- Sección Sin Confirmar -->
        <div class="repeater-column">
            <h2>Sin Confirmar</h2>
           <asp:Repeater ID="rptSinConfirmar" runat="server">
    <ItemTemplate>
        <div class="sin-confirmar">
            <h3>Pedido ID: <%# Eval("PedidoId") %></h3>
            <p>Cliente: <%# Eval("NombreCliente") %></p>
            <p>Fecha: <%# Eval("FechaPedido") %></p>
            <asp:Repeater ID="rptProductos" runat="server" DataSource='<%# Eval("Productos") %>'>
                <ItemTemplate>
                    <p>Producto: <%# Eval("NombreProducto") %>, Cantidad: <%# Eval("Cantidad") %>, Precio: <%# Eval("Precio", "{0:C2}") %></p>
                </ItemTemplate>
            </asp:Repeater>
            <!-- Botón Confirmar -->
            <asp:Button CommandName="Confirmar" CommandArgument='<%# Eval("PedidoId") %>' Text="Confirmar" runat="server" OnCommand="BtnConfirmar_Command" />
        </div>
    </ItemTemplate>
</asp:Repeater>

        </div>

        <!-- Sección Confirmados -->
        <div class="repeater-column">
            <h2>Confirmados</h2>
            <asp:Repeater ID="rptConfirmados" runat="server">
                <ItemTemplate>
                    <div class="confirmados">
                        <h3>Pedido ID: <%# Eval("PedidoId") %></h3>
                        <p>Fecha: <%# Eval("FechaPedido") %></p>
                        <asp:Repeater ID="rptProductos" runat="server" DataSource='<%# Eval("Productos") %>'>
                            <ItemTemplate>
                                <p>Producto: <%# Eval("NombreProducto") %>, Cantidad: <%# Eval("Cantidad") %>, Precio: <%# Eval("Precio", "{0:C2}") %></p>
                            </ItemTemplate>
                        </asp:Repeater>
                        <!-- Botón Realizar -->
                        <asp:Button CommandName="Realizar" CommandArgument='<%# Eval("PedidoId") %>' Text="Realizar" runat="server" OnCommand="BtnRealizar_Command" />
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Sección Realizados -->
<div class="repeater-column">
    <h2>Realizados</h2>
    <asp:Repeater ID="rptRealizados" runat="server">
        <ItemTemplate>
            <div class="realizados">
                <h3>Pedido ID: <%# Eval("PedidoId") %></h3>
                <p>Fecha: <%# Eval("FechaPedido") %></p>
                <asp:Repeater ID="rptProductos" runat="server" DataSource='<%# Eval("Productos") %>'>
                    <ItemTemplate>
                        <p>Producto: <%# Eval("NombreProducto") %>, Cantidad: <%# Eval("Cantidad") %>, Precio: <%# Eval("Precio", "{0:C2}") %></p>
                    </ItemTemplate>
                </asp:Repeater>
                <!-- Botón para eliminar -->
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" 
                            CommandName="Eliminar" 
                            CommandArgument='<%# Eval("PedidoId") %>' 
                            OnCommand="BtnEliminar_Command" />
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    </form>
</body>
</html>
