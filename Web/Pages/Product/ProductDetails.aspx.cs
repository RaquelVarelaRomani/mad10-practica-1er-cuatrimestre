using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Globalization;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Product
{
    public partial class ProductDetails : SpecificCulturePage
    {
        private const int PageSize = 10;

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

        protected void Page_Load(object sender, EventArgs e)
        {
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
                    litSellerName.Text = product.SellerName;

                    pnlProductDetails.Visible = true;
                    lnkAddComment.NavigateUrl = Response.ApplyAppPathModifier("~/Pages/Comment/AddComment.aspx?productId=" + productId.ToString(CultureInfo.InvariantCulture));
                    LoadComments(productId);
                    pnlCommentAdded.Visible = Request.QueryString["commentAdded"] == "1";
                    pnlCommentUpdated.Visible = Request.QueryString["commentUpdated"] == "1";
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
            if (!SessionManager.IsUserAuthenticated(Context))
            {
                return false;
            }

            UserSession userSession =
                SessionManager.GetUserSession(Context);

            return userSession.UserProfileId == Convert.ToInt64(userId)
                && !Convert.ToBoolean(isInReview);
        }
    }
}
