using SIICOP_V1._2.Servicios;
using System;
//using System.Configuration;

using System.Reflection;

using System.IO;


namespace SIICOP_V1._2.Inicio
{
    public partial class Launcher : System.Web.UI.Page
    {
        protected void Page_Load(
            object sender,
            EventArgs e)
        {            

            if (!IsPostBack)
            {
                CargarMenu();
                  string version = Assembly.GetExecutingAssembly()
                           .GetName()
                           .Version
                           .ToString();
                  string ruta = Assembly.GetExecutingAssembly().Location;

                  DateTime fechaPublicacion = File.GetLastWriteTime(ruta);

                  lblFechaPublicacion.Text =
                      "Publicado: " + fechaPublicacion.ToString("dd-MM-yyyy");

                  lblVersion.Text = "Versión " + version;
                
            }
        }

        private void CargarMenu()
        {
            var service =
                new MenuService();
            rptMenu.DataSource =
                service.ObtenerMenuUsuario();
            rptMenu.DataBind();
        }
    }

}