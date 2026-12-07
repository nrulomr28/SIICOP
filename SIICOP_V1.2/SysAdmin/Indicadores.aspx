<%@ Page Title="Administración de Indicadores de desempeño" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Indicadores.aspx.cs" Inherits="SIICOP_V1._2.SysAdmin.Indicadores" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">
    <script type="text/javascript">

        function abrirModal(id) {

            const elemento = document.getElementById(id);

            if (!elemento)
                return;

            if (typeof bootstrap !== 'undefined' &&
                bootstrap.Modal &&
                typeof bootstrap.Modal.getOrCreateInstance === 'function') {

                bootstrap.Modal
                    .getOrCreateInstance(elemento)
                    .show();

                return;
            }

            if (typeof jQuery !== 'undefined' &&
                typeof jQuery.fn.modal === 'function') {

                jQuery(elemento).modal('show');
                return;
            }

            console.error('Bootstrap Modal no está disponible.');
        }

        function cerrarModal(id) {

            const elemento = document.getElementById(id);

            if (!elemento)
                return;

            if (typeof bootstrap !== 'undefined' &&
                bootstrap.Modal &&
                typeof bootstrap.Modal.getInstance === 'function') {

                const modal = bootstrap.Modal.getInstance(elemento);

                if (modal)
                    modal.hide();

                return;
            }

            if (typeof jQuery !== 'undefined' &&
                typeof jQuery.fn.modal === 'function') {

                jQuery(elemento).modal('hide');
            }
        }

        function mostrarMensaje(mensaje, icono) {

            Swal.fire({
                title: icono === 'success'
                    ? '¡Correcto!'
                    : '¡Atención!',
                text: mensaje,
                icon: icono,
                confirmButtonText: 'Aceptar'
            });
        }

</script>

    <div class="container-fluid">
        <h3 class="text-center" style="margin-bottom: 25px;">Administración de ejes e indicadores de desempeño
        </h3>
        <asp:UpdatePanel ID="updEjes" runat="server">
            <ContentTemplate>
                <div class="row" style="margin-bottom: 20px;">
                    <div class="col-md-6">
                        <div class="input-group">
                            <span class="input-group-addon">
                                <i class="fas fa-search"></i>
                            </span>
                            <asp:TextBox
                                ID="txtBuscar"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Buscar por nombre del eje..." />
                            <span class="input-group-btn">
                                <asp:LinkButton
                                    ID="btnBuscar"
                                    runat="server"
                                    CssClass="btn btn-primary"
                                    OnClick="btnBuscar_Click">
                                    Buscar
                                </asp:LinkButton>
                                <asp:LinkButton
                                    ID="btnLimpiar"
                                    runat="server"
                                    CssClass="btn btn-default"
                                    OnClick="btnLimpiar_Click">
                                    <i class="fas fa-eraser"></i>
                                </asp:LinkButton>
                            </span>
                        </div>
                    </div>

                    <div class="col-md-6">
                        <asp:LinkButton
                            ID="btnNuevoEje"
                            runat="server"
                            CssClass="btn btn-success pull-right"
                            OnClick="btnNuevoEje_Click">

                            <i class="fas fa-plus-circle"></i>
                            Nuevo eje

                        </asp:LinkButton>

                    </div>

                </div>

                <div class="table-responsive">
                    <asp:GridView
                        ID="gvEjes"
                        runat="server"
                        AutoGenerateColumns="false"
                        DataKeyNames="EjeId"
                        CssClass="table table-bordered table-hover table-striped"
                        AllowPaging="true"
                        PageSize="10"
                        GridLines="None"
                        OnRowCommand="gvEjes_RowCommand"
                        OnPageIndexChanging="gvEjes_PageIndexChanging"
                        EmptyDataText="No se encontraron ejes registrados.">
                        <HeaderStyle
                            BackColor="#337ab7"
                            ForeColor="White" />
                        <Columns>
                            <asp:BoundField
                                DataField="EjeId"
                                HeaderText="ID" />
                            <asp:BoundField
                                DataField="Eje"
                                HeaderText="Eje" />
                            <asp:BoundField
                                DataField="Entorno"
                                HeaderText="Entorno"
                                SortExpression="Entorno" />
                            <asp:BoundField
                                DataField="TotalDependencias"
                                HeaderText="Total Dependencias" />
                            <asp:BoundField
                                DataField="TotalResponsabilidades"
                                HeaderText="Total Responsabilidades" />
                            <asp:BoundField
                                DataField="TotalIndicadores"
                                HeaderText="Total Indicadores" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label
                                        runat="server"
                                        Text='<%# TextoEstado(Eval("Habilitado")) %>'
                                        CssClass='<%# EstiloEstado(Eval("Habilitado")) %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton
                                        runat="server"
                                        CommandName="EditarEje"
                                        CommandArgument='<%# Eval("EjeId") %>'
                                        CssClass="btn btn-primary btn-sm"
                                        CausesValidation="false"
                                        ToolTip="Editar eje">
                                        <i class="fas fa-edit"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton
                                        runat="server"
                                        CommandName="AdministrarEje"
                                        CommandArgument='<%# Eval("EjeId") %>'
                                        CssClass="btn btn-info btn-sm"
                                        CausesValidation="false"
                                        ToolTip="Administrar dependencias e indicadores">

                                        <i class="fas fa-list"></i>

                                    </asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

    </div>

    <%-- AQUÍ SE AGREGAN LOS MODALES --%>
