<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Order_Detail_Invoice_Default" MasterPageFile="~/Site.master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Order Invoice" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .order-info-card { background: #fff; border: 1px solid #e9ecef; border-radius: 10px; padding: 1.25rem 1.5rem; margin-bottom: 1.25rem; }
        .order-info-title { font-size: 1rem; font-weight: 600; color: #344054; margin-bottom: 1rem; }
        .order-info-item { padding: 0.25rem 0; }
        .order-info-label { display: block; font-size: 0.78rem; font-weight: 600; color: #98a2b3; text-transform: uppercase; letter-spacing: 0.4px; margin-bottom: 0.35rem; }
        .order-info-value { display: block; font-size: 0.95rem; font-weight: 600; color: #344054; word-break: break-word; }
        .invoice-card { border: 1px solid #e9ecef; border-radius: 10px; overflow: hidden; }
        .invoice-card .card-header { background-color: #fff; border-bottom: 1px solid #e9ecef; padding: 1.25rem 1.5rem; }
        .invoice-card .card-title { margin-bottom: 0; font-size: 1.1rem; font-weight: 600; }
        .invoice-card .card-body { padding: 1.5rem; }
        .invoice-form-section { background-color: #f8f9fa; border: 1px solid #e9ecef; border-radius: 8px; padding: 1rem; margin-bottom: 1.5rem; }
        .invoice-form-section .form-label { font-weight: 600; margin-bottom: 0.5rem; color: #344054; }
        .invoice-table { margin-bottom: 0; vertical-align: middle; }
        .invoice-table th { background-color: #f8f9fa; color: #344054; font-size: 0.85rem; font-weight: 600; white-space: nowrap; padding: 0.85rem 1rem; border-bottom: 1px solid #dee2e6; }
        .invoice-table td { padding: 0.8rem 1rem; vertical-align: middle; }
        .invoice-table tbody tr:hover { background-color: #f8faff; }
        .invoice-table input[type="checkbox"] { width: 16px; height: 16px; cursor: pointer; vertical-align: middle; }
        .invoice-empty { text-align: center; color: #98a2b3; padding: 1.5rem !important; }
        .invoice-divider { border: 0; border-top: 1px solid #e9ecef; margin: 1.75rem 0; opacity: 1; }
        .price-type-section { display: flex; justify-content: flex-start; align-items: center; gap: 12px; margin-bottom: 1rem; }
        .price-type-section label { font-size: 0.85rem; font-weight: 600; color: #344054; margin-bottom: 0; white-space: nowrap; }
        .price-type-section select { width: 160px; }        
        @media (max-width: 576px) {
            .order-info-card { padding: 1rem; }
            .invoice-card .card-header, .invoice-card .card-body { padding: 1rem; }
        }
        @media (max-width: 576px) { .price-type-section { justify-content: space-between; } .price-type-section select { width: 140px; } }
    </style>
    <div class="page-heading">
        <div class="page-title">
            <div class="row align-items-center">
                <div class="col-12 col-md-6 order-md-1 order-last">
                    <h3><%: Page.Title %></h3>
                    <p class="text-subtitle text-muted mb-0">Manage and generate order invoices.</p>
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
        <section class="row mb-3" runat="server" id="divError">
            <div class="col-12">
                <div class="alert alert-danger mb-0" role="alert">
                    <span runat="server" id="msgError"></span>
                </div>
            </div>
        </section>
        <section class="row">
            <div class="col-12">
                <div class="order-info-card">
                    <div class="order-info-title">
                        <i class="bi bi-info-circle me-2 text-primary"></i>Order Information
                    </div>
                    <div class="row g-3">
                        <div class="col-6 col-lg-2">
                            <div class="order-info-item">
                                <span class="order-info-label">Order ID</span>
                                <span class="order-info-value">
                                    <asp:Label runat="server" ID="lblOrderId"></asp:Label>
                                </span>
                            </div>
                        </div>
                        <div class="col-6 col-lg-4">
                            <div class="order-info-item">
                                <span class="order-info-label">Customer Name</span>
                                <span class="order-info-value">
                                    <asp:Label runat="server" ID="lblCustomerName"></asp:Label>
                                </span>
                            </div>
                        </div>
                        <div class="col-6 col-lg-3">
                            <div class="order-info-item">
                                <span class="order-info-label">Order Number</span>
                                <span class="order-info-value">
                                    <asp:Label runat="server" ID="lblOrderNumber"></asp:Label>
                                </span>
                            </div>
                        </div>
                        <div class="col-6 col-lg-3">
                            <div class="order-info-item">
                                <span class="order-info-label">Order Name</span>
                                <span class="order-info-value">
                                    <asp:Label runat="server" ID="lblOrderName"></asp:Label>
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="price-type-section" runat="server" id="divPriceType">
                    <label for="<%= ddlPriceType.ClientID %>">
                        <i class="bi bi-currency-dollar me-1"></i>Price Type
                    </label>
                    <asp:DropDownList runat="server" ID="ddlPriceType" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlPriceType_SelectedIndexChanged">
                        <asp:ListItem Value="Sell" Text="Sell" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="Buy" Text="Buy"></asp:ListItem>
                        <asp:ListItem Value="Factory" Text="Factory"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="card invoice-card">
                    <div class="card-header">
                        <div class="d-flex justify-content-between align-items-center flex-wrap gap-3">
                            <div>
                                <h4 class="card-title">Invoice Form</h4>
                                <small class="text-muted">Enter the invoice number and select the items to include.</small>
                            </div>
                            <div>
                                <button class="btn btn-primary dropdown-toggle me-1" type="button" data-bs-toggle="dropdown" aria-expanded="false">Actions</button>
                                <ul class="dropdown-menu">
                                    <li>
                                        <a href="javascript:void(0);" runat="server" id="aDownloadInvoice" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDownloadInvoice">Download Invoice</a>
                                    </li>
                                    <li>
                                        <a href="javascript:void(0);" runat="server" id="aPreviewInvoice" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalPreviewInvoice">Preview Invoice</a>
                                    </li>
                                    <li>
                                        <a href="javascript:void(0);" runat="server" id="aSendInvoice" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalSendInvoice">Send Invoice</a>
                                    </li>
                                    <li>
                                        <a href="javascript:void(0);" runat="server" id="aUpdateInvoiceData" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalUpdateInvoice">Update Data Invoice</a>
                                    </li>
                                </ul>
                                <asp:Button runat="server" ID="btnDone" CssClass="btn btn-success" Text="Finish" OnClick="btnDone_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="invoice-form-section mt-3">
                            <div class="row">
                                <div class="col-12 col-sm-12 col-lg-7">
                                    <label class="form-label" for="<%= txtInvoiceNumber.ClientID %>">Invoice Number</label>
                                    <div class="input-group">
                                        <asp:TextBox runat="server" ID="txtInvoiceNumber" CssClass="form-control" placeholder="Enter invoice number..." autocomplete="off" ReadOnly="false"></asp:TextBox>
                                        <div runat="server" id="divApply">
                                            <button type="button" class="btn btn-primary" onclick="ApplyInvoiceNumber()">Apply</button>
                                        </div>
                                    </div>
                                    <div class="d-flex justify-content-between align-items-center mt-1">
                                        <small class="text-muted">Enter the invoice number to be used for this document.</small>
                                        <small id="invoiceNumberStatus" class="ms-2"></small>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <hr class="invoice-divider" />
                        <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
                            <div>
                                <h6 class="mb-1 fw-bold">Invoice Items</h6>
                                <small class="text-muted">Select the items you want to include in the invoice.</small>
                            </div>
                        </div>
                        <div class="table-responsive">
                            <asp:GridView runat="server" ID="gvList" CssClass="table table-bordered table-hover invoice-table" AutoGenerateColumns="false" EmptyDataText="DATA NOT FOUND :)" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-CssClass="invoice-empty" DataKeyNames="Id" OnRowDataBound="gvList_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="SELECT" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" ItemStyle-Width="75px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" Checked="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="NO" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="65px" ItemStyle-Width="65px">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" />
                                    <asp:TemplateField HeaderText="DESCRIPTION">
                                        <ItemTemplate>
                                            <%# BindProductDescription(Eval("Id")) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PRICE">
                                        <ItemTemplate>
                                            <%# ItemCosting(Eval("Id").ToString()) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <div class="modal fade text-left" id="modalDownloadInvoice" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Download Invoice</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">File Type</label>
                            <asp:DropDownList runat="server" ID="ddlDownloadFile" CssClass="form-select">
                                <asp:ListItem Value="pdf" Text="PDF"></asp:ListItem>
                                <asp:ListItem Value="csv" Text="CSV"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divDownloadCustomer">
                        <div class="col-12 form-group">
                            <label class="form-label">Customer</label>
                            <asp:DropDownList runat="server" ID="ddlDownloadInvoice" CssClass="form-select">
                                <asp:ListItem Value="Default" Text="Default"></asp:ListItem>
                                <asp:ListItem Value="Primary" Text="Primary Customer"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDownloadInvoice" CssClass="btn btn-primary" Text="Download" OnClick="btnDownloadInvoice_Click" OnClientClick="return showWaiting($(this).closest('.modal').attr('id'));" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-left" id="modalPreviewInvoice" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Preview Invoice</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row" runat="server" id="divPreviewCustomer">
                        <div class="col-12 form-group">
                            <label class="form-label">Customer</label>
                            <asp:DropDownList runat="server" ID="ddlPreviewInvoice" CssClass="form-select">
                                <asp:ListItem Value="Default" Text="Default"></asp:ListItem>
                                <asp:ListItem Value="Primary" Text="Primary Customer"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnPreviewInvoice" CssClass="btn btn-primary" Text="Preview" OnClick="btnPreviewInvoice_Click" OnClientClick="return showWaiting($(this).closest('.modal').attr('id'));" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-left" id="modalSendInvoice" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Send Invoice</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-3" runat="server" id="divSendPrimary">
                        <div class="col-12 form-group">
                            <label class="form-label">Customer</label>
                            <asp:DropDownList runat="server" ID="ddlSendInvoiceCustomer" CssClass="form-select">
                                <asp:ListItem Text="Default" Value=""></asp:ListItem>
                                <asp:ListItem Text="Primary Customer" Value="Primary Customer"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">To</label>
                            <asp:TextBox runat="server" ID="txtSendInvoiceTo" CssClass="form-control" placeholder="Customer Email ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">CC Customer</label>
                            <asp:TextBox runat="server" ID="txtSendInvoiceCCCustomer" TextMode="MultiLine" CssClass="form-control" Height="180px" placeholder="CC Customer ..." autocomplete="off" style="resize:none;"></asp:TextBox>
                            <p><small class="text-muted">* Please enter the required email address in a new line.</small></p>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">CC Staff</label>
                            <asp:TextBox runat="server" ID="txtSendInvoiceCCStaff" TextMode="MultiLine" CssClass="form-control" Height="180px" placeholder="CC ..." autocomplete="off" style="resize:none;"></asp:TextBox>
                            <p><small class="text-muted">* Please enter the required email address in a new line.</small></p>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnSendInvoice" CssClass="btn btn-primary" Text="Submit" OnClick="btnSendInvoice_Click" OnClientClick="return showWaiting($(this).closest('.modal').attr('id'));" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-left" id="modalUpdateInvoice" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Update Invoice Data</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Invoice Number</label>
                            <asp:TextBox runat="server" ID="txtUpdateInvoiceNumber" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Collector</label>
                            <asp:DropDownList runat="server" ID="ddlUpdateCollector" CssClass="form-select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-6 form-group">
                            <label class="form-label">Invoice Date</label>
                            <asp:TextBox runat="server" ID="txtUpdateInvoiceDate" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-6 form-group">
                            <label class="form-label">Due Date</label>
                            <asp:TextBox runat="server" ID="txtUpdateDueDate" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>                        
                    </div>
                    <div class="row mb-2">
                        <div class="col-6 form-group">
                            <label class="form-label">Payment Status</label>
                            <asp:DropDownList runat="server" ID="ddlUpdatePayment" CssClass="form-select">
                                <asp:ListItem Value="0" Text="Unpaid"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Paid"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-6 form-group">
                            <label class="form-label">Payment Date</label>
                            <asp:TextBox runat="server" ID="txtUpdatePaymentDate" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divErrorUpdateInvoice">
                        <div class="col-12">
                            <div class="alert alert-danger">
                                <span runat="server" id="msgErrorUpdateInvoice"></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnUpdateInvoice" CssClass="btn btn-primary" Text="Submit" OnClick="btnUpdateInvoice_Click" OnClientClick="return showWaiting();" />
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
        <asp:Label runat="server" ID="lblInvoiceNumber"></asp:Label>
        <asp:Label runat="server" ID="lblOrderStatus"></asp:Label>
        <asp:Label runat="server" ID="lblOrderPaid"></asp:Label>
        <asp:Label runat="server" ID="lblCustomerId"></asp:Label>
        <asp:Label runat="server" ID="lblCustomerLevel"></asp:Label>
        <asp:Label runat="server" ID="lblCustomerPrimaryId"></asp:Label>
        <asp:Label runat="server" ID="lblCompanyId"></asp:Label>
    </div>
    <script type="text/javascript">
        document.getElementById('<%= ddlSendInvoiceCustomer.ClientID %>').addEventListener('change', function () {
            var customerId = '<%= lblCustomerId.Text %>';
            var primaryId = '<%= lblCustomerPrimaryId.Text %>';
            var companyId = '<%= lblCompanyId.Text %>';

            if (this.value === 'Primary Customer' && primaryId !== '') {
                customerId = primaryId;
            }
            fetch('<%= ResolveUrl("~/order/detail/invoice.aspx") %>/BindDataEmail', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json; charset=utf-8' },
                body: JSON.stringify({
                    customerId: customerId,
                    companyId: companyId
                })
            }).then(response => response.json()).then(result => {
                if (result.d.success) {
                    document.getElementById('<%= txtSendInvoiceTo.ClientID %>').value = result.d.emailTo;
                    document.getElementById('<%= txtSendInvoiceCCCustomer.ClientID %>').value = result.d.ccCustomer;
                    document.getElementById('<%= txtSendInvoiceCCStaff.ClientID %>').value = result.d.ccStaff;
                } else {
                    alert(result.d.message);
                }
            }).catch(error => {
                console.error('Bind Email Error:', error);
                alert('Unable to load customer email.');
            });
        });
        function ApplyInvoiceNumber() {
            var invoiceNumber = document.getElementById('<%= txtInvoiceNumber.ClientID %>').value.trim();
            var headerId = new URLSearchParams(window.location.search).get('orderid');
            var status = document.getElementById('invoiceNumberStatus');
            var btn = document.querySelector('button[onclick="ApplyInvoiceNumber()"]');

            if (!headerId) {
                status.innerHTML = '<span class="text-danger">Invalid order ID.</span>';
                return;
            }
            if (invoiceNumber === '') {
                status.innerHTML = '<span class="text-danger">Invoice number is required.</span>';
                return;
            }

            btn.disabled = true;
            btn.innerText = 'Applying...';
            status.innerHTML = '';

            fetch('<%= ResolveUrl("~/order/detail/invoice/default.aspx") %>/UpdateInvoiceNumber', {
                method: 'POST',
                headers: {'Content-Type': 'application/json; charset=utf-8'},
                body: JSON.stringify({headerId: headerId, invoiceNumber: invoiceNumber})
            }).then(async response => {
                var responseText = await response.text();
                if (!response.ok) {
                    throw new Error('HTTP ' + response.status + ': ' + responseText);
                }
                return JSON.parse(responseText);
            }).then(result => {
                if (result.d.success) {
                    document.getElementById('<%= txtUpdateInvoiceNumber.ClientID %>').value = invoiceNumber;

                    status.innerHTML = '<span class="text-success"><i class="bi bi-check-circle"></i> Updated successfully.</span>';
                } else {
                    status.innerHTML = '<span class="text-danger">' + result.d.message + '</span>';
                }
            }).catch(error => {
                console.error('Invoice Update Error:', error);
                status.innerHTML = '<span class="text-danger">Update failed. Please try again.</span>';
            }).finally(() => {
                btn.disabled = false;
                btn.innerText = 'Apply';
            });
        }
        function showUdpateInvoice() {
            $("#modalUpdateInvoice").modal("show");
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
        ["modalDownloadInvoice", "modalPreviewInvoice", "modalSendInvoice", "modalUpdateInvoice", "modalWaiting"].forEach(id => {
            document.getElementById(id).addEventListener("hide.bs.modal", () => {
                document.activeElement.blur();
                document.body.focus();
            });
        });
        window.history.replaceState(null, null, window.location.href);
    </script>
</asp:Content>