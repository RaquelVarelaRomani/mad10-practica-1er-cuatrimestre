using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Util;
using System;
using System.Web.UI;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using System.Globalization;
using System.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_PreRender(object sender, EventArgs e)
        {
            UserSession userSession = SessionManager.GetUserSession(Context);
            anonymousLinks.Visible = userSession == null;
            authenticatedLinks.Visible = userSession != null;

            if (userSession != null)
            {
                lnkChangePassword.Visible = !userSession.IsExternal;
                litFirstName.Text = userSession.FirstName;
            }

            LoadTagCloud();
        }

        protected void BtnLogoutClick(object sender, EventArgs e)
        {
            SessionManager.Logout(Context);
            Response.Redirect(Response.ApplyAppPathModifier("~/Pages/MainPage.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
        private void LoadTagCloud()
        {
            IIoCManager manager =
                (IIoCManager)Application["managerIoC"];

            ITagService tagService =
                manager.Resolve<ITagService>();

            var tags = tagService.GetAllTags()
                .Where(t => t.Frequency > 0)
                .OrderBy(t => t.TagName)
                .ToList();

            rptTagCloud.DataSource = tags;
            rptTagCloud.DataBind();

            lclNoTags.Visible = tags.Count == 0;
        }

        protected string TagUrl(object tagId)
        {
            string url = "~/Pages/Comment/CommentsByTag.aspx?tagId="
                + Convert.ToString(tagId, CultureInfo.InvariantCulture);

            return Response.ApplyAppPathModifier(ResolveUrl(url));
        }

        public string GetTagCssClass(int frequency)
        {
            if (frequency > WebConstants.TagCloudSize4Threshold)
                return "tag-size-4";
            else if (frequency > WebConstants.TagCloudSize3Threshold)
                return "tag-size-3";
            else if (frequency > WebConstants.TagCloudSize2Threshold)
                return "tag-size-2";
            else
                return "tag-size-1";
        }
    }
}