<div class="modal fade"
    id="ModalEditarEje"
    tabindex="-1"
    role="dialog"
    aria-labelledby="tituloModalEje">

    <div class="modal-dialog" role="document">

        <div class="modal-content">

            <asp:UpdatePanel
                ID="updModalEje"
                runat="server"
                UpdateMode="Conditional">

                <ContentTemplate>

                    <%-- ENCABEZADO --%>

                    <div class="modal-header"
                        style="background:#337ab7; color:white;">

                        <button type="button"
                            class="close"
                            style="color:white; opacity:1;"
                            aria-label="Cerrar"
                            onclick="cerrarModal('ModalEditarEje');">

                            <span aria-hidden="true">&times;</span>

                        </button>

                        <h4 class="modal-title" id="tituloModalEje">

                            <i class="fas fa-edit"></i>

                            <asp:Label
                                ID="lblTituloEje"
                                runat="server"
                                Text="Administrar eje" />

                        </h4>

                    </div>

                    <%-- CONTENIDO --%>

                    <div class="modal-body">

                        <%-- ENTORNO --%>

                        <div class="form-group">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="ddlEntorno"
                                Text="Entorno *" />

                            <asp:DropDownList
                                ID="ddlEntorno"
                                runat="server"
                                CssClass="form-control" />

                        </div>

                        <%-- NOMBRE DEL EJE --%>

                        <div class="form-group">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtEje"
                                Text="Nombre del eje *" />

                            <asp:TextBox
                                ID="txtEje"
                                runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="3"
                                placeholder="Capture el nombre del eje..." />

                        </div>

                        <%-- ESTADO DEL EJE --%>

                        <div class="eje-estado">

                            <asp:CheckBox
                                ID="chkEjeHabilitado"
                                runat="server"
                                Checked="true" />

                            <div class="eje-estado-texto">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="chkEjeHabilitado"
                                    Text="Eje habilitado" />

                                <small>
                                    Permitir que el eje esté disponible
                                    en los formularios de SIICOP.
                                </small>

                            </div>

                        </div>

                    </div>

                    <%-- BOTONES --%>

                    <div class="modal-footer">

                        <button type="button"
                            class="btn btn-default"
                            onclick="cerrarModal('ModalEditarEje');">

                            <i class="fas fa-times"></i>
                            Cancelar

                        </button>

                        <asp:LinkButton
                            ID="btnGuardarEje"
                            runat="server"
                            CssClass="btn btn-success"
                            CausesValidation="False"
                            OnClick="btnGuardarEje_Click">

                            <i class="fas fa-save"></i>
                            Guardar eje

                        </asp:LinkButton>

                    </div>

                </ContentTemplate>

            </asp:UpdatePanel>

        </div>

    </div>

