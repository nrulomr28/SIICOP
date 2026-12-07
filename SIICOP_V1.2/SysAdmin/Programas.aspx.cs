using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SIICOP_V1._2.Datos;

namespace SIICOP_V1._2.SysAdmin
{
    public partial class Programas : Page
    {
        private readonly SIICOPEntities ctx = new SIICOPEntities();

        private int? ProgramaEditarId
        {
            get
            {
                return ViewState["ProgramaEditarId"] as int?;
            }
            set
            {
                ViewState["ProgramaEditarId"] = value;
            }
        }

        private int ProgramaAdminId
        {
            get
            {
                return (int?)ViewState["ProgramaAdminId"] ?? 0;
            }
            set
            {
                ViewState["ProgramaAdminId"] = value;
            }
        }

        private string Orden
        {
            get
            {
                return (string)ViewState["Orden"] ?? "Dependencia";
            }
            set
            {
                ViewState["Orden"] = value;
            }
        }

        private bool Ascendente
        {
            get
            {
                return (bool?)ViewState["Ascendente"] ?? true;
            }
            set
            {
                ViewState["Ascendente"] = value;
            }
        }


        private void CargarDependencias(
            DropDownList ddl,
            string inicial,
            int seleccionar = 0)
        {
            var datos = ctx.Cat_Dependencias
                .AsNoTracking()
                .OrderBy(d => d.DependenciaNombre)
                .ToList()
                .Select(d => new
                {
                    d.DependenciaId,

                    Nombre = string.IsNullOrWhiteSpace(
                        d.DependenciaSiglas)

                        ? d.DependenciaNombre

                        : d.DependenciaSiglas + " - " +
                          d.DependenciaNombre
                })
                .ToList();

            ddl.Items.Clear();

            ddl.DataSource = datos;
            ddl.DataTextField = "Nombre";
            ddl.DataValueField = "DependenciaId";

            ddl.DataBind();

            ddl.Items.Insert(
                0, new ListItem(inicial, "0"));

            Seleccionar(ddl, seleccionar);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Ejecutar(() =>
                {
                    CargarDependencias(
                        ddlFiltroDependencia,
                        "-- Todas --");

                    CargarGrid();
                });
            }
        }

        protected override void OnUnload(EventArgs e)
        {
            try
            {
                ctx.Dispose();
            }
            finally
            {
                base.OnUnload(e);
            }
        }


        private void Ejecutar(Action operacion)
        {
            try
            {
                operacion();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Programas: " + ex.ToString());

                Mensaje(
                    "No fue posible completar la operación. " +
                    "Compruebe si se guardó antes de reintentar.",
                    "error");
            }
        }

        private void Script(string clave, string codigo)
        {
            ScriptManager.RegisterStartupScript(
                Page,
                GetType(),
                clave,
                codigo,
                true);
        }

        private void Mensaje(
            string texto,
            string icono = "warning")
        {
            Script(
                "ProgramaMensaje",
                "programaMensaje(" +
                HttpUtility.JavaScriptStringEncode(texto, true) +
                "," +
                HttpUtility.JavaScriptStringEncode(icono, true) +
                ");");
        }

        private void Abrir(string id)
        {
            Script(
                "ProgramaAbrir",
                "programaModal('" + id + "',true);");
        }

        private static int Id(DropDownList ddl)
        {
            int id;

            return int.TryParse(ddl.SelectedValue, out id)
                ? id
                : 0;
        }

        private static void Seleccionar(
            DropDownList ddl,
            int id)
        {
            ddl.ClearSelection();

            var item = ddl.Items.FindByValue(id.ToString());

            if (item != null)
                item.Selected = true;

            else if (ddl.Items.Count > 0)
                ddl.SelectedIndex = 0;
        }

