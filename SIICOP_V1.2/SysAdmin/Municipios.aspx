<%@ Page Title="Administración de Municipios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Municipios.aspx.cs" Inherits="SIICOP_V1._2.SysAdmin.Municipios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script type="text/javascript">
        function Correcto() {
            Swal.fire({
                title: "¡Correcto!",
                text: "Operación realizada con éxito",
                icon: "success",
                confirmButtonText: "Aceptar"
            });
        }
        function ErrorOperacion(mensaje) {
            Swal.fire({
                title: "¡Atención!",
                text: mensaje,
                icon: "warning",
                confirmButtonText: "Aceptar"
            });
        }
        function openModalEditarMunicipio() {
            abrirModal('ModalEditarMunicipio');
        }

        function closeModalEditarMunicipio() {
            cerrarModal('ModalEditarMunicipio');
        }

        function openModalNuevaColonia() {
            abrirModal('ModalCrearColonia');
        }

        function closeModalNuevaColonia() {
            cerrarModal('ModalCrearColonia');
        }

        function openModalEditColonia() {
            abrirModal('ModalEditarColonia');
        }

        function openModalVerColonias() {
            abrirModal('ModalVerColonias');
        }

        function abrirModal(id) {
            const elemento = document.getElementById(id);

            if (!elemento) {
                console.error('No se encontró el modal: ' + id);
                return;
            }

            const modal = bootstrap.Modal.getOrCreateInstance(elemento);

            modal.show();
        }

        function cerrarModal(id) {
            const elemento = document.getElementById(id);

            if (!elemento) {
                return;
            }

            const modal = bootstrap.Modal.getInstance(elemento);

            if (modal) {
                modal.hide();
            }
        }

        function openModalVerColonias() {
            abrirModal('ModalVerColonias');
        }

        function closeModalVerColonias() {
            cerrarModal('ModalVerColonias');
        }

        function abrirModal(id) {

            const elemento = document.getElementById(id);

            if (!elemento) {
                console.error('No se encontró el modal: ' + id);
                return;
            }

            // BOOTSTRAP 5

            if (typeof bootstrap !== 'undefined' &&
                bootstrap.Modal &&
                typeof bootstrap.Modal.getOrCreateInstance === 'function') {

                bootstrap.Modal
                    .getOrCreateInstance(elemento)
                    .show();

                return;
            }

            // BOOTSTRAP 3 Y 4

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

            // BOOTSTRAP 5

            if (typeof bootstrap !== 'undefined' &&
                bootstrap.Modal &&
                typeof bootstrap.Modal.getInstance === 'function') {

                const modal = bootstrap.Modal.getInstance(elemento);

                if (modal)
                    modal.hide();

                return;
            }

            // BOOTSTRAP 3 Y 4

            if (typeof jQuery !== 'undefined' &&
                typeof jQuery.fn.modal === 'function') {

                jQuery(elemento).modal('hide');
            }
        }
