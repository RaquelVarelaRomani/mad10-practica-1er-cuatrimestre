<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="InternalError.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Errors.InternalError"
    Culture="es-ES" UICulture="es"
    meta:resourcekey="PageResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container registration-shell py-4 py-md-5">
        <div class="card border-0 shadow-sm rounded-4">
            <div class="card-body p-4 p-md-5 text-center">
                <h1 class="h3 fw-bold mb-3">
                    <asp:Localize ID="lclTitle" runat="server" meta:resourcekey="lclTitle" />
                </h1>
                <p class="text-muted mb-4">
                    <asp:Localize ID="lclMessage" runat="server" meta:resourcekey="lclMessage" />
                </p>
                <asp:HyperLink ID="lnkHome" runat="server"
                    NavigateUrl="~/Pages/MainPage.aspx"
                    CssClass="btn btn-primary"
                    meta:resourcekey="lnkHome" />
            </div>
        </div>
    </div>
</asp:Content>

