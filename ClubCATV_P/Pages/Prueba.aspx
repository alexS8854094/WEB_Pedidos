<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Prueba.aspx.cs" Inherits="ClubCATV_P.Pages.Prueba" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Buscador de Productos</title>
    <style>
        .table { width: 100%; border-collapse: collapse; }
        .table, .table th, .table td { border: 1px solid black; }
        .table th, .table td { padding: 8px; text-align: left; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Buscador de Productos</h2>
            <asp:TextBox ID="txtBuscar" runat="server" placeholder="Buscar por ID o Nombre" Width="300px"></asp:TextBox>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />

            <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se encontraron resultados" CssClass="table">
                <Columns>
                    <asp:BoundField DataField="id_producto" HeaderText="ID Producto" SortExpression="id_producto" />
                    <asp:BoundField DataField="nombre_prod" HeaderText="Nombre Producto" SortExpression="nombre_prod" />
                    <asp:BoundField DataField="compras" HeaderText="Compras" SortExpression="compras" />
                    <asp:BoundField DataField="ordenes" HeaderText="Órdenes" SortExpression="ordenes" />
                    <asp:BoundField DataField="existencias" HeaderText="Existencias" SortExpression="existencias" />
                    <asp:BoundField DataField="FechaHoy" HeaderText="Fecha Hoy" SortExpression="FechaHoy" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