</script>
    <style>
        .municipio-modal .modal-header {
            background-color: #337ab7;
            color: #fff;
            border-radius: 5px 5px 0 0;
        }

            .municipio-modal .modal-header .close {
                color: #fff;
                opacity: 0.9;
            }

        .municipio-modal .modal-body {
            padding: 25px;
        }

        .municipio-modal .modal-footer {
            background-color: #f8f9fa;
        }

        .municipio-opcion {
            display: flex;
            align-items: center;
            padding: 15px;
            margin-bottom: 10px;
            border: 1px solid #e0e4e8;
            border-radius: 6px;
            background-color: #fff;
            transition: all 0.2s ease;
        }

            .municipio-opcion:hover {
                background-color: #f0f6fc;
                border-color: #337ab7;
            }

            .municipio-opcion input[type="checkbox"] {
                width: 19px;
                height: 19px;
                margin: 0;
                cursor: pointer;
                accent-color: #337ab7;
            }

        .municipio-opcion-texto {
            margin-left: 15px;
            flex: 1;
        }

            .municipio-opcion-texto label {
                display: block;
                margin-bottom: 4px;
                cursor: pointer;
                font-size: 14px;
            }

            .municipio-opcion-texto small {
                color: #777;
            }

        .municipio-nombre {
            font-weight: bold;
            text-transform: uppercase;
            background-color: #f5f5f5 !important;
        }

        .municipio-modal .btn {
            border-radius: 5px;
            padding: 8px 18px;
        }

        .colonias-resumen {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 20px;
            margin: 15px 0 20px;
            background-color: #f0f6fc;
            border: 1px solid #d6e4f0;
            border-left: 5px solid #337ab7;
            border-radius: 6px;
        }

            .colonias-resumen small {
                font-size: 13px;
                color: #666;
            }

        .colonias-total {
            display: block;
            color: #337ab7;
            font-size: 32px;
            font-weight: bold;
            line-height: 1.3;
        }

        .colonias-resumen i {
            font-size: 36px;
            color: #337ab7;
            opacity: 0.65;
        }

        .colonias-grid-container {
            max-height: 400px;
            overflow: auto;
            border-radius: 5px;
        }

            .colonias-grid-container .table {
                margin-bottom: 0;
            }

            .colonias-grid-container th {
                position: sticky;
                top: 0;
                background-color: #337ab7;
                color: white;
                z-index: 1;
                padding: 12px !important;
            }

            .colonias-grid-container td {
                vertical-align: middle !important;
                padding: 12px !important;
            }

            .colonias-grid-container .label {
                font-size: 12px;
                padding: 5px 10px;
                border-radius: 4px;
            }
    </style>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h3 style="text-align: center; margin-bottom: 20px;"><span>Administración y control de Municipios, Colonias Prioritarias</span></h3>
                <div class="row" style="margin-bottom: 15px;">
                    <div class="col-md-6">
                        <div class="input-group">
                            <span class="input-group-addon"><i class="fas fa-search"></i></span>
                            <asp:TextBox runat="server" ID="txtBuscar" CssClass="form-control" placeholder="Buscar por nombre ..."></asp:TextBox>
                            <span class="input-group-btn">
                                <asp:LinkButton runat="server" ID="btnBuscar" CssClass="btn btn-primary" OnClick="btnBuscar_Click">
                                        Buscar
                                </asp:LinkButton>
                                <asp:LinkButton runat="server" ID="btnLimpiar" CssClass="btn btn-default" OnClick="btnLimpiar_Click" ToolTip="Limpiar búsqueda">
                                        <i class="fas fa-eraser"></i>
                                </asp:LinkButton>
                            </span>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <asp:LinkButton
                            runat="server"
                            ID="lnkbtnAgregarColonias"
                            CssClass="btn btn-success pull-right"
                            CausesValidation="False"
                            OnClick="lnkbtnAgregarColonias_Click">

                            <i class="fas fa-plus-circle"></i>
                            Agregar colonia prioritaria

                        </asp:LinkButton>
                    </div>
                </div>

                <asp:UpdatePanel
                    ID="UpdatePanel1"
                    runat="server"
                    UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView
                            runat="server"
                            ID="gvmunicipios"
                            CssClass="table table-bordered table-hover table-striped"
                            AutoGenerateColumns="False"
                            DataKeyNames="MunicipioID"
                            CellPadding="3"
                            AllowPaging="True"
                            AllowSorting="True"
                            EnableViewState="true"
                            PageSize="10"
                            GridLines="None"
                            EmptyDataText="No se encontraron municipios."
                            OnDataBound="gvmunicipios_DataBound"
                            OnRowCommand="gvmunicipios_RowCommand"
                            OnSorting="gvmunicipios_Sorting"
                            OnPageIndexChanging="gvmunicipios_PageIndexChanging">

                            <HeaderStyle BackColor="#337ab7" ForeColor="White" />

                            <SelectedRowStyle BackColor="#d9edf7" />

                            <PagerStyle
                                HorizontalAlign="Center"
                                CssClass="GridPager" />

                            <PagerTemplate>

                                <div class="row" style="width: 100%; padding: 10px;">

                                    <div class="col-md-6 text-right">

                                        <asp:Label
                                            ID="CurrentPageLabelt"
                                            runat="server"
                                            Font-Bold="true">
                                        </asp:Label>

                                    </div>

                                    <div class="col-md-6 text-left">
                                        Ir a página:              
                                    <asp:DropDownList
                                        ID="PageDropDownListAdmin"
                                        runat="server"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="PageDropDownListAdmin_SelectedIndexChanged"
                                        CssClass="form-control"
                                        Style="display: inline-block; width: auto;" />

                                    </div>

                                </div>

                            </PagerTemplate>

                            <Columns>

                                <%-- MUNICIPIO --%>

                                <asp:BoundField
                                    DataField="MUNICIPIO"
                                    HeaderText="Municipio"
                                    SortExpression="MUNICIPIO" />


                                <%-- MUNICIPIO PRIORITARIO --%>

                                <asp:TemplateField
                                    HeaderText="Prioritario"
                                    SortExpression="prioritario">

                                    <ItemTemplate>
                                        <asp:Label
                                            runat="server"
                                            Text='<%# TextoIndicador(Eval("prioritario")) %>'
                                            CssClass='<%# EstiloIndicador(Eval("prioritario")) %>' />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <%-- POBLACIÓN INDÍGENA --%>

                                <asp:TemplateField
                                    HeaderText="Población indígena"
                                    SortExpression="p_indigena">
                                    <ItemTemplate>
                                        <asp:Label
                                            runat="server"
                                            Text='<%# TextoIndicador(Eval("p_indigena")) %>'
                                            CssClass='<%# EstiloIndicador(Eval("p_indigena")) %>' />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <%-- PROGRAMA ISTMO --%>

                                <asp:TemplateField
                                    HeaderText="Programa Istmo"
                                    SortExpression="programa_istmo">
                                    <ItemTemplate>
                                        <asp:Label
                                            runat="server"
                                            Text='<%# TextoIndicador(Eval("programa_istmo")) %>'
                                            CssClass='<%# EstiloIndicador(Eval("programa_istmo")) %>' />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <%-- ACCIONES --%>

                                <asp:TemplateField HeaderText="Acciones">
                                    <ItemTemplate>
                                        <asp:LinkButton
                                            runat="server"
                                            ID="lnkEditarMunicipio"
                                            CommandName="EditarMunicipio"
                                            CommandArgument='<%# Eval("MunicipioID") %>'
                                            CssClass="btn btn-primary btn-sm"
                                            CausesValidation="False"
                                            ToolTip="Editar Municipio">
                                        <i class="fas fa-edit"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton
                                            runat="server"
                                            ID="lnkVerColonias"
                                            CommandName="VerColonias"
                                            CommandArgument='<%# Eval("MunicipioID") %>'
                                            CssClass="btn btn-info btn-sm"
                                            CausesValidation="False"
                                            ToolTip="Ver colonias prioritarias">
                                        <i class="fas fa-list"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="110px" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


    <%-- MODAL: CREAR COLONIA PRIORITARIA --%>

    <div class="modal fade municipio-modal"
        id="ModalCrearColonia"
        tabindex="-1"
        role="dialog"
        aria-labelledby="tituloAgregarColonia">

        <div class="modal-dialog" role="document">

            <div class="modal-content">

                <asp:UpdatePanel
                    ID="updModalColonia"
                    runat="server"
                    UpdateMode="Conditional">

                    <ContentTemplate>

                        <%-- ENCABEZADO --%>

                        <div class="modal-header">

                            <button type="button"
                                class="close"
                                data-dismiss="modal"
                                aria-label="Cerrar">

                                <span aria-hidden="true">&times;</span>

                            </button>

                            <h4 class="modal-title"
                                id="tituloAgregarColonia">

                                <i class="fas fa-plus-circle"></i>
                                Agregar colonia prioritaria

                        </h4>

                        </div>


                        <%-- CONTENIDO --%>

                        <div class="modal-body">

                            <div class="form-group">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="ddlMunicipioColonia"
                                    Text="Municipio *" />

                                <asp:DropDownList
                                    runat="server"
                                    ID="ddlMunicipioColonia"
                                    CssClass="form-control">
                                </asp:DropDownList>

                            </div>


                            <div class="form-group">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtNombreColonia"
                                    Text="Nombre de la colonia *" />

                                <asp:TextBox
                                    runat="server"
                                    ID="txtNombreColonia"
                                    CssClass="form-control"
                                    placeholder="Ingrese el nombre de la colonia"
                                    autocomplete="off"
                                    Style="text-transform: uppercase;" />

                            </div>


                            <div class="alert alert-info"
                                style="margin-top: 20px; margin-bottom: 0;">

                                <i class="fas fa-info-circle"></i>

                                La colonia se registrará como prioritaria
                            en el municipio seleccionado.

                       
                            </div>

                        </div>


                        <%-- BOTONES --%>

                        <div class="modal-footer">

                            <button type="button"
                                class="btn btn-danger"
                                data-dismiss="modal">

                                <i class="fas fa-times"></i>
                                Cancelar

                       
                            </button>

                            <asp:LinkButton
                                runat="server"
                                ID="btnGuardarColonia"
                                CssClass="btn btn-success"
                                CausesValidation="False"
                                OnClick="btnGuardarColonia_Click">

                            <i class="fas fa-save"></i>
                            Guardar colonia

                        </asp:LinkButton>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>

        </div>

    </div>

    <div class="modal fade municipio-modal"
        id="ModalEditarMunicipio"
        tabindex="-1"
        role="dialog"
        aria-labelledby="tituloEditarMunicipio">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <asp:UpdatePanel
                    ID="updModalMunicipio"
                    runat="server"
                    UpdateMode="Conditional">
                    <ContentTemplate>
                        <%-- ENCABEZADO --%>

                        <div class="modal-header">
                            <button type="button"
                                class="close"
                                data-dismiss="modal"
                                aria-label="Cerrar">

                                <span aria-hidden="true">&times;</span>

                            </button>

                            <h4 class="modal-title"
                                id="tituloEditarMunicipio">

                                <i class="fas fa-edit"></i>
                                Modificar municipio

                        </h4>

                        </div>


                        <%-- CONTENIDO --%>

                        <div class="modal-body">

                            <div class="form-group">

                                <asp:Label
                                    runat="server"
                                    AssociatedControlID="txtMunicipioEditar"
                                    Text="Nombre del municipio" />

                                <asp:TextBox
                                    runat="server"
                                    ID="txtMunicipioEditar"
                                    CssClass="form-control municipio-nombre"
                                    ReadOnly="true" />

                            </div>

                            <hr />


                            <%-- MUNICIPIO PRIORITARIO --%>

                            <div class="municipio-opcion">

                                <asp:CheckBox
                                    runat="server"
                                    ID="chkPrioritario" />

                                <div class="municipio-opcion-texto">

                                    <asp:Label
                                        runat="server"
                                        AssociatedControlID="chkPrioritario"
                                        Text="Municipio prioritario" />

                                    <small>Identificar como municipio prioritario.
                                </small>

                                </div>

                            </div>


                            <%-- POBLACIÓN INDÍGENA --%>

                            <div class="municipio-opcion">

                                <asp:CheckBox
                                    runat="server"
                                    ID="chkPoblacionIndigena" />

                                <div class="municipio-opcion-texto">

                                    <asp:Label
                                        runat="server"
                                        AssociatedControlID="chkPoblacionIndigena"
                                        Text="Población indígena" />

                                    <small>Indicador de población indígena.
                                </small>

                                </div>

                            </div>


                            <%-- PROGRAMA ISTMO --%>

                            <div class="municipio-opcion">

                                <asp:CheckBox
                                    runat="server"
                                    ID="chkProgramaIstmo" />

                                <div class="municipio-opcion-texto">

                                    <asp:Label
                                        runat="server"
                                        AssociatedControlID="chkProgramaIstmo"
                                        Text="Programa Istmo" />

                                    <small>Municipio perteneciente al programa Istmo.
                                </small>

                                </div>

                            </div>

                        </div>


                        <%-- BOTONES --%>

                        <div class="modal-footer">

                            <button
                                type="button"
                                class="btn btn-danger"
                                data-dismiss="modal">

                                <i class="fas fa-times"></i>
                                Cancelar

                       
                            </button>

                            <asp:LinkButton
                                runat="server"
                                ID="btnGuardarMunicipio"
                                CssClass="btn btn-success"
                                CausesValidation="False"
                                OnClick="btnGuardarMunicipio_Click">

                            <i class="fas fa-save"></i>
                            Guardar cambios

                        </asp:LinkButton>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>

        </div>

    </div>


    <%-- MODAL: VER COLONIAS PRIORITARIAS --%>

    <div class="modal fade municipio-modal"
        id="ModalVerColonias"
        tabindex="-1"
        role="dialog"
        aria-labelledby="tituloVerColonias">

        <div class="modal-dialog modal-lg" role="document">

            <div class="modal-content">

                <asp:UpdatePanel
                    ID="updModalVerColonias"
                    runat="server"
                    UpdateMode="Conditional">

                    <ContentTemplate>

                        <%-- ENCABEZADO --%>

                        <div class="modal-header">

                            <button type="button"
                                class="close"
                                aria-label="Cerrar"
                                onclick="closeModalVerColonias();">

                                <span aria-hidden="true">&times;</span>

                            </button>

                            <h4 class="modal-title"
                                id="tituloVerColonias">

                                <i class="fas fa-list"></i>
                                Colonias prioritarias

                        </h4>

                        </div>


                        <%-- CONTENIDO --%>

                        <div class="modal-body">

                            <div class="form-group">

                                <label>Municipio seleccionado</label>

                                <asp:TextBox
                                    runat="server"
                                    ID="txtMunicipioVerColonias"
                                    CssClass="form-control municipio-nombre"
                                    ReadOnly="true" />

                            </div>


                            <%-- CONTADOR DE COLONIAS --%>

                            <div class="colonias-resumen">

                                <div>
                                    <small>Total de colonias prioritarias
                                </small>

                                    <asp:Label
                                        runat="server"
                                        ID="lblTotalColonias"
                                        CssClass="colonias-total"
                                        Text="0" />
                                </div>

                                <i class="fas fa-map-marker-alt"></i>

                            </div>


                            <%-- GRID DE COLONIAS --%>

                            <div class="colonias-grid-container">

                      <asp:GridView
    runat="server"
    ID="gvColoniasPrioritarias"
    AutoGenerateColumns="False"
    DataKeyNames="id"
    OnRowCommand="gvColoniasPrioritarias_RowCommand"
    CssClass="table table-bordered table-hover table-striped"
    GridLines="None"
    ShowHeaderWhenEmpty="true"
    EmptyDataText="Este municipio no tiene colonias prioritarias activas.">

    <HeaderStyle
        BackColor="#337ab7"
        ForeColor="White" />

    <Columns>

        <%-- NUMERACIÓN --%>

        <asp:TemplateField HeaderText="#">

            <ItemTemplate>

                <%# Container.DataItemIndex + 1 %>

            </ItemTemplate>

            <ItemStyle
                Width="50px"
                HorizontalAlign="Center" />

        </asp:TemplateField>


        <%-- NOMBRE DE COLONIA --%>

        <asp:BoundField
            DataField="Colonia"
            HeaderText="Nombre de la colonia" />


        <%-- ESTADO --%>

        <asp:TemplateField HeaderText="Estado">

            <ItemTemplate>

                <span class="label label-success">

                    <i class="fas fa-check"></i>
                    Activa

                </span>

            </ItemTemplate>

            <ItemStyle
                Width="100px"
                HorizontalAlign="Center" />

        </asp:TemplateField>


        <%-- ACCIONES --%>

        <asp:TemplateField HeaderText="Acciones">

            <ItemTemplate>

                <asp:LinkButton
                    runat="server"
                    ID="lnkEliminarColonia"
                    CommandName="EliminarColonia"
                    CommandArgument='<%# Eval("id") %>'
                    CssClass="btn btn-danger btn-sm"
                    CausesValidation="False"
                    ToolTip="Eliminar colonia prioritaria"
                    OnClientClick="return confirmarEliminarColonia(this);">

                    <i class="fas fa-trash-alt"></i>

                </asp:LinkButton>

            </ItemTemplate>

            <ItemStyle
                Width="100px"
                HorizontalAlign="Center" />

        </asp:TemplateField>

    </Columns>

    <EmptyDataRowStyle
        HorizontalAlign="Center"
        ForeColor="#777777" />

</asp:GridView>

                            </div>

                        </div>


                        <%-- PIE DEL MODAL --%>

                        <div class="modal-footer">

                            <button
                                type="button"
                                class="btn btn-primary"
                                onclick="closeModalVerColonias();">

                                <i class="fas fa-times"></i>
                                Cerrar ventana

                       
                            </button>

                        </div>

                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>

        </div>

    </div>



</asp:Content>
