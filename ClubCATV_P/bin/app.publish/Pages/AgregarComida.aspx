<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AgregarComida.aspx.cs" Inherits="ClubCATV_P.Pages.AgregarComida" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Agregar Comida</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="margin: 20px;">
            <h2>Agregar Comida</h2>

            <!-- Seleccionar Categoría -->
            <asp:Label ID="lblCategoria" runat="server" Text="Categoría: " />
            <asp:DropDownList ID="ddlCategoria" runat="server">
            </asp:DropDownList>
            <br /><br />

            <!-- TextBox para el nombre del producto -->
            <asp:Label ID="lblNombre" runat="server" Text="Nombre del producto: " />
            <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
            <br /><br />

            <!-- TextBox para el precio -->
            <asp:Label ID="lblPrecio" runat="server" Text="Precio del producto: " />
            <asp:TextBox ID="txtPrecio" runat="server"></asp:TextBox>
            <br /><br />

            <!-- TextBox para descripción -->
            <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " />
            <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="3" Columns="40"></asp:TextBox>
            <br /><br />

            <!-- Checkbox para disponibilidad -->
            <asp:CheckBox ID="chkDisponible" runat="server" Text="Disponible" Checked="true" />
            <br /><br />

            <!-- Botón para guardar -->
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        </div>
    </form>
</body>
</html>

