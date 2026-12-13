using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Util;
using Es.Udc.DotNet.PracticaMAD.Model.UserProfileDao;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;
using System;
using System.Transactions;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class IUserServiceTest
    {
        public TestContext TestContext { get; set; }

        private const string firstName = "Darras";
        private const string lastName = "LastName";
        private const string password = "password";
        private const string language = "es";
        private const string country = "ES";

        private TransactionScope transactionScope;
        private IKernel kernel;
        private IUserService userService;
        private IUserProfileDao userProfileDao;

        #region Helpers & Test Lifecycle

        private static string UniqueLogin(string prefix)
        {
            return prefix + "_" + Guid.NewGuid().ToString("N").Substring(0, 10);
        }

        private static string UniqueEmail(string loginName)
        {
            return loginName + "@udc.es";
        }

        private static string UniqueSubject(string prefix)
        {
            return prefix + "-" + Guid.NewGuid().ToString("N");
        }

        private long RegisterNewUser(string loginName, string emailAddress = null)
        {
            string effectiveEmail = emailAddress ?? UniqueEmail(loginName);

            return userService.RegisterUser(
                loginName,
                password,
                new UserProfileDetails(
                    firstName,
                    lastName,
                    effectiveEmail,
                    language,
                    country
                )
            );
        }

        private long RegisterNewExternalUser(string externalLogin, string emailAddress = null)
        {
            string effectiveEmail = emailAddress ?? externalLogin;

            return userService.RegisterExternalUser(
                externalLogin,
                new UserProfileDetails(firstName, lastName, effectiveEmail, language, country)
            );
        }

        [TestInitialize]
        public void MyTestInitialize()
        {
            transactionScope = new TransactionScope();
            kernel = TestManager.ConfigureNInjectKernel();

            userProfileDao = kernel.Get<IUserProfileDao>();
            userService = kernel.Get<IUserService>();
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
                if (transactionScope != null)
                {
                    transactionScope.Dispose();
                }
            }
        }

        #endregion

        // REGISTER USER

        [TestMethod]
        public void RegisterUserTest()
        {
            string loginName = UniqueLogin("regUser");
            string emailAddress = UniqueEmail(loginName);

            long userId = RegisterNewUser(loginName, emailAddress);

            UserProfile user = userProfileDao.Find(userId);

            Assert.AreEqual(userId, user.usrId);
            Assert.AreEqual(loginName, user.loginName);
            Assert.AreEqual(
                PasswordEncrypter.Crypt(password),
                user.enPassword
            );
            Assert.AreEqual(firstName, user.firstName);
            Assert.AreEqual(lastName, user.lastName);
            Assert.AreEqual(emailAddress, user.email);
            Assert.AreEqual(language, user.language);
            Assert.AreEqual(country, user.country);
            Assert.IsFalse(user.isExternal);
        }

        [TestMethod]
        [ExpectedException(typeof(DuplicateInstanceException))]
        public void RegisterDuplicatedUserTest()
        {
            string loginName = UniqueLogin("dupUser");

            RegisterNewUser(loginName);
            RegisterNewUser(loginName);
        }

        // LOGIN

        [TestMethod]
        public void LoginClearPasswordTest()
        {
            string loginName = UniqueLogin("loginClear");
            long userId = RegisterNewUser(loginName);

            var expected = new LoginResult(
                userId,
                firstName,
                PasswordEncrypter.Crypt(password)
            );

            var actual = userService.Login(
                loginName,
                password,
                false
            );

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void LoginEncryptedPasswordTest()
        {
            string loginName = UniqueLogin("loginEnc");
            long userId = RegisterNewUser(loginName);

            var expected = new LoginResult(
                userId,
                firstName,
                PasswordEncrypter.Crypt(password)
            );

            var actual = userService.Login(
                loginName,
                PasswordEncrypter.Crypt(password),
                true
            );

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [ExpectedException(typeof(IncorrectPasswordException))]
        public void LoginIncorrectPasswordTest()
        {
            string loginName = UniqueLogin("badPwd");
            RegisterNewUser(loginName);

            userService.Login(
                loginName,
                password + "X",
                false
            );
        }

        [TestMethod]
        [ExpectedException(typeof(IncorrectPasswordException))]
        public void LoginIncorrectEncryptedPasswordTest()
        {
            string loginName = UniqueLogin("badEncPwd");
            RegisterNewUser(loginName);

            userService.Login(
                loginName,
                PasswordEncrypter.Crypt(password + "X"),
                true
            );
        }

        [TestMethod]
        [ExpectedException(typeof(InstanceNotFoundException))]
        public void LoginNonExistingUserTest()
        {
            userService.Login(
                UniqueLogin("nonExisting"),
                password,
                false
            );
        }

        [TestMethod]
        [ExpectedException(typeof(IncorrectPasswordException))]
        public void LoginExternalUserTest()
        {
            string loginName = UniqueLogin("extFlag");
            long userId = RegisterNewUser(loginName);

            UserProfile user = userProfileDao.Find(userId);
            user.isExternal = true;
            userProfileDao.Update(user);

            userService.Login(
                loginName,
                password,
                false
            );
        }

        [TestMethod]
        public void FindUserProfileDetailsTest()
        {
            string loginName = UniqueLogin("findProf");
            string emailAddress = UniqueEmail(loginName);
            long userId = RegisterNewUser(loginName, emailAddress);

            UserProfileDetails details =
                userService.FindUserProfileDetails(userId);

            Assert.AreEqual(firstName, details.FirstName);
            Assert.AreEqual(lastName, details.LastName);
            Assert.AreEqual(emailAddress, details.Email);
            Assert.AreEqual(language, details.Language);
            Assert.AreEqual(country, details.Country);
        }

        [TestMethod]
        public void UpdateUserProfileDetailsTest()
        {
            string loginName = UniqueLogin("updProf");
            long userId = RegisterNewUser(loginName);

            UserProfileDetails newDetails = new UserProfileDetails(
                "NuevoNombre",
                "NuevoApellido",
                UniqueEmail("upd_" + Guid.NewGuid().ToString("N").Substring(0, 6)),
                "gl",
                "ES"
            );

            userService.UpdateUserProfileDetails(userId, newDetails);

            UserProfileDetails updatedDetails =
                userService.FindUserProfileDetails(userId);

            Assert.AreEqual(newDetails, updatedDetails);

            // Comprobar que el seudonimo no ha cambiado
            UserProfile user = userProfileDao.Find(userId);
            Assert.AreEqual(loginName, user.loginName);
        }

        [TestMethod]
        public void ChangePasswordTest()
        {
            string loginName = UniqueLogin("chgPwd");
            long userId = RegisterNewUser(loginName);

            string newPassword = "nuevaPassword123";

            userService.ChangePassword(
                userId,
                password,
                newPassword
            );

            UserProfile user = userProfileDao.Find(userId);

            Assert.AreEqual(
                PasswordEncrypter.Crypt(newPassword),
                user.enPassword
            );

            Assert.AreNotEqual(
                PasswordEncrypter.Crypt(password),
                user.enPassword
            );

            LoginResult result = userService.Login(
                loginName,
                newPassword,
                false
            );

            Assert.AreEqual(userId, result.UsrId);
        }

        [TestMethod]
        public void GoogleLoginCreatesAnExternalAccountWithStableSubject()
        {
            string subject = UniqueSubject("stable-sub");
            var details = new UserProfileDetails(
                firstName,
                lastName,
                "g_" + Guid.NewGuid().ToString("N").Substring(0, 12) + "@example.com",
                language,
                country);

            LoginResult result = userService.LoginWithGoogle(subject, details);
            UserProfile user = userProfileDao.FindByGoogleSubject(subject);

            Assert.AreEqual(result.UsrId, user.usrId);
            Assert.AreEqual(subject, user.googleSubject);
            Assert.IsTrue(user.isExternal);
            Assert.AreEqual("", user.enPassword);
            Assert.AreEqual(ModelConstants.MaxLoginNameLength, user.loginName.Length);
            Assert.AreEqual(user.loginName, result.LoginName);
            Assert.AreEqual(details.Email, user.email);
        }

        [TestMethod]
        public void RepeatedGoogleLoginUsesSubjectAndKeepsEditedProfile()
        {
            string subject = UniqueSubject("repeat-sub");
            string initialEmail = UniqueEmail(UniqueLogin("ginit"));
            var details = new UserProfileDetails(firstName, lastName, initialEmail, language, country);

            LoginResult first = userService.LoginWithGoogle(subject, details);
            var edited = new UserProfileDetails(
                "Nombre editado",
                lastName,
                UniqueEmail(UniqueLogin("gedit")),
                "gl",
                country);

            userService.UpdateUserProfileDetails(first.UsrId, edited);
            LoginResult second = userService.LoginWithGoogle(subject, details);

            Assert.AreEqual(first.UsrId, second.UsrId);
            Assert.AreEqual(edited, userService.FindUserProfileDetails(second.UsrId));
        }

        [TestMethod]
        public void GoogleLoginDoesNotLinkLocalOrOtherGoogleAccountsByEmail()
        {
            string loginName = UniqueLogin("localAcc");
            string sharedEmail = UniqueEmail(loginName);
            long localId = RegisterNewUser(loginName, sharedEmail);

            var details = new UserProfileDetails(firstName, lastName, sharedEmail, language, country);
            var first = userService.LoginWithGoogle(UniqueSubject("first-google"), details);
            var second = userService.LoginWithGoogle(UniqueSubject("second-google"), details);

            Assert.AreNotEqual(localId, first.UsrId);
            Assert.AreNotEqual(first.UsrId, second.UsrId);
            Assert.AreEqual(localId, userService.Login(loginName, password, false).UsrId);
        }

        [TestMethod]
        [ExpectedException(typeof(IncorrectPasswordException))]
        public void GoogleAccountCannotChangeALocalPassword()
        {
            string subject = UniqueSubject("nopwd-google");
            string emailAddress = UniqueEmail(UniqueLogin("gnopwd"));
            var details = new UserProfileDetails(firstName, lastName, emailAddress, language, country);

            var result = userService.LoginWithGoogle(subject, details);
            userService.ChangePassword(result.UsrId, "", "new-password");
        }

        [TestMethod]
        public void GoogleSubjectsAreCaseSensitive()
        {
            string token = Guid.NewGuid().ToString("N").Substring(0, 12);
            string emailAddress = UniqueEmail(UniqueLogin("gcase"));
            var details = new UserProfileDetails(firstName, lastName, emailAddress, language, country);

            var first = userService.LoginWithGoogle("subject-A-" + token, details);
            var second = userService.LoginWithGoogle("subject-a-" + token, details);

            Assert.AreNotEqual(first.UsrId, second.UsrId);
        }

        [TestMethod]
        public void RegisterExternalUserTest()
        {
            string externalLogin = UniqueLogin("extReg") + "@udc.es";
            long userId = RegisterNewExternalUser(externalLogin);

            UserProfile user = userProfileDao.Find(userId);

            Assert.AreEqual(userId, user.usrId);
            Assert.AreEqual(externalLogin, user.loginName);
            Assert.AreEqual("", user.enPassword);
            Assert.AreEqual(firstName, user.firstName);
            Assert.AreEqual(lastName, user.lastName);
            Assert.AreEqual(externalLogin, user.email);
            Assert.AreEqual(language, user.language);
            Assert.AreEqual(country, user.country);
            Assert.IsTrue(user.isExternal);
        }

        [TestMethod]
        [ExpectedException(typeof(DuplicateInstanceException))]
        public void RegisterDuplicatedExternalUserTest()
        {
            string externalLogin = UniqueLogin("extDup") + "@udc.es";

            RegisterNewExternalUser(externalLogin);
            RegisterNewExternalUser(externalLogin);
        }

        [TestMethod]
        public void LoginExternalTest()
        {
            string externalLogin = UniqueLogin("extLogin") + "@udc.es";
            long userId = RegisterNewExternalUser(externalLogin);

            var expected = new LoginResult(userId, firstName, null, externalLogin);
            var actual = userService.LoginExternal(externalLogin);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [ExpectedException(typeof(InstanceNotFoundException))]
        public void LoginExternalNonExternalUserTest()
        {
            string loginName = UniqueLogin("normUser");
            RegisterNewUser(loginName);

            userService.LoginExternal(loginName);
        }

        [TestMethod]
        [ExpectedException(typeof(InstanceNotFoundException))]
        public void LoginExternalNonExistingUserTest()
        {
            userService.LoginExternal(UniqueLogin("noExt") + "@google.com");
        }
    }
}