        private static string Normalizar(string texto)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                (texto ?? "").Trim(),
                @"\s+",
                " ");
        }

        private static string ConEstado(
            string nombre,
            bool? activo)
        {
            return (nombre ?? "SIN NOMBRE") +
                (activo == true
                    ? ""
                    : activo == null
                        ? " (SIN DEFINIR)"
                        : " (INACTIVO)");
        }

        protected string TextoEstado(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return "SIN DEFINIR";

            return Convert.ToBoolean(valor)
                ? "ACTIVO"
                : "INACTIVO";
        }

        protected string EstiloEstado(object valor)
        {
            string estado = TextoEstado(valor);

            return "label " +
                (estado == "ACTIVO"
                    ? "label-success"
                    : estado == "INACTIVO"
                        ? "label-default"
                        : "label-warning");
        }

        private void ActualizarPrincipal(string mensaje)
        {
            CargarGrid();

            updProgramas.Update();

            Mensaje(mensaje, "success");
        }



        private void CargarGrid(string busqueda = null)
        {
            string texto =
                (busqueda ?? txtBuscar.Text ?? "").Trim();

            int filtro = Id(ddlFiltroDependencia);

            // CONSULTA PRINCIPAL

            var query =
                from p in ctx.tb_programa.AsNoTracking()

                join d in ctx.Cat_Dependencias.AsNoTracking()
                    on p.DependenciaId equals
                    (int?)d.DependenciaId into dependencias

                from d in dependencias.DefaultIfEmpty()

                select new
                {
                    p.programasID,
                    p.NombrePrograma,
                    p.DependenciaId,
                    p.activo,

                    Dependencia =
                        d.DependenciaNombre ?? "SIN DEPENDENCIA",

                    Siglas = d.DependenciaSiglas
                };



            if (filtro > 0)
            {
                query = query.Where(p =>
                    p.DependenciaId == filtro);
            }


            if (ddlFiltroEstado.SelectedValue == "1")
            {
                query = query.Where(p =>
                    p.activo == true);
            }

            if (ddlFiltroEstado.SelectedValue == "0")
            {
                query = query.Where(p =>
                    p.activo == false ||
                    p.activo == null);
            }



            if (!string.IsNullOrWhiteSpace(texto))
            {
                query = query.Where(p =>
                    p.NombrePrograma.Contains(texto) ||
                    p.Dependencia.Contains(texto) ||
                    p.Siglas.Contains(texto));
            }



            var datos = query.Select(p => new
            {
                p.programasID,
                p.NombrePrograma,
                p.Dependencia,
                p.activo,

                TotalSubprogramas =
                    ctx.TB_subprograma.Count(s =>
                        s.programasID == p.programasID),

                TotalAcciones =
                    ctx.Cat_Acciones.Count(a =>

                        ((a.subprogramaId == null ||
                          a.subprogramaId == 0) &&
                          a.IdPrograma == p.programasID)

                        ||

                        (a.subprogramaId > 0 &&

                         (a.IdPrograma == null ||
                          a.IdPrograma == 0 ||
                          a.IdPrograma == p.programasID) &&

                         ctx.TB_subprograma.Any(s =>
                             s.subprogramaId == a.subprogramaId &&
                             s.programasID == p.programasID))),

                TotalSubacciones =
                    ctx.Cat_SubAcciones.Count(sa =>

                        ctx.Cat_Acciones.Any(a =>

                            a.AccionesID == sa.AccionesID &&

                            (
                                ((a.subprogramaId == null ||
                                  a.subprogramaId == 0) &&
                                  a.IdPrograma == p.programasID)

                                ||

                                (a.subprogramaId > 0 &&

                                 (a.IdPrograma == null ||
                                  a.IdPrograma == 0 ||
                                  a.IdPrograma == p.programasID) &&

                                 ctx.TB_subprograma.Any(s =>
                                     s.subprogramaId ==
                                         a.subprogramaId &&
                                     s.programasID ==
                                         p.programasID))
                            )))
            });

            var ordenados = datos.OrderBy(p => p.Dependencia);

            switch (Orden)
            {
                case "NombrePrograma":

                    ordenados = Ascendente
                        ? datos.OrderBy(p => p.NombrePrograma)
                        : datos.OrderByDescending(p => p.NombrePrograma);

                    break;

                case "TotalSubprogramas":

                    ordenados = Ascendente
                        ? datos.OrderBy(p => p.TotalSubprogramas)
                        : datos.OrderByDescending(p => p.TotalSubprogramas);

                    break;

                case "TotalAcciones":

                    ordenados = Ascendente
                        ? datos.OrderBy(p => p.TotalAcciones)
                        : datos.OrderByDescending(p => p.TotalAcciones);

                    break;

                case "TotalSubacciones":

                    ordenados = Ascendente
                        ? datos.OrderBy(p => p.TotalSubacciones)
                        : datos.OrderByDescending(p => p.TotalSubacciones);

                    break;

                case "activo":

                    ordenados = Ascendente
                        ? datos.OrderBy(p => p.activo)
                        : datos.OrderByDescending(p => p.activo);

                    break;

                default:

                    ordenados = Ascendente
                        ? datos.OrderBy(p => p.Dependencia)
                        : datos.OrderByDescending(p => p.Dependencia);

                    break;
            }

            var lista = ordenados
            .ThenBy(p => p.NombrePrograma)
            .ThenBy(p => p.programasID)
            .ToList()
            .OrderByDescending(p => p.activo == true)
            .ToList();



            int paginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    (double)lista.Count / gvProgramas.PageSize));

            gvProgramas.PageIndex = Math.Min(
                gvProgramas.PageIndex,
                paginas - 1);


            gvProgramas.DataSource = lista;
            gvProgramas.DataBind();
        }

        protected void btnBuscar_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                gvProgramas.PageIndex = 0;

                CargarGrid();
            });
        }

        protected void btnLimpiar_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                txtBuscar.Text = string.Empty;

                Seleccionar(ddlFiltroDependencia, 0);

                ddlFiltroEstado.SelectedValue = "todos";

                Orden = "Dependencia";
                Ascendente = true;

                gvProgramas.PageIndex = 0;

                CargarGrid();
            });
        }

        protected void ddlFiltroDependencia_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            btnBuscar_Click(sender, e);
        }

        protected void gvProgramas_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            Ejecutar(() =>
            {
                gvProgramas.PageIndex = e.NewPageIndex;

                CargarGrid();
            });
        }

        protected void gvProgramas_Sorting(
            object sender,
            GridViewSortEventArgs e)
        {
            Ejecutar(() =>
            {
                Ascendente =
                    Orden != e.SortExpression || !Ascendente;

                Orden = e.SortExpression;

                gvProgramas.PageIndex = 0;

                CargarGrid();
            });
        }




        private IQueryable<Cat_Acciones> AccionesPrograma(
            int programaId)
        {
            return ctx.Cat_Acciones.Where(a =>


                ((a.subprogramaId == null ||
                  a.subprogramaId == 0) &&
                  a.IdPrograma == programaId)

                ||

                     (a.subprogramaId > 0 &&

                 (a.IdPrograma == null ||
                  a.IdPrograma == 0 ||
                  a.IdPrograma == programaId) &&

                 ctx.TB_subprograma.Any(s =>
                     s.subprogramaId == a.subprogramaId &&
                     s.programasID == programaId)));
        }

        private IQueryable<Cat_Acciones> AccionesAmbito(
            int programaId,
            int ambito)
        {
            var query = AccionesPrograma(programaId);



            if (ambito == -1)
            {
                return query.Where(a =>
                    a.subprogramaId == null ||
                    a.subprogramaId == 0);
            }


            return query.Where(a =>
                ambito > 0 &&
                a.subprogramaId == ambito);
        }

        private bool AmbitoValido(int ambito)
        {
            return ProgramaAdminId > 0 &&

                ctx.tb_programa.Any(p =>
                    p.programasID == ProgramaAdminId) &&

                (ambito == -1 ||

                 (ambito > 0 &&
                  ctx.TB_subprograma.Any(s =>
                      s.subprogramaId == ambito &&
                      s.programasID == ProgramaAdminId)));
        }

        private bool AccionValida(int id)
        {
            int ambito = Id(ddlSubprograma);

            return id > 0 &&
                AmbitoValido(ambito) &&
                AccionesAmbito(ProgramaAdminId, ambito)
                    .Any(a => a.AccionesID == id);
        }
        protected void btnNuevoPrograma_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                ProgramaEditarId = 0;

                lblTituloPrograma.Text = "Registrar programa";

                txtPrograma.Text = string.Empty;

                chkProgramaActivo.Checked = true;

                CargarDependencias(
                    ddlDependenciaPrograma,
                    "-- Seleccione --");

                updModalPrograma.Update();

                Abrir("ModalEditarPrograma");
            });
        }

        protected void gvProgramas_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditarPrograma" &&
                e.CommandName != "AdministrarPrograma")
            {
                return;
            }

            Ejecutar(() =>
            {
                int id;

                if (!int.TryParse(
                        Convert.ToString(e.CommandArgument),
                        out id) ||
                    id <= 0)
                {
                    Mensaje("Programa inválido.");
                    return;
                }

                var programa = ctx.tb_programa
                    .AsNoTracking()
                    .FirstOrDefault(p =>
                        p.programasID == id);

                if (programa == null)
                {
                    Mensaje("No se encontró el programa.");
                    return;
                }

                switch (e.CommandName)
                {
                    case "EditarPrograma":

                        ProgramaEditarId = id;

                        lblTituloPrograma.Text =
                            "Modificar programa";

                        txtPrograma.Text =
                            programa.NombrePrograma;

                        chkProgramaActivo.Checked =
                            programa.activo == true;

                        CargarDependencias(
                            ddlDependenciaPrograma,
                            "-- Seleccione --",
                            programa.DependenciaId ?? 0);

                        updModalPrograma.Update();

                        Abrir("ModalEditarPrograma");

                        break;

                    case "AdministrarPrograma":

                        ProgramaAdminId = id;

                        lblProgramaSeleccionado.Text =
                            HttpUtility.HtmlEncode(
                                programa.NombrePrograma);

                        CargarSubprogramas();

                        updAdministrarPrograma.Update();

                        Abrir("ModalAdministrarPrograma");

                        break;
                }
            });
        }

        protected void btnGuardarPrograma_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                if (!ProgramaEditarId.HasValue)
                {
                    Mensaje(
                        "Abra el formulario de edición nuevamente.");

                    return;
                }

                int programaId = ProgramaEditarId.Value;

                int dependenciaId =
                    Id(ddlDependenciaPrograma);

                string nombre =
                    Normalizar(txtPrograma.Text);


                if (dependenciaId <= 0 ||
                    !ctx.Cat_Dependencias.Any(d =>
                        d.DependenciaId == dependenciaId))
                {
                    Mensaje("Seleccione una dependencia válida.");

                    return;
                }


                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Mensaje("Capture el nombre del programa.");

                    return;
                }


                string nombreComparacion =
                    nombre.ToUpperInvariant();

                bool existe = ctx.tb_programa.Any(p =>
                    p.programasID != programaId &&
                    p.DependenciaId == dependenciaId &&
                    p.NombrePrograma.Trim().ToUpper()
                        == nombreComparacion);

                if (existe)
                {
                    Mensaje(
                        "El programa ya existe en la dependencia.");

                    return;
                }

                bool esNuevo = programaId == 0;

                var programa = esNuevo

                    ? ctx.tb_programa.Create()

                    : ctx.tb_programa.FirstOrDefault(p =>
                        p.programasID == programaId);

                if (programa == null)
                {
                    Mensaje("No se encontró el programa.");
                    return;
                }


                if (!esNuevo &&
                    programa.DependenciaId.HasValue &&
                    programa.DependenciaId.Value > 0 &&
                    programa.DependenciaId != dependenciaId)
                {
                    Mensaje(
                        "No se permite cambiar la dependencia " +
                        "de un programa existente en esta pantalla.");

                    return;
                }



                programa.NombrePrograma = nombre;

                programa.DependenciaId = dependenciaId;

                programa.activo =
                    chkProgramaActivo.Checked;

                if (esNuevo)
                {
                    ctx.tb_programa.Add(programa);
                }

                ctx.SaveChanges();

                ProgramaEditarId = null;

                CargarGrid();

                updProgramas.Update();



                Script(
                    "ProgramaGuardado",
                    "programaModal('ModalEditarPrograma',false);" +
                    "programaMensaje(" +
                    "'Programa guardado correctamente.','success');");
            });
        }


        private void CargarSubprogramas(
            int seleccionar = 0,
            int accion = 0,
            int subaccion = 0)
        {
            int programaId = ProgramaAdminId;

            var datos = ctx.TB_subprograma
                .AsNoTracking()
                .Where(s => s.programasID == programaId)
                .OrderBy(s => s.NombreSubPrograma)
                .ToList()
                .Select(s => new
                {
                    s.subprogramaId,

                    Nombre = ConEstado(
                        s.NombreSubPrograma,
                        s.activo)
                })
                .ToList();

            ddlSubprograma.Items.Clear();

            ddlSubprograma.DataSource = datos;
            ddlSubprograma.DataTextField = "Nombre";
            ddlSubprograma.DataValueField = "subprogramaId";

            ddlSubprograma.DataBind();

            ddlSubprograma.Items.Insert(
                0,
                new ListItem(
                    "-- Nuevo subprograma --", "0"));

            ddlSubprograma.Items.Insert(
                1,
                new ListItem(
                    "-- Acciones directas del programa --", "-1"));

            Seleccionar(ddlSubprograma, seleccionar);



            int conflictos = ctx.Cat_Acciones.Count(a =>
                a.subprogramaId > 0 &&

                (
                    (a.IdPrograma == programaId &&
                     !ctx.TB_subprograma.Any(s =>
                         s.subprogramaId == a.subprogramaId &&
                         s.programasID == programaId))

                    ||

                    (a.IdPrograma != null &&
                     a.IdPrograma != 0 &&
                     a.IdPrograma != programaId &&

                     ctx.TB_subprograma.Any(s =>
                         s.subprogramaId == a.subprogramaId &&
                         s.programasID == programaId))
                ));

            lblAvisoRelaciones.Text = conflictos > 0

                ? "Hay " + conflictos +
                  " acciones con vínculos inconsistentes; " +
                  "no se editan aquí."

                : string.Empty;

            CargarSubprogramaEditar(accion, subaccion);
        }

        private void CargarSubprogramaEditar(
            int accion = 0,
            int subaccion = 0)
        {
            int subprogramaId = Id(ddlSubprograma);

            int programaId = ProgramaAdminId;

            var subprograma = ctx.TB_subprograma
                .AsNoTracking()
                .FirstOrDefault(s =>
                    s.subprogramaId == subprogramaId &&
                    s.programasID == programaId &&
                    subprogramaId > 0);



            txtSubprograma.Text = subprograma == null

                ? string.Empty

                : subprograma.NombreSubPrograma;

            chkSubprogramaActivo.Checked =
                subprograma == null || subprograma.activo;

            lblProgramaCompartido.Text =

              subprograma != null &&
              subprograma.ProgramaCompartidoID.HasValue &&
              subprograma.ProgramaCompartidoID.Value != 0

              ? "ProgramaCompartidoID: " +
                subprograma.ProgramaCompartidoID +
                " (se conserva; los cambios pueden afectar " +
                "usos compartidos)."

              : string.Empty;

            bool editar =
                subprogramaId == 0 || subprograma != null;

            txtSubprograma.Enabled = editar;

            chkSubprogramaActivo.Enabled = editar;

            btnGuardarSubprograma.Enabled = editar;

            btnGuardarSubprograma.Text = subprogramaId == 0

                ? "Registrar subprograma"

                : "Actualizar subprograma";



            CargarAcciones(accion, subaccion);
        }

        protected void ddlSubprograma_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                CargarSubprogramaEditar();
            });
        }

        protected void btnGuardarSubprograma_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                int programaId = ProgramaAdminId;

                int subprogramaId = Id(ddlSubprograma);

                string nombre =
                    Normalizar(txtSubprograma.Text);


                if (programaId <= 0 ||
                    subprogramaId < 0 ||
                    !ctx.tb_programa.Any(p =>
                        p.programasID == programaId))
                {
                    Mensaje(
                        "Seleccione un programa y un " +
                        "subprograma válido.");

                    return;
                }


                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Mensaje("Capture el nombre del subprograma.");

                    return;
                }



                string nombreComparacion =
                    nombre.ToUpperInvariant();

                bool existe = ctx.TB_subprograma.Any(s =>
                    s.programasID == programaId &&
                    s.subprogramaId != subprogramaId &&
                    s.NombreSubPrograma.Trim().ToUpper()
                        == nombreComparacion);

                if (existe)
                {
                    Mensaje("El subprograma ya existe.");

                    return;
                }

                bool esNuevo = subprogramaId == 0;

                var subprograma = esNuevo

                    ? ctx.TB_subprograma.Create()

                    : ctx.TB_subprograma.FirstOrDefault(s =>
                        s.subprogramaId == subprogramaId &&
                        s.programasID == programaId);

                if (subprograma == null)
                {
                    Mensaje("No se encontró el subprograma.");

                    return;
                }


                if (esNuevo)
                {
                    subprograma.programasID = programaId;

                    subprograma.ProgramaCompartidoID = null;
                }


                subprograma.NombreSubPrograma = nombre;

                subprograma.activo =
                    chkSubprogramaActivo.Checked;

                if (esNuevo)
                {
                    ctx.TB_subprograma.Add(subprograma);
                }

                ctx.SaveChanges();


                int accionId = esNuevo
                    ? 0
                    : Id(ddlAccion);

                int subaccionId = esNuevo
                    ? 0
                    : Id(ddlSubaccion);

                CargarSubprogramas(
                    subprograma.subprogramaId,
                    accionId,
                    subaccionId);

                ActualizarPrincipal(
                    "Subprograma guardado correctamente.");
            });
        }



        private void CargarAcciones(
            int seleccionar = 0,
            int subaccion = 0)
        {
            int ambito = Id(ddlSubprograma);

            bool valido = AmbitoValido(ambito);

            var datos = AccionesAmbito(
                    ProgramaAdminId,
                    valido ? ambito : 0)
                .AsNoTracking()
                .OrderBy(a => a.AccionesNombre)
                .ToList()
                .Select(a => new
                {
                    a.AccionesID,

                    Nombre = ConEstado(
                        a.AccionesNombre,
                        a.activo)
                })
                .ToList();

            ddlAccion.Items.Clear();

            ddlAccion.DataSource = datos;
            ddlAccion.DataTextField = "Nombre";
            ddlAccion.DataValueField = "AccionesID";

            ddlAccion.DataBind();

            ddlAccion.Items.Insert(
                0,
                new ListItem("-- Nueva acción --", "0"));

            Seleccionar(ddlAccion, seleccionar);

            ddlAccion.Enabled = valido;

            CargarAccionEditar(subaccion);
        }

        private void CargarAccionEditar(int subaccion = 0)
        {
            int ambito = Id(ddlSubprograma);

            int accionId = Id(ddlAccion);

            bool valido = AmbitoValido(ambito);

            var accion = AccionesAmbito(
                    ProgramaAdminId,
                    ambito)
                .AsNoTracking()
                .FirstOrDefault(a =>
                    a.AccionesID == accionId &&
                    accionId > 0);


            txtAccion.Text = accion == null

                ? string.Empty

                : accion.AccionesNombre;

            chkAccionActiva.Checked =
                accion == null || accion.activo == true;



            bool editar =
                valido &&
                (accionId == 0 || accion != null);

            txtAccion.Enabled = editar;

            chkAccionActiva.Enabled = editar;

            btnGuardarAccion.Enabled = editar;

            btnGuardarAccion.Text = accionId == 0

                ? "Registrar acción"

                : "Actualizar acción";

            CargarSubacciones(subaccion);
        }

        protected void ddlAccion_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                CargarAccionEditar();
            });
        }

        protected void btnGuardarAccion_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                int programaId = ProgramaAdminId;

                int ambito = Id(ddlSubprograma);

                int accionId = Id(ddlAccion);

                string nombre =
                    Normalizar(txtAccion.Text);



                if (!AmbitoValido(ambito) ||
                    accionId < 0)
                {
                    Mensaje(
                        "Seleccione un subprograma existente " +
                        "o acciones directas.");

                    return;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Mensaje("Capture el nombre de la acción.");

                    return;
                }


                var query = AccionesAmbito(
                    programaId,
                    ambito);

                string nombreComparacion =
                    nombre.ToUpperInvariant();

                bool existe = query.Any(a =>
                    a.AccionesID != accionId &&
                    a.AccionesNombre.Trim().ToUpper()
                        == nombreComparacion);

                if (existe)
                {
                    Mensaje(
                        "La acción ya existe en este ámbito.");

                    return;
                }

                bool esNuevo = accionId == 0;

                var accion = esNuevo

                    ? ctx.Cat_Acciones.Create()

                    : query.FirstOrDefault(a =>
                        a.AccionesID == accionId);

                if (accion == null)
                {
                    Mensaje(
                        "No se encontró la acción dentro " +
                        "de este programa.");

                    return;
                }

                if (esNuevo)
                {
                    accion.IdPrograma = programaId;

                    accion.subprogramaId = ambito == -1

                        ? (int?)null

                        : ambito;
                }


                accion.AccionesNombre = nombre;

                accion.activo =
                    chkAccionActiva.Checked;

                if (esNuevo)
                {
                    ctx.Cat_Acciones.Add(accion);
                }

                ctx.SaveChanges();

                CargarAcciones(
                    accion.AccionesID,
                    esNuevo ? 0 : Id(ddlSubaccion));

                ActualizarPrincipal(
                    "Acción guardada correctamente.");
            });
        }



        private void CargarSubacciones(
            int seleccionar = 0)
        {
            int accionId = Id(ddlAccion);

            bool valido = AccionValida(accionId);

            var datos = ctx.Cat_SubAcciones
                .AsNoTracking()
                .Where(s =>
                    valido &&
                    s.AccionesID == accionId)
                .OrderBy(s => s.SubAccion)
                .ToList()
                .Select(s => new
                {
                    s.SubAccionesId,

                    Nombre = ConEstado(
                        s.SubAccion,
                        s.activo)
                })
                .ToList();

            ddlSubaccion.Items.Clear();

            ddlSubaccion.DataSource = datos;
            ddlSubaccion.DataTextField = "Nombre";
            ddlSubaccion.DataValueField = "SubAccionesId";

            ddlSubaccion.DataBind();

            ddlSubaccion.Items.Insert(
                0,
                new ListItem(
                    "-- Nueva subacción --", "0"));

            Seleccionar(ddlSubaccion, seleccionar);

            ddlSubaccion.Enabled = valido;

            CargarSubaccionEditar();
        }

        private void CargarSubaccionEditar()
        {
            int accionId = Id(ddlAccion);

            int subaccionId = Id(ddlSubaccion);

            bool valido = AccionValida(accionId);

            var subaccion = ctx.Cat_SubAcciones
                .AsNoTracking()
                .FirstOrDefault(s =>
                    valido &&
                    s.SubAccionesId == subaccionId &&
                    s.AccionesID == accionId &&
                    subaccionId > 0);



            txtSubaccion.Text = subaccion == null

                ? string.Empty

                : subaccion.SubAccion;

            chkSubaccionActiva.Checked =
                subaccion == null ||
                subaccion.activo == true;

            bool editar =
                valido &&
                (subaccionId == 0 || subaccion != null);

            txtSubaccion.Enabled = editar;

            chkSubaccionActiva.Enabled = editar;

            btnGuardarSubaccion.Enabled = editar;

            btnGuardarSubaccion.Text = subaccionId == 0

                ? "Registrar subacción"

                : "Actualizar subacción";
        }

        protected void ddlSubaccion_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                CargarSubaccionEditar();
            });
        }

        protected void btnGuardarSubaccion_Click(
            object sender,
            EventArgs e)
        {
            Ejecutar(() =>
            {
                int accionId = Id(ddlAccion);

                int subaccionId = Id(ddlSubaccion);

                string nombre =
                    Normalizar(txtSubaccion.Text);


                if (!AccionValida(accionId) ||
                    subaccionId < 0)
                {
                    Mensaje("Seleccione una acción válida.");

                    return;
                }


                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Mensaje(
                        "Capture el nombre de la subacción.");

                    return;
                }



                string nombreComparacion =
                    nombre.ToUpperInvariant();

                bool existe = ctx.Cat_SubAcciones.Any(s =>
                    s.AccionesID == accionId &&
                    s.SubAccionesId != subaccionId &&
                    s.SubAccion.Trim().ToUpper()
                        == nombreComparacion);

                if (existe)
                {
                    Mensaje("La subacción ya existe.");

                    return;
                }


                bool esNuevo = subaccionId == 0;

                var subaccion = esNuevo

                    ? ctx.Cat_SubAcciones.Create()

                    : ctx.Cat_SubAcciones.FirstOrDefault(s =>
                        s.SubAccionesId == subaccionId &&
                        s.AccionesID == accionId);

                if (subaccion == null)
                {
                    Mensaje("No se encontró la subacción.");

                    return;
                }


                if (esNuevo)
                {
                    subaccion.AccionesID = accionId;
                }


                subaccion.SubAccion = nombre;

                subaccion.activo =
                    chkSubaccionActiva.Checked;

                if (esNuevo)
                {
                    ctx.Cat_SubAcciones.Add(subaccion);
                }

                ctx.SaveChanges();

                CargarSubacciones(
                    subaccion.SubAccionesId);

                ActualizarPrincipal(
                    "Subacción guardada correctamente.");
            });
        }



    }

}
