<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Report_Default" MasterPageFile="~/Site.master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Report" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .grid-container { width: 100%; height: calc(100vh - 150px); overflow: auto; border: 1px solid #ddd; }
        .grid-container table { width: 100%; border-collapse: collapse; table-layout: auto; }
        .grid-container td, .grid-container th { white-space: nowrap; padding: 6px 10px; }
        .grid-container th { position: sticky; top: 0; background: #f5f5f5; z-index: 3; }
        .grid-container td:first-child, .grid-container th:first-child { position: sticky; left: 0; background: #fff; z-index: 2; white-space: normal; word-break: break-word; min-width: 220px; max-width: 320px; }
        .grid-container th:first-child { z-index: 5; background: #f5f5f5; }
        .grid-container tr:last-child td { position: sticky; bottom: 0; background: #f5f5f5; z-index: 3; }
        .grid-container tr:last-child td:first-child { left: 0; z-index: 6; background: #f5f5f5; }
        .report-filter-card { border: 1px solid #e9ecef;  border-radius: 10px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.035); overflow: hidden; }
        .report-filter-card .card-header { background: #fff; border-bottom: 1px solid #f0f0f0; padding: 16px 20px; }
        .report-filter-card .card-title { font-size: 16px; font-weight: 600; margin: 0; color: #25396f; }
        .report-filter-card .card-body { padding: 20px; }
        .report-filter-card .filter-label { display: block; font-size: 12px; font-weight: 600; color: #6c757d; margin-bottom: 7px; }
        .report-filter-card .form-control, .report-filter-card .form-select { height: 42px; border-radius: 6px; border-color: #dce1e8; font-size: 13px; box-shadow: none; }
        .report-filter-card .form-control:focus, .report-filter-card .form-select:focus { border-color: #6078d0; box-shadow: 0 0 0 2px rgba(96, 120, 208, 0.10); }
        .report-filter-card .filter-actions { display: flex; gap: 8px; align-items: center; }
        .report-filter-card .filter-actions .btn { height: 42px; padding: 0 18px; border-radius: 6px; font-size: 13px; font-weight: 600; white-space: nowrap; }
        .report-filter-card .btn-filter-submit { flex: 1; }
        .report-filter-card .btn-filter-cancel { background: #fff; border: 1px solid #e0e0e0; color: #6c757d; }
        .report-filter-card .btn-filter-cancel:hover { background: #f5f5f5; border-color: #d0d0d0; }
        @media (max-width: 991.98px) {
            .report-filter-card .filter-actions { margin-top: 4px; }
        }
        @media (max-width: 575.98px) {
            .report-filter-card .card-body { padding: 16px; }
            .report-filter-card .filter-actions { width: 100%; }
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
                            <li class="breadcrumb-item active" aria-current="page"><%: Page.Title %></li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="page-content">
        <section class="row mb-4">
            <div class="col-12 d-flex justify-content-end flex-wrap gap-2">
                <asp:Button runat="server" ID="btnGenerate" CssClass="btn btn-secondary" Text="Generate Report" OnClick="btnGenerate_Click" />
            </div>
        </section>
        <section class="row mb-3" runat="server" id="divError">
            <div class="col-12">
                <div class="alert alert-danger">
                    <span runat="server" id="msgError"></span>
                </div>
            </div>
        </section>
        <section class="row mb-4">
            <div class="col-12">
                <div class="card report-filter-card mb-0">
                    <div class="card-header">
                        <h4 class="card-title">Report Filters</h4>
                    </div>
                    <div class="card-body">
                        <div class="row mt-1 g-3 align-items-end">
                            <div class="col-12 col-lg-3">
                                <label class="filter-label">COMPANY</label>
                                <asp:DropDownList runat="server" ID="ddlCompany" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-12 col-sm-6 col-lg-2">
                                <label class="filter-label">STATUS ORDER</label>
                                <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-select">
                                    <asp:ListItem Value="" Text=""></asp:ListItem>
                                    <asp:ListItem Value="Unsubmitted" Text="Unsubmitted"></asp:ListItem>
                                    <asp:ListItem Value="Submitted" Text="Submitted"></asp:ListItem>
                                    <asp:ListItem Value="In Production" Text="In Production"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-12 col-sm-6 col-lg-2">
                                <label class="filter-label">START DATE</label>
                                <asp:TextBox runat="server" ID="txtStartDate" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="col-12 col-sm-6 col-lg-2">
                                <label class="filter-label">END DATE</label>
                                <asp:TextBox runat="server" ID="txtEndDate" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="col-12 col-sm-6 col-lg-3">
                                <div class="filter-actions">
                                    <asp:Button runat="server" ID="btnSubmit" CssClass="btn btn-success btn-filter-submit" Text="Submit" OnClick="btnSubmit_Click" />
                                    <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-filter-cancel" Text="Cancel" OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
        <section class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title">Report Outputs</h4>
                    </div>
                    <div class="card-body">
                        <div class="list-group list-group-horizontal-sm mb-1 text-center" role="tablist">
                            <a class="list-group-item list-group-item-action active" id="listCustomer" data-bs-toggle="list" href="#list-customer" role="tab">Customers</a>
                            <a class="list-group-item list-group-item-action" id="listProduct" data-bs-toggle="list" href="#list-product" role="tab">Products</a>
                            <a class="list-group-item list-group-item-action" id="listFabric" data-bs-toggle="list" href="#list-fabric" role="tab">Fabric Types</a>
                            <a class="list-group-item list-group-item-action" id="listFabricColour" data-bs-toggle="list" href="#list-fabric-colour" role="tab">Fabric Colours</a>
                            <a class="list-group-item list-group-item-action" id="listChain" data-bs-toggle="list" href="#list-chain" role="tab">Chain Types</a>
                            <a class="list-group-item list-group-item-action" id="listMotor" data-bs-toggle="list" href="#list-motor" role="tab">Motor Types</a>
                            <a class="list-group-item list-group-item-action" id="listBottom" data-bs-toggle="list" href="#list-bottom" role="tab">Bottom Rails</a>
                            <a class="list-group-item list-group-item-action" id="listTube" data-bs-toggle="list" href="#list-tube" role="tab">Tube Types</a>
                        </div>
                        <div class="tab-content text-justify">
                            <div class="tab-pane fade show active" id="list-customer" role="tabpanel" aria-labelledby="listCustomer">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="grid-container table-responsive">
                                            <asp:GridView runat="server" ID="gvCustomer" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvCustomer_RowDataBound"></asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-product" role="tabpanel" aria-labelledby="listProduct">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvProduct" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvProduct_RowDataBound"></asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-fabric" role="tabpanel" aria-labelledby="listFabric">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvFabric" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                                        </div>
                                    </div>
                                    <p><small class="text-muted">* This data does not include Vertical Track Only with Fabric Insert.</small></p>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-fabric-colour" role="tabpanel" aria-labelledby="listFabricColour">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvFabricColour" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                                        </div>
                                        <p><small class="text-muted">* This data does not include Vertical Track Only with Fabric Insert.</small></p>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-chain" role="tabpanel" aria-labelledby="listChain">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvChain" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-motor" role="tabpanel" aria-labelledby="listMotor">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvMotor" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-bottom" role="tabpanel" aria-labelledby="listBottom">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvBottom" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-tube" role="tabpanel" aria-labelledby="listTube">
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvTube" CssClass="table table-bordered table-hover" AutoGenerateColumns="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center"></asp:GridView>
                                        </div>
                                        <p><small class="text-muted">* This is currently used to display data for Roller Blind products only.</small></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        window.history.replaceState(null, null, window.location.href);
    </script>
</asp:Content>