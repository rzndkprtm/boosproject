<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Order_Detail_Job_Default" MasterPageFile="~/Site.master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Order Job" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .info-item { height: 100%; }
        .info-label { font-size: 0.78rem; font-weight: 600; color: #6c757d; text-transform: uppercase; letter-spacing: 0.03em; margin-bottom: 7px; }
        .info-value { font-size: 1rem; font-weight: 600; color: #212529; min-height: 24px; }
        .info-description { background: #f8f9fa; border: 1px solid #edf0f2; border-radius: 6px; padding: 12px 14px; min-height: 45px; color: #495057; line-height: 1.5; }
        .card { border-radius: 8px; }
        .card-header { border-radius: 8px 8px 0 0 !important; }
        .card-title { color: #212529; }
        @media (max-width: 767.98px) {
            .card-header,
            .card-body { padding-left: 16px !important; padding-right: 16px !important; }
        }
    </style>
    <div class="page-heading">
        <div class="page-title">
            <div class="row align-items-center">
                <div class="col-12 col-md-6 order-md-1 order-last">
                    <h3><%: Page.Title %></h3>
                    <p class="text-subtitle text-muted mb-0">Manage and generate order jobs.</p>
                </div>
                <div class="col-12 col-md-6 order-md-2 order-first">
                    <nav aria-label="breadcrumb" class="breadcrumb-header float-start float-lg-end">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a runat="server" href="~/">Home</a></li>
                            <li class="breadcrumb-item"><a runat="server" href="~/order">Order</a></li>
                            <li class="breadcrumb-item"><a href='<%= ResolveUrl("~/order/detail?orderid=" & lblHeaderId.Text) %>'>Detail</a></li>
                            <li class="breadcrumb-item active" aria-current="page"><%: Page.Title %></li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="page-content">
        <section class="row" runat="server" id="divError">
            <div class="col-12">
                <div class="alert alert-danger">
                    <span runat="server" id="msgError"></span>
                </div>
            </div>
        </section>
        <section class="row mb-3">
            <div class="col-lg-12 d-flex flex-wrap justify-content-end gap-1">
                <a href="javascript:void(0);" class="btn btn-primary me-1" data-bs-toggle="modal" data-bs-target="#modalDeleteOrder">Download</a>
                <asp:Button runat="server" ID="btnPreview" CssClass="btn btn-secondary me-1" Text="Preview" />
                <a href="javascript:void(0);" runat="server" id="aConvert" class="btn btn-danger me-1" data-bs-toggle="modal" data-bs-target="#modalConvert">Re-Convert</a>
                <a href="javascript:void(0);" runat="server" id="aUpdate" class="btn btn-info me-1" data-bs-toggle="modal" data-bs-target="#modalUpdate">Update Job</a>
            </div>
        </section>
        <section class="row g-1">
            <div class="col-12">
                <div class="card border-0 shadow-sm">
                    <div class="card-header bg-white border-bottom py-3 px-4">
                        <div class="d-flex align-items-center justify-content-between">
                            <div>
                                <h5 class="card-title mt-2 mb-1 fw-semibold">Job Information</h5>
                            </div>
                            <div class="text-muted small">
                                <span class="me-1">Status : </span>
                                <asp:Label runat="server" ID="lblStatus" CssClass="fw-semibold"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="card-body px-4 py-4">
                        <div class="row g-4">
                            <div class="col-12 col-md-6 col-lg-3">
                                <div class="info-item">
                                    <div class="info-label">Job Number</div>
                                    <div class="info-value">
                                        <asp:Label runat="server" ID="lblJobNumber"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-12 col-md-6 col-lg-3">
                                <div class="info-item">
                                    <div class="info-label">Work Order</div>
                                    <div class="info-value">
                                        <asp:Label runat="server" ID="lblWorkOrder"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-12 col-md-6 col-lg-3">
                                <div class="info-item">
                                    <div class="info-label">Convert By</div>
                                    <div class="info-value">
                                        <asp:Label runat="server" ID="lblConvertBy"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-12 col-md-6 col-lg-3">
                                <div class="info-item">
                                    <div class="info-label">Convert Date</div>
                                    <div class="info-value">
                                        <asp:Label runat="server" ID="lblConvertDate"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-12">
                                <div class="info-item">
                                    <div class="info-label">Job Note</div>
                                    <div class="info-description">
                                        <asp:Label runat="server" ID="lblJobNote"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-12">
                <asp:UpdatePanel ID="updatePanel" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="card">
                            <div class="card-header">
                                <div class="d-flex align-items-center justify-content-between flex-wrap gap-2">
                                    <div>
                                        <h5 class="card-title mb-1 fw-semibold">List Colour</h5>
                                    </div>
                                    <div style="min-width: 220px;">
                                        <asp:DropDownList runat="server" ID="ddlJobSheet" CssClass="choices form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlJobSheet_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <asp:GridView runat="server" ID="gvList" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </section>
    </div>
    <div class="modal fade text-center" id="modalDownload" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h5 class="modal-title white">Download Job</h5>
                </div>
                <div class="modal-body text-center py-4">
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDownload" CssClass="btn btn-info" Text="Confirm" OnClick="btnDownload_Click" OnClientClick="return showWaiting($(this).closest('.modal').attr('id'));" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-center" id="modalConvert" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Re-Convert Order</h5>
                </div>
                <div class="modal-body text-center py-4">
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnConvert" CssClass="btn btn-danger" Text="Confirm" OnClick="btnConvert_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="modalUpdate" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h5 class="modal-title white">Update Job</h5>
                </div>
                <div class="modal-body">
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Job Number (New)</label>
                            <asp:TextBox runat="server" ID="txtJobNumber" CssClass="form-control" placeholder="Job Number ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Work Order (New)</label>
                            <asp:TextBox runat="server" ID="txtWorkOrder" CssClass="form-control" placeholder="Work Order ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Job Note (New)</label>
                            <asp:TextBox runat="server" TextMode="MultiLine" ID="txtJobNote" Height="100px" CssClass="form-control" placeholder="Job Note ..." autocomplete="off" style="resize:none;"></asp:TextBox>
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
                    <asp:Button runat="server" ID="btnUpdate" CssClass="btn btn-info" Text="Confirm" OnClick="btnUpdate_Click" OnClientClick="return showWaiting();" />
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
    <div runat="server" visible="false">
        <asp:Label runat="server" ID="lblHeaderId"></asp:Label>
        <asp:Label runat="server" ID="lblOrderId"></asp:Label>
        <asp:Label runat="server" ID="lblCustomerName"></asp:Label>
        <asp:Label runat="server" ID="lblOrderJobId"></asp:Label>
        <asp:Label runat="server" ID="lblCompanyDetailId"></asp:Label>
    </div>
    <script type="text/javascript">
        window.addEventListener("pageshow", function () {
            var loading = document.getElementById("loadingOverlay");
            if (loading) loading.style.display = "none";
        });
        function initUpdatePanelLoading() {
            if (typeof Sys === "undefined") return;
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_beginRequest(function () {
                var loading = document.getElementById("loadingOverlay");
                if (loading) loading.style.display = "block";
            });
            prm.add_endRequest(function () {
                var loading = document.getElementById("loadingOverlay");
                if (loading) loading.style.display = "none";
                initChoices();
            });
        }
        function initChoices() {
            document.querySelectorAll("select.choices").forEach(function (el) {
                if (el.choices) {
                    el.choices.destroy();
                }
                el.choices = new Choices(el, {
                    searchEnabled: true,
                    itemSelectText: '',
                    shouldSort: false
                });
            });
        }
        document.addEventListener("DOMContentLoaded", function () {
            initUpdatePanelLoading();
            initChoices();
        });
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
            }, 1000);

            return true;
        }
        ["modalDownload", "modalConvert", "modalUpdate", "modalWaiting"].forEach(id => {
            document.getElementById(id).addEventListener("hide.bs.modal", () => {
                document.activeElement.blur();
                document.body.focus();
            });
        });
        window.history.replaceState(null, null, window.location.href);
    </script>
</asp:Content>