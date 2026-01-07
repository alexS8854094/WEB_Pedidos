<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="buscar_productos.aspx.cs" Inherits="ClubCATV_P.Pages.buscar_productos" %>

<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Buscar Productos</title>
    <link rel="stylesheet" href="styles.css">
     <link href="../Styles/buscar_Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    
    
    <!-- Toda la página dentro del form -->
    <form id="form1" runat="server">
        <div class="navbar">
   <button class="menu-toggle">☰</button>
    <div class="nav-links">
        <button class="nav-button">Inicio</button>
        <button class="nav-button">Productos</button>
        <button class="nav-button">Contacto</button>
    </div>
</div>
  <h1>Buscar Productos</h1>
        
        <div>
            <label for="txtBuscar">Buscar Producto:</label>
            <asp:TextBox ID="txtBuscar" runat="server"></asp:TextBox>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
        </div>

        <!-- Tabla de resultados -->
    <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False"  OnRowCommand="btnSeleccionar_Command" OnRowDataBound="gvProductos_RowDataBound">
   
    
    <Columns>
        <asp:BoundField DataField="ProductoID" HeaderText="ID del Producto" />
        <asp:BoundField DataField="NombreProducto" HeaderText="Nombre del Producto" />
        <asp:BoundField DataField="CategoriaID" HeaderText="ID de la Categoría" />
        <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
        <asp:BoundField DataField="Precio" HeaderText="Precio" SortExpression="Precio" />
        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
        <asp:TemplateField>
            <ItemTemplate>
                <asp:Button ID="btnSeleccionar" runat="server" Text="Seleccionar" CommandName="Seleccionar"
                    CommandArgument='<%# Eval("ProductoID") + "|" + Eval("NombreProducto") + "|" + Eval("Precio") + "|" + Eval("CategoriaID") + "|" + Eval("NombreCategoria") %>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>


        <!-- Mensaje dinámico -->
        <asp:Label ID="lblMensaje" runat="server" ForeColor="Green"></asp:Label>

    </form>
    <script>

    document.querySelector('.menu-toggle').addEventListener('click', function (event) {
        event.preventDefault(); // Evita comportamientos no deseados como recargas
        const navLinks = document.querySelector('.nav-links');
        navLinks.classList.toggle('show'); // Alterna la clase 'show' para abrir/cerrar el menú
    });


    </script>
</body>
</html>
