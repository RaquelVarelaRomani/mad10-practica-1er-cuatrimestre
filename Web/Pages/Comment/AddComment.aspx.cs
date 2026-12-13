using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Security;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment
{
    public partial class AddComment : SpecificCulturePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            pnlError.Visible = false;

            long productId;
            if (!TryGetProductId(out productId))
            {
                ShowNotFound();
                return;
            }

            if (!IsPostBack)
            {
                try
                {
                    IIoCManager manager =
                        (IIoCManager)Application["managerIoC"];

                    IProductService productService =
                        manager.Resolve<IProductService>();

                    ProductVO product =
                        productService.FindProductById(productId);

                    litProductName.Text = product.Name;
                    LoadTags();

                    lnkCancel.NavigateUrl = Response.ApplyAppPathModifier(
                        BuildProductDetailsUrl(productId));

                    pnlProductSummary.Visible = true;
                    pnlCommentForm.Visible = true;
                }
                catch (InstanceNotFoundException)
                {
                    ShowNotFound();
                }
            }
        }

        protected void BtnAddCommentClick(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            Page.Validate("AddComment");

            if (!Page.IsValid)
            {
                return;
            }

            long productId;
            if (!TryGetProductId(out productId))
            {
                ShowNotFound();
                return;
            }

            UserSession userSession =
                SessionManager.GetUserSession(Context);

            try
            {
                IIoCManager manager =
                    (IIoCManager)Application["managerIoC"];

                ICommentService commentService =
                    manager.Resolve<ICommentService>();

                commentService.AddComment(
                    userSession.UserProfileId,
                    productId,
                    txtComment.Text,
                    GetSelectedTagNames());

                string url = BuildProductDetailsUrl(productId)
                    + "&commentAdded=1#comments";

                Response.Redirect(
                    Response.ApplyAppPathModifier(url), false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.ParamName == "tagNames"
                    ? "errInvalidTag"
                    : "errInvalidComment");
            }
            catch (InstanceNotFoundException)
            {
                ShowError("errSaveComment");
            }
        }

        private bool TryGetProductId(out long productId)
        {
            return Int64.TryParse(Request.QueryString["productId"],
                NumberStyles.Integer, CultureInfo.InvariantCulture,
                out productId) && productId > 0;
        }

        private string BuildProductDetailsUrl(long productId)
        {
            return "~/Pages/Product/ProductDetails.aspx?productId="
                + productId.ToString(CultureInfo.InvariantCulture);
        }

        private void ShowNotFound()
        {
            pnlNotFound.Visible = true;
            pnlProductSummary.Visible = false;
            pnlCommentForm.Visible = false;
        }

        private void ShowError(string resourceKey)
        {
            lblError.Text = GetLocalizedText(resourceKey);
            pnlError.Visible = true;
        }

        private string GetLocalizedText(string resourceKey)
        {
            object resource = GetLocalResourceObject(resourceKey);
            return resource != null ? resource.ToString() : resourceKey;
        }

        private bool EnsureAuthenticated()
        {
            if (SessionManager.IsUserAuthenticated(Context))
            {
                return true;
            }

            FormsAuthentication.SignOut();
            FormsAuthentication.RedirectToLoginPage();
            Context.ApplicationInstance.CompleteRequest();

            return false;
        }
        private void LoadTags()
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ITagService tagService =
                manager.Resolve<ITagService>();

            cblTags.Items.Clear();

            foreach (TagVO tag in tagService.GetAllTags()
                .OrderBy(t => t.TagName))
            {
                cblTags.Items.Add(new ListItem(
                    HttpUtility.HtmlEncode(tag.TagName),
                    tag.TagName));
            }
        }
        private List<string> GetSelectedTagNames()
        {
            List<string> tagNames = cblTags.Items
                .Cast<ListItem>()
                .Where(item => item.Selected)
                .Select(item => item.Value)
                .ToList();

            tagNames.AddRange(txtNewTags.Text.Split(
                new[] { ',', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries));

            return tagNames;
        }
    }
}
