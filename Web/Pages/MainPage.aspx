<%@ Page Language="C#"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session.SpecificCulturePage"
    Culture="es-ES" UICulture="es" AutoEventWireup="true" %>

<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Redirect(Response.ApplyAppPathModifier(
            "~/Pages/Product/FindProducts.aspx"), false);

        Context.ApplicationInstance.CompleteRequest();
    }
</script>