using Xunit;
using Lap5;

namespace TestLap5
{
    public class UserManagerTests
    {
        [Fact]
        public void Register_ShouldReturnTrue_ForNewUser()
        {
            var userManager = new UserManager();
            var result = userManager.Register("testUser", "password123");
            Assert.True(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_ForDuplicateUsername()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result = userManager.Register("testUser", "anotherPassword");
            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldThrowException_ForEmptyUsernameOrPassword()
        {
            var userManager = new UserManager();
            Assert.Throws<ArgumentException>(() => userManager.Register("", "password123"));
            Assert.Throws<ArgumentException>(() => userManager.Register("testUser", ""));
        }

        [Fact]
        public void Login_ShouldReturnTrue_ForValidCredentials()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result = userManager.Login("testUser", "password123");
            Assert.True(result);
        }

        [Fact]
        public void Login_ShouldReturnFalse_ForInvalidCredentials()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result = userManager.Login("testUser", "wrongPassword");
            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldHandleCaseSensitivity_ForUsername()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result = userManager.Register("TestUser", "password123");
            Assert.True(result); // Case-sensitive usernames.
        }

        [Fact]
        public void Login_ShouldReturnFalse_ForUnregisteredUser()
        {
            var userManager = new UserManager();
            var result = userManager.Login("unregisteredUser", "password123");
            Assert.False(result);
        }

        [Theory]
        [InlineData("user1", "pass1", true)]
        [InlineData("user2", "pass2", true)]
        [InlineData("user1", "pass1", false)] // Duplicate
        public void Register_ShouldHandleMultipleUsers(string username, string password, bool expected)
        {
            var userManager = new UserManager();
            var firstRegister = userManager.Register(username, password);
            Assert.True(firstRegister);

            // ??ng ký l?i ?? ki?m tra tr??ng h?p duplicate
            var secondRegister = userManager.Register(username, password);
            if (expected)
                Assert.True(firstRegister);
            else
                Assert.False(secondRegister);
        }
        [Fact]
        public void Register_ShouldThrowException_ForWhitespaceUsernameOrPassword()
        {
            var userManager = new UserManager();
            Assert.Throws<ArgumentException>(() => userManager.Register("   ", "password123"));
            Assert.Throws<ArgumentException>(() => userManager.Register("testUser", "   "));
        }
        [Fact]
        public void Login_ShouldReturnFalse_ForEmptyUsernameOrPassword()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result1 = userManager.Login("", "password123");
            var result2 = userManager.Login("testUser", "");
            Assert.False(result1);
            Assert.False(result2);
        }
        [Fact]
        public void Login_ShouldReturnFalse_ForWhitespaceUsernameOrPassword()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result1 = userManager.Login("   ", "password123");
            var result2 = userManager.Login("testUser", "   ");
            Assert.False(result1);
            Assert.False(result2);
        }
        [Fact]
        public void Register_ShouldAllowSpecialCharacters_InUsernameAndPassword()
        {
            var userManager = new UserManager();
            var result = userManager.Register("user!@#", "pass$%^");
            Assert.True(result);
            var loginResult = userManager.Login("user!@#", "pass$%^");
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldAllowLongUsernamesAndPasswords()
        {
            var userManager = new UserManager();
            var longUsername = new string('a', 100);
            var longPassword = new string('b', 100);
            var result = userManager.Register(longUsername, longPassword);
            Assert.True(result);
            var loginResult = userManager.Login(longUsername, longPassword);
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldBeIndependent_AcrossDifferentUserManagerInstances()
        {
            var userManager1 = new UserManager();
            var userManager2 = new UserManager();
            userManager1.Register("testUser", "password123");
            var result = userManager2.Login("testUser", "password123");
            Assert.False(result); // userManager2 should not have testUser
        }
        [Fact]
        public void Login_ShouldBeIndependent_AcrossDifferentUserManagerInstances()
        {
            var userManager1 = new UserManager();
            var userManager2 = new UserManager();
            userManager1.Register("testUser", "password123");
            var result = userManager2.Login("testUser", "password123");
            Assert.False(result); // userManager2 should not have testUser
        }
        [Fact]
        public void Register_ShouldAllowMultipleUniqueUsers()
        {
            var userManager = new UserManager();
            var result1 = userManager.Register("user1", "pass1");
            var result2 = userManager.Register("user2", "pass2");
            var result3 = userManager.Register("user3", "pass3");
            Assert.True(result1);
            Assert.True(result2);
            Assert.True(result3);
        }
        [Fact]
        public void Login_ShouldReturnFalse_ForCorrectUsernameButWrongPassword()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result = userManager.Login("testUser", "wrongPassword");
            Assert.False(result);
        }
        [Fact]
        public void Login_ShouldReturnFalse_ForWrongUsernameButCorrectPassword()
        {
            var userManager = new UserManager();
            userManager.Register("testUser", "password123");
            var result = userManager.Login("wrongUser", "password123");
            Assert.False(result);
        }
        [Fact]
        public void Register_ShouldAllowUsernamesWithSpaces()
        {
            var userManager = new UserManager();
            var result = userManager.Register("user name", "password123");
            Assert.True(result);
            var loginResult = userManager.Login("user name", "password123");
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldAllowPasswordsWithSpaces()
        {
            var userManager = new UserManager();
            var result = userManager.Register("username", "pass word 123");
            Assert.True(result);
            var loginResult = userManager.Login("username", "pass word 123");
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldAllowUnicodeCharacters_InUsernameAndPassword()
        {
            var userManager = new UserManager();
            var result = userManager.Register("??", "??123");
            Assert.True(result);
            var loginResult = userManager.Login("??", "??123");
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldAllowVeryShortUsernamesAndPasswords()
        {
            var userManager = new UserManager();
            var result = userManager.Register("u", "p");
            Assert.True(result);
            var loginResult = userManager.Login("u", "p");
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldAllowNumericUsernamesAndPasswords()
        {
            var userManager = new UserManager();
            var result = userManager.Register("123456", "7890");
            Assert.True(result);
            var loginResult = userManager.Login("123456", "7890");
            Assert.True(loginResult);
        }
        [Fact]
        public void Register_ShouldAllowMixedCharacterUsernamesAndPasswords()
        {
            var userManager = new UserManager();
            var result = userManager.Register("User123!@#", "Pass456$%^");
            Assert.True(result);
            var loginResult = userManager.Login("User123!@#", "Pass456$%^");
            Assert.True(loginResult);
        }

    }
}