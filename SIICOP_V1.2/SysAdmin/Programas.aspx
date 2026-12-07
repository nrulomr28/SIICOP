<%@ Page Title="Administración de programas"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Programas.aspx.cs"
    Inherits="SIICOP_V1._2.SysAdmin.Programas" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <style>
        .programas-admin .modal-header {
            background: #337ab7;
            color: #fff;
        }

        .programas-admin .modal-header .close {
            color: #fff;
            opacity: 1;
        }

        .programas-admin .modal-body {
            max-height: 70vh;
            overflow-y: auto;
            padding: 20px;
        }

        .programas-admin .panel-heading {
            font-weight: bold;
        }

        .programas-admin textarea {
            resize: vertical;
        }

        .programas-admin .form-group {
            margin-bottom: 15px;
        }

        .programas-admin .modal-footer {
            background: #f7f8fa;
        }
    </style>

    <script type="text/javascript">

        function programaModal(id, abrir) {

            var el = document.getElementById(id);

            if (!el)
                return;

 

            if (window.bootstrap &&
                bootstrap.Modal &&
                typeof bootstrap.Modal.getOrCreateInstance === 'function') {

                var m = abrir
                    ? bootstrap.Modal.getOrCreateInstance(el)
                    : bootstrap.Modal.getInstance(el);

                if (m) {
                    if (abrir)
                        m.show();
                    else
                        m.hide();
                }



            } else if (window.jQuery &&
                typeof jQuery.fn.modal === 'function') {

                jQuery(el).modal(abrir ? 'show' : 'hide');

            } else {

                console.error(
                    'Bootstrap Modal no está disponible. Revise Site.Master.');

            }
        }

        function programaMensaje(mensaje, icono) {

            if (window.Swal &&
                typeof Swal.fire === 'function') {

                Swal.fire({

                    title: icono === 'success'
                        ? '¡Correcto!'
                        : 'Atención',

                    text: mensaje,
                    icon: icono,
                    confirmButtonText: 'Aceptar'

                });

            } else {

                window.alert(mensaje);

            }
        }

    </script>




    <div class="container-fluid">

        <h3 class="text-center">
            Administración de programas, subprogramas y acciones
        </h3>

        <asp:UpdatePanel
            ID="updProgramas"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>    

                <div class="row" style="margin:15px 0;">     
                    <div class="col-md-4 form-group">
                        <label>Dependencia</label>

                        <asp:DropDownList
                            ID="ddlFiltroDependencia"
                            runat="server"
                            CssClass="form-control"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlFiltroDependencia_SelectedIndexChanged" />

                    </div>


      

                    <div class="col-md-3 form-group">

                        <label>Estado</label>

                        <asp:DropDownList
                            ID="ddlFiltroEstado"
                            runat="server"
                            CssClass="form-control"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlFiltroDependencia_SelectedIndexChanged">

                            <asp:ListItem Value="todos">
                                Todos
                            </asp:ListItem>

                            <asp:ListItem Value="1">
                                Activos
                            </asp:ListItem>

                            <asp:ListItem Value="0">
                                Inactivos / sin definir
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>


       

                    <div class="col-md-5 form-group">

                        <label>Buscar</label>

                        <div class="input-group">

                            <asp:TextBox
                                ID="txtBuscar"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Programa o dependencia" />

                            <span class="input-group-btn">

                                <asp:LinkButton
                                    ID="btnBuscar"
                                    runat="server"
                                    CssClass="btn btn-primary"
                                    CausesValidation="false"
                                    OnClick="btnBuscar_Click">

                                    Buscar

                                </asp:LinkButton>

                                <asp:LinkButton
                                    ID="btnLimpiar"
                                    runat="server"
                                    CssClass="btn btn-default"
                                    CausesValidation="false"
                                    OnClick="btnLimpiar_Click">

                                    Limpiar

                                </asp:LinkButton>

                            </span>

                        </div>

                    </div>

                </div>




                <div class="text-right"
                    style="margin-bottom:15px;">

                    <asp:LinkButton
                        ID="btnNuevoPrograma"
                        runat="server"
                        CssClass="btn btn-success"
                        CausesValidation="false"
                        OnClick="btnNuevoPrograma_Click">

                        <i class="fas fa-plus-circle"></i>
                        Nuevo programa

                    </asp:LinkButton>

                </div>


                <%-- GRIDVIEW PRINCIPAL --%>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvProgramas"
                        runat="server"
                        AutoGenerateColumns="false"
                        DataKeyNames="programasID"
                        CssClass="table table-bordered table-striped table-hover"
                        AllowPaging="true"
                        PageSize="10"
                        AllowSorting="true"
                        OnSorting="gvProgramas_Sorting"
                        OnPageIndexChanging="gvProgramas_PageIndexChanging"
                        OnRowCommand="gvProgramas_RowCommand"
                        EmptyDataText="No se encontraron programas.">

                        <HeaderStyle
                            BackColor="#337ab7"
                            ForeColor="White" />

                        <Columns>

                            <%-- DEPENDENCIA --%>

                            <asp:BoundField
                                DataField="Dependencia"
                                HeaderText="Dependencia"
                                SortExpression="Dependencia" />


                            <%-- PROGRAMA --%>

                            <asp:BoundField
                                DataField="NombrePrograma"
                                HeaderText="Programa"
                                SortExpression="NombrePrograma" />


                            <%-- TOTAL SUBPROGRAMAS --%>

                            <asp:BoundField
                                DataField="TotalSubprogramas"
                                HeaderText="Subprogramas"
                                SortExpression="TotalSubprogramas" />


                            <%-- TOTAL ACCIONES --%>

                            <asp:BoundField
                                DataField="TotalAcciones"
                                HeaderText="Acciones"
                                SortExpression="TotalAcciones" />


                            <%-- TOTAL SUBACCIONES --%>

                            <asp:BoundField
                                DataField="TotalSubacciones"
                                HeaderText="Subacciones"
                                SortExpression="TotalSubacciones" />


                            <%-- ESTADO --%>

                            <asp:TemplateField
                                HeaderText="Estado"
                                SortExpression="activo">

                                <ItemTemplate>

                                   <asp:Label
                                    runat="server"
                                    Text='<%# object.Equals(Eval("activo"), true)
                                        ? "ACTIVO" : "INACTIVO" %>'
                                    CssClass='<%# object.Equals(Eval("activo"), true)
                                        ? "label label-success" : "label label-danger" %>' />

                                </ItemTemplate>

                            </asp:TemplateField>


                            <%-- ACCIONES ADMINISTRATIVAS --%>

                            <asp:TemplateField HeaderText="Administrar">

                                <ItemTemplate>

                                    <asp:LinkButton
                                        runat="server"
                                        CssClass="btn btn-primary btn-sm"
                                        CausesValidation="false"
                                        CommandName="EditarPrograma"
                                        CommandArgument='<%# Eval("programasID") %>'
                                        ToolTip="Editar programa">

                                        <i class="fas fa-edit"></i>
                                        Editar

                                    </asp:LinkButton>

                                    <asp:LinkButton
                                        runat="server"
                                        CssClass="btn btn-info btn-sm"
                                        CausesValidation="false"
                                        CommandName="AdministrarPrograma"
                                        CommandArgument='<%# Eval("programasID") %>'
                                        ToolTip="Administrar jerarquía">

                                        <i class="fas fa-list"></i>
                                        Administrar

                                    </asp:LinkButton>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>


    <div class="modal fade programas-admin"
        id="ModalEditarPrograma"
        tabindex="-1"
        role="dialog"
        aria-labelledby="tituloPrograma">

        <div class="modal-dialog" role="document">

            <div class="modal-content">

                <asp:UpdatePanel
                    ID="updModalPrograma"
                    runat="server"
                    UpdateMode="Conditional">

                    <ContentTemplate>

                        <%-- ENCABEZADO --%>

                        <div class="modal-header">

                            <button type="button"
                                class="close"
                                aria-label="Cerrar"
                                onclick="programaModal('ModalEditarPrograma',false);">

                                &times;

                            </button>

                            <h4 id="tituloPrograma"
                                class="modal-title">

                                <asp:Label
                                    ID="lblTituloPrograma"
                                    runat="server" />

                            </h4>

                        </div>


                        <%-- CONTENIDO --%>

                        <div class="modal-body">

                            <%-- DEPENDENCIA --%>

                            <div class="form-group">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="ddlDependenciaPrograma"
                                    Text="Dependencia *" />

                                <asp:DropDownList
                                    ID="ddlDependenciaPrograma"
                                    runat="server"
                                    CssClass="form-control" />

                            </div>


                            <%-- NOMBRE DEL PROGRAMA --%>

                            <div class="form-group">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtPrograma"
                                    Text="Nombre del programa *" />

                                <asp:TextBox
                                    ID="txtPrograma"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="MultiLine"
                                    Rows="3" />

                            </div>


                            <%-- ESTADO --%>

                            <asp:CheckBox
                                ID="chkProgramaActivo"
                                runat="server"
                                Text=" Programa activo" />

                        </div>


                        <%-- BOTONES --%>

                        <div class="modal-footer">

                            <button type="button"
                                class="btn btn-default"
                                onclick="programaModal('ModalEditarPrograma',false);">

                                Cancelar

                            </button>

                            <asp:LinkButton
                                ID="btnGuardarPrograma"
                                runat="server"
                                CssClass="btn btn-success"
                                CausesValidation="false"
                                OnClick="btnGuardarPrograma_Click">

                                <i class="fas fa-save"></i>
                                Guardar programa

                            </asp:LinkButton>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>

        </div>

    </div>


    <div class="modal fade programas-admin"
        id="ModalAdministrarPrograma"
        tabindex="-1"
        role="dialog"
        aria-labelledby="tituloAdminPrograma">

        <div class="modal-dialog modal-lg" role="document">

            <div class="modal-content">

                <asp:UpdatePanel
                    ID="updAdministrarPrograma"
                    runat="server"
                    UpdateMode="Conditional">

                    <ContentTemplate>

                        <%-- ENCABEZADO --%>

                        <div class="modal-header">

                            <button type="button"
                                class="close"
                                aria-label="Cerrar"
                                onclick="programaModal('ModalAdministrarPrograma',false);">

                                &times;

                            </button>

                            <h4 id="tituloAdminPrograma"
                                class="modal-title">

                                Administración de subprogramas y acciones

                            </h4>

                        </div>


                        <%-- CONTENIDO --%>

                        <div class="modal-body">

                            <%-- PROGRAMA SELECCIONADO --%>

                            <div class="alert alert-info">

                                <strong>Programa:</strong>

                                <asp:Label
                                    ID="lblProgramaSeleccionado"
                                    runat="server" />

                            </div>

                            <asp:Label
                                ID="lblAvisoRelaciones"
                                runat="server"
                                CssClass="text-warning" />


                            <%-- ================================= --%>
                            <%-- 1. SUBPROGRAMAS                   --%>
                            <%-- ================================= --%>

                            <div class="panel panel-primary">

                                <div class="panel-heading">

                                    1. Subprogramas

                                </div>

                                <div class="panel-body">
                          <div class="form-group">

                                        <asp:Label
                                            runat="server"
                                            AssociatedControlID="ddlSubprograma"
                                            Text="Seleccionar registro" />

                                        <asp:DropDownList
                                            ID="ddlSubprograma"
                                            runat="server"
                                            CssClass="form-control"
                                            AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlSubprograma_SelectedIndexChanged" />

                                    </div>


                 

                                    <asp:Label
                                        ID="lblProgramaCompartido"
                                        runat="server"
                                        CssClass="text-warning" />


                      

                                    <div class="form-group">

                                        <asp:Label
                                            runat="server"
                                            AssociatedControlID="txtSubprograma"
                                            Text="Nombre del subprograma *" />

                                        <asp:TextBox
                                            ID="txtSubprograma"
                                            runat="server"
                                            CssClass="form-control"
                                            TextMode="MultiLine"
                                            Rows="2" />

                                    </div>


                        
                                    <asp:CheckBox
                                        ID="chkSubprogramaActivo"
                                        runat="server"
                                        Text=" Habilitado" />


              

                                    <div class="text-right">

                                        <asp:LinkButton
                                            ID="btnGuardarSubprograma"
                                            runat="server"
                                            CssClass="btn btn-success"
                                            CausesValidation="false"
                                            OnClick="btnGuardarSubprograma_Click">

                                            Guardar

                                        </asp:LinkButton>

                                    </div>

                                </div>

                            </div>


                  
                            <div class="panel panel-primary">

                                <div class="panel-heading">

                                    2. Acciones

                                </div>

                                <div class="panel-body">

       

                                    <div class="form-group">

                                        <asp:Label
                                            runat="server"
                                            AssociatedControlID="ddlAccion"
                                            Text="Seleccionar registro" />

                                        <asp:DropDownList
                                            ID="ddlAccion"
                                            runat="server"
                                            CssClass="form-control"
                                            AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlAccion_SelectedIndexChanged" />

                                    </div>


                    

                                    <div class="form-group">

                                        <asp:Label
                                            runat="server"
                                            AssociatedControlID="txtAccion"
                                            Text="Nombre de la acción *" />

                                        <asp:TextBox
                                            ID="txtAccion"
                                            runat="server"
                                            CssClass="form-control"
                                            TextMode="MultiLine"
                                            Rows="2" />

                                    </div>


                  

                                    <asp:CheckBox
                                        ID="chkAccionActiva"
                                        runat="server"
                                        Text=" Habilitado" />


            

                                    <div class="text-right">

                                        <asp:LinkButton
                                            ID="btnGuardarAccion"
                                            runat="server"
                                            CssClass="btn btn-success"
                                            CausesValidation="false"
                                            OnClick="btnGuardarAccion_Click">

                                            Guardar

                                        </asp:LinkButton>

                                    </div>

                                </div>

                            </div>



                            <div class="panel panel-primary">

                                <div class="panel-heading">

                                    3. Subacciones

                                </div>

                                <div class="panel-body">

                      

                                    <div class="form-group">

                                        <asp:Label
                                            runat="server"
                                            AssociatedControlID="ddlSubaccion"
                                            Text="Seleccionar registro" />

                                        <asp:DropDownList
                                            ID="ddlSubaccion"
                                            runat="server"
                                            CssClass="form-control"
                                            AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlSubaccion_SelectedIndexChanged" />

                                    </div>



                                    <div class="form-group">

                                        <asp:Label
                                            runat="server"
                                            AssociatedControlID="txtSubaccion"
                                            Text="Nombre de la subacción *" />

                                        <asp:TextBox
                                            ID="txtSubaccion"
                                            runat="server"
                                            CssClass="form-control"
                                            TextMode="MultiLine"
                                            Rows="2" />

                                    </div>


                           

                                    <asp:CheckBox
                                        ID="chkSubaccionActiva"
                                        runat="server"
                                        Text=" Habilitado" />


                     

                                    <div class="text-right">

                                        <asp:LinkButton
                                            ID="btnGuardarSubaccion"
                                            runat="server"
                                            CssClass="btn btn-success"
                                            CausesValidation="false"
                                            OnClick="btnGuardarSubaccion_Click">

                                            Guardar

                                        </asp:LinkButton>

                                    </div>

                                </div>

                            </div>

                        </div>


    
                        <div class="modal-footer">

                            <button type="button"
                                class="btn btn-primary"
                                onclick="programaModal('ModalAdministrarPrograma',false);">

                                Cerrar ventana

                            </button>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>

        </div>

    </div>

</asp:Content>