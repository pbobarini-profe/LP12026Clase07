using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase07
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarGrilla();
            }
        }
        public void cargarGrilla() {

            string path = $"{Server.MapPath(".")}/archivos";
            if(Directory.Exists(path))
            {
                string[] nombresArchivos = Directory.GetFiles(path);
                List<DtoArchivo> archivos = new List<DtoArchivo>();
                foreach (string archivo in nombresArchivos)
                {
                    string nombre = Path.GetFileName(archivo);
                    long tamanio = new FileInfo(archivo).Length/1024;
                    string vpath = $"~/archivos/{nombre}";
                    string extension = Path.GetExtension(archivo);
                    DtoArchivo archivo1 = new DtoArchivo(nombre, tamanio, archivo, vpath, extension);
                    archivos.Add(archivo1);
                }
                GridView1.DataSource = archivos;
                GridView1.DataBind();
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string path = $"{Server.MapPath(".")}/archivos";
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                string mensaje = "";
                bool validador = true;
                foreach (HttpPostedFile file in FileUpload1.PostedFiles)
                {
                    
                    if (file.FileName == "")
                    {
                        validador = false;
                        mensaje += "No se selecciono un archivo. ";
                    }
                    if(file.ContentLength > (1024 * 1024)*2)
                    {
                        validador = false;
                        mensaje += $"El archivo {file.FileName} supera el tamaño permitido. ";
                    }
                    if(file.ContentType != "image/jpeg" && file.ContentType != "image/jpg")
                    {
                        validador = false;
                        mensaje += $"El archivo {file.FileName} no es un formato de imagen permitido. ";
                    }
                    if(File.Exists($"{path}/{file.FileName}"))
                    {
                        validador = false;
                        mensaje += $"El archivo {file.FileName} ya existe. ";
                    }
                    if (validador)
                    {
                        file.SaveAs($"{path}/{file.FileName}");
                    }
                }
                
                if(!validador)
                {
                    throw new Exception(mensaje);
                }
            }
            catch (Exception ex)
            {
                string script = $@"
            <script>
                    Swal.fire({{title: 'Error!',
                      text: '{ex.Message}',
                      icon: 'error',
                      confirmButtonText: 'Ok'
                    }});
                        </script>";
                //alert('{ex.Message}');

                ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert",script);
            }
            
            cargarGrilla();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
            if (e.CommandName == "Descargar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow fila = GridView1.Rows[index];
                string rutaAbsoluta = fila.Cells[2].Text;
                Response.ContentType = "application/octet-stream";
                Response.AppendHeader("Content-Disposition", $"attachment; filename={Path.GetFileName(rutaAbsoluta)}");
                Response.TransmitFile(rutaAbsoluta);
                Response.End();
            }
            if(e.CommandName == "Eliminar")
            {
                string nombre = e.CommandArgument.ToString();
                string rutaAbsoluta = $"{Server.MapPath(".")}/archivos/{nombre}";

                if (File.Exists(rutaAbsoluta)) {
                    File.Delete(rutaAbsoluta);
                    cargarGrilla();
                }
            }
        }
    }
}