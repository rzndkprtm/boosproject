<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Edit.aspx.vb" Inherits="Order_Edit" MasterPageFile="~/Site.master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Edit Order" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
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
        <section class="row">
            <div class="col-12 col-sm-12 col-lg-7">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title">Order Form</h4>
                    </div>
                    <div class="card-body">
                        <div class="form form-vertical">
                            <div class="form-body">
                                <asp:UpdatePanel ID="updateData" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="row mb-2" runat="server" id="divCustomer">
                                            <div class="col-12 form-group">
                                                <label class="form-label">Customer Account</label>
                                                <asp:DropDownList runat="server" ID="ddlCustomer" CssClass="choices form-select"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row mb-2" runat="server" id="divOrderId">
                                            <div class="col-12 form-group">
                                                <label class="form-label">Order ID</label>
                                                <asp:TextBox runat="server" ID="txtOrderId" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-sm-12 col-lg-5 form-group">
                                                <label class="form-label">Order Number</label>
                                                <asp:TextBox runat="server" ID="txtOrderNumber" CssClass="form-control" placeholder="Order Number ..." autocomplete="off"></asp:TextBox>
                                            </div>
                                            <div class="col-12 col-sm-12 col-lg-7 form-group">
                                                <label class="form-label">Order Number</label>
                                                <asp:TextBox runat="server" ID="txtOrderName" CssClass="form-control" placeholder="Order Name ...." autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row mb-2">
                                            <div class="col-12 form-group">
                                                <label class="form-label">Order Note</label>
                                                <asp:TextBox runat="server" TextMode="MultiLine" ID="txtOrderNote" Height="100px" CssClass="form-control" placeholder="Order Note ...." autocomplete="off" style="resize:none;"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row mb-2" runat="server" id="divOrderType">
                                            <div class="col-12 col-sm-12 col-lg-4 form-group">
                                                <label class="form-label">Order Type</label>
                                                <asp:DropDownList runat="server" ID="ddlOrderType" CssClass="choices form-select">
                                                    <asp:ListItem Value="Regular" Text="Regular"></asp:ListItem>
                                                    <asp:ListItem Value="Builder" Text="Builder"></asp:ListItem>
                                                    <asp:ListItem Value="Rework" Text="Rework"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row mb-2" runat="server" id="divOrderFactory">
                                            <div class="col-12 form-group">
                                                <label class="form-label">Order Factory</label>
                                                <asp:ListBox runat="server" ID="lbOrderFactory" CssClass="choices form-select multiple-remove" SelectionMode="Multiple">
                                                    <asp:ListItem Value="" Text=""></asp:ListItem>
                                                    <asp:ListItem Value="BIG" Text="BIG"></asp:ListItem>
                                                    <asp:ListItem Value="CHINA" Text="CHINA"></asp:ListItem>
                                                    <asp:ListItem Value="TAIWAN" Text="TAIWAN"></asp:ListItem>
                                                    <asp:ListItem Value="AUS" Text="AUS"></asp:ListItem>
                                                </asp:ListBox>
                                            </div>
                                        </div>
                                        <div class="row mb-2" runat="server" id="divOrderDelivery">
                                            <div class="col-4 form-group">
                                                <label class="form-label">Order Delivery</label>
                                                <asp:DropDownList runat="server" ID="ddlOrderDelivery" CssClass="choices form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlOrderDelivery_SelectedIndexChanged">
                                                    <asp:ListItem Value="Default" Text="Default"></asp:ListItem>
                                                    <asp:ListItem Value="Special" Text="Special"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div runat="server" id="divOrderContact">
                                            <div class="row mb-2">
                                                <div class="col-12 form-group">
                                                    <label class="form-label">Order Contact (Delivery)</label>
                                                    <div class="input-group">
                                                        <asp:TextBox runat="server" ID="txtOrderContact" CssClass="form-control" ReadOnly="true" ClientIDMode="Static" placeholder="Order Contact ..." autocomplete="off" onclick="openOrderContactModal();"></asp:TextBox>
                                                        <span class="input-group-text" onclick="openOrderContactModal();">CHANGE</span>
                                                    </div>
                                                    <small class="text-muted">Format : {Contact Name} | {Phone} | {Email}</small>
                                                    <asp:HiddenField runat="server" ID="hfOrderContact" ClientIDMode="Static" />
                                                </div>
                                            </div>
                                        </div>
                                        <div runat="server" id="divOrderAddress">
                                            <div class="row mb-2">
                                                <div class="col-12 form-group">
                                                    <label class="form-label">Order Address (Delivery)</label>
                                                    <div class="input-group">
                                                        <asp:TextBox runat="server" ID="txtOrderAddress" CssClass="form-control" ReadOnly="true" ClientIDMode="Static" placeholder="Order Address ..." autocomplete="off" onclick="openOrderAddressModal();"></asp:TextBox>
                                                        <span class="input-group-text" onclick="openOrderAddressModal();">CHANGE</span>
                                                    </div>
                                                    <small class="text-muted">Format : {Address}, {Suburb}, {State} {Post Code}</small>
                                                    <asp:HiddenField runat="server" ID="hfOrderAddress" ClientIDMode="Static" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mb-2" runat="server" id="divOrderContainer">
                                            <div class="col-12 form-group">
                                                <label class="form-label">Order Container</label>
                                                <asp:DropDownList runat="server" ID="ddlOrderContainer" CssClass="choices form-select">
                                                    <asp:ListItem Value="" Text=""></asp:ListItem>
                                                    <asp:ListItem Value="SYD" Text="SYD"></asp:ListItem>
                                                    <asp:ListItem Value="MEL" Text="MEL"></asp:ListItem>
                                                    <asp:ListItem Value="NZN" Text="NZN"></asp:ListItem>
                                                    <asp:ListItem Value="NZS" Text="NZS"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="row" runat="server" id="divError">
                                    <div class="col-12">
                                        <div class="alert alert-danger">
                                            <span runat="server" id="msgError"></span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="card-footer text-center">
                        <asp:Button runat="server" ID="btnSubmit" CssClass="btn btn-primary" Text="Update Order" OnClick="btnSubmit_Click" />
                        <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-danger" Text="Cancel" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
            <div class="col-12 col-sm-12 col-lg-5">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title text-center">Information</h4>
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <h6 class="fw-bold mb-1">Order Number</h6>
                            <ul class="mb-0">
                                <li>Maximum 30 characters, including spaces.</li>
                                <li>Cannot contain the following characters: <code>,</code>, <code>'</code>, or <code>;</code>.</li>
                                <li>Each Order Number must be unique and cannot be reused from a previous order.</li>
                            </ul>
                        </div>
                        <div class="mb-3">
                            <h6 class="fw-bold mb-1">Order Name</h6>
                            <ul class="mb-0">
                                <li>Cannot contain the following characters: <code>,</code>, <code>'</code>, or <code>;</code>.</li>
                            </ul>
                        </div>
                        <div class="mb-3">
                            <h6 class="fw-bold mb-1">Order Note</h6>
                            <p class="mb-0">
                                Use this field to provide general instructions or additional information
                                to our team regarding your order.
                            </p>
                        </div>
                        <div class="mb-0">
                            <h6 class="fw-bold mb-1">Order Delivery</h6>
                            <ul class="mb-0">
                                <li><strong>Default:</strong> Your order will be delivered to the address currently registered in our system.</li>
                                <li><strong>Special:</strong> You will be required to provide an alternative delivery address. Additional delivery charges may apply.</li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <div class="modal fade text-left" id="modalOrderContact" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Order Contact</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Name</label>
                            <asp:TextBox runat="server" ID="txtContactName" CssClass="form-control" ClientIDMode="Static" placeholder="Address ..." autocomplete="off"></asp:TextBox>
                            <span id="spanErrorContactName" style="color:red;"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Phone</label>
                            <asp:TextBox runat="server" ID="txtContactPhone" CssClass="form-control" ClientIDMode="Static" placeholder="Phone ..." autocomplete="off"></asp:TextBox>
                            <span id="spanErrorContactPhone" style="color:red;"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Email</label>
                            <asp:TextBox runat="server" ID="txtContactEmail" CssClass="form-control" ClientIDMode="Static" placeholder="Email ..." autocomplete="off"></asp:TextBox>
                            <span id="spanErrorContactEmail" style="color:red;"></span>
                        </div>
                    </div>
                    <div class="row mt-3">
                        <div class="col-12">
                            <div class="alert alert-info">
                                Please contact Customer Service to set your contact as the default contact for all future orders.
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnOrderContact" CssClass="btn btn-primary" Text="Submit" OnClientClick="updateOrderContact(); return false;" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade text-left" id="modalOrderAddress" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Order Address</h4>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Address</label>
                            <asp:TextBox runat="server" ID="txtAddress" CssClass="form-control" ClientIDMode="Static" placeholder="Address ..." autocomplete="off"></asp:TextBox>
                            <span id="spanErrorAddress" style="color:red;"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 form-group">
                            <label class="form-label">Suburb</label>
                            <asp:TextBox runat="server" ID="txtSuburb" CssClass="form-control" ClientIDMode="Static" placeholder="Suburb ..." autocomplete="off"></asp:TextBox>
                            <span id="spanErrorSuburb" style="color:red;"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">State</label>
                            <asp:DropDownList runat="server" ID="ddlState" CssClass="form-select" ClientIDMode="Static">
                                <asp:ListItem Value="" Text=""></asp:ListItem>
                                <asp:ListItem Value="NSW" Text="NSW"></asp:ListItem>
                                <asp:ListItem Value="QLD" Text="QLD"></asp:ListItem>
                                <asp:ListItem Value="SA" Text="SA"></asp:ListItem>
                                <asp:ListItem Value="TAS" Text="TAS"></asp:ListItem>
                                <asp:ListItem Value="NT" Text="NT"></asp:ListItem>
                                <asp:ListItem Value="ACT" Text="ACT"></asp:ListItem>
                                <asp:ListItem Value="VIC" Text="VIC"></asp:ListItem>
                                <asp:ListItem Value="WA" Text="WA"></asp:ListItem>
                            </asp:DropDownList>
                            <span id="spanErrorState" style="color:red;"></span>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Post Code</label>
                            <asp:TextBox runat="server" ID="txtPostCode" CssClass="form-control" ClientIDMode="Static" placeholder="Post Code ..." autocomplete="off"></asp:TextBox>
                            <span id="spanErrorPostCode" style="color:red;"></span>
                        </div>
                    </div>
                    <div class="row mt-3">
                        <div class="col-12">
                            <div class="alert alert-info">
                                Please contact Customer Service to set your address as the default address for all future orders.<br /><br />
                                If you use a different address, an additional delivery fee may apply to this order.
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnOrderAddress" CssClass="btn btn-primary" Text="Submit" OnClientClick="updateOrderAddress(); return false;" />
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
    <div runat="server" visible="false">
        <asp:Label runat="server" ID="lblHeaderId"></asp:Label>
        <asp:Label runat="server" ID="lblOrderNo"></asp:Label>
        <asp:Label runat="server" ID="lblCustomerId"></asp:Label>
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
        function openOrderContactModal() {
            var orderContact = $("#<%= txtOrderContact.ClientID %>").val().trim();

            $("#<%= txtContactName.ClientID %>").val("");
            $("#<%= txtContactPhone.ClientID %>").val("");
            $("#<%= txtContactEmail.ClientID %>").val("");

            if (orderContact !== "") {
                var parts = orderContact.split("|").map(function (x) {
                    return x.trim();
                });
                if (parts.length >= 1) {
                    $("#<%= txtContactName.ClientID %>").val(parts[0]);
                }
                if (parts.length >= 2) {
                    $("#<%= txtContactPhone.ClientID %>").val(parts[1]);
                }
                if (parts.length >= 3) {
                    $("#<%= txtContactEmail.ClientID %>").val(parts[2]);
                }
            }

            var modalElement = document.getElementById("modalOrderContact");
            var modal = new bootstrap.Modal(modalElement, {
                backdrop: "static",
                keyboard: false
            });
            modal.show();
        }
        function updateOrderContact() {
            $("#spanErrorContactName").text("");
            $("#spanErrorContactPhone").text("");
            $("#spanErrorContactEmail").text("");

            var contactName = $("#<%= txtContactName.ClientID %>").val().trim();
            var contactPhone = $("#<%= txtContactPhone.ClientID %>").val().trim();
            var contactEmail = $("#<%= txtContactEmail.ClientID %>").val().trim();

            var hasError = false;

            if (contactName === "") {
                $("#spanErrorContactName").text("CONTACT NAME IS REQUIRED !");
                hasError = true;
            }
            if (contactPhone === "") {
                $("#spanErrorContactPhone").text("CONTACT PHONE IS REQUIRED !");
                hasError = true;
            }
            if (contactEmail === "") {
                $("#spanErrorContactEmail").text("CONTACT EMAIL IS REQUIRED !");
                hasError = true;
            }
            if (hasError) {
                return false;
            }

            var orderContact = contactName + " | " + contactPhone + " | " + contactEmail;

            $("#txtOrderContact").val(orderContact);
            $("#hfOrderContact").val(orderContact);

            var modalElement = document.getElementById("modalOrderContact");
            var modal = bootstrap.Modal.getInstance(modalElement);

            if (modal) {
                modal.hide();
            }
            return false;
        }
        function openOrderAddressModal() {
            var orderAddress = $("#<%= txtOrderAddress.ClientID %>").val().trim();

            $("#<%= txtAddress.ClientID %>").val("");
            $("#<%= txtSuburb.ClientID %>").val("");
            $("#<%= ddlState.ClientID %>").val("");
            $("#<%= txtPostCode.ClientID %>").val("");

            if (orderAddress !== "") {
                var parts = orderAddress.split(",").map(function (x) {
                    return x.trim();
                }).filter(function (x) {
                    return x !== '';
                });

                if (parts.length >= 4) {
                    var postCode = parts[parts.length - 1];
                    var state = parts[parts.length - 2];
                    var suburb = parts[parts.length - 3];
                    var address = parts.slice(0, parts.length - 3).join(", ");

                    if (/^(NSW|VIC|QLD|SA|WA|TAS|NT|ACT)$/i.test(state) && /^\d{4,5}$/.test(postCode)) {
                        state = state.toUpperCase();

                        $("#<%= txtAddress.ClientID %>").val(address);
                        $("#<%= txtSuburb.ClientID %>").val(suburb);
                        $("#<%= ddlState.ClientID %>").val(state);
                        $("#<%= txtPostCode.ClientID %>").val(postCode);
                    } else {
                        $("#<%= txtAddress.ClientID %>").val(orderAddress);
                    }
                } else {
                    $("#<%= txtAddress.ClientID %>").val(orderAddress);
                }
            }

            var modalElement = document.getElementById("modalOrderAddress");
            var modal = new bootstrap.Modal(modalElement, {
                backdrop: "static",
                keyboard: false
            });

            modal.show();
        }
        function updateOrderAddress() {
            $("#spanErrorAddress").text("");
            $("#spanErrorSuburb").text("");
            $("#spanErrorState").text("");
            $("#spanErrorPostCode").text("");

            var address = $("#txtAddress").val().trim();
            var suburb = $("#txtSuburb").val().trim();
            var state = $("#ddlState").val().trim();
            var postCode = $("#txtPostCode").val().trim();

            var hasError = false;

            if (address === "") {
                $("#spanErrorAddress").text("ADDRESS IS REQUIRED !");
                hasError = true;
            }

            if (suburb === "") {
                $("#spanErrorSuburb").text("SUBURB IS REQUIRED !");
                hasError = true;
            }

            if (state === "") {
                $("#spanErrorState").text("STATE IS REQUIRED !");
                hasError = true;
            }

            if (postCode === "") {
                $("#spanErrorPostCode").text("POST CODE IS REQUIRED !");
                hasError = true;
            }
            else if (!/^\d{4,5}$/.test(postCode)) {
                $("#spanErrorPostCode").text("POST CODE MUST BE 4 OR 5 DIGITS !");
                hasError = true;
            }

            if (hasError) {
                return false;
            }

            var orderAddress = address + ", " + suburb + ", " + state + ", " + postCode;

            $("#txtOrderAddress").val(orderAddress);
            $("#hfOrderAddress").val(orderAddress);

            var modalElement = document.getElementById("modalOrderAddress");
            var modal = bootstrap.Modal.getInstance(modalElement);

            if (modal) {
                modal.hide();
            }

            return false;
        }
        ["modalOrderContact", "modalOrderAddress"].forEach(function (id) {
            document.getElementById(id).addEventListener("hide.bs.modal", function () {
                document.activeElement.blur();
                document.body.focus();
            });
        });
        window.history.replaceState(null, null, window.location.href);
    </script>
</asp:Content>