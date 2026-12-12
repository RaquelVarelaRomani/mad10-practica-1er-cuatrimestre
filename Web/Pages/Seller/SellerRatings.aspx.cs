using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Globalization;
using System.Web;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Seller
{
    public partial class SellerRatings : SpecificCulturePage
    {
        private const int PageSize = 10;

        private string SellerLoginName
        {
            get { return (Request.QueryString["seller"] ?? String.Empty).Trim(); }
        }

        private bool ShowRatingsList
        {
            get { return Request.QueryString["showRatings"] == "1"; }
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
            pnlNotFound.Visible = false;
            pnlSummary.Visible = false;
            pnlRatings.Visible = false;
            pnlSellers.Visible = false;

            if (!IsPostBack)
            {
                txtSellerLogin.Text = SellerLoginName;

                if (String.IsNullOrEmpty(SellerLoginName))
                {
                    LoadSellers();
                }
                else
                {
                    LoadSellerOpinion(SellerLoginName);
                }
            }
            else if (String.IsNullOrEmpty(SellerLoginName))
            {
                LoadSellers();
            }
        }

        protected void BtnSearchClick(object sender, EventArgs e)
        {
            txtSellerLogin.Text = txtSellerLogin.Text.Trim();
            Page.Validate("SellerSearch");

            if (!Page.IsValid)
            {
                return;
            }

            string url = "~/Pages/Seller/SellerRatings.aspx?seller="
                + HttpUtility.UrlEncode(txtSellerLogin.Text);

            Response.Redirect(Response.ApplyAppPathModifier(url), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected string FormatComment(object comment)
        {
            string text = Convert.ToString(comment);
            if (String.IsNullOrWhiteSpace(text))
            {
                return HttpUtility.HtmlEncode(GetLocalizedText("noComment"));
            }

            return HttpUtility.HtmlEncode(text);
        }

        private void LoadSellerOpinion(string sellerLoginName)
        {
            IIoCManager manager = (IIoCManager)Application["managerIoC"];
            ISellerService sellerService = manager.Resolve<ISellerService>();

            SellerRatingSummaryVO summary;
            try
            {
                summary = sellerService.GetSellerRatingSummary(sellerLoginName);
            }
            catch (InstanceNotFoundException)
            {
                pnlNotFound.Visible = true;
                return;
            }

            litSellerName.Text = summary.SellerLoginName;
            litTotalRatings.Text = summary.TotalRatings.ToString(CultureInfo.CurrentCulture);
            litAverageScore.Text = summary.TotalRatings > 0
                ? String.Format(CultureInfo.CurrentCulture, "{0:F2} / 5", summary.AverageScore)
                : GetLocalizedText("noRatingsAverage");

            lnkViewRatings.NavigateUrl = Response.ApplyAppPathModifier(
                BuildRatingsUrl(summary.SellerLoginName, true, 0));

            ConfigureRateSellerLink(summary.SellerLoginName);
            pnlSummary.Visible = true;

            if (ShowRatingsList)
            {
                Block<SellerRatingVO> ratings = sellerService.FindSellerRatings(
                    summary.SellerLoginName, StartIndex, PageSize);

                gvRatings.DataSource = ratings.Items;
                gvRatings.DataBind();
                pnlRatings.Visible = true;

                lnkPrevious.Visible = StartIndex > 0;
                if (lnkPrevious.Visible)
                {
                    lnkPrevious.NavigateUrl = Response.ApplyAppPathModifier(
                        BuildRatingsUrl(summary.SellerLoginName, true, Math.Max(0, StartIndex - PageSize)));
                }

                lnkNext.Visible = ratings.ExistsMoreItems;
                if (lnkNext.Visible)
                {
                    lnkNext.NavigateUrl = Response.ApplyAppPathModifier(
                        BuildRatingsUrl(summary.SellerLoginName, true, StartIndex + PageSize));
                }
            }
        }

        private void ConfigureRateSellerLink(string sellerLoginName)
        {
            long productId;
            if (!Int64.TryParse(Request.QueryString["productId"], NumberStyles.Integer,
                CultureInfo.InvariantCulture, out productId) || productId <= 0)
            {
                lnkRateSeller.Visible = false;
                return;
            }

            string url = "~/Pages/Seller/RateSeller.aspx?productId="
                + productId.ToString(CultureInfo.InvariantCulture)
                + "&sellerName=" + HttpUtility.UrlEncode(sellerLoginName);

            string productName = Request.QueryString["productName"];
            string categoryName = Request.QueryString["categoryName"];

            if (!String.IsNullOrEmpty(productName))
            {
                url += "&productName=" + HttpUtility.UrlEncode(productName);
            }
            if (!String.IsNullOrEmpty(categoryName))
            {
                url += "&categoryName=" + HttpUtility.UrlEncode(categoryName);
            }

            lnkRateSeller.NavigateUrl = Response.ApplyAppPathModifier(url);
            lnkRateSeller.Visible = true;
        }

        private string BuildRatingsUrl(string sellerLoginName, bool showRatings, int startIndex)
        {
            string url = "~/Pages/Seller/SellerRatings.aspx?seller="
                + HttpUtility.UrlEncode(sellerLoginName);

            if (showRatings)
            {
                url += "&showRatings=1&startIndex=" + startIndex.ToString(CultureInfo.InvariantCulture);
            }

            string productId = Request.QueryString["productId"];
            string productName = Request.QueryString["productName"];
            string categoryName = Request.QueryString["categoryName"];

            if (!String.IsNullOrEmpty(productId))
            {
                url += "&productId=" + HttpUtility.UrlEncode(productId);
            }
            if (!String.IsNullOrEmpty(productName))
            {
                url += "&productName=" + HttpUtility.UrlEncode(productName);
            }
            if (!String.IsNullOrEmpty(categoryName))
            {
                url += "&categoryName=" + HttpUtility.UrlEncode(categoryName);
            }

            return url;
        }

        private string GetLocalizedText(string resourceKey)
        {
            object resource = GetLocalResourceObject(resourceKey);
            return resource != null ? resource.ToString() : resourceKey;
        }

        private void LoadSellers()
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ISellerService sellerService =
                manager.Resolve<ISellerService>();

            gvSellers.DataSource = sellerService.FindAllSellers();
            gvSellers.DataBind();

            pnlSellers.Visible = true;
        }

        protected string SellerOpinionUrl(object sellerName)
        {
            string url = "~/Pages/Seller/SellerRatings.aspx?seller="
                + HttpUtility.UrlEncode(Convert.ToString(sellerName));

            return Response.ApplyAppPathModifier(url);
        }
    }
}

