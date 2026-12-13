<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ProductDetails.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Product.ProductDetails"
    Culture="es-ES" UICulture="es" UnobtrusiveValidationMode="None"
    meta:resourcekey="PageResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4 py-md-5">

        <h1 class="h3 fw-bold mb-4">
            <asp:Localize ID="lclTitle" runat="server"
                meta:resourcekey="lclTitle" />
        </h1>

        <asp:Panel ID="pnlNotFound" runat="server"
            Visible="false" CssClass="alert alert-warning" role="alert">
            <asp:Localize ID="lclNotFound" runat="server"
                meta:resourcekey="lclNotFound" />
        </asp:Panel>

        <asp:Panel ID="pnlProductDetails" runat="server"
            Visible="false" CssClass="card border-0 shadow-sm rounded-4 mb-4">

            <div class="card-body p-4">

                <h2 class="h4 fw-bold mb-4">
                    <asp:Literal ID="litProductName" runat="server" Mode="Encode" />
                </h2>

                <div class="row g-3">

                    <div class="col-12 col-md-4">
                        <span class="text-muted d-block">
                            <asp:Localize ID="lclCategory" runat="server"
                                meta:resourcekey="lclCategory" />
                        </span>
                        <span class="fw-semibold">
                            <asp:Literal ID="litCategoryName" runat="server" Mode="Encode" />
                        </span>
                    </div>

                    <div class="col-12 col-md-4">
                        <span class="text-muted d-block">
                            <asp:Localize ID="lclCreationDate" runat="server"
                                meta:resourcekey="lclCreationDate" />
                        </span>
                        <span class="fw-semibold">
                            <asp:Literal ID="litCreationDate" runat="server" Mode="Encode" />
                        </span>
                    </div>

                    <div class="col-12 col-md-4">
                        <span class="text-muted d-block">
                            <asp:Localize ID="lclSeller" runat="server"
                                meta:resourcekey="lclSeller" />
                        </span>
                        <span class="fw-semibold">
                            <asp:Literal ID="litSellerName" runat="server" Mode="Encode" />
                        </span>
                    </div>

                </div>
            </div>

        </asp:Panel>
        
        <asp:Panel ID="pnlProductTags" runat="server"
            Visible="false"
            CssClass="card border-0 shadow-sm rounded-4 mb-4">

            <div class="card-body p-4" id="tags">

                <h2 class="h5 fw-bold mb-3">
                    <asp:Localize ID="lclProductTags" runat="server"
                        meta:resourcekey="lclProductTags" />
                </h2>

                <div class="d-flex flex-wrap gap-2">

                    <asp:Repeater ID="rptProductTags" runat="server">
                        <ItemTemplate>

                            <a href='<%# TagUrl(Eval("TagId")) %>'
                                class="badge rounded-pill bg-light text-primary border text-decoration-none">
                                <%#: Eval("TagName") %>
                            </a>

                        </ItemTemplate>
                    </asp:Repeater>

                </div>

            </div>

        </asp:Panel>


        <asp:Panel ID="pnlCommentAdded" runat="server"
            Visible="false" CssClass="alert alert-success" role="status">

            <asp:Localize ID="lclCommentAdded" runat="server"
                meta:resourcekey="lclCommentAdded" />

        </asp:Panel>

        <asp:Panel ID="pnlCommentUpdated" runat="server"
            Visible="false" CssClass="alert alert-success" role="status">

            <asp:Localize ID="lclCommentUpdated" runat="server"
                meta:resourcekey="lclCommentUpdated" />

        </asp:Panel>

        <asp:Panel ID="pnlCommentDeleted" runat="server"
            Visible="false" CssClass="alert alert-success" role="status">

            <asp:Localize ID="lclCommentDeleted" runat="server"
                meta:resourcekey="lclCommentDeleted" />

        </asp:Panel>

        <asp:Panel ID="pnlCommentReported" runat="server"
            Visible="false" CssClass="alert alert-success" role="status">

            <asp:Localize ID="lclCommentReported" runat="server"
                meta:resourcekey="lclCommentReported" />

        </asp:Panel>

        <asp:Panel ID="pnlDeleteError" runat="server"
            Visible="false" CssClass="alert alert-danger" role="alert">

            <asp:Localize ID="lclDeleteError" runat="server"
                meta:resourcekey="lclDeleteError" />

        </asp:Panel>

        <asp:Panel ID="pnlComments" runat="server"
            Visible="false" CssClass="mb-4">

            <div id="comments"
                class="d-flex justify-content-between align-items-center mb-3">

                <h2 class="h5 fw-bold mb-0">
                    <asp:Localize ID="lclComments" runat="server"
                        meta:resourcekey="lclComments" />
                </h2>

                <asp:HyperLink ID="lnkAddComment" runat="server"
                    CssClass="btn btn-primary"
                    meta:resourcekey="lnkAddComment" />

            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvComments" runat="server"
                    AutoGenerateColumns="false" GridLines="None"
                    CssClass="table table-striped align-middle"
                    UseAccessibleHeader="true"
                    EnableViewState="true"
                    OnRowCommand="GvCommentsRowCommand"
                    meta:resourcekey="gvComments">

                    <Columns>
                        <asp:BoundField DataField="Date"
                            DataFormatString="{0:dd/MM/yyyy HH:mm}"
                            HtmlEncode="true"
                            meta:resourcekey="colDate" />

                        <asp:BoundField DataField="UserName"
                            HtmlEncode="true"
                            meta:resourcekey="colUser" />

                        <asp:BoundField DataField="Text"
                            HtmlEncode="true"
                            meta:resourcekey="colComment" />

                        <asp:TemplateField meta:resourcekey="colTags">
                            <ItemTemplate>

                                <div class="d-flex flex-wrap gap-1">

                                    <asp:Repeater ID="rptCommentTags" runat="server"
                                        DataSource='<%# Eval("Tags") %>'>

                                        <ItemTemplate>
                                            <a href='<%# TagUrl(Eval("TagId")) %>'
                                                class="badge rounded-pill bg-light text-primary border text-decoration-none">
                                                <%#: Eval("TagName") %>
                                            </a>
                                        </ItemTemplate>

                                    </asp:Repeater>

                                </div>

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField meta:resourcekey="colStatus">
                            <ItemTemplate>

                                <asp:Label ID="lblInReview" runat="server"
                                    CssClass="badge bg-warning text-dark"
                                    Visible='<%# Convert.ToBoolean(Eval("IsInReview")) %>'
                                    meta:resourcekey="lblInReview" />

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField meta:resourcekey="colActions">
                            <ItemTemplate>

                                <div class="d-flex flex-wrap gap-3">

                                    <asp:HyperLink ID="lnkEditComment" runat="server"
                                        NavigateUrl='<%# EditCommentUrl(Eval("CommentId")) %>'
                                        Visible='<%# CanEditComment(Eval("UserId"), Eval("IsInReview")) %>'
                                        meta:resourcekey="lnkEditComment" />

                                    <asp:LinkButton ID="lnkDeleteComment" runat="server"
                                        CssClass="text-danger"
                                        CommandName="DeleteComment"
                                        CommandArgument='<%# Eval("CommentId") %>'
                                        Visible='<%# CanDeleteComment(Eval("UserId")) %>'
                                        CausesValidation="false"
                                        OnClientClick="<%$ Resources: confirmDeleteComment %>"
                                        meta:resourcekey="lnkDeleteComment" />
                                   <asp:HyperLink ID="lnkReportComment" runat="server"
                                        NavigateUrl='<%# ReportCommentUrl(Eval("CommentId")) %>'
                                        Visible='<%# !CanDeleteComment(Eval("UserId")) %>'
                                        meta:resourcekey="lnkReportComment" />

                                </div>

                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>
            </div>

            <div class="d-flex justify-content-between gap-3 mt-3">
                <asp:HyperLink ID="lnkPrevious" runat="server"
                    CssClass="btn btn-outline-primary"
                    Visible="false"
                    meta:resourcekey="lnkPrevious" />

                <asp:HyperLink ID="lnkNext" runat="server"
                    CssClass="btn btn-outline-primary ms-auto"
                    Visible="false"
                    meta:resourcekey="lnkNext" />
            </div>

        </asp:Panel>

        <asp:HyperLink ID="lnkBack" runat="server"
            NavigateUrl="~/Pages/Product/FindProducts.aspx"
            CssClass="btn btn-outline-secondary"
            meta:resourcekey="lnkBack" />

    </div>
</asp:Content>
