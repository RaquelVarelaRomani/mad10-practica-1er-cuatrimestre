using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using System;
using System.Globalization;
using System.Web;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Seller
{
    public partial class RateSeller : SpecificCulturePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            pnlError.Visible = false;
            pnlNotFound.Visible = false;
            pnlSuccess.Visible = false;

            long productId;
            if (!TryGetProductId(out productId))
            {
                pnlNotFound.Visible = true;
                pnlProductSummary.Visible = false;
                pnlRateForm.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                PopulateScoreDropDown();
                BindProductSummaryFromQueryString();

                bool rated = Request.QueryString["rated"] == "1";
                pnlSuccess.Visible = rated;
                pnlRateForm.Visible = !rated;

                if (rated)
                {
                    string sellerName = (Request.QueryString["sellerName"] ?? String.Empty).Trim();
                    if (!String.IsNullOrEmpty(sellerName))
                    {
                        lnkViewSellerRatings.NavigateUrl = Response.ApplyAppPathModifier(
                            "~/Pages/Seller/SellerRatings.aspx?seller="
                            + HttpUtility.UrlEncode(sellerName)
                            + "&showRatings=1&startIndex=0");
                        lnkViewSellerRatings.Visible = true;
                    }
                }
            }
        }

        protected void BtnRateClick(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated())
            {
                return;
            }

            Page.Validate("RateSeller");
            if (!Page.IsValid)
            {
                return;
            }

            long productId;
            if (!TryGetProductId(out productId))
            {
                pnlNotFound.Visible = true;
                pnlProductSummary.Visible = false;
                pnlRateForm.Visible = false;
                return;
            }

            int score;
            if (!Int32.TryParse(ddlScore.SelectedValue, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out score))
            {
                ShowError("errInvalidScore");
                return;
            }

            string comment = txtComment.Text;
            UserSession userSession = SessionManager.GetUserSession(Context);

            try
            {
                IIoCManager manager = (IIoCManager)Application["managerIoC"];
                ISellerService sellerService = manager.Resolve<ISellerService>();

                sellerService.RateSeller(userSession.UserProfileId, productId, score, comment);

                string redirectUrl = BuildRatedRedirectUrl(productId);
                Response.Redirect(Response.ApplyAppPathModifier(redirectUrl), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SelfRatingException)
            {
                ShowError("errSelfRating");
            }
            catch (DuplicateInstanceException)
            {
                ShowError("errDuplicateRating");
            }
            catch (InvalidRatingScoreException)
            {
                ShowError("errInvalidScore");
            }
            catch (ArgumentException)
            {
                ShowError("errCommentLength");
            }
            catch (InstanceNotFoundException)
            {
                pnlNotFound.Visible = true;
                pnlProductSummary.Visible = false;
                pnlRateForm.Visible = false;
            }
        }

        private bool TryGetProductId(out long productId)
        {
            return Int64.TryParse(Request.QueryString["productId"], NumberStyles.Integer,
                CultureInfo.InvariantCulture, out productId) && productId > 0;
        }

        private void BindProductSummaryFromQueryString()
        {
            string sellerName = (Request.QueryString["sellerName"] ?? String.Empty).Trim();
            string productName = (Request.QueryString["productName"] ?? String.Empty).Trim();
            string categoryName = (Request.QueryString["categoryName"] ?? String.Empty).Trim();

            if (String.IsNullOrEmpty(sellerName) && String.IsNullOrEmpty(productName) && String.IsNullOrEmpty(categoryName))
            {
                pnlProductSummary.Visible = false;
                return;
            }

            litSellerName.Text = sellerName;
            litProductName.Text = productName;
            litCategoryName.Text = categoryName;
            pnlProductSummary.Visible = true;
        }

        private string BuildRatedRedirectUrl(long productId)
        {
            string url = "~/Pages/Seller/RateSeller.aspx?productId="
                + productId.ToString(CultureInfo.InvariantCulture)
                + "&rated=1";

            string productName = Request.QueryString["productName"];
            string sellerName = Request.QueryString["sellerName"];
            string categoryName = Request.QueryString["categoryName"];

            if (!String.IsNullOrEmpty(productName))
            {
                url += "&productName=" + HttpUtility.UrlEncode(productName);
            }
            if (!String.IsNullOrEmpty(sellerName))
            {
                url += "&sellerName=" + HttpUtility.UrlEncode(sellerName);
            }
            if (!String.IsNullOrEmpty(categoryName))
            {
                url += "&categoryName=" + HttpUtility.UrlEncode(categoryName);
            }

            return url;
        }

        private void PopulateScoreDropDown()
        {
            ddlScore.Items.Clear();
            ddlScore.Items.Add(new ListItem(GetLocalizedText("ddlScoreSelect"), String.Empty));
            ddlScore.Items.Add(new ListItem(GetLocalizedText("ddlScore1"), "1"));
            ddlScore.Items.Add(new ListItem(GetLocalizedText("ddlScore2"), "2"));
            ddlScore.Items.Add(new ListItem(GetLocalizedText("ddlScore3"), "3"));
            ddlScore.Items.Add(new ListItem(GetLocalizedText("ddlScore4"), "4"));
            ddlScore.Items.Add(new ListItem(GetLocalizedText("ddlScore5"), "5"));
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