</div>

    <%-- MODAL ADMINISTRACION EJE --%>

    <div class="modal fade"
        id="ModalAdministrarEje"
        tabindex="-1"
        role="dialog">

        <div class="modal-dialog modal-lg" role="document">

            <div class="modal-content">

                <asp:UpdatePanel
                    ID="updAdministrarEje"
                    runat="server">

                    <ContentTemplate>

                        <div class="modal-header"
                            style="background: #337ab7; color: white;">

                            <h4 class="modal-title">Administración de dependencias e indicadores
                        </h4>

                        </div>

                        <div class="modal-body">

                            <div class="alert alert-info">

                                <strong>Eje seleccionado:</strong>

                                <asp:Label
                                    ID="lblEjeSeleccionado"
                                    runat="server" />

                            </div>

                            <%-- DEPENDENCIAS --%>

                          <%-- DEPENDENCIAS --%>

<div class="panel panel-primary">

    <div class="panel-heading">
        <i class="fas fa-building"></i>
        Dependencias asignadas
    </div>

    <div class="panel-body">

        <div class="form-group">

            <label>Dependencias asignadas al eje</label>

            <asp:DropDownList
                ID="ddlDependenciaEje"
                runat="server"
                CssClass="form-control"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlDependenciaEje_SelectedIndexChanged" />

        </div>

        <hr />

        <div class="form-group">

            <label>Asignar nueva dependencia</label>

            <asp:DropDownList
                ID="ddlNuevaDependencia"
                runat="server"
                CssClass="form-control" />

        </div>

        <div class="text-right">

            <asp:LinkButton
                ID="btnAsignarDependencia"
                runat="server"
                CssClass="btn btn-success"
                CausesValidation="False"
                OnClick="btnAsignarDependencia_Click">

                <i class="fas fa-plus-circle"></i>
                Asignar dependencia

            </asp:LinkButton>

        </div>

    </div>

</div>

                            <%-- RESPONSABILIDADES --%>

                            <div class="panel panel-primary">

                                <div class="panel-heading">
                                    Responsabilidades principales
                           
                                </div>

                                <div class="panel-body">

                                    <asp:DropDownList
                                        ID="ddlResponsabilidad"
                                        runat="server"
                                        CssClass="form-control"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlResponsabilidad_SelectedIndexChanged" />

                                    <br />

                                    <asp:TextBox
                                        ID="txtResponsabilidad"
                                        runat="server"
                                        TextMode="MultiLine"
                                        Rows="3"
                                        CssClass="form-control"
                                        placeholder="Descripción de la responsabilidad" />

                                    <div class="checkbox">

                                        <label>

                                            <asp:CheckBox
                                                ID="chkResponsabilidad"
                                                runat="server"
                                                Checked="true" />

                                            Habilitada

                                   
                                        </label>

                                    </div>

                                    <asp:LinkButton
                                        ID="btnGuardarResponsabilidad"
                                        runat="server"
                                        CssClass="btn btn-success"
                                        OnClick="btnGuardarResponsabilidad_Click">

                                    <i class="fas fa-save"></i>
                                    Guardar responsabilidad

                                </asp:LinkButton>

                                </div>

                            </div>

                            <%-- INDICADORES --%>

                            <div class="panel panel-primary">
                                <div class="panel-heading">
                                    Indicadores de desempeño                           
                                </div>
                                <div class="panel-body">
                                    <asp:DropDownList
                                        ID="ddlIndicador"
                                        runat="server"
                                        CssClass="form-control"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlIndicador_SelectedIndexChanged" />
                                    <br />
                                    <asp:TextBox
                                        ID="txtIndicador"
                                        runat="server"
                                        TextMode="MultiLine"
                                        Rows="3"
                                        CssClass="form-control"
                                        placeholder="Descripción del indicador" />
                                    <div class="checkbox">

                                        <label>

                                            <asp:CheckBox
                                                ID="chkIndicador"
                                                runat="server"
                                                Checked="true" />

                                            Habilitado

                                   
                                        </label>

                                    </div>

                                    <asp:LinkButton
                                        ID="btnGuardarIndicador"
                                        runat="server"
                                        CssClass="btn btn-success"
                                        OnClick="btnGuardarIndicador_Click">

                                    <i class="fas fa-save"></i>
                                    Guardar indicador

                                </asp:LinkButton>

                                </div>

                            </div>

                        </div>

                        <div class="modal-footer">

                            <button type="button"
                                class="btn btn-primary"
                                onclick="cerrarModal('ModalAdministrarEje');">
                                Cerrar ventana

                       
                            </button>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>

        </div>

    </div>

</asp:Content>
