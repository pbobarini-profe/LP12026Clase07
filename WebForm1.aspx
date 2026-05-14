<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="LP12026Clase07.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="sweetalert2.min.js"></script>
    <link rel="stylesheet" href="sweetalert2.min.css">
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:FileUpload ID="FileUpload1" runat="server" AllowMultiple="True" />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Cargar" />
            <br />
            <asp:GridView ID="GridView1" CssClass="table table-striped" 
                runat="server" AutoGenerateColumns="False" 
                OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Tamanio" HeaderText="Tamaño (Kb)" />
                    <asp:BoundField DataField="Extension" HeaderText="Extension" />
                    <asp:BoundField DataField="Ruta" HeaderText="Ruta" />
                    <asp:TemplateField HeaderText="Vista">
                        <ItemTemplate>
                            <asp:Image ID="Image1" runat="server" ImageUrl='<%# Eval("VPath") %>' Height="80px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField ButtonType="Button" CommandName="Descargar" Text="Descargar" />
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="Button1" runat="server"
                                CommandArgument='<%# Eval("Nombre") %>'
                                CausesValidation="false" OnClientClick="return confirm('¿Está seguro de eliminar este archivo?');"
                                CommandName="Eliminar" Text="Eliminar" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="Button2" runat="server"
                                OnClientClick='<%# "mostrarModal(\"" + ResolveUrl(Eval("VPath").ToString()) + "\"); return false;" %>'
                                CausesValidation="false" CommandName="" Text="Ver" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <div class="modal" tabindex="-1">
  <div class="modal-dialog">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
      </div>
      <div class="modal-body">
        <img id="imagenModalSrc" src="" alt="Imagen" class="img-fluid" />
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
        </div>
    </form>
    <script>
        function mostrarModal(imagenSrc) {
            document.getElementById('imagenModalSrc').src = imagenSrc;
            var modal = new bootstrap.Modal(document.querySelector('.modal'));
            modal.show();
        }
    </script>
</body>
</html>
