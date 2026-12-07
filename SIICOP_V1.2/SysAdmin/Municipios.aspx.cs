using AjaxControlToolkit.Bundling;
using SIICOP_V1._2.Datos;
using System;
using System.Data;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Data.Entity;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SIICOP_V1._2.SysAdmin
{
    public partial class Municipios : System.Web.UI.Page
    {
        private SIICOPEntities ctx;

        protected void Page_Load(object sender, EventArgs e)
        {
            ctx = new SIICOPEntities();

            if (!IsPostBack)
            {

                CargarGrid();
            }

        }

        protected void lnkbtnAgregarColonias_Click(
        object sender, EventArgs e)
        {
            try
            {
                CargarMunicipiosColonia();

                txtNombreColonia.Text = string.Empty;

                updModalColonia.Update();

                ScriptManager.RegisterStartupScript(
                    this.Page,
                    this.GetType(),
                    "AbrirModalNuevaColonia",
                    "openModalNuevaColonia();",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                MostrarMensajeError(
                    "No fue posible cargar los municipios.");
            }
        }
        private void CargarMunicipiosColonia()
        {
            var municipios = ctx.Municipios
                .AsNoTracking()
                .Where(m => m.prioritario == true)
                .OrderBy(m => m.MUNICIPIO)
                .Select(m => new
                {
                    m.MunicipioID,
                    m.MUNICIPIO
                })
                .ToList();

            ddlMunicipioColonia.DataSource = municipios;

            ddlMunicipioColonia.DataTextField = "MUNICIPIO";

            ddlMunicipioColonia.DataValueField = "MunicipioID";

            ddlMunicipioColonia.DataBind();

            ddlMunicipioColonia.Items.Insert(
                0,
                new ListItem("-- Seleccione municipio --", "0"));

            ddlMunicipioColonia.SelectedIndex = 0;
        }

        protected void btnGuardarColonia_Click(
    object sender, EventArgs e)
        {
            try
            {
                // VALIDAR MUNICIPIO

                if (!int.TryParse(
                        ddlMunicipioColonia.SelectedValue,
                        out int municipioId) ||
                    municipioId <= 0)
                {
                    MostrarMensajeError(
                        "Seleccione un municipio.");

                    ddlMunicipioColonia.Focus();

                    return;
                }


                // VALIDAR NOMBRE DE COLONIA

                string nombreColonia =
                    txtNombreColonia.Text.Trim().ToUpperInvariant();

                if (string.IsNullOrWhiteSpace(nombreColonia))
                {
                    MostrarMensajeError(
                        "Capture el nombre de la colonia.");

                    txtNombreColonia.Focus();

                    return;
                }


                // ELIMINAR ESPACIOS REPETIDOS

                nombreColonia =
                    System.Text.RegularExpressions.Regex.Replace(
                        nombreColonia, @"\s+", " ");


                // VALIDAR MUNICIPIO PRIORITARIO

                bool municipioValido = ctx.Municipios
                    .Any(m =>
                        m.MunicipioID == municipioId &&
                        m.prioritario == true);

                if (!municipioValido)
                {
                    MostrarMensajeError(
                        "El municipio seleccionado no existe " +
                        "o no está registrado como prioritario.");

                    return;
                }


                // VALIDAR COLONIA DUPLICADA

                bool existeColonia = ctx.Colonias.Any(c =>
                    c.MunicipioID == municipioId &&
                    c.Borrado == false &&
                    c.colonia != null &&
                    c.colonia.Trim().ToUpper() == nombreColonia);

                if (existeColonia)
                {
                    MostrarMensajeError(
                        "La colonia ya se encuentra registrada " +
                        "en el municipio seleccionado.");

                    return;
                }


                // CREAR NUEVO REGISTRO

                var nuevaColonia = ctx.Colonias.Create();

                nuevaColonia.MunicipioID = municipioId;

                nuevaColonia.colonia = nombreColonia;

                nuevaColonia.Borrado = false;
                nuevaColonia.FechaBorrado = null;
                nuevaColonia.UsuarioBorrado = null;


                // GUARDAR EN BASE DE DATOS

                ctx.Colonias.Add(nuevaColonia);

                ctx.SaveChanges();


                // LIMPIAR FORMULARIO

                txtNombreColonia.Text = string.Empty;

                ddlMunicipioColonia.SelectedIndex = 0;


                // ACTUALIZAR GRID PRINCIPAL

                CargarGrid(txtBuscar.Text.Trim());

                UpdatePanel1.Update();


                // CERRAR MODAL Y MOSTRAR CONFIRMACIÓN

                ScriptManager.RegisterStartupScript(
                    this.Page,
                    this.GetType(),
                    "ColoniaGuardada",
                    "closeModalNuevaColonia(); Correcto();",
                    true);
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var entidad in ex.EntityValidationErrors)
                {
                    foreach (var error in entidad.ValidationErrors)
                    {
                        System.Diagnostics.Trace.TraceError(
                            $"{error.PropertyName}: {error.ErrorMessage}");
                    }
                }

                MostrarMensajeError(
                    "Verifique los datos de la colonia.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                MostrarMensajeError(
                    "Ocurrió un error al guardar la colonia.");
            }
        }

        protected void gvmunicipios_RowCommand(
    object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName != "EditarMunicipio" &&
                    e.CommandName != "VerColonias")
                {
                    return;
                }

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out int municipioId) ||
                    municipioId <= 0)
                {
                    MostrarMensajeError(
                        "No se pudo identificar el municipio.");

                    return;
                }

                switch (e.CommandName)
                {
                    case "EditarMunicipio":

                        CargarMunicipioEditar(municipioId);

                        break;

                    case "VerColonias":

                        CargarColoniasMunicipio(municipioId);

                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                MostrarMensajeError(
                    "Ocurrió un error al procesar la solicitud.");
            }
        }



        private void CargarMunicipioEditar(int municipioId)
        {
            MunicipioSeleccionadoId = null;
            var municipio = ctx.Municipios
                .AsNoTracking()
                .FirstOrDefault(m => m.MunicipioID == municipioId);
            if (municipio == null)
            {
                MostrarMensajeError(
                    "No se encontró el municipio seleccionado.");

                return;
            }
            // GUARDAR IDENTIFICADOR
            MunicipioSeleccionadoId = municipio.MunicipioID;
            // CARGAR INFORMACIÓN
            txtMunicipioEditar.Text = municipio.MUNICIPIO;
            chkPrioritario.Checked =
                municipio.prioritario == true;
            chkPoblacionIndigena.Checked =
                municipio.p_indigena == true;
            chkProgramaIstmo.Checked =
                municipio.programa_istmo == true;
            // ACTUALIZAR CONTENIDO DEL MODAL
            updModalMunicipio.Update();
            // MOSTRAR MODAL
            ScriptManager.RegisterStartupScript(
                this.Page,
                this.GetType(),
                "openModalEditarMunicipio",
                "openModalEditarMunicipio();",
                true);
        }

        protected void btnGuardarMunicipio_Click(
        object sender, EventArgs e)
        {
            try
            {
                // VALIDAR MUNICIPIO SELECCIONADO
                if (!MunicipioSeleccionadoId.HasValue)
                {
                    MostrarMensajeError(
                        "No hay un municipio seleccionado.");

                    return;
                }

                int municipioId = MunicipioSeleccionadoId.Value;

                // CONSULTAR REGISTRO
                var municipio = ctx.Municipios
                    .FirstOrDefault(
                        m => m.MunicipioID == municipioId);

                if (municipio == null)
                {
                    MostrarMensajeError(
                        "El municipio seleccionado no existe.");

                    return;
                }

                // VALIDAR SI EXISTEN CAMBIOS
                bool existenCambios =
                    municipio.prioritario != chkPrioritario.Checked ||
                    municipio.p_indigena != chkPoblacionIndigena.Checked ||
                    municipio.programa_istmo != chkProgramaIstmo.Checked;

                if (!existenCambios)
                {
                    MostrarMensajeError(
                        "No se han realizado modificaciones.");

                    return;
                }

                // ACTUALIZAR INFORMACIÓN
                municipio.prioritario =
                    chkPrioritario.Checked;

                municipio.p_indigena =
                    chkPoblacionIndigena.Checked;

                municipio.programa_istmo =
                    chkProgramaIstmo.Checked;

                // GUARDAR EN BASE DE DATOS
                ctx.SaveChanges();

                // LIMPIAR IDENTIFICADOR
                MunicipioSeleccionadoId = null;

                // RECARGAR GRID CONSERVANDO BÚSQUEDA
                CargarGrid(txtBuscar.Text.Trim());

                // ACTUALIZAR GRID
                UpdatePanel1.Update();

                // CERRAR MODAL Y MOSTRAR CONFIRMACIÓN
                ScriptManager.RegisterStartupScript(
                    this.Page,
                    this.GetType(),
                    "MunicipioActualizado",
                    "closeModalEditarMunicipio(); Correcto();",
                    true);
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var entidad in ex.EntityValidationErrors)
                {
                    foreach (var error in entidad.ValidationErrors)
                    {
                        System.Diagnostics.Trace.TraceError(
                            $"{error.PropertyName}: {error.ErrorMessage}");
                    }
                }

                MostrarMensajeError(
                    "Error de validación al guardar el municipio.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());

                MostrarMensajeError(
                    "No fue posible guardar las modificaciones.");
            }
        }

        private void MostrarMensajeError(string mensaje)
        {
            string mensajeSeguro =
                HttpUtility.JavaScriptStringEncode(mensaje, true);

            ScriptManager.RegisterStartupScript(
                this.Page,
                this.GetType(),
                "ErrorOperacion",
                $"ErrorOperacion({mensajeSeguro});",
                true);
        }

        private int? MunicipioSeleccionadoId
        {
            get
            {
                return ViewState["MunicipioSeleccionadoId"] as int?;
            }
            set
            {
                ViewState["MunicipioSeleccionadoId"] = value;
            }
        }
        private string SortExpression
        {
            get
            {
                return ViewState["SortExpression"] as string
                    ?? "MUNICIPIO";
            }
            set
            {
                ViewState["SortExpression"] = value;
            }
        }

        private string SortDirection
        {
            get
            {
                return ViewState["SortDirection"] as string
                    ?? "ASC";
            }
            set
            {
                ViewState["SortDirection"] = value;
            }
        }
        protected void gvmunicipios_PageIndexChanging(
        object sender, GridViewPageEventArgs e)
        {
            gvmunicipios.PageIndex = e.NewPageIndex;
            gvmunicipios.SelectedIndex = -1;

            CargarGrid(txtBuscar.Text.Trim());
        }
        protected string TextoIndicador(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return "SIN DEFINIR";

            string texto = Convert.ToString(valor);

            if (texto == "1" ||
                texto.Equals("True", StringComparison.OrdinalIgnoreCase))
            {
                return "SÍ";
            }

            if (texto == "0" ||
                texto.Equals("False", StringComparison.OrdinalIgnoreCase))
            {
                return "NO";
            }

            return "SIN DEFINIR";
        }

        protected string EstiloIndicador(object valor)
        {
            switch (TextoIndicador(valor))
            {
                case "SÍ":
                    return "label label-success";

                case "NO":
                    return "label label-default";

                default:
                    return "label label-warning";
            }
        }


        protected void gvmunicipios_Sorting(
        object sender, GridViewSortEventArgs e)
        {
            if (SortExpression == e.SortExpression)
            {
                SortDirection = SortDirection == "ASC"
                    ? "DESC"
                    : "ASC";
            }
            else
            {
                SortExpression = e.SortExpression;
                SortDirection = "ASC";
            }

            gvmunicipios.PageIndex = 0;
            gvmunicipios.SelectedIndex = -1;

            CargarGrid(txtBuscar.Text.Trim());
        }
       


        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvmunicipios.PageIndex = 0;
            gvmunicipios.SelectedIndex = -1;

            CargarGrid(txtBuscar.Text.Trim());
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;

            SortExpression = "MUNICIPIO";
            SortDirection = "ASC";

            gvmunicipios.PageIndex = 0;
            gvmunicipios.SelectedIndex = -1;

            CargarGrid();

            txtBuscar.Focus();
        }

        private void CargarGrid(string busqueda = "")
        {
            try
            {
                busqueda = busqueda?.Trim() ?? string.Empty;
                var query = ctx.Municipios
                    .AsNoTracking()
                    .AsQueryable();
                // BÚSQUEDA
                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    query = query.Where(u =>
                        u.MUNICIPIO != null &&
                        u.MUNICIPIO.Contains(busqueda));
                }

                bool isAsc = SortDirection == "ASC";
                // ORDENAMIENTO
                switch (SortExpression)
                {
                    case "prioritario":

                        query = isAsc
                            ? query.OrderBy(u => u.prioritario)
                                   .ThenBy(u => u.MUNICIPIO)
                            : query.OrderByDescending(u => u.prioritario)
                                   .ThenBy(u => u.MUNICIPIO);
                        break;

                    case "p_indigena":
                        query = isAsc
                            ? query.OrderBy(u => u.p_indigena)
                                   .ThenBy(u => u.MUNICIPIO)
                            : query.OrderByDescending(u => u.p_indigena)
                                   .ThenBy(u => u.MUNICIPIO);
                        break;

                    case "programa_istmo":
                        query = isAsc
                            ? query.OrderBy(u => u.programa_istmo)
                                   .ThenBy(u => u.MUNICIPIO)
                            : query.OrderByDescending(u => u.programa_istmo)
                                   .ThenBy(u => u.MUNICIPIO);
                        break;

                    case "MUNICIPIO":
                    default:
                        query = isAsc
                            ? query.OrderBy(u => u.MUNICIPIO)
                            : query.OrderByDescending(u => u.MUNICIPIO);
                        break;
                }

                var municipios = query.ToList();
                gvmunicipios.DataSource = municipios;
                gvmunicipios.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error al cargar municipios: " + ex.ToString());
            }
        }
        protected void PageDropDownListAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow pagerRow = gvmunicipios.BottomPagerRow;
            if (pagerRow != null)
            {
                DropDownList pageList = (DropDownList)pagerRow.FindControl("PageDropDownListAdmin");
                if (pageList != null)
                {
                    gvmunicipios.PageIndex = pageList.SelectedIndex;

                    CargarGrid(txtBuscar.Text.Trim());
                }
            }
        }

        protected void gvmunicipios_DataBound(object sender, EventArgs e)
        {
            try
            {
                GridViewRow pagerRow = gvmunicipios.BottomPagerRow;
                if (pagerRow == null) return;

                DropDownList pageList = (DropDownList)pagerRow.FindControl("PageDropDownListAdmin");
                Label pageLabel = (Label)pagerRow.FindControl("CurrentPageLabelt");

                if (pageList != null)
                {
                    pageList.Items.Clear();
                    for (int i = 0; i < gvmunicipios.PageCount; i++)
                    {
                        int pageNumber = i + 1;
                        ListItem item = new ListItem(pageNumber.ToString(), i.ToString());
                        if (i == gvmunicipios.PageIndex)
                        {
                            item.Selected = true;
                        }
                        pageList.Items.Add(item);
                    }
                }
                if (pageLabel != null)
                {
                    int currentPage = gvmunicipios.PageIndex + 1;
                    pageLabel.Text = "Página " + currentPage.ToString() + " de " + gvmunicipios.PageCount.ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en DataBound: " + ex.Message);
            }
        }

        private void CargarColoniasMunicipio(
       int municipioId,
       bool abrirModal = true)
        {
            try
            {
                // CONSULTAR MUNICIPIO

                var municipio = ctx.Municipios
                    .AsNoTracking()
                    .Where(m => m.MunicipioID == municipioId)
                    .Select(m => new
                    {
                        m.MunicipioID,
                        m.MUNICIPIO
                    })
                    .FirstOrDefault();

                if (municipio == null)
                {
                    MunicipioColoniasId = null;

                    MostrarMensajeError(
                        "No se encontró el municipio seleccionado.");

                    return;
                }

                MunicipioColoniasId = municipioId;


                // CONSULTAR COLONIAS ACTIVAS

                var colonias = ctx.Colonias
                    .AsNoTracking()
                    .Where(c =>
                        c.MunicipioID == municipioId &&
                        c.Borrado == false)
                    .OrderBy(c => c.colonia)
                    .Select(c => new
                    {
                        c.id,
                        c.colonia
                    })
                    .ToList();


                // MOSTRAR MUNICIPIO

                txtMunicipioVerColonias.Text =
                    municipio.MUNICIPIO;


                // TOTAL DE COLONIAS ACTIVAS

                lblTotalColonias.Text =
                    colonias.Count.ToString();


                // CARGAR GRIDVIEW

                gvColoniasPrioritarias.DataSource = colonias;

                gvColoniasPrioritarias.DataBind();


                // ACTUALIZAR MODAL

                updModalVerColonias.Update();


                // ABRIR MODAL SOLAMENTE CUANDO SEA NECESARIO

                if (abrirModal)
                {
                    ScriptManager.RegisterStartupScript(
                        this.Page,
                        this.GetType(),
                        "AbrirModalVerColonias",
                        "openModalVerColonias();",
                        true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                MostrarMensajeError(
                    "No fue posible consultar las colonias.");
            }
        }


        protected void gvColoniasPrioritarias_RowCommand(
    object sender,
    GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EliminarColonia")
                return;

            if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out int coloniaId) ||
                coloniaId <= 0)
            {
                MostrarMensajeError(
                    "No se pudo identificar la colonia.");

                return;
            }

            EliminarColoniaLogicamente(coloniaId);
        }


        private void EliminarColoniaLogicamente(int coloniaId)
        {
            try
            {
                // VALIDAR MUNICIPIO SELECCIONADO

                if (!MunicipioColoniasId.HasValue)
                {
                    MostrarMensajeError(
                        "No hay un municipio seleccionado.");

                    return;
                }

                int municipioId = MunicipioColoniasId.Value;


                // CONSULTAR COLONIA

                var colonia = ctx.Colonias.FirstOrDefault(c =>
                    c.id == coloniaId &&
                    c.MunicipioID == municipioId);

                if (colonia == null)
                {
                    MostrarMensajeError(
                        "No se encontró la colonia seleccionada.");

                    return;
                }


                // VALIDAR SI YA FUE ELIMINADA

                if (colonia.Borrado == true)
                {
                    MostrarMensajeError(
                        "La colonia ya se encuentra eliminada.");

                    CargarColoniasMunicipio(municipioId, false);

                    return;
                }


                // APLICAR BORRADO LÓGICO

                colonia.Borrado = true;

                colonia.FechaBorrado = DateTime.Now;

                colonia.UsuarioBorrado = User.Identity.Name;


                // GUARDAR CAMBIOS

                ctx.SaveChanges();


                // RECARGAR COLONIAS SIN CERRAR EL MODAL

                CargarColoniasMunicipio(
                    municipioId,
                    false);


                // MOSTRAR CONFIRMACIÓN

                ScriptManager.RegisterStartupScript(
                    this.Page,
                    this.GetType(),
                    "ColoniaEliminada",
                    "Swal.fire({" +
                        "title: '¡Colonia eliminada!'," +
                        "text: 'Se desactivó correctamente la colonia prioritaria.'," +
                        "icon: 'success'," +
                        "confirmButtonText: 'Aceptar'" +
                    "});",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error al eliminar colonia: " + ex.ToString());

                MostrarMensajeError(
                    "No fue posible eliminar la colonia.");
            }
        }
        private int? MunicipioColoniasId
        {
            get
            {
                return ViewState["MunicipioColoniasId"] as int?;
            }
            set
            {
                ViewState["MunicipioColoniasId"] = value;
            }
        }

        public override void Dispose()
        {
            if (ctx != null)
            {
                ctx.Dispose();
            }
            base.Dispose();
        }
    }
}