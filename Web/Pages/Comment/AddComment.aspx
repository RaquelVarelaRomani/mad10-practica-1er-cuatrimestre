<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="AddComment.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment.AddComment"
    Culture="es-ES" UICulture="es" UnobtrusiveValidationMode="None"
    meta:resourcekey="PageResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container registration-shell py-4 py-md-5">
        <div class="card border-0 shadow-sm rounded-4">
            <div class="card-body p-4 p-md-5">

                <h1 class="h3 fw-bold text-center mb-4">
                    <asp:Localize ID="lclTitle" runat="server"
                        meta:resourcekey="lclTitle" />
                </h1>

                <asp:Panel ID="pnlNotFound" runat="server"
                    Visible="false" CssClass="alert alert-warning" role="alert">

                    <p class="mb-3">
                        <asp:Localize ID="lclNotFound" runat="server"
                            meta:resourcekey="lclNotFound" />
                    </p>

                    <asp:HyperLink ID="lnkBack" runat="server"
                        NavigateUrl="~/Pages/Product/FindProducts.aspx"
                        CssClass="btn btn-outline-secondary"
                        meta:resourcekey="lnkBack" />

                </asp:Panel>

                <asp:Panel ID="pnlProductSummary" runat="server"
                    Visible="false" CssClass="bg-light border rounded-3 p-3 mb-4">

                    <span class="text-muted d-block">
                        <asp:Localize ID="lclProduct" runat="server"
                            meta:resourcekey="lclProduct" />
                    </span>

                    <span class="fw-semibold">
                        <asp:Literal ID="litProductName" runat="server" Mode="Encode" />
                    </span>

                </asp:Panel>

                <asp:Panel ID="pnlError" runat="server"
                    Visible="false" CssClass="alert alert-danger" role="alert">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlCommentForm" runat="server"
                    Visible="false" CssClass="registration-form row g-3"
                    DefaultButton="btnAddComment">

                    <div class="col-12">
                        <asp:Label ID="lclComment" runat="server"
                            CssClass="form-label fw-semibold"
                            AssociatedControlID="txtComment"
                            meta:resourcekey="lclComment" />

                        <asp:TextBox ID="txtComment" runat="server"
                            CssClass="form-control" TextMode="MultiLine"
                            Rows="5" MaxLength="1000" />

                        <p class="form-text mb-0">
                            <asp:Localize ID="lclCommentHint" runat="server"
                                meta:resourcekey="lclCommentHint" />
                        </p>

                        <asp:RequiredFieldValidator ID="rfvComment" runat="server"
                            ControlToValidate="txtComment"
                            ValidationGroup="AddComment"
                            CssClass="text-danger small" Display="Dynamic"
                            meta:resourcekey="rfvComment" />

                        <asp:RegularExpressionValidator ID="revCommentLength" runat="server"
                            ControlToValidate="txtComment"
                            ValidationExpression="[\s\S]{1,1000}"
                            ValidationGroup="AddComment"
                            CssClass="text-danger small" Display="Dynamic"
                            meta:resourcekey="revCommentLength" />
                    </div>
                    
                    <div class="col-12">
                        <h2 class="h5 fw-bold mt-3">
                            <asp:Localize ID="lclTags" runat="server"
                                meta:resourcekey="lclTags" />
                        </h2>

                        <p class="form-text">
                            <asp:Localize ID="lclExistingTags" runat="server"
                                meta:resourcekey="lclExistingTags" />
                        </p>

                        <div class="border rounded-3 p-3"
                            style="max-height: 200px; overflow-y: auto;">

                            <asp:CheckBoxList ID="cblTags" runat="server"
                                RepeatColumns="3"
                                RepeatDirection="Horizontal"
                                CssClass="w-100" />

                        </div>
                    </div>

                    <div class="col-12">

                        <asp:Label ID="lclNewTags" runat="server"
                            AssociatedControlID="txtNewTags"
                            CssClass="form-label fw-semibold"
                            meta:resourcekey="lclNewTags" />

                        <asp:TextBox ID="txtNewTags" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3" />

                        <p class="form-text mb-0">
                            <asp:Localize ID="lclNewTagsHint" runat="server"
                                meta:resourcekey="lclNewTagsHint" />
                        </p>

                    </div>

                    <div class="col-12 mt-4 d-flex flex-wrap gap-2">
                        <asp:Button ID="btnAddComment" runat="server"
                            CssClass="btn btn-primary"
                            ValidationGroup="AddComment"
                            OnClick="BtnAddCommentClick"
                            meta:resourcekey="btnAddComment" />

                        <asp:HyperLink ID="lnkCancel" runat="server"
                            CssClass="btn btn-outline-secondary"
                            meta:resourcekey="lnkCancel" />
                    </div>

                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
