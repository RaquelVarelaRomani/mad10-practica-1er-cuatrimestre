using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.ProductDao;
using Es.Udc.DotNet.PracticaMAD.Model.CategoryDao;
using Es.Udc.DotNet.PracticaMAD.Model.UserProfileDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;
using System;
using System.Linq;
using System.Transactions;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class IProductServiceTest
    {
        public TestContext TestContext { get; set; }

        private TransactionScope transaction;
        private IKernel kernel;
        private IProductService productService;
        private IProductDao productDao;
        private ICategoryDao categoryDao;
        private IUserProfileDao userProfileDao;

        private const string password = "password";
        private const string firstName = "Vendedor";
        private const string lastName = "Prueba";
        private const string language = "es";
        private const string country = "ES";

        private static string UniqueToken(string prefix)
        {
            return prefix + "_" + Guid.NewGuid().ToString("N").Substring(0, 10);
        }

        private UserProfile CreateSeller(string loginPrefix)
        {
            string uniqueLogin = UniqueToken(loginPrefix);

            UserProfile seller = new UserProfile
            {
                loginName = uniqueLogin,
                enPassword = password,
                firstName = firstName,
                lastName = lastName,
                email = uniqueLogin + "@udc.es",
                language = language,
                country = country,
                isExternal = false
            };

            userProfileDao.Create(seller);
            return seller;
        }

        private Category CreateCategory(string categoryPrefix)
        {
            Category category = new Category
            {
                categoryName = UniqueToken(categoryPrefix)
            };

            categoryDao.Create(category);
            return category;
        }

        private Product CreateProduct(UserProfile seller, Category category, string productName, DateTime? creationDate = null)
        {
            Product product = new Product
            {
                productName = productName,
                creationDate = creationDate ?? DateTime.Now,
                description = "Descripcion de " + productName,
                categoryId = category.categoryId,
                sellerId = seller.usrId
            };

            productDao.Create(product);
            return product;
        }

        [TestInitialize]
        public void MyTestInitialize()
        {
            transaction = new TransactionScope();
            kernel = TestManager.ConfigureNInjectKernel();
            productService = kernel.Get<IProductService>();
            productDao = kernel.Get<IProductDao>();
            categoryDao = kernel.Get<ICategoryDao>();
            userProfileDao = kernel.Get<IUserProfileDao>();
        }

        [TestCleanup]
        public void MyTestCleanup()
        {
            try
            {
                if (kernel != null)
                {
                    TestManager.ClearNInjectKernel(kernel);
                }
            }
            finally
            {
                if (transaction != null)
                {
                    transaction.Dispose();
                }
            }
        }

        [TestMethod]
        public void FindProductByNameTest()
        {
            UserProfile seller = CreateSeller("prodSeller1");
            Category category = CreateCategory("CatFindName");
            string brand = UniqueToken("PhoneModel");
            string name1 = brand + " 13";
            string name2 = brand + " 15";

            CreateProduct(seller, category, name1);
            CreateProduct(seller, category, name2);

            Block<ProductVO> result = productService.FindProductByName(brand, 0, 10);

            Assert.AreEqual(2, result.Items.Count);
            Assert.IsTrue(result.Items.Any(p => p.Name == name1));
            Assert.IsTrue(result.Items.Any(p => p.Name == name2));
        }

        [TestMethod]
        public void FindProductByNameIgnoreCaseTest()
        {
            UserProfile seller = CreateSeller("prodSeller2");
            Category category = CreateCategory("CatIgnoreCase");
            string brand = UniqueToken("CaseBrand");

            CreateProduct(seller, category, brand.ToLowerInvariant() + " Alpha");
            CreateProduct(seller, category, brand.ToLowerInvariant() + " Beta");

            Block<ProductVO> result = productService.FindProductByName(brand.ToUpperInvariant(), 0, 10);

            Assert.AreEqual(2, result.Items.Count);
        }

        [TestMethod]
        public void FindProductByNamePartialMatchTest()
        {
            UserProfile seller = CreateSeller("prodSeller3");
            Category category = CreateCategory("CatPartial");
            string token = UniqueToken("PartialItem");
            string fullName = "Prefijo" + token + "Sufijo";

            CreateProduct(seller, category, fullName);
            CreateProduct(seller, category, "OtroProductoDistinto_" + UniqueToken("Other"));

            Block<ProductVO> result = productService.FindProductByName(token, 0, 10);

            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(fullName, result.Items.First().Name);
        }

        [TestMethod]
        public void FindProductByNameNotFoundTest()
        {
            string nonExistentTerm = UniqueToken("InexistenteXYZ");

            Block<ProductVO> result = productService.FindProductByName(nonExistentTerm, 0, 10);

            Assert.AreEqual(0, result.Items.Count);
            Assert.IsFalse(result.ExistsMoreItems);
        }

        [TestMethod]
        public void FindProductByNamePaginationTest()
        {
            UserProfile seller = CreateSeller("prodSeller4");
            Category category = CreateCategory("CatPaging");
            string brand = UniqueToken("PagedItem");

            CreateProduct(seller, category, brand + " Uno", new DateTime(2026, 10, 10, 10, 0, 0));
            CreateProduct(seller, category, brand + " Dos", new DateTime(2026, 10, 11, 10, 0, 0));

            Block<ProductVO> result1 = productService.FindProductByName(brand, 0, 1);
            Block<ProductVO> result2 = productService.FindProductByName(brand, 1, 1);

            Assert.AreEqual(1, result1.Items.Count);
            Assert.IsTrue(result1.ExistsMoreItems);
            Assert.AreEqual(1, result2.Items.Count);
            Assert.IsFalse(result2.ExistsMoreItems);
            Assert.AreNotEqual(result1.Items.First().Name, result2.Items.First().Name);
        }

        [TestMethod]
        public void FindProductByNameDetailsTest()
        {
            UserProfile seller = CreateSeller("prodSeller5");
            Category category = CreateCategory("CatDetails");
            string exactToken = UniqueToken("DetalleUnico");
            Product product = CreateProduct(seller, category, exactToken, new DateTime(2026, 10, 12, 9, 30, 0));

            Block<ProductVO> result = productService.FindProductByName(exactToken, 0, 10);

            Assert.AreEqual(1, result.Items.Count);

            ProductVO details = result.Items.First();

            Assert.AreEqual(product.productId, details.ProductId);
            Assert.AreEqual(product.productName, details.Name);
            Assert.AreEqual(category.categoryName, details.CategoryName);
            Assert.AreEqual(product.creationDate, details.CreationDate);
            Assert.AreEqual(seller.usrId, details.SellerId);
            Assert.AreEqual(seller.loginName, details.SellerName);
        }

        [TestMethod]
        public void FindProductByIdTest()
        {
            UserProfile seller = CreateSeller("prodSeller6");
            Category category = CreateCategory("CatById");
            Product product = CreateProduct(
                seller,
                category,
                UniqueToken("ProductoPorId"),
                new DateTime(2026, 10, 15, 11, 0, 0));

            ProductVO result = productService.FindProductById(product.productId);

            Assert.AreEqual(product.productId, result.ProductId);
            Assert.AreEqual(product.productName, result.Name);
            Assert.AreEqual(category.categoryName, result.CategoryName);
            Assert.AreEqual(product.creationDate, result.CreationDate);
            Assert.AreEqual(seller.usrId, result.SellerId);
            Assert.AreEqual(seller.loginName, result.SellerName);
        }
    }
}
