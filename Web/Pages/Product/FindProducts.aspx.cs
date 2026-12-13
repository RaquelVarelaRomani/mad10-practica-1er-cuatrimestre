using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Globalization;
using System.Web;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Product
{
    public partial class FindProducts : SpecificCulturePage
    {
        private const int PageSize = 10;

        private string Keyword
        {
            get { return (Request.QueryString["keywords"] ?? String.Empty).Trim(); }
        }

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
                txtKeyword.Text = Keyword;

                if (!String.IsNullOrEmpty(Keyword))
                {
                    Page.Validate("Search");
                    if (!Page.IsValid)
                        return;
                }

                IIoCManager manager = (IIoCManager)Application["managerIoC"];

                Block<ProductVO> products = manager.Resolve<IProductService>()
                    .FindProductByName(Keyword, StartIndex, PageSize);

                productList.DataSource = products.Items;
                productList.DataBind();
                pnlResults.Visible = true;

                lnkPrevious.Visible = StartIndex > 0;
                lnkPrevious.NavigateUrl = SearchUrl(Math.Max(0, StartIndex - PageSize));

                lnkNext.Visible = products.ExistsMoreItems;
                lnkNext.NavigateUrl = SearchUrl(StartIndex + PageSize);
            }
        }

        protected void BtnSearchClick(object sender, EventArgs e)
        {
            txtKeyword.Text = txtKeyword.Text.Trim();
            Page.Validate("Search");
            pnlResults.Visible = false;
            if (Page.IsValid)
            {
                Response.Redirect(Response.ApplyAppPathModifier(
                    "~/Pages/Product/FindProducts.aspx?keywords="
                    + HttpUtility.UrlEncode(txtKeyword.Text) + "&startIndex=0"), false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private string SearchUrl(int startIndex)
        {
            return "~/Pages/Product/FindProducts.aspx?keywords=" + HttpUtility.UrlEncode(Keyword)
                + "&startIndex=" + startIndex.ToString(CultureInfo.InvariantCulture);
        }

        protected string RateSellerUrl(object productId, object productName, object sellerName, object categoryName)
        {
            string url = "~/Pages/Seller/SellerRatings.aspx?seller="
                + HttpUtility.UrlEncode(Convert.ToString(sellerName))
                + "&productId=" + HttpUtility.UrlEncode(Convert.ToString(productId, CultureInfo.InvariantCulture))
                + "&productName=" + HttpUtility.UrlEncode(Convert.ToString(productName))
                + "&categoryName=" + HttpUtility.UrlEncode(Convert.ToString(categoryName));

            return Response.ApplyAppPathModifier(url);
        }
        protected string ProductDetailsUrl(object productId)
        {
            string url = "~/Pages/Product/ProductDetails.aspx?productId="
                + HttpUtility.UrlEncode(
                    Convert.ToString(productId, CultureInfo.InvariantCulture));

            return Response.ApplyAppPathModifier(url);
        }

        protected bool HasComments(object productId)
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ICommentService commentService =
                manager.Resolve<ICommentService>();

            return commentService.GetNumberOfCommentsByProduct(
                Convert.ToInt64(productId)) > 0;
        }
        protected string AddCommentUrl(object productId)
        {
            string url = "~/Pages/Comment/AddComment.aspx?productId="
                + HttpUtility.UrlEncode(
                    Convert.ToString(productId, CultureInfo.InvariantCulture));

            return Response.ApplyAppPathModifier(url);
        }

        protected bool HasTags(object productId)
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ITagService tagService =
                manager.Resolve<ITagService>();

            return tagService.FindTagsByProductId(
                Convert.ToInt64(productId)).Count > 0;
        }
    }
}
