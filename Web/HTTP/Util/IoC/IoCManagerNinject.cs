using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.Cache;
using Es.Udc.DotNet.PracticaMAD.Model.CommentDao;
using Es.Udc.DotNet.PracticaMAD.Model.CommentReportDao;
using Es.Udc.DotNet.PracticaMAD.Model.ProductDao;
using Es.Udc.DotNet.PracticaMAD.Model.SellerRatingDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.TagDao;
using Es.Udc.DotNet.PracticaMAD.Model.UserProfileDao;
using Ninject;
using System.Web;
using Ninject.Activation.Caching;
using System.Configuration;
using System.Data.Entity;

namespace Es.Udc.DotNet.PracticaMAD.HTTP.Util.IoC
{
    internal class IoCManagerNinject : IIoCManager
    {
        private static IKernel kernel;
        private static NinjectSettings settings;

        public void Configure()
        {
            settings = new NinjectSettings() { LoadExtensions = true };
            kernel = new StandardKernel(settings);

            /* UserProfileDao */
            kernel.Bind<IUserProfileDao>().
                To<UserProfileDaoEntityFramework>();

            /* UserService */
            kernel.Bind<IUserService>().
                To<UserService>();

            kernel.Bind<IProductDao>().To<ProductDaoEntityFramework>();
            kernel.Bind<IProductService>().To<ProductService>();
            kernel.Bind<ISellerRatingDao>().To<SellerRatingDaoEntityFramework>();
            kernel.Bind<ISellerService>().To<SellerService>();
            kernel.Bind<ISearchCache>().To<SearchCache>().InSingletonScope();
            kernel.Bind<ICommentDao>().To<CommentDaoEntityFramework>();
            kernel.Bind<ICommentReportDao>().To<CommentReportDaoEntityFramework>();
            kernel.Bind<ITagDao>().To<TagDaoEntityFramework>();
            kernel.Bind<ICommentService>().To<CommentService>();
            kernel.Bind<ITagService>().To<TagService>();

            /* DbContext */
            string connectionString =
                ConfigurationManager.ConnectionStrings["PracticaMADModelEntities"].ConnectionString;

            kernel.Bind<DbContext>().
                To<PracticaMADModelEntities>().
                InScope(context => HttpContext.Current).
                WithConstructorArgument("nameOrConnectionString", connectionString);
        }

        public T Resolve<T>()
        {
            return kernel.Get<T>();
        }
        public void ReleaseRequest(HttpContext context)
        {
            if (kernel != null && context != null)
            {
                kernel.Components.Get<ICache>().Clear(context);
            }
        }
        public void Dispose()
        {
            if (kernel != null)
            {
                kernel.Dispose();
                kernel = null;
            }
        }
    }
}
