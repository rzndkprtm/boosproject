<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Order_Sales_Default" MasterPageFile="~/Site.master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Order Sales" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .order-filter-card { border: 1px solid #e9ecef; border-radius: 10px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04); overflow: hidden; background: #fff; }
        .order-filter-card .card-header { background: #f8f9fa; border-bottom: 1px solid #e9ecef; padding: 0.85rem 1.25rem; }
        .order-filter-card .filter-title { display: flex; align-items: center; gap: 0.55rem; margin: 0; color: #495057; font-size: 0.9rem; font-weight: 600; line-height: 1.2; }
        .order-filter-card .filter-title i { font-size: 0.95rem; }
        .order-filter-card .card-body { padding: 1rem 1.25rem; }
        .order-filter-card .input-group { height: 42px; }
        .order-filter-card .input-group-text { display: flex; align-items: center; justify-content: center; min-width: 95px; padding: 0.375rem 0.75rem; background: #f8f9fa; border-color: #dee2e6; color: #495057; font-size: 0.85rem; font-weight: 600; white-space: nowrap; }
        .order-filter-card .form-select { height: 42px; border-color: #dee2e6; color: #495057; font-size: 0.9rem; box-shadow: none; cursor: pointer; }
        .order-filter-card .form-select:hover { border-color: #adb5bd; }
        .order-filter-card .form-select:focus { border-color: #86b7fe; box-shadow: 0 0 0 0.15rem rgba(13, 110, 253, 0.10); }
        .order-list-card { border: 1px solid #e9ecef; border-radius: 10px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04); overflow: visible !important; background: #fff; }
        .order-list-card .card-header { background: #fff; border-bottom: 1px solid #e9ecef; padding: 1rem 1.25rem; overflow: visible !important; }
        .order-list-card .card-body { overflow: visible !important; }
        .order-list-card .input-group { height: 42px; }
        .order-list-card .input-group-text { display: flex; align-items: center; justify-content: center; min-width: 75px; padding: 0.375rem 0.75rem; background: #f8f9fa; border-color: #dee2e6; color: #495057; font-size: 0.85rem; font-weight: 600; white-space: nowrap; }
        .order-list-card .form-select, .order-list-card .form-control { height: 42px; border-color: #dee2e6; color: #495057; font-size: 0.9rem; box-shadow: none; }
        .order-list-card .form-select:focus, .order-list-card .form-control:focus { border-color: #86b7fe; box-shadow: 0 0 0 0.15rem rgba(13, 110, 253, 0.10); }
        .order-list-card .btn-primary { min-width: 90px; font-weight: 500; }
        .order-grid-responsive { width: 100%; max-width: 100%; overflow-x: auto !important; overflow-y: hidden !important; -webkit-overflow-scrolling: touch; overscroll-behavior-x: contain; scrollbar-width: thin; }
        .order-grid { width: 100%; font-size: 0.95rem; margin-bottom: 0; }
        .order-grid thead th { background: #f8f9fa; color: #495057; font-size: 0.85rem; font-weight: 600; white-space: nowrap; vertical-align: middle; border-bottom: 1px solid #dee2e6; padding: 0.7rem 0.65rem; }
        .order-grid tbody td { padding: 0.65rem 0.65rem; vertical-align: middle; }
        .order-grid tbody tr { transition: background-color 0.15s ease; }
        .order-grid tbody tr:hover { background-color: rgba(13, 110, 253, 0.035); }
        .order-grid .btn-sm { font-size: 0.78rem; padding: 0.3rem 0.65rem; }
        .order-grid td:last-child { position: relative; white-space: nowrap; }
        .order-grid td:last-child .dropdown { position: static; }
        .order-grid .dropdown-toggle { white-space: nowrap; }
        .order-grid .dropdown-menu { font-size: 0.85rem; min-width: 170px; border: 1px solid #e9ecef; box-shadow: 0 0.35rem 1rem rgba(0, 0, 0, 0.10); z-index: 99999 !important; position: fixed !important; margin: 0 !important; max-height: calc(100vh - 20px); overflow-y: auto; overflow-x: hidden; }
        .order-grid .dropdown-menu.show { display: block !important; }
        .order-grid .dropdown-item { padding: 0.45rem 0.85rem; white-space: nowrap; }
        .order-grid .dropdown-item:hover { background-color: #f8f9fa; }
        .order-grid-body { padding: 1rem 1.25rem 1.25rem !important; overflow: visible !important; }
        #navPager .pagination { gap: 3px; }
        #navPager .page-link { border-radius: 6px !important; border: 1px solid #dee2e6; font-size: 0.82rem; min-width: 34px; text-align: center; }
        #navPager .page-item.active .page-link { font-weight: 600; }
        .order-filter-footer { background: #fff; border-top: 1px solid #e9ecef; padding: 0.85rem 1.25rem !important; }
        .order-filter-footer .form-select { min-width: 130px; height: 38px; font-size: 0.85rem; border-color: #dee2e6; box-shadow: none; }
        .order-filter-footer .form-select:focus { border-color: #86b7fe; box-shadow: 0 0 0 0.15rem rgba(13, 110, 253, 0.10); }
        .order-action-buttons { display: flex; justify-content: flex-end; align-items: center; flex-wrap: wrap; gap: 0.5rem; }
        .order-action-buttons .btn { min-height: 38px; }
        @media (max-width: 991.98px) {
            .order-filter-card .card-header { padding: 0.75rem 1rem; }
            .order-filter-card .card-body { padding: 0.85rem 1rem; }
            .order-filter-card .input-group { height: 40px; }
            .order-filter-card .input-group-text { min-width: 90px; font-size: 0.82rem; }
            .order-filter-card .form-select { height: 40px; font-size: 0.88rem; }
            .order-list-card .card-header { padding: 0.85rem 1rem; }
            .order-list-card .input-group { height: 40px; }
            .order-list-card .input-group-text { min-width: 70px; font-size: 0.82rem; }
            .order-list-card .form-select, .order-list-card .form-control { height: 40px; font-size: 0.88rem; }
            .order-grid-body { padding: 0.75rem !important; }
            .order-grid-responsive { width: 100%; max-width: 100%; overflow-x: auto !important; overflow-y: hidden !important; -webkit-overflow-scrolling: touch; overscroll-behavior-x: contain; }
            .order-grid { width: max-content; min-width: 100%; }
            .order-grid th, .order-grid td { white-space: nowrap; }
            .order-filter-footer { padding: 0.75rem 1rem !important; }
        }
        @media (max-width: 575.98px) {
            .order-filter-card { border-radius: 8px; }
            .order-list-card { border-radius: 8px; }
            .order-filter-card .filter-title { font-size: 0.85rem; }
            .order-filter-card .input-group-text { min-width: 85px; padding-left: 0.5rem; padding-right: 0.5rem; }
            .order-list-card .input-group-text { min-width: 65px; padding-left: 0.5rem; padding-right: 0.5rem; }
            .order-action-buttons { justify-content: stretch; }
            .order-action-buttons .btn { flex: 1 1 auto; }
            .order-grid-responsive { width: 100%; max-width: 100%; overflow-x: auto !important; overflow-y: hidden !important; -webkit-overflow-scrolling: touch; overscroll-behavior-x: contain; }
            .order-grid { width: max-content; min-width: 100%; }
            .order-grid th, .order-grid td { white-space: nowrap; }
            .order-filter-footer { padding: 0.75rem 1rem !important; }
            .order-grid .dropdown-menu { min-width: 165px; max-width: calc(100vw - 20px); }
        }
    </style>
    <div class="page-heading">
        <div class="page-title">
            <div class="row">
                <div class="col-12 col-md-6 order-md-1 order-last">
                    <h3><%: Page.Title %></h3>
                    <p class="text-subtitle text-muted"></p>
                </div>
                <div class="col-12 col-md-6 order-md-2 order-first">
                    <nav aria-label="breadcrumb" class="breadcrumb-header float-start float-lg-end">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a runat="server" href="~/">Home</a></li>
                            <li class="breadcrumb-item"><a runat="server" href="~/order">Order</a></li>
                            <li class="breadcrumb-item active" aria-current="page"><%: Page.Title %></li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="page-content">
        <section class="row mb-3" runat="server" id="divError">
            <div class="col-12">
                <div class="alert alert-danger">
                    <span runat="server" id="msgError"></span>
                </div>
            </div>
        </section>
        <section class="row mb-3">
            <div class="col-12 d-flex justify-content-end flex-wrap gap-2">
                <asp:Button runat="server" ID="btnGenerate" CssClass="btn btn-info" Text="Generate" OnClick="btnGenerate_Click" />
            </div>
        </section>
        <section class="row">
            <div class="col-12">
                <asp:UpdatePanel runat="server" ID="updatePanel" UpdateMode="Conditional">
                    <ContentTemplate>
                        <section class="row" runat="server" id="divFilter">
                            <div class="col-12">
                                <div class="card order-filter-card">
                                    <div class="card-header">
                                        <div class="filter-title">
                                            <span>Filters</span>
                                        </div>
                                    </div>
                                    <div class="card-body">
                                        <div class="row mt-2 g-3">
                                            <div class="col-12 col-md-4">
                                                <div class="input-group">
                                                    <span class="input-group-text">Company :</span>
                                                    <asp:DropDownList runat="server" ID="ddlCompany" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-12 col-md-4" runat="server" id="divType">
                                                <div class="input-group">
                                                    <span class="input-group-text">Type : </span>
                                                    <asp:DropDownList runat="server" ID="ddlType" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                                                        <asp:ListItem Value="" Text="All"></asp:ListItem>
                                                        <asp:ListItem Value="Sell" Text="Sell"></asp:ListItem>
                                                        <asp:ListItem Value="Buy" Text="Buy"></asp:ListItem>
                                                        <asp:ListItem Value="Factory" Text="Factory"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-12 col-md-4">
                                                <div class="input-group">
                                                    <span class="input-group-text">Status :</span>
                                                    <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                                        <asp:ListItem Value="" Text="All"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Paid"></asp:ListItem>
                                                        <asp:ListItem Value="0" Text="Unpaid"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-2 g-3">
                                            <div class="col-12 col-md-4">
                                                <div class="input-group">
                                                    <span class="input-group-text">Shipment Number :</span>
                                                    <asp:DropDownList runat="server" ID="ddlShipmentNumber" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlShipmentNumber_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </section>
                        <section class="row">
                            <div class="col-12">
                                <div class="card order-list-card">
                                    <div class="card-header order-filter-header">
                                        <div class="row mt-1 g-2 align-items-center">
                                            <div class="col-12 col-sm-12 col-lg-7 ms-auto">
                                                <asp:Panel runat="server" DefaultButton="btnSearch" Width="100%">
                                                    <div class="input-group">
                                                        <span class="input-group-text">Search :</span>
                                                        <asp:TextBox runat="server" ID="txtSearch" CssClass="form-control" placeholder="Enter search keywords" autocomplete="off" />
                                                        <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card-body order-grid-body">
                                        <div class="table-responsive order-grid-responsive">
                                            <asp:GridView runat="server" ID="gvList" CssClass="table table-striped table-hover align-middle order-grid" AutoGenerateColumns="false" AllowPaging="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" PageSize="50" EmptyDataRowStyle-HorizontalAlign="Center" PagerSettings-Visible="false" OnPageIndexChanging="gvList_PageIndexChanging" OnDataBound="gvList_DataBound">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="OrderId" HeaderText="Order ID" ItemStyle-Width="130px" />
                                                    <asp:BoundField DataField="Type" HeaderText="Type" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                                                    <asp:TemplateField HeaderText="Payment" ItemStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <span class='<%# If(Convert.ToBoolean(Eval("Payment")), "badge bg-success", "badge bg-danger") %>'>
                                                                <%# If(Convert.ToBoolean(Eval("Payment")), "Paid", "Unpaid") %>
                                                            </span>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Price" ItemStyle-Width="180px">
                                                        <ItemTemplate>
                                                            <%# BindValue(Eval("CompanyId").ToString(), Eval("Price")) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Amount" ItemStyle-Width="180px">
                                                        <ItemTemplate>
                                                            <%# BindValue(Eval("CompanyId").ToString(), Eval("Amount")) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                                    <asp:TemplateField ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <a class="btn btn-sm btn-info" runat="server" visible='<%# Convert.ToBoolean(Not Convert.ToBoolean(Eval("Payment"))) %>' href="javascript:void(0);" data-bs-toggle="modal" data-bs-target="#modalUpdate" onclick='<%# String.Format("return dataUpdate(`{0}`, `{1}`, `{2}`, `{3}`, `{4}`, `{5}`, `{6}`);", Eval("Id").ToString(), Eval("HeaderId").ToString(), Eval("Type").ToString(), Convert.ToDecimal(Eval("Price")).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Convert.ToDecimal(Eval("Amount")).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Convert.ToInt32(Eval("Payment")), Eval("Description").ToString()) %>'>Update</a>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div class="d-flex justify-content-end mt-3">
                                            <nav runat="server" id="navPager" visible="false">
                                                <ul class="pagination mb-0">
                                                    <asp:Repeater runat="server" ID="rptPager" OnItemCommand="rptPager_ItemCommand">
                                                        <ItemTemplate>
                                                            <li class='page-item <%# Eval("CssClass") %>'>
                                                                <asp:LinkButton runat="server" ID="lnkPage" CssClass="page-link" Text='<%# Eval("Text") %>' CommandName="Page" CommandArgument='<%# Eval("PageIndex") %>' />
                                                            </li>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </ul>
                                            </nav>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </section>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </section>
    </div>
    <div class="modal fade text-left" id="modalUpdate" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-lg modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h5 class="modal-title white">Update</h5>
                </div>
                <div class="modal-body">
                    <asp:TextBox runat="server" ID="txtSalesId" style="display:none;"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtSalesHeaderId" style="display:none;"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtSalesType" style="display:none;"></asp:TextBox>
                    <div class="row mb-2">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Payment Status</label>
                            <asp:DropDownList runat="server" ID="ddlUpdatePayment" CssClass="form-select">
                                <asp:ListItem Value="0" Text="Unpaid"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Paid"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Payment Date</label>
                            <asp:TextBox runat="server" ID="txtUpdatePaymentDate" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Price</label>
                            <asp:TextBox runat="server" ID="txtUpdatePrice" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Amount</label>
                            <asp:TextBox runat="server" ID="txtUpdateAmount" CssClass="form-control" placeholder="........." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12">
                            <label class="form-label">Description</label>
                            <asp:TextBox runat="server" ID="txtUpdateDescription" TextMode="MultiLine" Height="100px" CssClass="form-control" placeholder="Description " autocomplete="off" style="resize:none;"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divErrorUpdate">
                        <div class="col-12">
                            <div class="alert alert-danger">
                                <span runat="server" id="msgErrorUpdate"></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnUpdate" CssClass="btn btn-info" Text="Submit" OnClick="btnUpdate_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-center" id="modalWaiting" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-body text-center py-4">
                    <div class="spinner-border text-primary" role="status">
                        <span class="visually-hidden">Loading...</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="loadingOverlay" style="display:none; position:fixed; top:0; left:0; width:100%; height:100%; background:rgba(255,255,255,.5); z-index:99999;">
        <div class="position-absolute top-50 start-50 translate-middle">
            <div class="card shadow">
                <div class="card-body text-center">
                    <div class="spinner-border"></div>
                    <div class="mt-2">Loading...</div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        window.addEventListener("pageshow", function () {
            var loading = document.getElementById("loadingOverlay");
            if (loading) {
                loading.style.display = "none";
            }
        });
        function initUpdatePanelLoading() {
            if (typeof Sys === "undefined") {
                return;
            }
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_beginRequest(function () {
                var loading = document.getElementById("loadingOverlay");
                if (loading) {
                    loading.style.display = "block";
                }
            });
            prm.add_endRequest(function () {
                var loading = document.getElementById("loadingOverlay");
                if (loading) {
                    loading.style.display = "none";
                }
            });
        }
        document.addEventListener("DOMContentLoaded", function () {
            initUpdatePanelLoading();
        });
        function dataUpdate(id, headerId, type, price, amount, payment, description) {
            document.getElementById("<%=txtSalesId.ClientID %>").value = id;
            document.getElementById("<%=txtSalesHeaderId.ClientID %>").value = headerId;
            document.getElementById("<%=txtSalesType.ClientID %>").value = type;
            document.getElementById("<%=txtUpdatePrice.ClientID %>").value = price;
            document.getElementById("<%=txtUpdateAmount.ClientID %>").value = amount;
            document.getElementById("<%=ddlUpdatePayment.ClientID %>").value = payment;
            document.getElementById("<%=txtUpdateDescription.ClientID %>").value = description;
        }
        function showUpdate() {
            $("#modalUpdate").modal("show");
        }
        function showWaiting(hideModal = null) {
            $("#modalWaiting").modal("show");

            setTimeout(function () {
                $("#modalWaiting").modal("hide");
                if (hideModal) {
                    $(`#${hideModal}`).modal("hide");
                }
            }, 5000);
            return true;
        }
        ["modalUpdate"].forEach(function (id) {
            const modal = document.getElementById(id);

            if (modal) {
                modal.addEventListener("hide.bs.modal", function () {
                    document.activeElement.blur();
                    document.body.focus();
                });
            }
        });
        window.history.replaceState(null, null, window.location.href);
    </script>
</asp:Content>