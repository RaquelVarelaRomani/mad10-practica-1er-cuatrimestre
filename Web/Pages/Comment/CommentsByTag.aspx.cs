using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Session;
using Es.Udc.DotNet.PracticaMAD.Web.HTTP.Util;
using System;
using System.Globalization;
using System.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comment
{
    public partial class CommentsByTag : SpecificCulturePage
    {
        private const int PageSize = WebConstants.DefaultPageSize;

        private int StartIndex
        {
            get
            {
                int value;

                return Int32.TryParse(
                    Request.QueryString["startIndex"],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out value) && value <= Int32.MaxValue - PageSize
                    ? value - value % PageSize : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                long tagId;

                if (!Int64.TryParse(Request.QueryString["tagId"],
                    NumberStyles.None, CultureInfo.InvariantCulture,
                    out tagId) || tagId <= 0)
                {
                    pnlNotFound.Visible = true;
                    return;
                }

                IIoCManager manager =
                    (IIoCManager)Application["managerIoC"];

                ITagService tagService =
                    manager.Resolve<ITagService>();

                ICommentService commentService =
                    manager.Resolve<ICommentService>();

                TagVO tag = tagService.GetAllTags()
                    .FirstOrDefault(t => t.TagId == tagId);

                if (tag == null)
                {
                    pnlNotFound.Visible = true;
                    return;
                }

                litTagName.Text = tag.TagName;

                Block<CommentVO> comments =
                    commentService.FindCommentsByTagId(
                        tagId, StartIndex, PageSize);

                gvComments.DataSource = comments.Items;
                gvComments.DataBind();

                pnlResults.Visible = true;

                lnkPrevious.Visible = StartIndex > 0;
                lnkPrevious.NavigateUrl = BuildCommentsUrl(
                    tagId, Math.Max(0, StartIndex - PageSize));

                lnkNext.Visible = comments.ExistsMoreItems;
                lnkNext.NavigateUrl = BuildCommentsUrl(
                    tagId, StartIndex + PageSize);
            }
        }

        private string BuildCommentsUrl(long tagId, int startIndex)
        {
            string url = "~/Pages/Comment/CommentsByTag.aspx?tagId="
                + tagId.ToString(CultureInfo.InvariantCulture)
                + "&startIndex="
                + startIndex.ToString(CultureInfo.InvariantCulture);

            return Response.ApplyAppPathModifier(url);
        }

        protected string ProductDetailsUrl(object productId)
        {
            string url = "~/Pages/Product/ProductDetails.aspx?productId="
                + Convert.ToString(productId, CultureInfo.InvariantCulture)
                + "#comments";

            return Response.ApplyAppPathModifier(url);
        }
    }
}
