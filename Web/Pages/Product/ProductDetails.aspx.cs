using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Util;
using Es.Udc.DotNet.PracticaMAD.Model.Exceptions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.Security;
using System;
using System.Globalization;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Product
{
    public partial class ProductDetails : SpecificCulturePage
    {
        private const int PageSize = WebConstants.DefaultPageSize;

        private int StartIndex
        {
            get
            {
                int value;
                return Int32.TryParse(Request.QueryString["startIndex"], NumberStyles.None,
                    CultureInfo.InvariantCulture, out value) && value <= Int32.MaxValue - PageSize
                    ? value - value % PageSize : 0;
            }
        }
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session != null && SessionManager.IsUserAuthenticated(Context))
            {
                ViewStateUserKey = Session.SessionID;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlDeleteError.Visible = false;

            if (!IsPostBack)
            {
                long productId;

                if (!TryGetProductId(out productId))
                {
                    pnlNotFound.Visible = true;
                    return;
                }

                try
                {
                    IIoCManager manager =
                        (IIoCManager)Application["managerIoC"];

                    IProductService productService =
                        manager.Resolve<IProductService>();

                    ProductVO product =
                        productService.FindProductById(productId);

                    litProductName.Text = product.Name;
                    litCategoryName.Text = product.CategoryName;
                    litCreationDate.Text =
                        product.CreationDate.ToString("dd/MM/yyyy");
                    lnkSellerName.Text = HttpUtility.HtmlEncode(product.SellerName);
                    lnkSellerName.NavigateUrl = Response.ApplyAppPathModifier(
                        "~/Pages/Seller/SellerRatings.aspx?seller="
                        + HttpUtility.UrlEncode(product.SellerName)
                        + "&productId="
                        + productId.ToString(CultureInfo.InvariantCulture));

                    pnlProductDetails.Visible = true;
                    lnkAddComment.NavigateUrl = Response.ApplyAppPathModifier("~/Pages/Comment/AddComment.aspx?productId=" + productId.ToString(CultureInfo.InvariantCulture));
                    LoadComments(productId);
                    LoadProductTags(productId);
                    pnlCommentAdded.Visible = Request.QueryString["commentAdded"] == "1";
                    pnlCommentUpdated.Visible = Request.QueryString["commentUpdated"] == "1";
                    pnlCommentDeleted.Visible = Request.QueryString["commentDeleted"] == "1";
                    pnlCommentReported.Visible = Request.QueryString["commentReported"] == "1";
                }
                catch (InstanceNotFoundException)
                {
                    pnlNotFound.Visible = true;
                }
            }
        }

        private bool TryGetProductId(out long productId)
        {
            return Int64.TryParse(Request.QueryString["productId"],
                NumberStyles.Integer, CultureInfo.InvariantCulture,
                out productId) && productId > 0;
        }

        private void LoadComments(long productId)
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ICommentService commentService =
                manager.Resolve<ICommentService>();

            Block<CommentVO> comments =
                commentService.FindCommentsByProduct(
                    productId, StartIndex, PageSize);

            gvComments.DataSource = comments.Items;
            gvComments.DataBind();

            pnlComments.Visible = true;

            lnkPrevious.Visible = StartIndex > 0;
            if (lnkPrevious.Visible)
            {
                lnkPrevious.NavigateUrl = Response.ApplyAppPathModifier(
                    BuildCommentsUrl(productId, Math.Max(0, StartIndex - PageSize)));
            }

            lnkNext.Visible = comments.ExistsMoreItems;
            if (lnkNext.Visible)
            {
                lnkNext.NavigateUrl = Response.ApplyAppPathModifier(
                    BuildCommentsUrl(productId, StartIndex + PageSize));
            }
        }

        private string BuildCommentsUrl(long productId, int startIndex)
        {
            string url = "~/Pages/Product/ProductDetails.aspx?productId="
                + productId.ToString(CultureInfo.InvariantCulture)
                + "&startIndex="
                + startIndex.ToString(CultureInfo.InvariantCulture);

            return url;
        }
        protected string EditCommentUrl(object commentId)
        {
            string url = "~/Pages/Comment/EditComment.aspx?commentId="
                + Convert.ToString(commentId, CultureInfo.InvariantCulture);

            return Response.ApplyAppPathModifier(url);
        }

        protected bool CanEditComment(object userId, object isInReview)
        {
            return CanDeleteComment(userId)
                && !Convert.ToBoolean(isInReview);
        }

        protected bool CanDeleteComment(object userId)
        {
            if (!SessionManager.IsUserAuthenticated(Context))
            {
                return false;
            }

            UserSession userSession =
                SessionManager.GetUserSession(Context);

            return userSession.UserProfileId == Convert.ToInt64(userId);
        }
        protected void GvCommentsRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteComment")
            {
                return;
            }

            if (!SessionManager.IsUserAuthenticated(Context))
            {
                FormsAuthentication.RedirectToLoginPage();
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            long commentId;
            long productId;

            if (!Int64.TryParse(Convert.ToString(e.CommandArgument),
                NumberStyles.Integer, CultureInfo.InvariantCulture,
                out commentId) || commentId <= 0 ||
                !TryGetProductId(out productId))
            {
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

                if (comment.ProductId != productId)
                {
                    pnlDeleteError.Visible = true;
                    return;
                }

                commentService.DeleteComment(
                    commentId, userSession.UserProfileId);

                string url = BuildCommentsUrl(productId, 0)
                    + "&commentDeleted=1#comments";

                Response.Redirect(
                    Response.ApplyAppPathModifier(url), false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (NotCommentAuthorException)
            {
                pnlDeleteError.Visible = true;
            }
            catch (InstanceNotFoundException)
            {
                pnlDeleteError.Visible = true;
                LoadComments(productId);
            }
        }

        protected string ReportCommentUrl(object commentId)
        {
            string url = "~/Pages/Comment/ReportComment.aspx?commentId="
                + Convert.ToString(commentId, CultureInfo.InvariantCulture);

            return Response.ApplyAppPathModifier(url);
        }
        private void LoadProductTags(long productId)
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ITagService tagService =
                manager.Resolve<ITagService>();

            var tags = tagService.FindTagsByProductId(productId);

            rptProductTags.DataSource = tags;
            rptProductTags.DataBind();

            pnlProductTags.Visible = tags.Count > 0;
        }
        protected string TagUrl(object tagId)
        {
            string url = "~/Pages/Comment/CommentsByTag.aspx?tagId="
                + Convert.ToString(tagId, CultureInfo.InvariantCulture);

            return Response.ApplyAppPathModifier(ResolveUrl(url));
        }
    }
}
