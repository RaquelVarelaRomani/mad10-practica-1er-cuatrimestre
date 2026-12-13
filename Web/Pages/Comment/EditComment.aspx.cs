using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Security;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment
{
    public partial class EditComment : SpecificCulturePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            pnlError.Visible = false;

            long commentId;
            if (!TryGetCommentId(out commentId))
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

                    ICommentService commentService =
                        manager.Resolve<ICommentService>();

                    IProductService productService =
                        manager.Resolve<IProductService>();

                    CommentVO comment =
                        commentService.FindCommentById(commentId);

                    ProductVO product =
                        productService.FindProductById(comment.ProductId);

                    UserSession userSession =
                        SessionManager.GetUserSession(Context);

                    litProductName.Text = product.Name;
                    pnlProductSummary.Visible = true;

                    lnkCancel.NavigateUrl = Response.ApplyAppPathModifier(
                        BuildProductDetailsUrl(comment.ProductId) + "#comments");

                    lnkCancel.Visible = true;

                    if (comment.UserId != userSession.UserProfileId)
                    {
                        ShowError("errNotAuthor");
                        return;
                    }

                    if (comment.IsInReview)
                    {
                        ShowError("errInReview");
                        return;
                    }

                    txtComment.Text = comment.Text;
                    LoadTags(comment);
                    pnlCommentForm.Visible = true;
                }
                catch (InstanceNotFoundException)
                {
                    ShowNotFound();
                }
            }
        }

        protected void BtnSaveCommentClick(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            Page.Validate("EditComment");

            if (!Page.IsValid)
            {
                return;
            }

            long commentId;
            if (!TryGetCommentId(out commentId))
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

                CommentVO comment =
                    commentService.FindCommentById(commentId);

                commentService.UpdateComment(
                    commentId,
                    userSession.UserProfileId,
                    txtComment.Text,
                    GetSelectedTagNames());

                string url = BuildProductDetailsUrl(comment.ProductId)
                    + "&commentUpdated=1#comments";

                Response.Redirect(
                    Response.ApplyAppPathModifier(url), false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (NotCommentAuthorException)
            {
                pnlCommentForm.Visible = false;
                ShowError("errNotAuthor");
            }
            catch (CommentInReviewException)
            {
                pnlCommentForm.Visible = false;
                ShowError("errInReview");
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.ParamName == "tagNames"
                    ? "errInvalidTag"
                    : "errInvalidComment");
            }
            catch (InstanceNotFoundException)
            {
                ShowNotFound();
            }
        }

        private bool TryGetCommentId(out long commentId)
        {
            return Int64.TryParse(Request.QueryString["commentId"],
                NumberStyles.Integer, CultureInfo.InvariantCulture,
                out commentId) && commentId > 0;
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
            lnkCancel.Visible = false;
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

        private void LoadTags(CommentVO comment)
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ITagService tagService =
                manager.Resolve<ITagService>();

            cblTags.Items.Clear();

            foreach (TagVO tag in tagService.GetAllTags()
                .OrderBy(t => t.TagName))
            {
                ListItem item = new ListItem(
                    HttpUtility.HtmlEncode(tag.TagName),
                    tag.TagName);

                item.Selected = comment.Tags.Any(
                    t => t.TagId == tag.TagId);

                cblTags.Items.Add(item);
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
