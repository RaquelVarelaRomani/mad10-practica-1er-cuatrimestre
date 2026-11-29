<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="RateSeller.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Seller.RateSeller"
    Culture="es-ES" UICulture="es" UnobtrusiveValidationMode="None"
    meta:resourcekey="PageResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container registration-shell py-4 py-md-5">
        <div class="card border-0 shadow-sm rounded-4">
            <div class="card-body p-4 p-md-5">
                <h1 class="h3 fw-bold text-center mb-4">
                    <asp:Localize ID="lclTitle" runat="server" meta:resourcekey="lclTitle" />
                </h1>

                <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="alert alert-warning" role="alert">
                    <p class="mb-3">
                        <asp:Localize ID="lclNotFound" runat="server" meta:resourcekey="lclNotFound" />
                    </p>
                    <asp:HyperLink ID="lnkBackNotFound" runat="server" CssClass="btn btn-outline-primary btn-sm"
                        NavigateUrl="~/Pages/Product/FindProducts.aspx" meta:resourcekey="lnkBack" />
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success" role="status">
                    <p class="mb-3">
                        <asp:Localize ID="lclSuccess" runat="server" meta:resourcekey="lclSuccess" />
                    </p>
                    <div class="d-flex flex-wrap gap-2">
                        <asp:HyperLink ID="lnkViewSellerRatings" runat="server" Visible="false"
                            CssClass="btn btn-success btn-sm" meta:resourcekey="lnkViewSellerRatings" />
                        <asp:HyperLink ID="lnkBackSuccess" runat="server" CssClass="btn btn-outline-success btn-sm"
                            NavigateUrl="~/Pages/Product/FindProducts.aspx" meta:resourcekey="lnkBack" />
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlProductSummary" runat="server" Visible="false"
                    CssClass="bg-light border rounded-3 p-3 mb-4">
                    <div class="row g-2 small">
                        <div class="col-12 col-md-4">
                            <span class="text-muted d-block">
                                <asp:Localize ID="lclSellerLabel" runat="server" meta:resourcekey="lclSellerLabel" />
                            </span>
                            <span class="fw-semibold">
                                <asp:Literal ID="litSellerName" runat="server" Mode="Encode" />
                            </span>
                        </div>
                        <div class="col-12 col-md-5">
                            <span class="text-muted d-block">
                                <asp:Localize ID="lclProductLabel" runat="server" meta:resourcekey="lclProductLabel" />
                            </span>
                            <span class="fw-semibold">
                                <asp:Literal ID="litProductName" runat="server" Mode="Encode" />
                            </span>
                        </div>
                        <div class="col-12 col-md-3">
                            <span class="text-muted d-block">
                                <asp:Localize ID="lclCategoryLabel" runat="server" meta:resourcekey="lclCategoryLabel" />
                            </span>
                            <span class="fw-semibold">
                                <asp:Literal ID="litCategoryName" runat="server" Mode="Encode" />
                            </span>
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger" role="alert">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlRateForm" runat="server" Visible="false"
                    CssClass="registration-form row g-3" DefaultButton="btnRate">
                    <div class="col-12">
                        <asp:Label ID="lclScore" runat="server" CssClass="form-label fw-semibold"
                            AssociatedControlID="ddlScore" meta:resourcekey="lclScore" />
                        <asp:DropDownList ID="ddlScore" runat="server" CssClass="form-select" />
                        <asp:RequiredFieldValidator ID="rfvScore" runat="server"
                            ControlToValidate="ddlScore" ValidationGroup="RateSeller"
                            CssClass="text-danger small" Display="Dynamic" meta:resourcekey="rfvScore" />
                        <asp:RangeValidator ID="rvScore" runat="server"
                            ControlToValidate="ddlScore" Type="Integer" MinimumValue="1" MaximumValue="5"
                            ValidationGroup="RateSeller" CssClass="text-danger small" Display="Dynamic"
                            meta:resourcekey="rvScore" />
                    </div>

                    <div class="col-12">
                        <asp:Label ID="lclComment" runat="server" CssClass="form-label fw-semibold"
                            AssociatedControlID="txtComment" meta:resourcekey="lclComment" />
                        <asp:TextBox ID="txtComment" runat="server" CssClass="form-control"
                            TextMode="MultiLine" Rows="4" MaxLength="1000" />
                        <p class="form-text mb-0">
                            <asp:Localize ID="lclCommentHint" runat="server" meta:resourcekey="lclCommentHint" />
                        </p>
                        <asp:RegularExpressionValidator ID="revCommentLength" runat="server"
                            ControlToValidate="txtComment" ValidationExpression="[\s\S]{0,1000}"
                            ValidationGroup="RateSeller" CssClass="text-danger small" Display="Dynamic"
                            meta:resourcekey="revCommentLength" />
                    </div>

                    <div class="col-12 mt-4 d-flex flex-wrap gap-2">
                        <asp:Button ID="btnRate" runat="server" CssClass="btn btn-primary"
                            ValidationGroup="RateSeller" OnClick="BtnRateClick" meta:resourcekey="btnRate" />
                        <asp:HyperLink ID="lnkCancel" runat="server" CssClass="btn btn-outline-secondary"
                            NavigateUrl="~/Pages/Product/FindProducts.aspx" meta:resourcekey="lnkCancel" />
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>

