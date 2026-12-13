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
        private ProductVO currentProduct;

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

            try
            {
                IIoCManager manager =
                    (IIoCManager)Application["managerIoC"];

                IProductService productService =
                    manager.Resolve<IProductService>();

                currentProduct = productService.FindProductById(productId);

                BindProductSummary(currentProduct);
            }
            catch (InstanceNotFoundException)
            {
                pnlNotFound.Visible = true;
                pnlProductSummary.Visible = false;
                pnlRateForm.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                PopulateScoreDropDown();

                bool rated = Request.QueryString["rated"] == "1";
                pnlSuccess.Visible = rated;
                pnlRateForm.Visible = !rated;

                if (rated)
                {
                    lnkViewSellerRatings.NavigateUrl =
                        Response.ApplyAppPathModifier(
                            "~/Pages/Seller/SellerRatings.aspx?seller="
                            + HttpUtility.UrlEncode(currentProduct.SellerName)
                            + "&showRatings=1&startIndex=0");

                    lnkViewSellerRatings.Visible = true;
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

            if (currentProduct == null)
            {
                return;
            }

            long productId = currentProduct.ProductId;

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

        private void BindProductSummary(ProductVO product)
        {
            litSellerName.Text = product.SellerName;
            litProductName.Text = product.Name;
            litCategoryName.Text = product.CategoryName;

            pnlProductSummary.Visible = true;
        }

        private string BuildRatedRedirectUrl(long productId)
        {
            return "~/Pages/Seller/RateSeller.aspx?productId="
                + productId.ToString(CultureInfo.InvariantCulture)
                + "&rated=1";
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
