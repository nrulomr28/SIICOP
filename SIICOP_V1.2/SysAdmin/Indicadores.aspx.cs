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
    public partial class Indicadores : System.Web.UI.Page
    {
        private SIICOPEntities ctx;

        protected void Page_Load(object sender, EventArgs e)
        {
            ctx = new SIICOPEntities();

            if (!IsPostBack)
            {
                CargarGrid();
                CargarEntornos();
            }

        }
        protected string TextoEstado(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return "SIN DEFINIR";

            switch (Convert.ToByte(valor))
            {
                case 1:
                    return "ACTIVO";

                case 0:
                    return "INACTIVO";

                default:
                    return "SIN DEFINIR";
            }
        }

        private void CargarEntornos(int? entornoId = null)
        {
            var entornos = ctx.Cat_Entorno
                .AsNoTracking()
                .OrderBy(e => e.Entorno)
                .Select(e => new
                {
                    e.EntornoId,
                    e.Entorno
                })
                .ToList();

            ddlEntorno.Items.Clear();

            ddlEntorno.DataSource = entornos;
            ddlEntorno.DataTextField = "Entorno";
            ddlEntorno.DataValueField = "EntornoId";

            ddlEntorno.DataBind();

            ddlEntorno.Items.Insert(
                0, new ListItem("-- Seleccione entorno --", "0"));

            ddlEntorno.SelectedIndex = 0;

          

            if (entornoId.HasValue)
            {
                var item = ddlEntorno.Items.FindByValue(
                    entornoId.Value.ToString());

                if (item != null)
                {
                    ddlEntorno.SelectedValue = item.Value;
                }
            }
        }


        private void CargarIndicadores(int seleccionarId = 0)
        {
            int responsabilidadId =
                ObtenerId(ddlResponsabilidad);

            var indicadores = ctx.Cat_IndicadorDesempeno
                .AsNoTracking()
                .Where(i =>
                    i.ResponsabilidadId == responsabilidadId &&
                    responsabilidadId > 0)
                .OrderBy(i => i.DescripcionIndicador)
                .ToList()
                .Select(i => new
                {
                    i.IndicadorId,

                    Nombre = i.DescripcionIndicador +
                        (Convert.ToInt32(i.Habilitado) == 1
                            ? ""
                            : " (INACTIVO)")
                })
                .ToList();

            ddlIndicador.Items.Clear();

            ddlIndicador.DataSource = indicadores;
            ddlIndicador.DataTextField = "Nombre";
            ddlIndicador.DataValueField = "IndicadorId";

            ddlIndicador.DataBind();

            ddlIndicador.Items.Insert(
                0,
                new ListItem("-- Nuevo indicador --", "0"));

            SeleccionarValor(ddlIndicador, seleccionarId);

            EstadoControlesIndicador(responsabilidadId > 0);

            CargarIndicadorEditar();
        }



        private void SeleccionarValor(
         DropDownList ddl, int id)
        {
            var item = ddl.Items.FindByValue(id.ToString());
            if (item != null)
            {
                ddl.SelectedValue = item.Value;
            }
            else if (ddl.Items.Count > 0)
            {
                ddl.SelectedIndex = 0;
            }
        }
        private int ObtenerId(DropDownList ddl)
        {
            return int.TryParse(ddl.SelectedValue, out int id)
                ? id
                : 0;
        }
        protected void btnGuardarIndicador_Click(
    object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int ejeId = EjeSeleccionadoId;

                int dependenciaEjeId =
                    ObtenerId(ddlDependenciaEje);

                int responsabilidadId =
                    ObtenerId(ddlResponsabilidad);

                int indicadorId =
                    ObtenerId(ddlIndicador);

                string descripcion = txtIndicador.Text.Trim();

                // VALIDAR RESPONSABILIDAD
                if (responsabilidadId <= 0)
                {
                    MostrarMensaje(
                        "Seleccione una responsabilidad.");

                    return;
                }

                // VALIDAR JERARQUÍA
                bool responsabilidadValida =
                    ctx.Cat_ResponsabilidadPrincipal.Any(r =>
                        r.ResponsabilidadId == responsabilidadId &&
                        r.DependenciaEjeId == dependenciaEjeId &&
                        ctx.Cat_DependenciaEje.Any(d =>
                            d.DependenciaEjeId == dependenciaEjeId &&
                            d.EjeId == ejeId));

                if (!responsabilidadValida)
                {
                    MostrarMensaje(
                        "La responsabilidad seleccionada no es válida.");

                    return;
                }

                // VALIDAR DESCRIPCIÓN
                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    MostrarMensaje(
                        "Capture la descripción del indicador.");

                    txtIndicador.Focus();

                    return;
                }

                descripcion =
                    System.Text.RegularExpressions.Regex.Replace(
                        descripcion, @"\s+", " ");

                string descripcionComparacion =
                    descripcion.ToUpperInvariant();

                // VALIDAR DUPLICADOS
                bool existe = ctx.Cat_IndicadorDesempeno.Any(i =>
                    i.IndicadorId != indicadorId &&
                    i.ResponsabilidadId == responsabilidadId &&
                    i.DescripcionIndicador != null &&
                    i.DescripcionIndicador.Trim().ToUpper()
                        == descripcionComparacion);

                if (existe)
                {
                    MostrarMensaje(
                        "El indicador ya se encuentra registrado.");

                    return;
                }

                // IDENTIFICAR OPERACIÓN
                bool esNuevo = indicadorId == 0;

                var indicador = esNuevo
                    ? ctx.Cat_IndicadorDesempeno.Create()
                    : ctx.Cat_IndicadorDesempeno.FirstOrDefault(i =>
                        i.IndicadorId == indicadorId &&
                        i.ResponsabilidadId == responsabilidadId);

                if (indicador == null)
                {
                    MostrarMensaje(
                        "No se encontró el indicador seleccionado.");

                    return;
                }

                // ASIGNAR INFORMACIÓN
                indicador.ResponsabilidadId = responsabilidadId;

                indicador.DescripcionIndicador = descripcion;

                indicador.Habilitado =
                    chkIndicador.Checked ? (byte)1 : (byte)0;

                // AGREGAR NUEVO REGISTRO
                if (esNuevo)
                {
                    ctx.Cat_IndicadorDesempeno.Add(indicador);
                }

                // GUARDAR CAMBIOS
                ctx.SaveChanges();

                // RECARGAR Y MANTENER SELECCIÓN
                CargarIndicadores(indicador.IndicadorId);

                // ACTUALIZAR GRID PRINCIPAL
                CargarGrid(txtBuscar.Text.Trim());

                // CONFIRMACIÓN
                MostrarMensaje(
                    esNuevo
                        ? "Indicador registrado correctamente."
                        : "Indicador actualizado correctamente.",
                    "success");
            });
        }

        private void EstadoControlesResponsabilidad(bool habilitar)
        {
            ddlResponsabilidad.Enabled = habilitar;
            txtResponsabilidad.Enabled = habilitar;
            chkResponsabilidad.Enabled = habilitar;
            btnGuardarResponsabilidad.Enabled = habilitar;
        }

        private void EstadoControlesIndicador(bool habilitar)
        {
            ddlIndicador.Enabled = habilitar;
            txtIndicador.Enabled = habilitar;
            chkIndicador.Enabled = habilitar;
            btnGuardarIndicador.Enabled = habilitar;
        }
        private void CargarIndicadorEditar()
        {
            int indicadorId = ObtenerId(ddlIndicador);

            int responsabilidadId =
                ObtenerId(ddlResponsabilidad);

            // LIMPIAR CONTROLES
            txtIndicador.Text = string.Empty;
            chkIndicador.Checked = true;

            btnGuardarIndicador.Text =
                "<i class='fas fa-plus-circle'></i> " +
                "Registrar indicador";

            if (indicadorId <= 0)
                return;

            var indicador = ctx.Cat_IndicadorDesempeno
                .AsNoTracking()
                .FirstOrDefault(i =>
                    i.IndicadorId == indicadorId &&
                    i.ResponsabilidadId == responsabilidadId);

            if (indicador == null)
                return;

            // CARGAR INFORMACIÓN
            txtIndicador.Text =
                indicador.DescripcionIndicador;

            chkIndicador.Checked =
                Convert.ToInt32(indicador.Habilitado) == 1;

            btnGuardarIndicador.Text =
                "<i class='fas fa-save'></i> Actualizar indicador";
        }
        protected void btnGuardarResponsabilidad_Click(
    object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                int ejeId = EjeSeleccionadoId;

                int dependenciaEjeId =
                    ObtenerId(ddlDependenciaEje);

                int responsabilidadId =
                    ObtenerId(ddlResponsabilidad);

                string descripcion =
                    txtResponsabilidad.Text.Trim();

                // VALIDAR DEPENDENCIA
                bool dependenciaValida =
                    ctx.Cat_DependenciaEje.Any(d =>
                        d.DependenciaEjeId == dependenciaEjeId &&
                        d.EjeId == ejeId);

                if (dependenciaEjeId <= 0 || !dependenciaValida)
                {
                    MostrarMensaje("Seleccione una dependencia válida.");
                    return;
                }

                // VALIDAR DESCRIPCIÓN
                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    MostrarMensaje("Capture la responsabilidad principal.");
                    txtResponsabilidad.Focus();
                    return;
                }

                descripcion =
                    System.Text.RegularExpressions.Regex.Replace(
                        descripcion, @"\s+", " ");

                string descripcionComparacion =
                    descripcion.ToUpperInvariant();

                // VALIDAR DUPLICADOS
                bool existe = ctx.Cat_ResponsabilidadPrincipal.Any(r =>
                    r.ResponsabilidadId != responsabilidadId &&
                    r.DependenciaEjeId == dependenciaEjeId &&
                    r.DescripcionResponsabilidad != null &&
                    r.DescripcionResponsabilidad.Trim().ToUpper()
                        == descripcionComparacion);

                if (existe)
                {
                    MostrarMensaje(
                        "La responsabilidad ya se encuentra registrada.");

                    return;
                }

                // IDENTIFICAR OPERACIÓN
                bool esNuevo = responsabilidadId == 0;

                var responsabilidad = esNuevo
                    ? ctx.Cat_ResponsabilidadPrincipal.Create()
                    : ctx.Cat_ResponsabilidadPrincipal.FirstOrDefault(r =>
                        r.ResponsabilidadId == responsabilidadId &&
                        r.DependenciaEjeId == dependenciaEjeId);

                if (responsabilidad == null)
                {
                    MostrarMensaje(
                        "No se encontró la responsabilidad seleccionada.");

                    return;
                }

                // ASIGNAR INFORMACIÓN
                responsabilidad.DependenciaEjeId = dependenciaEjeId;

                responsabilidad.DescripcionResponsabilidad = descripcion;

                responsabilidad.Habilitado =
                    chkResponsabilidad.Checked ? (byte)1 : (byte)0;

                // AGREGAR SI ES NUEVA
                if (esNuevo)
                {
                    ctx.Cat_ResponsabilidadPrincipal.Add(responsabilidad);
                }

                // GUARDAR CAMBIOS
                ctx.SaveChanges();

                // RECARGAR Y MANTENER SELECCIÓN
                CargarResponsabilidades(
                    responsabilidad.ResponsabilidadId);

                // ACTUALIZAR GRID PRINCIPAL
                CargarGrid(txtBuscar.Text.Trim());

                // CONFIRMACIÓN
                MostrarMensaje(
                    esNuevo
                        ? "Responsabilidad registrada correctamente."
                        : "Responsabilidad actualizada correctamente.",
                    "success");
            });
        }

        protected void ddlResponsabilidad_SelectedIndexChanged(
     object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                CargarResponsabilidadEditar();
            });
        }

        protected void btnAsignarDependencia_Click(
        object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (!int.TryParse(
                        ddlNuevaDependencia.SelectedValue,
                        out int dependenciaId) ||
                    dependenciaId <= 0)
                {
                    MostrarMensaje("Capture una dependencia válida.");
                    return;
                }

                /*     if (!ctx.Cat_Eje.Any(e =>
                         e.EjeId == EjeSeleccionadoId))
                     {
                         MostrarMensaje("No existe el eje seleccionado.");
                         return;
                     }
                */
                bool existe = ctx.Cat_DependenciaEje.Any(d =>
                    d.EjeId == EjeSeleccionadoId &&
                    d.DependenciaId == dependenciaId);

                if (existe)
                {
                    MostrarMensaje(
                        "La dependencia ya está asignada a este eje.");

                    return;
                }

                var nueva = ctx.Cat_DependenciaEje.Create();

                nueva.EjeId = EjeSeleccionadoId;
                nueva.DependenciaId = dependenciaId;

                ctx.Cat_DependenciaEje.Add(nueva);

                ctx.SaveChanges();

                ddlNuevaDependencia.SelectedIndex = 0;

                CargarDependencias(nueva.DependenciaEjeId);

                CargarGrid(txtBuscar.Text);

                MostrarMensaje(
                    "Dependencia asignada correctamente.", "success");
            });
        }
        private void CargarResponsabilidadEditar()
        {
            int responsabilidadId = ObtenerId(ddlResponsabilidad);
            int dependenciaEjeId = ObtenerId(ddlDependenciaEje);

            // LIMPIAR CONTROLES
            txtResponsabilidad.Text = string.Empty;
            chkResponsabilidad.Checked = true;

            btnGuardarResponsabilidad.Text =
                "<i class='fas fa-plus-circle'></i> " +
                "Registrar responsabilidad";

            if (responsabilidadId > 0)
            {
                var responsabilidad = ctx.Cat_ResponsabilidadPrincipal
                    .AsNoTracking()
                    .FirstOrDefault(r =>
                        r.ResponsabilidadId == responsabilidadId &&
                        r.DependenciaEjeId == dependenciaEjeId);

                if (responsabilidad != null)
                {
                    txtResponsabilidad.Text =
                        responsabilidad.DescripcionResponsabilidad;

                    chkResponsabilidad.Checked =
                        Convert.ToInt32(responsabilidad.Habilitado) == 1;

                    btnGuardarResponsabilidad.Text =
                        "<i class='fas fa-save'></i> " +
                        "Actualizar responsabilidad";
                }
            }

            // CARGAR INDICADORES ASOCIADOS
            CargarIndicadores();
        }


        private void MostrarMensaje(
    string mensaje,
    string icono = "warning")
        {
            string textoSeguro =
                HttpUtility.JavaScriptStringEncode(mensaje, true);

            string iconoSeguro =
                HttpUtility.JavaScriptStringEncode(icono, true);

            ScriptManager.RegisterStartupScript(
                Page,
                GetType(),
                "MensajeOperacion",
                $"mostrarMensaje({textoSeguro}, {iconoSeguro});",
                true);
        }
        private void AbrirModal(string id)
        {
            string idSeguro =
                HttpUtility.JavaScriptStringEncode(id, true);

            ScriptManager.RegisterStartupScript(
                Page,
                GetType(),
                "AbrirModal",
                $"abrirModal({idSeguro});",
                true);
        }

        private void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                MostrarMensaje(
                    "No fue posible completar la operación. " +
                    "Verifique el estado del registro antes de reintentar.",
                    "error");
            }
        }


        private void CargarResponsabilidades(int seleccionarId = 0)
        {
            int dependenciaEjeId = ObtenerId(ddlDependenciaEje);

            var responsabilidades = ctx.Cat_ResponsabilidadPrincipal
                .AsNoTracking()
                .Where(r =>
                    r.DependenciaEjeId == dependenciaEjeId &&
                    dependenciaEjeId > 0)
                .OrderBy(r => r.DescripcionResponsabilidad)
                .ToList()
                .Select(r => new
                {
                    r.ResponsabilidadId,

                    Nombre = r.DescripcionResponsabilidad +
                        (Convert.ToInt32(r.Habilitado) == 1
                            ? ""
                            : " (INACTIVA)")
                })
                .ToList();

            ddlResponsabilidad.Items.Clear();

            ddlResponsabilidad.DataSource = responsabilidades;
            ddlResponsabilidad.DataTextField = "Nombre";
            ddlResponsabilidad.DataValueField = "ResponsabilidadId";

            ddlResponsabilidad.DataBind();

            ddlResponsabilidad.Items.Insert(
                0,
                new ListItem("-- Nueva responsabilidad --", "0"));

            SeleccionarValor(ddlResponsabilidad, seleccionarId);

            EstadoControlesResponsabilidad(dependenciaEjeId > 0);

            CargarResponsabilidadEditar();
        }

        protected void ddlDependenciaEje_SelectedIndexChanged(
        object sender, EventArgs e)
        {
            Ejecutar(() => CargarResponsabilidades());
        }

        protected void ddlIndicador_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                CargarIndicadorEditar();
            });
        }

        private void CargarDependenciasDisponibles()
        {
            int ejeId = EjeSeleccionadoId;

            var dependencias = ctx.Cat_Dependencias
                .AsNoTracking()
                .Where(d =>
                    !d.Cat_DependenciaEje.Any(de =>
                        de.EjeId == ejeId))
                .OrderBy(d => d.DependenciaNombre)
                .Select(d => new
                {
                    d.DependenciaId,
                    d.DependenciaNombre,
                    d.DependenciaSiglas
                })
                .ToList()
                .Select(d => new
                {
                    d.DependenciaId,

                    Nombre = string.IsNullOrWhiteSpace(d.DependenciaSiglas)
                        ? d.DependenciaNombre
                        : d.DependenciaSiglas + " - " + d.DependenciaNombre
                })
                .ToList();

            ddlNuevaDependencia.Items.Clear();

            ddlNuevaDependencia.DataSource = dependencias;
            ddlNuevaDependencia.DataTextField = "Nombre";
            ddlNuevaDependencia.DataValueField = "DependenciaId";

            ddlNuevaDependencia.DataBind();

            bool disponibles = dependencias.Count > 0;

            ddlNuevaDependencia.Items.Insert(
                0,
                new ListItem(
                    disponibles
                        ? "-- Seleccione dependencia --"
                        : "-- No hay dependencias disponibles --",
                    "0"));

            ddlNuevaDependencia.SelectedIndex = 0;

            ddlNuevaDependencia.Enabled = disponibles;

            btnAsignarDependencia.Enabled = disponibles;
        }
        private void CargarDependencias(int seleccionarId = 0)
        {
            int ejeId = EjeSeleccionadoId;

            var dependencias =
                (from d in ctx.Cat_Dependencias.AsNoTracking()

                 from de in d.Cat_DependenciaEje

                 where de.EjeId == ejeId

                 orderby d.DependenciaNombre

                 select new
                 {
                     de.DependenciaEjeId,
                     d.DependenciaNombre,
                     d.DependenciaSiglas
                 })
                 .ToList()
                 .Select(d => new
                 {
                     d.DependenciaEjeId,

                     Nombre = string.IsNullOrWhiteSpace(d.DependenciaSiglas)
                         ? d.DependenciaNombre
                         : d.DependenciaSiglas + " - " + d.DependenciaNombre
                 })
                 .ToList();

            ddlDependenciaEje.Items.Clear();

            ddlDependenciaEje.DataSource = dependencias;
            ddlDependenciaEje.DataTextField = "Nombre";
            ddlDependenciaEje.DataValueField = "DependenciaEjeId";

            ddlDependenciaEje.DataBind();

            ddlDependenciaEje.Items.Insert(
                0,
                new ListItem("-- Seleccione dependencia --", "0"));

            SeleccionarValor(ddlDependenciaEje, seleccionarId);

            ddlDependenciaEje.Enabled = dependencias.Count > 0;

            CargarDependenciasDisponibles();

            CargarResponsabilidades();
        }
        protected void btnGuardarEje_Click(
      object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                // VALIDAR ENTORNO
                if (!int.TryParse(
                        ddlEntorno.SelectedValue,
                        out int entornoId) ||
                    entornoId <= 0)
                {
                    MostrarMensaje(
                        "Seleccione un entorno.");

                    return;
                }

                // VALIDAR EXISTENCIA DEL ENTORNO
                if (!ctx.Cat_Entorno.Any(x =>
                    x.EntornoId == entornoId))
                {
                    MostrarMensaje(
                        "El entorno seleccionado no existe.");

                    return;
                }

                // VALIDAR NOMBRE
                string nombre = txtEje.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MostrarMensaje(
                        "Capture el nombre del eje.");

                    return;
                }

                nombre = System.Text.RegularExpressions.Regex.Replace(
                    nombre, @"\s+", " ");

                string nombreComparacion = nombre.ToUpperInvariant();

                int ejeId = EjeSeleccionadoId;

                // VALIDAR DUPLICADOS
                bool duplicado = ctx.Cat_Eje.Any(x =>
                    x.EjeId != ejeId &&
                    x.EntornoId == entornoId &&
                    x.Eje != null &&
                    x.Eje.Trim().ToUpper() == nombreComparacion);

                if (duplicado)
                {
                    MostrarMensaje(
                        "El eje ya se encuentra registrado.");

                    return;
                }

                // IDENTIFICAR OPERACIÓN
                bool esNuevo = ejeId == 0;

                var eje = esNuevo
                    ? ctx.Cat_Eje.Create()
                    : ctx.Cat_Eje.FirstOrDefault(x =>
                        x.EjeId == ejeId);

                if (eje == null)
                {
                    MostrarMensaje(
                        "No se encontró el eje seleccionado.");

                    return;
                }

                // ASIGNAR DATOS
                eje.Eje = nombre;

                eje.EntornoId = entornoId;

                // HABILITADO ES BYTE NULLABLE
                eje.Habilitado = chkEjeHabilitado.Checked
                    ? (byte)1
                    : (byte)0;

                // AGREGAR NUEVO REGISTRO
                if (esNuevo)
                {
                    ctx.Cat_Eje.Add(eje);
                }

                // GUARDAR CAMBIOS
                ctx.SaveChanges();

                EjeSeleccionadoId = eje.EjeId;

                gvEjes.PageIndex = 0;

                CargarGrid(txtBuscar.Text);

                // CONFIRMACIÓN
                string mensaje = esNuevo
                    ? "El eje fue registrado correctamente."
                    : "El eje fue actualizado correctamente.";

                string mensajeSeguro =
                    HttpUtility.JavaScriptStringEncode(
                        mensaje, true);

                ScriptManager.RegisterStartupScript(
                    this.Page,
                    this.GetType(),
                    "EjeGuardado",
                    "cerrarModal('ModalEditarEje');" +
                    $"mostrarMensaje({mensajeSeguro}, 'success');",
                    true);
            });
        }

        protected void SeleccionarValor()
        {

        }
        protected void Ejecutar()
        {

        }

        protected void AbrirModal()
        {

        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvEjes.PageIndex = 0;
            CargarGrid(txtBuscar.Text);
        }

        protected void gvEjes_RowCommand(
        object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditarEje" &&
                e.CommandName != "AdministrarEje")
            {
                return;
            }

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out int ejeId))
            {
                return;
            }

            Ejecutar(() =>
            {
                var eje = ctx.Cat_Eje
                    .AsNoTracking()
                    .FirstOrDefault(x => x.EjeId == ejeId);

                if (eje == null)
                {
                    MostrarMensaje("No se encontró el eje.");
                    return;
                }

                EjeSeleccionadoId = ejeId;

                switch (e.CommandName)
                {
                    case "EditarEje":

                        CargarEjeEditar(ejeId);

                     //   AbrirModal("ModalEditarEje");

                        break;

                    case "AdministrarEje":

                        lblEjeSeleccionado.Text =
                            HttpUtility.HtmlEncode(eje.Eje);

                        ddlNuevaDependencia.SelectedIndex = 0;

                        CargarDependencias();

                        AbrirModal("ModalAdministrarEje");

                        break;
                }
            });
        }

        private void CargarEjeEditar(int ejeId)
        {
            var eje = ctx.Cat_Eje
                .AsNoTracking()
                .FirstOrDefault(e => e.EjeId == ejeId);

            if (eje == null)
            {
                MostrarMensaje(
                    "No se encontró el eje seleccionado.");

                return;
            }

            EjeSeleccionadoId = eje.EjeId;

            lblTituloEje.Text = "Modificar eje";

            txtEje.Text = eje.Eje;

            // HABILITADO ES BYTE?
            chkEjeHabilitado.Checked = eje.Habilitado == 1;

            // SELECCIONAR ENTORNO CORRESPONDIENTE
            CargarEntornos(eje.EntornoId);

            updModalEje.Update();

            AbrirModal("ModalEditarEje");
        }
        protected void btnNuevoEje_Click(
     object sender, EventArgs e)
        {
            try
            {
                EjeSeleccionadoId = 0;

                lblTituloEje.Text = "Registrar nuevo eje";

                txtEje.Text = string.Empty;

                chkEjeHabilitado.Checked = true;

                CargarEntornos();

                updModalEje.Update();

                AbrirModal("ModalEditarEje");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    ex.ToString());

                MostrarMensaje(
                    "No fue posible cargar el formulario.",
                    "error");
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            gvEjes.PageIndex = 0;

            CargarGrid();
        }

        protected void gvEjes_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvEjes.PageIndex = e.NewPageIndex;

            CargarGrid(txtBuscar.Text);
        }

        protected string EstiloEstado(object valor)
        {
            switch (TextoEstado(valor))
            {
                case "ACTIVO":
                    return "label label-success";

                case "INACTIVO":
                    return "label label-danger";

                default:
                    return "label label-warning";
            }
        }
        private void CargarGrid(string busqueda = "")
        {
            try
            {
                busqueda = busqueda?.Trim() ?? string.Empty;

                var query = ctx.Cat_Eje
                    .AsNoTracking()
                    .AsQueryable();

                // BÚSQUEDA POR EJE O ENTORNO
                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    query = query.Where(e =>
                        (e.Eje != null &&
                         e.Eje.Contains(busqueda)) ||

                        (e.Cat_Entorno.Entorno != null &&
                         e.Cat_Entorno.Entorno.Contains(busqueda)));
                }

                // CONSULTAR INFORMACIÓN
                var ejes = query
                    .Select(e => new
                    {
                        e.EjeId,
                        e.Eje,
                        e.EntornoId,
                        e.Habilitado,

                        Entorno = e.Cat_Entorno.Entorno
                            ?? "SIN ENTORNO",

                        // TOTAL DE DEPENDENCIAS
                        TotalDependencias =
                            e.Cat_DependenciaEje.Count(),

                        // TOTAL DE RESPONSABILIDADES
                        TotalResponsabilidades =
                            ctx.Cat_ResponsabilidadPrincipal.Count(r =>
                                ctx.Cat_DependenciaEje.Any(d =>
                                    d.DependenciaEjeId ==
                                        r.DependenciaEjeId &&
                                    d.EjeId == e.EjeId)),

                        // TOTAL DE INDICADORES
                        TotalIndicadores =
                            ctx.Cat_IndicadorDesempeno.Count(i =>
                                ctx.Cat_ResponsabilidadPrincipal.Any(r =>
                                    r.ResponsabilidadId ==
                                        i.ResponsabilidadId &&
                                    ctx.Cat_DependenciaEje.Any(d =>
                                        d.DependenciaEjeId ==
                                            r.DependenciaEjeId &&
                                        d.EjeId == e.EjeId)))
                    })
                    .OrderBy(e => e.Entorno)
                    .ThenBy(e => e.Eje)
                    .ThenBy(e => e.EjeId)
                    .ToList();

                // VALIDAR PAGINACIÓN
                int totalPaginas = (int)Math.Ceiling(
                    (double)ejes.Count / gvEjes.PageSize);

                if (gvEjes.PageIndex >= totalPaginas)
                {
                    gvEjes.PageIndex =
                        Math.Max(0, totalPaginas - 1);
                }

                // CARGAR GRIDVIEW
                gvEjes.DataSource = ejes;
                gvEjes.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error al cargar ejes: " + ex.ToString());

                MostrarMensaje(
                    "No fue posible cargar los ejes.",
                    "error");
            }
        }
        private int EjeSeleccionadoId
        {
            get
            {
                return (int?)ViewState["EjeSeleccionadoId"] ?? 0;
            }
            set
            {
                ViewState["EjeSeleccionadoId"] = value;
            }
        }



    }
}