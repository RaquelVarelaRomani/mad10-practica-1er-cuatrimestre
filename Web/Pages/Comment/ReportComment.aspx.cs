using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Globalization;
using System.Web.Security;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment
{
    public partial class ReportComment : SpecificCulturePage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session != null && SessionManager.IsUserAuthenticated(Context))
            {
                ViewStateUserKey = Session.SessionID;
            }
        }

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

                    litProductName.Text = product.Name;
                    litAuthor.Text = comment.UserName;
                    litComment.Text = comment.Text;

                    lnkCancel.NavigateUrl = Response.ApplyAppPathModifier(
                        BuildProductDetailsUrl(comment.ProductId)
                        + "#comments");

                    pnlCommentSummary.Visible = true;
                    lnkCancel.Visible = true;

                    UserSession userSession =
                        SessionManager.GetUserSession(Context);

                    if (comment.UserId == userSession.UserProfileId)
                    {
                        ShowError("errOwnComment");
                        return;
                    }

                    pnlReportForm.Visible = true;
                }
                catch (InstanceNotFoundException)
                {
                    ShowNotFound();
                }
            }
        }

        protected void BtnReportCommentClick(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            Page.Validate("ReportComment");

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

                commentService.ReportComment(
                    commentId,
                    userSession.UserProfileId,
                    txtReason.Text);

                string url = BuildProductDetailsUrl(comment.ProductId)
                    + "&commentReported=1#comments";

                Response.Redirect(
                    Response.ApplyAppPathModifier(url), false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (CommentAlreadyReportedException)
            {
                pnlReportForm.Visible = false;
                ShowError("errAlreadyReported");
            }
            catch (ArgumentException)
            {
                ShowError("errInvalidReason");
            }
            catch (InvalidOperationException)
            {
                pnlReportForm.Visible = false;
                ShowError("errOwnComment");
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
            pnlCommentSummary.Visible = false;
            pnlReportForm.Visible = false;
            pnlError.Visible = false;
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
    }
}
