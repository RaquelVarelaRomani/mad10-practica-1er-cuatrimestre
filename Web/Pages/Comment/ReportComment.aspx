<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ReportComment.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment.ReportComment"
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

                <asp:Panel ID="pnlCommentSummary" runat="server"
                    Visible="false" CssClass="bg-light border rounded-3 p-3 mb-4">

                    <div class="mb-2">
                        <asp:Localize ID="lclProduct" runat="server"
                            meta:resourcekey="lclProduct" />

                        <strong>
                            <asp:Literal ID="litProductName" runat="server"
                                Mode="Encode" />
                        </strong>
                    </div>

                    <div class="mb-2">
                        <asp:Localize ID="lclAuthor" runat="server"
                            meta:resourcekey="lclAuthor" />

                        <strong>
                            <asp:Literal ID="litAuthor" runat="server"
                                Mode="Encode" />
                        </strong>
                    </div>

                    <div class="text-break" style="white-space: pre-wrap;"><asp:Literal
                        ID="litComment" runat="server" Mode="Encode" /></div>

                </asp:Panel>

                <asp:Panel ID="pnlError" runat="server"
                    Visible="false" CssClass="alert alert-danger" role="alert">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlReportForm" runat="server"
                    Visible="false" CssClass="registration-form row g-3"
                    DefaultButton="btnReportComment">

                    <div class="col-12">

                        <asp:Label ID="lclReason" runat="server"
                            CssClass="form-label fw-semibold"
                            AssociatedControlID="txtReason"
                            meta:resourcekey="lclReason" />

                        <asp:TextBox ID="txtReason" runat="server"
                            CssClass="form-control" TextMode="MultiLine"
                            Rows="4" MaxLength="255" />

                        <p class="form-text mb-0">
                            <asp:Localize ID="lclReasonHint" runat="server"
                                meta:resourcekey="lclReasonHint" />
                        </p>

                        <asp:RequiredFieldValidator ID="rfvReason" runat="server"
                            ControlToValidate="txtReason"
                            ValidationGroup="ReportComment"
                            CssClass="text-danger small" Display="Dynamic"
                            meta:resourcekey="rfvReason" />

                        <asp:RegularExpressionValidator ID="revReasonLength"
                            runat="server" ControlToValidate="txtReason"
                            ValidationExpression="[\s\S]{1,255}"
                            ValidationGroup="ReportComment"
                            CssClass="text-danger small" Display="Dynamic"
                            meta:resourcekey="revReasonLength" />

                    </div>

                    <div class="col-12 mt-4">
                        <asp:Button ID="btnReportComment" runat="server"
                            CssClass="btn btn-danger"
                            ValidationGroup="ReportComment"
                            OnClick="BtnReportCommentClick"
                            meta:resourcekey="btnReportComment" />
                    </div>

                </asp:Panel>

                <asp:HyperLink ID="lnkCancel" runat="server"
                    Visible="false"
                    CssClass="btn btn-outline-secondary mt-3"
                    meta:resourcekey="lnkCancel" />

            </div>
        </div>
    </div>
</asp:Content>
