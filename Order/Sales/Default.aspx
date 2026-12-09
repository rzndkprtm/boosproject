<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Order_Sales_Default" MasterPageFile="~/Site.master" MaintainScrollPositionOnPostback="true" Debug="true" Title="Order Sales" %>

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
        <section class="row mb-3" runat="server" id="divError">
            <div class="col-12">
                <div class="row mb-2">
                    <div class="col-12">
                        <div class="alert alert-danger">
                            <span runat="server" id="msgError"></span>
                        </div>
                    </div>
                </div>
            </div>
        </section>
        <section class="row">
            <div class="col-12">
                <asp:UpdatePanel runat="server" ID="updatePanel" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="card">
                            <div class="card-header">
                                <div class="row">
                                    <div class="col-12 col-sm-12 col-lg-4 mb-2">
                                        <div class="input-group">
                                            <span class="input-group-text">Company :</span>
                                            <asp:DropDownList runat="server" ID="ddlCompany" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-12 col-sm-12 col-lg-8 d-flex justify-content-end">
                                        <asp:Panel runat="server" DefaultButton="btnSearch" Width="100%">
                                            <div class="input-group">
                                                <span class="input-group-text">Search :</span>
                                                <asp:TextBox runat="server" ID="txtSearch" CssClass="form-control" placeholder="Search..." autocomplete="off" />
                                                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:GridView runat="server" ID="gvList" CssClass="table table-bordered table-hover mb-0" AutoGenerateColumns="false" AllowPaging="true" ShowHeaderWhenEmpty="true" EmptyDataText="DATA NOT FOUND :)" PageSize="50" EmptyDataRowStyle-HorizontalAlign="Center" PagerSettings-Visible="false" OnPageIndexChanging="gvList_PageIndexChanging" OnDataBound="gvList_DataBound">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Id" HeaderText="ID" />
                                            <asp:BoundField DataField="OrderId" HeaderText="Order ID" />
                                            <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
                                            <asp:TemplateField HeaderText="Sell Price" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%# BindValue(Eval("CompanyId").ToString(), Eval("SellPrice")) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sell Paid" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%# BindValue(Eval("CompanyId").ToString(), Eval("SellPaid")) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sell Desc">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Text='<%# If(String.IsNullOrEmpty(If(Eval("SellDescription"), "").ToString()), "-", If(If(Eval("SellDescription"), "").ToString().Length > 100, Server.HtmlEncode(If(Eval("SellDescription"), "").ToString().Substring(0, 100)) & " ", Server.HtmlEncode(If(Eval("SellDescription"), "").ToString()))) %>'></asp:Label>
                                                    <asp:LinkButton runat="server" Text="Full Description" CssClass="text-primary text-decoration-none" CausesValidation="false" Visible='<%# If(Eval("SellDescription"), "").ToString().Length > 100 %>' OnClientClick='<%# "showDescription(" & System.Web.HttpUtility.JavaScriptStringEncode(If(Eval("SellDescription"), "").ToString(), True) & "); return false;" %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Buy Price" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%# BindValue(Eval("CompanyId").ToString(), Eval("BuyPrice")) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Buy Paid" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%# BindValue(Eval("CompanyId").ToString(), Eval("BuyPaid")) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Buy Desc">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Text='<%# If(String.IsNullOrEmpty(If(Eval("BuyDescription"), "").ToString()), "-", If(If(Eval("BuyDescription"), "").ToString().Length > 100, Server.HtmlEncode(If(Eval("BuyDescription"), "").ToString().Substring(0, 100)) & " ", Server.HtmlEncode(If(Eval("BuyDescription"), "").ToString()))) %>'></asp:Label>
                                                    <asp:LinkButton runat="server" Text="Full Description" CssClass="text-primary text-decoration-none" CausesValidation="false" Visible='<%# If(Eval("BuyDescription"), "").ToString().Length > 100 %>' OnClientClick='<%# "showDescription(" & System.Web.HttpUtility.JavaScriptStringEncode(If(Eval("BuyDescription"), "").ToString(), True) & "); return false;" %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Factory Price" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%# BindValue(Eval("CompanyId").ToString(), Eval("FactoryPrice")) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Factory Paid" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%# BindValue(Eval("CompanyId").ToString(), Eval("FactoryPaid")) %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Factory Desc">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Text='<%# If(String.IsNullOrEmpty(If(Eval("FactoryDescription"), "").ToString()), "-", If(If(Eval("FactoryDescription"), "").ToString().Length > 100, Server.HtmlEncode(If(Eval("FactoryDescription"), "").ToString().Substring(0, 100)) & " ", Server.HtmlEncode(If(Eval("FactoryDescription"), "").ToString()))) %>'></asp:Label>
                                                    <asp:LinkButton runat="server" Text="Full Description" CssClass="text-primary text-decoration-none" CausesValidation="false" Visible='<%# If(Eval("FactoryDescription"), "").ToString().Length > 100 %>' OnClientClick='<%# "showDescription(" & System.Web.HttpUtility.JavaScriptStringEncode(If(Eval("FactoryDescription"), "").ToString(), True) & "); return false;" %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <button class="btn btn-sm btn-primary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Actions</button>
                                                    <ul class="dropdown-menu">
                                                        <li>
                                                            <a class="dropdown-item" href="javascript:void(0);" data-bs-toggle="modal" data-bs-target="#modalChange" onclick='<%# String.Format("return dataChange(`{0}`, `{1}`, `{2}`, `{3}`, `{4}`, `{5}`, `{6}`, `{7}`, `{8}`, `{9}`);", Eval("Id"), Convert.ToDecimal(If(Eval("SellPrice") Is DBNull.Value, 0, Eval("SellPrice"))).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Convert.ToDecimal(If(Eval("SellPaid") Is DBNull.Value, 0, Eval("SellPaid"))).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Eval("SellDescription"), Convert.ToDecimal(If(Eval("BuyPrice") Is DBNull.Value, 0, Eval("BuyPrice"))).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Convert.ToDecimal(If(Eval("BuyPaid") Is DBNull.Value, 0, Eval("BuyPaid"))).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Eval("BuyDescription"), Convert.ToDecimal(If(Eval("FactoryPrice") Is DBNull.Value, 0, Eval("FactoryPrice"))).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Convert.ToDecimal(If(Eval("FactoryPaid") Is DBNull.Value, 0, Eval("FactoryPaid"))).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture), Eval("FactoryDescription")) %>'>Change</a>
                                                        </li>
                                                    </ul>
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
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </section>
    </div>
    <div class="modal fade text-left" id="modalChange" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-dialog-centered modal-lg modal-dialog-scrollable" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger">
                    <h5 class="modal-title white">Change</h5>
                </div>
                <div class="modal-body">
                    <asp:TextBox runat="server" ID="txtSalesId" style="display:none;"></asp:TextBox>
                    <div class="row mb-2" runat="server" id="divSell">
                        <div class="col-12 form-group">
                            <div class="divider">
                                <div class="divider-text">SELL</div>
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Sell Price</label>
                            <asp:TextBox runat="server" ID="txtSellPrice" CssClass="form-control" autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Sell Paid</label>
                            <asp:TextBox runat="server" ID="txtSellPaid" CssClass="form-control" autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 form-group">
                            <label class="form-label">Description</label>
                            <asp:TextBox runat="server" TextMode="MultiLine" ID="txtSellDescription" Height="70px" CssClass="form-control" placeholder="Description ..." autocomplete="off" style="resize:none;"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2" runat="server" id="divBuy">
                        <div class="col-12 form-group">
                            <div class="divider">
                                <div class="divider-text">BUY</div>
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Buy Price</label>
                            <asp:TextBox runat="server" ID="txtBuyPrice" CssClass="form-control" autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Buy Paid</label>
                            <asp:TextBox runat="server" ID="txtBuyPaid" CssClass="form-control" autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 form-group">
                            <label class="form-label">Description</label>
                            <asp:TextBox runat="server" TextMode="MultiLine" ID="txtBuyDescription" Height="70px" CssClass="form-control" placeholder="Description ..." autocomplete="off" style="resize:none;"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2" runat="server" id="divFactory">
                        <div class="col-12 form-group">
                            <div class="divider">
                                <div class="divider-text">FACTORY</div>
                            </div>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Factory Price</label>
                            <asp:TextBox runat="server" ID="txtFactoryPrice" CssClass="form-control" autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 col-sm-12 col-lg-6 form-group">
                            <label class="form-label">Factory Paid</label>
                            <asp:TextBox runat="server" ID="txtFactoryPaid" CssClass="form-control" autocomplete="off"></asp:TextBox>
                        </div>
                        <div class="col-12 form-group">
                            <label class="form-label">Description</label>
                            <asp:TextBox runat="server" TextMode="MultiLine" ID="txtFactoryDescription" Height="70px" CssClass="form-control" placeholder="Description ..." autocomplete="off" style="resize:none;"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divErrorChange">
                        <div class="col-12">
                            <div class="alert alert-danger">
                                <span runat="server" id="msgErrorChangeOrder"></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a href="javascript:void(0);" class="btn btn-light-secondary" data-bs-dismiss="modal">Cancel</a>
                    <asp:Button runat="server" ID="btnChange" CssClass="btn btn-danger" Text="Submit" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="modalDescription" tabindex="-1" role="dialog" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="modalDescriptionLabel">Full Description</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div id="fullDescription" style="white-space: pre-wrap; overflow-wrap: anywhere;"></div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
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
        function dataChange(id, sellPrice, sellPaid, sellDesc, buyPrice, buyPaid, buyDesc, factoryPrice, factoryPaid, factoryDesc) {
            document.getElementById("<%=txtSalesId.ClientID %>").value = id;
            document.getElementById("<%=txtSellPrice.ClientID %>").value = sellPrice;
            document.getElementById("<%=txtSellPaid.ClientID %>").value = sellPaid;
            document.getElementById("<%=txtSellDescription.ClientID %>").value = sellDesc;

            document.getElementById("<%=txtBuyPrice.ClientID %>").value = buyPrice;
            document.getElementById("<%=txtBuyPaid.ClientID %>").value = buyPaid;
            document.getElementById("<%=txtBuyDescription.ClientID %>").value = buyDesc;

            document.getElementById("<%=txtFactoryPrice.ClientID %>").value = factoryPrice;
            document.getElementById("<%=txtFactoryPaid.ClientID %>").value = factoryPaid;
            document.getElementById("<%=txtFactoryDescription.ClientID %>").value = factoryDesc;
        }
        function showChange() {
            $("#modalChange").modal("show");
        }
        function showDescription(description) {
            document.getElementById("fullDescription").textContent = description || "-";
            $("#modalDescription").modal("show");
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
        ["modalChange", "modalDescription"].forEach(function (id) {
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