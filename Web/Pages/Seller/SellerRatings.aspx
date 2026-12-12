<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SellerRatings.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Seller.SellerRatings"
    Culture="es-ES" UICulture="es" UnobtrusiveValidationMode="None"
    meta:resourcekey="PageResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4 py-md-5">
        <h1 class="h3 fw-bold mb-4">
            <asp:Localize ID="lclTitle" runat="server" meta:resourcekey="lclTitle" />
        </h1>

        <asp:Panel ID="pnlSearch" runat="server" CssClass="card border-0 shadow-sm rounded-4 mb-4" DefaultButton="btnSearch">
            <div class="card-body p-4">
                <asp:Label ID="lclSellerLogin" runat="server" CssClass="form-label fw-semibold"
                    AssociatedControlID="txtSellerLogin" meta:resourcekey="lclSellerLogin" />
                <div class="d-flex flex-wrap gap-2">
                    <asp:TextBox ID="txtSellerLogin" runat="server" CssClass="form-control catalog-keyword" MaxLength="30" />
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" ValidationGroup="SellerSearch"
                        OnClick="BtnSearchClick" meta:resourcekey="btnSearch" />
                    <asp:HyperLink ID="lnkClearSellerSearch" runat="server" NavigateUrl="~/Pages/Seller/SellerRatings.aspx"
                        CssClass="btn btn-outline-secondary" meta:resourcekey="lnkClearSellerSearch" />
                </div>
                <asp:RequiredFieldValidator ID="rfvSellerLogin" runat="server"
                    ControlToValidate="txtSellerLogin" ValidationGroup="SellerSearch"
                    CssClass="text-danger small d-block mt-2" Display="Dynamic" meta:resourcekey="rfvSellerLogin" />
            </div>
        </asp:Panel>
        
        <asp:Panel ID="pnlSellers" runat="server" Visible="false">

            <h2 class="h5 fw-bold mb-3">
                <asp:Localize ID="lclSellersTitle" runat="server"
                    meta:resourcekey="lclSellersTitle" />
            </h2>

            <div class="table-responsive">

                <asp:GridView ID="gvSellers" runat="server"
                    AutoGenerateColumns="false"
                    GridLines="None"
                    CssClass="table table-striped align-middle"
                    UseAccessibleHeader="true"
                    EnableViewState="false"
                    meta:resourcekey="gvSellers">

                    <Columns>

                        <asp:BoundField DataField="!"
                            HtmlEncode="true"
                            meta:resourcekey="colSellerName" />

                        <asp:TemplateField meta:resourcekey="colSellerActions">
                            <ItemTemplate>

                                <asp:HyperLink ID="lnkSellerOpinion" runat="server"
                                    NavigateUrl='<%# SellerOpinionUrl(Container.DataItem) %>'
                                    meta:resourcekey="lnkSellerOpinion" />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </asp:Panel>

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="alert alert-warning" role="alert">
            <asp:Localize ID="lclNotFound" runat="server" meta:resourcekey="lclNotFound" />
        </asp:Panel>

        <asp:Panel ID="pnlSummary" runat="server" Visible="false" CssClass="card border-0 shadow-sm rounded-4 mb-4">
            <div class="card-body p-4">
                <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-3">
                    <div>
                        <span class="text-muted small d-block">
                            <asp:Localize ID="lclSellerLabel" runat="server" meta:resourcekey="lclSellerLabel" />
                        </span>
                        <h2 class="h4 fw-bold mb-0">
                            <asp:Literal ID="litSellerName" runat="server" Mode="Encode" />
                        </h2>
                    </div>
                    <div class="d-flex flex-wrap gap-2">
                        <asp:HyperLink ID="lnkViewRatings" runat="server" CssClass="btn btn-outline-primary"
                            meta:resourcekey="lnkViewRatings" />
                        <asp:HyperLink ID="lnkRateSeller" runat="server" CssClass="btn btn-primary" Visible="false"
                            meta:resourcekey="lnkRateSeller" />
                    </div>
                </div>

                <div class="row g-3">
                    <div class="col-12 col-sm-6">
                        <div class="bg-light border rounded-3 p-3">
                            <span class="text-muted small d-block">
                                <asp:Localize ID="lclTotalRatings" runat="server" meta:resourcekey="lclTotalRatings" />
                            </span>
                            <span class="fs-4 fw-bold">
                                <asp:Literal ID="litTotalRatings" runat="server" Mode="Encode" />
                            </span>
                        </div>
                    </div>
                    <div class="col-12 col-sm-6">
                        <div class="bg-light border rounded-3 p-3">
                            <span class="text-muted small d-block">
                                <asp:Localize ID="lclAverageScore" runat="server" meta:resourcekey="lclAverageScore" />
                            </span>
                            <span class="fs-4 fw-bold">
                                <asp:Literal ID="litAverageScore" runat="server" Mode="Encode" />
                            </span>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlRatings" runat="server" Visible="false">
            <h2 class="h5 fw-bold mb-3">
                <asp:Localize ID="lclRatingsListTitle" runat="server" meta:resourcekey="lclRatingsListTitle" />
            </h2>
            <div class="table-responsive">
                <asp:GridView ID="gvRatings" runat="server" AutoGenerateColumns="false" GridLines="None"
                    CssClass="table table-striped align-middle" UseAccessibleHeader="true"
                    EnableViewState="false" meta:resourcekey="gvRatings">
                    <Columns>
                        <asp:BoundField DataField="RatingDate" DataFormatString="{0:dd/MM/yyyy HH:mm}"
                            HtmlEncode="true" meta:resourcekey="colDate" />
                        <asp:BoundField DataField="BuyerLoginName" HtmlEncode="true" meta:resourcekey="colBuyer" />
                        <asp:BoundField DataField="Score" DataFormatString="{0} / 5"
                            HtmlEncode="true" meta:resourcekey="colScore" />
                        <asp:TemplateField meta:resourcekey="colComment">
                            <ItemTemplate>
                                <%# FormatComment(Eval("Comment")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div class="d-flex justify-content-between gap-3 mt-3">
                <asp:HyperLink ID="lnkPrevious" runat="server" CssClass="btn btn-outline-primary"
                    Visible="false" meta:resourcekey="lnkPrevious" />
                <asp:HyperLink ID="lnkNext" runat="server" CssClass="btn btn-outline-primary ms-auto"
                    Visible="false" meta:resourcekey="lnkNext" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>

