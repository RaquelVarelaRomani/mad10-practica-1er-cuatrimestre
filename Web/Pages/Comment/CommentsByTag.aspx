
<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CommentsByTag.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment.CommentsByTag"
    Culture="es-ES" UICulture="es" UnobtrusiveValidationMode="None"
    meta:resourcekey="PageResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4 py-md-5">

        <h1 class="h3 fw-bold mb-4">
            <asp:Localize ID="lclTitle" runat="server"
                meta:resourcekey="lclTitle" />
        </h1>

        <asp:Panel ID="pnlNotFound" runat="server"
            Visible="false" CssClass="alert alert-warning">

            <asp:Localize ID="lclNotFound" runat="server"
                meta:resourcekey="lclNotFound" />

        </asp:Panel>

        <asp:Panel ID="pnlResults" runat="server" Visible="false">

            <div class="card border-0 shadow-sm rounded-4 mb-4">
                <div class="card-body p-4">

                    <span class="text-muted d-block">
                        <asp:Localize ID="lclTag" runat="server"
                            meta:resourcekey="lclTag" />
                    </span>

                    <h2 class="h4 fw-bold text-primary mb-0">
                        <asp:Literal ID="litTagName" runat="server"
                            Mode="Encode" />
                    </h2>

                </div>
            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvComments" runat="server"
                    AutoGenerateColumns="false" GridLines="None"
                    CssClass="table table-striped align-middle"
                    UseAccessibleHeader="true" EnableViewState="false"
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

                        <asp:TemplateField meta:resourcekey="colStatus">
                            <ItemTemplate>

                                <asp:Label ID="lblInReview" runat="server"
                                    CssClass="badge bg-warning text-dark"
                                    Visible='<%# Convert.ToBoolean(Eval("IsInReview")) %>'
                                    meta:resourcekey="lblInReview" />

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField meta:resourcekey="colProduct">
                            <ItemTemplate>

                                <asp:HyperLink ID="lnkProduct" runat="server"
                                    NavigateUrl='<%# ProductDetailsUrl(Eval("ProductId")) %>'
                                    meta:resourcekey="lnkProduct" />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

            <div class="d-flex justify-content-between gap-3 mt-3">

                <asp:HyperLink ID="lnkPrevious" runat="server"
                    CssClass="btn btn-outline-primary"
                    Visible="false" meta:resourcekey="lnkPrevious" />

                <asp:HyperLink ID="lnkNext" runat="server"
                    CssClass="btn btn-outline-primary ms-auto"
                    Visible="false" meta:resourcekey="lnkNext" />

            </div>

        </asp:Panel>

        <asp:HyperLink ID="lnkBack" runat="server"
            NavigateUrl="~/Pages/Product/FindProducts.aspx"
            CssClass="btn btn-outline-secondary mt-4"
            meta:resourcekey="lnkBack" />

    </div>
</asp:Content>
