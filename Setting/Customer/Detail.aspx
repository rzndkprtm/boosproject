<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Detail.aspx.vb" Inherits="Setting_Customer_Detail" MasterPageFile="~/Site.Master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Customer Detail" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .text-muted { font-size: 0.875rem; }
        .fw-semibold { font-weight: 600; }
        h6.text-uppercase { letter-spacing: .5px; border-bottom: 1px solid #dee2e6; padding-bottom: .5rem; }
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
                            <li class="breadcrumb-item"><a runat="server" href="~/setting">Setting</a></li>
                            <li class="breadcrumb-item"><a runat="server" href="~/setting/customer">Customer</a></li>
                            <li class="breadcrumb-item"><a runat="server" href="~/setting/customer/list">List</a></li>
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
        <section class="row mb-5">
            <div class="col-lg-12 d-flex flex-wrap justify-content-end gap-1">
                <asp:Button runat="server" ID="btnEditCustomer" CssClass="btn btn-primary" Text="Edit" OnClick="btnEditCustomer_Click" />
                <a href="javascript:void(0);" runat="server" id="aDelete" class="btn btn-danger" data-bs-toggle="modal" data-bs-target="#modalDelete">Delete</a>
                <a href="javascript:void(0);" runat="server" id="aWelcome" class="btn btn-success" data-bs-toggle="modal" data-bs-target="#modalWelcome">Welcome</a>
                <a href="javascript:void(0);" class="btn btn-dark" data-bs-toggle="modal" data-bs-target="#modalRecalculate">Re-Price Order</a>
                <button class="btn btn-success dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Setting</button>
                <ul class="dropdown-menu">
                    <li><a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalOnStop">Change On Stop</a></li>
                    <li><a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalCashSale">Change Cash Sale</a></li>
                    <li><a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalNewsletter">Change Newsletter</a></li>
                </ul>
                <button class="btn btn-info dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Mailing</button>
                <ul class="dropdown-menu">
                    <li><a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalSendLogin">Send Login</a></li>
                    <li><a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalSendFile">Send File</a></li>
                </ul>
                <a href="javascript:void(0);" class="btn btn-secondary" onclick="showLog('Customers', '<%= lblId.Text %>')">Log</a>
            </div>
        </section>
        <section class="row" runat="server" id="secDetail">
            <div class="col-12">
                <div class="card mb-4">
                    <div class="card-body">
                        <div class="border-bottom pb-3 mb-4">
                            <h3 class="fw-bold mb-1">
                                <asp:Label runat="server" ID="lblName"></asp:Label>
                            </h3>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <h6 class="text-uppercase fw-bold text-primary mb-3">Company Information</h6>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Main Company</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblCompanyName"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Sub Company</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblCompanyDetailName"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">State</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblState"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-4">
                                    <div class="col-4 text-muted">Sales</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblOperator"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Level</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblLevel"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-4">
                                    <div class="col-4 text-muted">Primary Account</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblPrimary"></asp:Label>
                                    </div>
                                </div>
                                <h6 class="text-uppercase fw-bold text-primary mb-3">Pricing Information</h6>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Price Group</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblPriceGroup"></asp:Label>
                                        <asp:Label runat="server" ID="lblPriceCustom" Font-Bold="true" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Shutter Price Group</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblPriceGroupShutter"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-4">
                                    <div class="col-4 text-muted">Door Price Group</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblPriceGroupDoor"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <h6 class="text-uppercase fw-bold text-success mb-3">Status & Settings</h6>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">On Stop</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblOnStop"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Cash Sale</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblCashSale"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-4">
                                    <div class="col-4 text-muted">Newsletter</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblNewsletter"></asp:Label>
                                    </div>
                                </div>
                                <h6 class="text-uppercase fw-bold text-secondary mb-3">System Information</h6>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">ID</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblId"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Debtor Code</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblDebtorCode"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Type</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblType"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-4 text-muted">Status</div>
                                    <div class="col-8 fw-semibold">
                                        <asp:Label runat="server" ID="lblStatus"></asp:Label>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-body">
                        <div class="list-group list-group-horizontal-sm mb-4 text-center" id="dvTab" role="tablist">
                            <a class="list-group-item list-group-item-action active" id="listContact" data-bs-toggle="list" href="#list-contact" role="tab" aria-controls="list-contact">Contact</a>
                            <a class="list-group-item list-group-item-action" id="listAddress" data-bs-toggle="list" href="#list-address" role="tab" aria-controls="list-address">Address</a>
                            <a class="list-group-item list-group-item-action" id="listBusiness" data-bs-toggle="list" href="#list-business" role="tab" aria-controls="list-business">Business</a>
                            <a class="list-group-item list-group-item-action" id="listLogin" data-bs-toggle="list" href="#list-login" role="tab" aria-controls="list-login">Login</a>
                            <a class="list-group-item list-group-item-action" id="listMarkup" data-bs-toggle="list" href="#list-markup" role="tab" aria-controls="list-markup">Markup</a>
                            <a class="list-group-item list-group-item-action" id="listDiscount" data-bs-toggle="list" href="#list-discount" role="tab" aria-controls="list-discount">Discount</a>
                            <a class="list-group-item list-group-item-action" id="listPromo" data-bs-toggle="list" href="#list-promo" role="tab" aria-controls="list-promo">Promo</a>
                            <a class="list-group-item list-group-item-action" id="listProduct" data-bs-toggle="list" href="#list-product" role="tab" aria-controls="list-product">Product</a>
                            <a class="list-group-item list-group-item-action" id="listService" data-bs-toggle="list" href="#list-service" role="tab" aria-controls="list-service">Service</a>
                        </div>
                        <div class="tab-content text-justify">
                            <div class="tab-pane fade show active" id="list-contact" role="tabpanel" aria-labelledby="listContact">
                                <div class="row mt-5" runat="server" id="divErrorContact">
                                    <div class="col-12">
                                        <div class="alert alert-danger">
                                            <span runat="server" id="msgErrorContact"></span>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListContact" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Name" HeaderText="Name" />
                                                    <asp:BoundField DataField="Email" HeaderText="Email" />
                                                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                                    <asp:BoundField DataField="Tags" HeaderText="Tags" />
                                                    <asp:BoundField DataField="PrimaryData" HeaderText="Primary" />
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110px">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a class="dropdown-item" id="aDetailContact" href='<%# Page.ResolveUrl("~/setting/customer/contact/edit?contactid=" & Eval("Id") & "&returnpage=detail") %>'>Detail / Edit</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteContact" onclick='<%# String.Format("return dataDeleteContact(`{0}`);", Eval("Id").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li runat="server" visible='<%# VisiblePrimaryContact(Eval("Primary")) %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalPrimaryContact" onclick='<%# String.Format("return dataPrimaryContact(`{0}`);", Eval("Id").ToString()) %>'>Set As Primary</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerContacts', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddContact" CssClass="btn btn-primary" Text="Add New" OnClick="btnAddContact_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-address" role="tabpanel" aria-labelledby="listAddress">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorAddress">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorAddress"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListAddress" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="ADDRESS NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Type" HeaderText="Type" />
                                                    <asp:TemplateField HeaderText="Address">
                                                        <ItemTemplate>
                                                            <%# BindDetailAddress(Eval("Id").ToString()) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Note" HeaderText="Note" />
                                                    <asp:BoundField DataField="PrimaryData" HeaderText="Primary" />
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a class="dropdown-item" id="aDetailAddress" href='<%# Page.ResolveUrl("~/setting/customer/address/edit?addressid=" & Eval("Id") & "&returnpage=detail") %>'>Detail / Edit</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalCopyAddress" onclick='<%# String.Format("return dataCopyAddress(`{0}`);", Eval("Id").ToString()) %>'>Copy</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteAddress" onclick='<%# String.Format("return dataDeleteAddress(`{0}`);", Eval("Id").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li runat="server" visible='<%# VisiblePrimaryAddress(Eval("Type").ToString(), Eval("Primary")) %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalPrimaryAddress" onclick='<%# String.Format("return dataPrimaryAddress(`{0}`);", Eval("Id").ToString()) %>'>Set As Primary</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerAddress', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div> 
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddAddress" CssClass="btn btn-primary" Text="Add New" OnClick="btnAddAddress_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-business" role="tabpanel" aria-labelledby="listBusiness">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorBusiness">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorBusiness"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListBusiness" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="ABNNumber" HeaderText="ABN Number" />
                                                    <asp:BoundField DataField="RegisteredName" HeaderText="Registered Name" />
                                                    <asp:BoundField DataField="PrimaryData" HeaderText="Primary" />
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a class="dropdown-item" id="aDetailBusiness" href='<%# Page.ResolveUrl("~/setting/customer/business/edit?businessid=" & Eval("Id") & "&returnpage=detail") %>'>Detail / Edit</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteBusiness" onclick='<%# String.Format("return dataDeleteBusiness(`{0}`);", Eval("Id").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li runat="server" visible='<%# VisiblePrimaryBusiness(Eval("Primary")) %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalPrimaryBusiness" onclick='<%# String.Format("return dataPrimaryBusiness(`{0}`);", Eval("Id").ToString()) %>'>Set As Primary</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerBusiness', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddBusiness" CssClass="btn btn-primary" Text="Add New" OnClick="btnAddBusiness_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-login" role="tabpanel" aria-labelledby="listLogin">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorLogin">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorLogin"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListLogin" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="LOGIN NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Role">
                                                        <ItemTemplate>
                                                            <%# If(IsDBNull(Eval("RoleName")) OrElse IsDBNull(Eval("LevelName")) OrElse String.IsNullOrEmpty(Eval("RoleName") & "") OrElse String.IsNullOrEmpty(Eval("LevelName") & ""), "Requires correction", Eval("RoleName") & " - " & Eval("LevelName")) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="UserName" HeaderText="User" />
                                                    <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                                                    <asp:BoundField DataField="LastLogin" HeaderText="Last Login" DataFormatString="{0:dd MMM yyyy HH:mm:ss}" />
                                                    <asp:BoundField DataField="DataPricing" HeaderText="Pricing" />
                                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li runat="server" visible='<%# Eval("Status").ToString() = "Active" OrElse Eval("Status").ToString() = "Inactive" %>'>
                                                                    <a class="dropdown-item" id="aDetailLogin" href='<%# Page.ResolveUrl("~/setting/customer/login/edit?loginid=" & Eval("Id") & "&returnpage=detail") %>'>Detail / Edit</a>
                                                                </li>
                                                                <li runat="server" visible='<%# VisibleStatusLogin(Eval("Status").ToString()) %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#ModalStatusLogin" onclick='<%# String.Format("return dataStatusLogin(`{0}`, `{1}`);", Eval("Id").ToString(), Eval("Status").ToString()) %>'><%# TextStatus_Login(Eval("Status")) %></a>
                                                                </li>
                                                                <li runat="server" visible='<%# Eval("Status").ToString() = "Active" OrElse Eval("Status").ToString() = "Inactive" %>'>
                                                                    <a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteLogin" onclick='<%# String.Format("return dataDeleteLogin(`{0}`);", Eval("Id").ToString()) %>'>Delete Login</a>
                                                                </li>
                                                                <li runat="server" visible='<%# VisibleSendPersonalLogin(Eval("Status").ToString()) %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalSendPersonalLogin" onclick='<%# String.Format("return dataSendPersonalLogin(`{0}`, `{1}`);", Eval("Id").ToString(), Eval("Email").ToString()) %>'>Send Personal Login</a>
                                                                </li>
                                                                <li runat="server" visible='<%# Eval("Status").ToString() = "Active" OrElse Eval("Status").ToString() = "Inactive" %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalChangePasswordLogin" onclick='<%# String.Format("return dataChangePasswordLogin(`{0}`);", Eval("Id").ToString()) %>'>Change Password</a>
                                                                </li>
                                                                <li runat="server" visible='<%# Eval("Status").ToString() = "Active" OrElse Eval("Status").ToString() = "Inactive" %>'>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalResetPasswordLogin" onclick='<%# String.Format("return dataResetPasswordLogin(`{0}`, `{1}`);", Eval("Id").ToString(), Eval("UserName").ToString()) %>'>Reset Password</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('Logins', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div> 
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddLogin" CssClass="btn btn-primary" Text="Add New" OnClick="btnAddLogin_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-markup" role="tabpanel" aria-labelledby="listMarkup">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorMarkup">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorMarkup"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddMarkup" CssClass="btn btn-primary" Text="Add Markup" OnClick="btnAddMarkup_Click" />
                                        <a href="javascript:void(0);" class="btn btn-danger" data-bs-toggle="modal" data-bs-target="#modalResetMarkup">Reset Markup</a>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListMarkup" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="MarkupTitle" HeaderText="Markup Tile" />
                                                    <asp:BoundField DataField="MarkupValue1" HeaderText="Markup 1" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="MarkupValue2" HeaderText="Markup 2" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="MarkupValue3" HeaderText="Markup 3" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="MarkupValue4" HeaderText="Markup 4" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="MarkupValue5" HeaderText="Markup 5" ItemStyle-Width="100px" />
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a href="javascript:void(0);" id="aChangeMarkup" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalChangeMarkup" onclick='<%# String.Format("return dataChangeMarkup(`{0}`, `{1}`, `{2}`, `{3}`,`{4}`, `{5}`,`{6}`);", Eval("Id").ToString(), Eval("Markup1"), Eval("Markup2"), Eval("Markup3"), Eval("Markup4"), Eval("Markup5"), Eval("Description").ToString()) %>'>Change</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteMarkup" onclick='<%# String.Format("return dataDeleteMarkup(`{0}`);", Eval("Id").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerMarkups', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-discount" role="tabpanel" aria-labelledby="listDiscount">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorDiscount">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorDiscount"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddDiscount" CssClass="btn btn-primary" Text="Add Discount" OnClick="btnAddDiscount_Click" />
                                        <a href="javascript:void(0);" runat="server" id="aResetDiscount" class="btn btn-danger" data-bs-toggle="modal" data-bs-target="#modalResetDiscount">Reset Discount</a>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListDiscount" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="DiscountTitle" HeaderText="Discount Tile" />
                                                    <asp:BoundField DataField="DiscountValue1" HeaderText="Discount 1" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="DiscountValue2" HeaderText="Discount 2" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="DiscountValue3" HeaderText="Discount 3" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="DiscountValue4" HeaderText="Discount 4" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="DiscountValue5" HeaderText="Discount 5" ItemStyle-Width="100px" />
                                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a href="javascript:void(0);" id="aChangeDiscount" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalChangeDiscount" onclick='<%# String.Format("return dataChangeDiscount(`{0}`, `{1}`, `{2}`, `{3}`,`{4}`, `{5}`,`{6}`);", Eval("Id").ToString(), Eval("Discount1"), Eval("Discount2"), Eval("Discount3"), Eval("Discount4"), Eval("Discount5"), Eval("Description").ToString()) %>'>Change</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteDiscount" onclick='<%# String.Format("return dataDeleteDiscount(`{0}`);", Eval("Id").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerDiscounts', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-promo" role="tabpanel" aria-labelledby="listPromo">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorPromo">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorPromo"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListPromo" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="PromoName" HeaderText="Promo" />
                                                    <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:dd MMM yyyy}" />
                                                    <asp:BoundField DataField="EndDate" HeaderText="End Date" DataFormatString="{0:dd MMM yyyy}" />
                                                    <asp:BoundField DataField="PromoStatus" HeaderText="Promo Status" />
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a href="javascript:void(0);" id="aDetailPromo" class="dropdown-item" onclick="showDetailPromo('<%# Eval("Id") %>');">Detail</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeletePromo" onclick='<%# String.Format("return dataDeletePromo(`{0}`, `{1}`);", Eval("Id").ToString(), Eval("PromoId").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerPromos', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddPromo" CssClass="btn btn-primary" Text="Add Promo" OnClick="btnAddPromo_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-product" role="tabpanel" aria-labelledby="listProduct">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorProduct">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorProduct"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListProduct" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <%# BindDetailProduct(Eval("Id").ToString()) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a class="dropdown-item" id="aDetailProduct" href='<%# Page.ResolveUrl("~/setting/customer/product/edit?productid=" & Eval("Id") & "&returnpage=detail") %>'>Detail / Edit</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerProductAccess', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <a href="javascript:void(0);" class="btn btn-danger" data-bs-toggle="modal" data-bs-target="#modalResetProduct">Reset Product Access</a>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane fade" id="list-service" role="tabpanel" aria-labelledby="listProduct">
                                <div class="row mt-5">
                                    <div class="col-12" runat="server" id="divErrorService">
                                         <div class="col-12">
                                             <div class="alert alert-danger">
                                                 <span runat="server" id="msgErrorService"></span>
                                             </div>
                                         </div>
                                    </div>
                                </div>
                                <div class="row mt-5">
                                    <div class="col-12">
                                        <div class="table-responsive">
                                            <asp:GridView runat="server" ID="gvListService" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" EmptyDataRowStyle-HorizontalAlign="Center">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="PriceServiceName" HeaderText="Name" />
                                                    <asp:BoundField DataField="Type" HeaderText="Type" />
                                                    <asp:TemplateField HeaderText="Sell Price">
                                                        <ItemTemplate>
                                                            <%# BindServiceDecimal(Eval("SellPrice")) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Buy Price">
                                                        <ItemTemplate>
                                                            <%# BindServiceDecimal(Eval("BuyPrice")) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Factory Price">
                                                        <ItemTemplate>
                                                            <%# BindServiceDecimal(Eval("FactoryPrice")) %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Action</button>
                                                            <ul class="dropdown-menu">
                                                                <li>
                                                                    <a class="dropdown-item" id="aDetailService" href='<%# Page.ResolveUrl("~/setting/customer/service/edit?serviceid=" & Eval("Id") & "&returnpage=detail") %>'>Detail / Edit</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" runat="server" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalDeleteService" onclick='<%# String.Format("return dataDeleteService(`{0}`);", Eval("Id").ToString()) %>'>Delete</a>
                                                                </li>
                                                                <li>
                                                                    <a href="javascript:void(0);" class="dropdown-item" onclick="showLog('CustomerServices', '<%# Eval("Id") %>')">Log</a>
                                                                </li>
                                                            </ul>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-12">
                                        <asp:Button runat="server" ID="btnAddService" CssClass="btn btn-primary" Text="Add Service" OnClick="btnAddService_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <div class="modal fade text-center" id="modalDelete" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtIdDelete" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDelete" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDelete_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalWelcome" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-success">
                    <h5 class="modal-title white">Send Welcome Email</h5>
                </div>
                <div class="modal-body">
                    Hi <b><%: Session("FullName") %></b>,<br />All login details will be sent to the primary contact email address.<br /><br />

                    <div class="row mb-3">
                        <div class="col-12 form-group">
                            <label class="form-label">Attachment File (Additional)</label>
                            <asp:FileUpload ID="fuWelcome" runat="server" CssClass="form-control" AllowMultiple="true" />
                        </div>
                    </div>
                    Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnWelcome" CssClass="btn btn-success" Text="Confirm" OnClick="btnWelcome_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalRecalculate" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-dark">
                    <h5 class="modal-title white">Re-Price Order</h5>
                </div>
                <div class="modal-body text-center py-4">
                    Hi <b><%: Session("FullName") %></b>,<br /><br />
                    For all orders with the status <b>"Unsubmitted"</b> or <b>"Waiting Proforma"</b>, the price will be recalculated using the latest pricing version.<br /><br />
                    If the issue persists, please contact the IT team.<br />
                    This issue is caused by a product group that is not registered in the system.
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnRecalculate" CssClass="btn btn-dark" OnClick="btnRecalculate_Click" Text="Confirm" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalOnStop" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Change On Stop</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">On Stop (OLD)</label>
                            <asp:DropDownList runat="server" ID="ddlOnStopOld" CssClass="choices form-select" Enabled="false">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="0" Text="No"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">On Stop (NEW)</label>
                            <asp:DropDownList runat="server" ID="ddlOnStopNew" CssClass="choices form-select">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="0" Text="No"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnOnStop" Text="Submit" CssClass="btn btn-info" OnClick="btnOnStop_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalCashSale" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Change Cash Sale</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Cash Sale (OLD)</label>
                            <asp:DropDownList runat="server" ID="ddlCashSaleOld" CssClass="choices form-select" Enabled="false">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="0" Text="No"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Cash Sale (NEW)</label>
                            <asp:DropDownList runat="server" ID="ddlCashSaleNew" CssClass="choices form-select">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="0" Text="No"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnCashSale" Text="Submit" CssClass="btn btn-info" OnClick="btnCashSale_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalNewsletter" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Change Newsletter</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Newsletter (OLD)</label>
                            <asp:DropDownList runat="server" ID="ddlNewsletterOld" CssClass="choices form-select" Enabled="false">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="0" Text="No"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Newsletter (NEW)</label>
                            <asp:DropDownList runat="server" ID="ddlNewsletterNew" CssClass="choices form-select">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="0" Text="No"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnNewsletter" Text="Submit" CssClass="btn btn-info" OnClick="btnNewsletter_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalSendLogin" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Send Login</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Email Address</label>
                            <asp:TextBox runat="server" ID="txtSendLoginEmail" CssClass="form-control" placeholder="Email Address ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-12 form-group">
                        <label class="form-label">Attachments <small class="text-muted">(Optional)</small></label>
                        <asp:FileUpload runat="server" ID="fuSendLogin" CssClass="form-control" AllowMultiple="true" />
                        <small class="text-muted">You can attach multiple files.</small>
                    </div>
                    <div class="row" runat="server" id="divErrorSendLogin">
                        <div class="col-12">
                            <div class="alert alert-danger">
                                <span runat="server" id="msgErrorSendLogin"></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnSendLogin" Text="Submit" CssClass="btn btn-info" OnClick="btnSendLogin_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalSendFile" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Send File</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Email Address</label>
                            <asp:TextBox runat="server" ID="txtSendFileEmail" CssClass="form-control" placeholder="Email Address ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-12 form-group">
                        <label class="form-label">Attachments</label>
                        <asp:FileUpload runat="server" ID="fuSendFile" CssClass="form-control" AllowMultiple="true" />
                        <small class="text-muted">You can attach multiple files.</small>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnSendFile" Text="Submit" CssClass="btn btn-info" OnClick="btnSendFile_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalLog" tabindex="-1" data-bs-backdrop="static" data-bs-keyboard="false" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Changelog</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="alert alert-danger d-none" id="logError"></div>
                    <div class="table-responsive">
                        <table class="table table-vcenter card-table" id="tblLogs">
                            <tbody></tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteContact" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Contact</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeleteContactId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteContact" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteContact_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalPrimaryContact" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-secondary">
                    <h5 class="modal-title white">Set Primary Contact</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtPrimaryContactId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnPrimaryContact" CssClass="btn btn-secondary" Text="Confirm" OnClick="btnPrimaryContact_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-center" id="modalCopyAddress" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h5 class="modal-title white">Copy Address</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtCopyAddressId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnCopyAddress" CssClass="btn btn-info" Text="Confirm" OnClick="btnCopyAddress_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteAddress" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Address</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeleteAddressId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteAddress" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteAddress_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalPrimaryAddress" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-secondary">
                    <h5 class="modal-title white">Set Primary Address</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtPrimaryAddressId" style="display:none;"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtTypeAddressId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnPrimaryAddress" CssClass="btn btn-secondary" Text="Confirm" OnClick="btnPrimaryAddress_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteBusiness" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Business</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtBusinessDeleteId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteBusiness" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteBusiness_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalPrimaryBusiness" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-secondary">
                    <h5 class="modal-title white">Set Primary Business</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtPrimaryBusinessId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnPrimaryBusiness" CssClass="btn btn-secondary" Text="Confirm" OnClick="btnPrimaryBusiness_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="ModalStatusLogin" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white" id="titleStatusLogin"></h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtStatusLoginId" style="display:none;"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtStatusLoginText" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnStatusLogin" CssClass="btn btn-danger" Text="Confirm" OnClick="btnStatusLogin_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteLogin" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Login</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeleteLoginId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteLogin" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteLogin_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalSendPersonalLogin" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Send Personal Login</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:TextBox runat="server" ID="txtSendPersonalLoginId" style="display:none;"></asp:TextBox>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Email Address</label>
                            <asp:TextBox runat="server" ID="txtSendPersonalLoginEmail" CssClass="form-control" placeholder="Email Address ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divErrorSendPersonalLogin">
                        <div class="col-12">
                            <div class="alert alert-danger">
                                <span runat="server" id="msgErrorSendPersonalLogin"></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnSendPersonalLogin" Text="Submit" CssClass="btn btn-primary" OnClick="btnSendPersonalLogin_Click" OnClientClick="return showWaiting();" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalChangePasswordLogin" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Change Password</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:TextBox runat="server" ID="txtChangePasswordLoginId" style="display:none;"></asp:TextBox>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">New Password</label>
                            <asp:TextBox runat="server" ID="txtChangePassword" CssClass="form-control" placeholder="Password ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnChangePasswordLogin" Text="Submit" CssClass="btn btn-primary" OnClick="btnChangePasswordLogin_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalResetPasswordLogin" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h5 class="modal-title white">Reset Password</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtResetPasswordLoginId" style="display:none;"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtResetPasswordLoginNew" style="display:none;"></asp:TextBox>
                    <span id="spanResetPasswordLoginDesc"></span>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnResetPasswordLogin" CssClass="btn btn-info" Text="Confirm" OnClick="btnResetPasswordLogin_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalChangeMarkup" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Change Markup</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:TextBox runat="server" ID="txtChangeMarkupId" style="display:none;"></asp:TextBox>
                    <div class="row">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Markup 1</label>
                            <asp:TextBox runat="server" ID="txtChangeMarkupValue1" CssClass="form-control" placeholder="Markup 1 ..." autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Markup 2</label>
                            <asp:TextBox runat="server" ID="txtChangeMarkupValue2" CssClass="form-control" placeholder="Markup 2 ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Markup 3</label>
                            <asp:TextBox runat="server" ID="txtChangeMarkupValue3" CssClass="form-control" placeholder="Markup 3 ..." autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Markup 4</label>
                            <asp:TextBox runat="server" ID="txtChangeMarkupValue4" CssClass="form-control" placeholder="Markup 4 ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Markup 5</label>
                            <asp:TextBox runat="server" ID="txtChangeMarkupValue5" CssClass="form-control" placeholder="Markup 5 ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Description</label>
                            <asp:TextBox runat="server" ID="txtChangeMarkupDescription" CssClass="form-control" placeholder="Description ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnChangeMarkup" Text="Submit" CssClass="btn btn-primary" OnClick="btnChangeMarkup_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalResetMarkup" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Reset Markup</h5>
                </div>
                <div class="modal-body text-center py-4">
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnResetMarkup" CssClass="btn btn-danger" Text="Confirm" OnClick="btnResetMarkup_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteMarkup" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Markup</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeleteMarkupId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteMarkup" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteMarkup_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalChangeDiscount" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Change Discount</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:TextBox runat="server" ID="txtChangeDiscountId" style="display:none;"></asp:TextBox>
                    <div class="row">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Discount 1</label>
                            <asp:TextBox runat="server" ID="txtChangeDiscountValue1" CssClass="form-control" placeholder="Discount 1 ..." autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Discount 2</label>
                            <asp:TextBox runat="server" ID="txtChangeDiscountValue2" CssClass="form-control" placeholder="Discount 2 ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Discount 3</label>
                            <asp:TextBox runat="server" ID="txtChangeDiscountValue3" CssClass="form-control" placeholder="Discount 3 ..." autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Discount 4</label>
                            <asp:TextBox runat="server" ID="txtChangeDiscountValue4" CssClass="form-control" placeholder="Discount 4 ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Discount 5</label>
                            <asp:TextBox runat="server" ID="txtChangeDiscountValue5" CssClass="form-control" placeholder="Discount 5 ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 form-group">
                            <label class="form-label">Description</label>
                            <asp:TextBox runat="server" ID="txtChangeDiscountDescription" CssClass="form-control" placeholder="Description ..." autocomplete="off"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnChangeDiscount" Text="Submit" CssClass="btn btn-primary" OnClick="btnChangeDiscount_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalResetDiscount" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Reset Discount</h5>
                </div>
                <div class="modal-body text-center py-4">
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnResetDiscount" CssClass="btn btn-danger" Text="Confirm" OnClick="btnResetDiscount_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteDiscount" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Discount</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeleteDiscountId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteDiscount" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteDiscount_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDetailPromo" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-lg modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Detail Promo</h5>
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Close</a>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12">
                            <div class="table-responsive">
                                <table class="table table-bordered table-hover mb-0">
                                    <thead>
                                        <tr>
                                            <th style="width:60px;"></th>
                                            <th>Type</th>
                                            <th>Discount</th>
                                        </tr>
                                    </thead>
                                    <tbody id="promoDetailBody"></tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Close</a>
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeletePromo" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Promo</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeletePromoId" style="display:none;"></asp:TextBox>
                    <asp:TextBox runat="server" ID="txtDeleteDetailPromoId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeletePromo" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeletePromo_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalResetProduct" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Reset Product Access</h5>
                </div>
                <div class="modal-body text-center py-4">
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnResetProduct" CssClass="btn btn-danger" Text="Confirm" OnClick="btnResetProduct_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal modal-blur fade" id="modalDeleteService" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-sm modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Delete Customer Service</h5>
                </div>
                <div class="modal-body text-center py-4">
                    <asp:TextBox runat="server" ID="txtDeleteServiceId" style="display:none;"></asp:TextBox>
                    Hi <b><%: Session("FullName") %></b>,<br />Are you sure you would like to do this?
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnDeleteService" CssClass="btn btn-danger" Text="Confirm" OnClick="btnDeleteService_Click" />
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
        <asp:Label runat="server" ID="lblIdContact"></asp:Label>
        <asp:Label runat="server" ID="lblIdAddress"></asp:Label>
        <asp:Label runat="server" ID="lblIdBusiness"></asp:Label>
        <asp:Label runat="server" ID="lblIdLogin"></asp:Label>
        <asp:Label runat="server" ID="lblIdMarkup"></asp:Label>
        <asp:Label runat="server" ID="lblIdDiscount"></asp:Label>
        <asp:Label runat="server" ID="lblIdPromo"></asp:Label>
        <asp:Label runat="server" ID="lblCompanyId"></asp:Label>
        <asp:Label runat="server" ID="lblCompanyDetailId"></asp:Label>
    </div>
    <script type="text/javascript">
        $(document).ready(function () {
            var selectedTab = $("#<%=selected_tab.ClientID%>");
            var tabId = selectedTab.val() != "" ? selectedTab.val() : "list-contact";
            $('#dvTab a[href="#' + tabId + '"]').tab('show');
            $("#dvTab a").click(function () {
                selectedTab.val($(this).attr("href").substring(1));
            });
            $("#listContact").on("click", function () {
                updateSessionValue("list-contact");
            });
            $("#listAddress").on("click", function () {
                updateSessionValue("list-address");
            });
            $("#listBusiness").on("click", function () {
                updateSessionValue("list-business");
            });
            $("#listLogin").on("click", function () {
                updateSessionValue("list-login");
            });
            $("#listMarkup").on("click", function () {
                updateSessionValue("list-markup");
            });
            $("#listDiscount").on("click", function () {
                updateSessionValue("list-discount");
            });
            $("#listPromo").on("click", function () {
                updateSessionValue("list-promo");
            });
            $("#listProduct").on("click", function () {
                updateSessionValue("list-product");
            });
            $("#listService").on("click", function () {
                updateSessionValue("list-service");
            });
        });
        document.addEventListener('DOMContentLoaded', function () {
            const gridConfigs = [
                { id: '<%= gvListContact.ClientID %>', link: "aDetailContact" },
                { id: '<%= gvListAddress.ClientID %>', link: "aDetailAddress" },
                { id: '<%= gvListBusiness.ClientID %>', link: "aDetailBusiness" },
                { id: '<%= gvListLogin.ClientID %>', link: "aDetailLogin" },
                { id: '<%= gvListMarkup.ClientID %>', link: "aChangeMarkup" },
                { id: '<%= gvListDiscount.ClientID %>', link: "aChangeDiscount" },
                { id: '<%= gvListProduct.ClientID %>', link: "aDetailProduct" },
                { id: '<%= gvListService.ClientID %>', link: "aDetailService" },
            ];
            gridConfigs.forEach(cfg => {
                const gv = document.getElementById(cfg.id);
                if (!gv) return;
                for (let i = 1; i < gv.rows.length; i++) {
                    const row = gv.rows[i];
                    row.style.cursor = 'pointer';
                    row.addEventListener('click', function (e) {
                        if (e.target.closest("a") || e.target.closest("button") || e.target.closest("[data-bs-toggle]")) {
                            return;
                        }
                        const btn = this.querySelector(`a[id*='${cfg.link}']`);
                        if (btn) btn.click();
                    });
                }
            });
        });
        function updateSessionValue(session) {
            $.ajax({
                type: "POST",
                url: "Detail.aspx/UpdateSession",
                data: JSON.stringify({ value: session }),
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            });
        }
        function showSendLogin() {
            $("#modalSendLogin").modal("show");
        }
        function showLog(type, dataId) {
            $("#logError").addClass("d-none").html("");
            $("#tblLogs tbody").html("");
            $("#modalLog").modal("show");

            $.ajax({
                type: "POST",
                url: "/Setting/Method.aspx/GetLogs",
                data: JSON.stringify({ type: type, dataId: dataId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    const logs = res.d;

                    if (!logs || logs.length === 0) {
                        $("#tblLogs tbody").html(
                            `<tr><td class="text-center">DATA LOG NOT FOUND</td></tr>`
                        );
                        return;
                    }

                    let html = "";
                    logs.forEach(r => {
                        html += `<tr><td>${r.TextLog}</td></tr>`;
                    });

                    $("#tblLogs tbody").html(html);
                },
                error: function (err) {
                    $("#logError").removeClass("d-none").html("FAILED TO LOAD LOG DATA");
                }
            });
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
        function dataDeleteContact(contactid) {
            document.getElementById("<%=txtDeleteContactId.ClientID %>").value = contactid;
        }
        function dataPrimaryContact(contactid) {
            document.getElementById("<%=txtPrimaryContactId.ClientID %>").value = contactid;
        }
        function dataDeleteAddress(addressid) {
            document.getElementById("<%=txtDeleteAddressId.ClientID %>").value = addressid;
        }
        function dataPrimaryAddress(addressid, type) {
            document.getElementById("<%=txtPrimaryAddressId.ClientID %>").value = addressid;
            document.getElementById("<%=txtTypeAddressId.ClientID %>").value = type;
        }
        function dataCopyAddress(addressid) {
            document.getElementById("<%=txtCopyAddressId.ClientID %>").value = addressid;
        }
        function dataDeleteBusiness(businessid) {
            document.getElementById("<%=txtBusinessDeleteId.ClientID %>").value = businessid;
        }
        function dataPrimaryBusiness(businessid) {
            document.getElementById("<%=txtPrimaryBusinessId.ClientID %>").value = businessid;
        }
        function dataStatusLogin(loginid, status) {
            document.getElementById("<%=txtStatusLoginId.ClientID %>").value = loginid;
            document.getElementById("<%=txtStatusLoginText.ClientID %>").value = status;
            let title = "";
            if (status === "Active") {
                title = "Deactivate Login";
            } else {
                title = "Activate Login";
            }
            document.getElementById("titleStatusLogin").innerHTML = title;
        }
        function dataDeleteLogin(id) {
            document.getElementById("<%=txtDeleteLoginId.ClientID %>").value = id;
        }
        function dataSendPersonalLogin(loginid, email) {
            document.getElementById("<%=txtSendPersonalLoginId.ClientID %>").value = loginid;
            document.getElementById("<%=txtSendPersonalLoginEmail.ClientID %>").value = email;
        }
        function showSendPersonalLogin() {
            $("#modalSendPersonalLogin").modal("show");
        }
        function dataChangePasswordLogin(loginid) {
            document.getElementById("<%=txtChangePasswordLoginId.ClientID %>").value = loginid;
        }
        function dataResetPasswordLogin(loginid, username) {
            let newPass = generateNewPassword(15);
            let result = `Hi <b><%: Session("FullName") %></b>,<br />Are you sure you want to reset this account password?<br /><br /><b>USERNAME : ${username.toUpperCase()}</b><br /><b>USER ID : ${loginid.toUpperCase()}</b><br/><br />NEW PASSWORD : <br/><b>${newPass}</b>`;

            document.getElementById("<%=txtResetPasswordLoginId.ClientID %>").value = loginid;
            document.getElementById("<%=txtResetPasswordLoginNew.ClientID %>").value = newPass;
            document.getElementById("spanResetPasswordLoginDesc").innerHTML = result;
        }
        function generateNewPassword(length) {
            const chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            let result = "";
            const cryptoArray = new Uint8Array(length);
            window.crypto.getRandomValues(cryptoArray);
            for (let i = 0; i < length; i++) {
                result += chars[cryptoArray[i] % chars.length];
            }
            return result;
        }
        function dataChangeMarkup(id, markup1, markup2, markup3, markup4, markup5, description) {
            document.getElementById("<%=txtChangeMarkupId.ClientID %>").value = id;
            document.getElementById("<%=txtChangeMarkupValue1.ClientID %>").value = parseFloat(markup1) || 0;
            document.getElementById("<%=txtChangeMarkupValue2.ClientID %>").value = parseFloat(markup2) || 0;
            document.getElementById("<%=txtChangeMarkupValue3.ClientID %>").value = parseFloat(markup3) || 0;
            document.getElementById("<%=txtChangeMarkupValue4.ClientID %>").value = parseFloat(markup4) || 0;
            document.getElementById("<%=txtChangeMarkupValue5.ClientID %>").value = parseFloat(markup5) || 0;
            document.getElementById("<%=txtChangeMarkupDescription.ClientID %>").value = description;
        }
        function dataDeleteMarkup(markupid) {
            document.getElementById("<%=txtDeleteMarkupId.ClientID %>").value = markupid;
        }
        function dataChangeDiscount(id, disc1, disc2, disc3, disc4, disc5, description) {
            document.getElementById("<%=txtChangeDiscountId.ClientID %>").value = id;
            document.getElementById("<%=txtChangeDiscountValue1.ClientID %>").value = parseFloat(disc1) || 0;
            document.getElementById("<%=txtChangeDiscountValue2.ClientID %>").value = parseFloat(disc2) || 0;
            document.getElementById("<%=txtChangeDiscountValue3.ClientID %>").value = parseFloat(disc3) || 0;
            document.getElementById("<%=txtChangeDiscountValue4.ClientID %>").value = parseFloat(disc4) || 0;
            document.getElementById("<%=txtChangeDiscountValue5.ClientID %>").value = parseFloat(disc5) || 0;
            document.getElementById("<%=txtChangeDiscountDescription.ClientID %>").value = description;
        }
        function dataDeleteDiscount(discountid) {
            document.getElementById("<%=txtDeleteDiscountId.ClientID %>").value = discountid;
        }
        function showDetailPromo(id) {
            $.ajax({
                type: "POST",
                url: "Detail.aspx/GetPromoDetail",
                data: JSON.stringify({id: id}),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    let html = "";
                    if (res.d.length > 0) {
                        $.each(res.d, function (i, item) {
                            html += `
                            <tr>
                            <td class="text-center">${i + 1}</td>
                            <td>${item.Type}</td>
                            <td>${item.Discount}</td>
                            </tr>`;
                        });
                    } else {
                        html = `
                        <tr>
                        <td colspan="3" class="text-center">DATA NOT FOUND :)</td>
                        </tr>`;
                    }
                    $("#promoDetailBody").html(html);
                    $("#modalDetailPromo").modal("show");
                },
                error: function (xhr) {
                    console.log(xhr);
                }
            });
        }
        function dataDeletePromo(promoid, detailid) {
            document.getElementById("<%=txtDeletePromoId.ClientID %>").value = promoid;
            document.getElementById("<%=txtDeleteDetailPromoId.ClientID %>").value = detailid;
        }
        function dataDeleteService(serviceid) {
            document.getElementById("<%=txtDeleteServiceId.ClientID %>").value = serviceid;
        }
        [
            "modalDelete", "modalWelcome", "modalRecalculate",
            "modalOnStop", "modalCashSale", "modalNewsletter",
            "modalSendLogin", "modalSendFile",
            "modalWaiting", , "modalLog",
            "modalDeleteContact", "modalPrimaryContact",
            "modalCopyAddress", "modalDeleteAddress", "modalPrimaryAddress",
            "modalDeleteBusiness", "modalPrimaryBusiness",
            "ModalStatusLogin", "modalDeleteLogin", "modalSendPersonalLogin", "modalChangePasswordLogin", "modalResetPasswordLogin",
            "modalResetMarkup", "modalDeleteMarkup",
            "modalChangeDiscount", "modalResetDiscount", "modalDeleteDiscount",
            "modalDetailPromo", "modalDeletePromo",
            "modalResetProduct",
            "modalDeleteService"
        ].forEach(function (id) {
            document.getElementById(id).addEventListener("hide.bs.modal", function () {
                document.activeElement.blur();
                document.body.focus();
            });
        });
        window.history.replaceState(null, null, window.location.href);
    </script>
    <asp:HiddenField ID="selected_tab" runat="server" />
</asp:Content>