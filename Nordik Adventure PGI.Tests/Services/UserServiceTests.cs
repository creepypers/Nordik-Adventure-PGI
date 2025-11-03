using NUnit.Framework;
using Nordik_Adventure_PGI.Services;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Tests.Services
{
    [TestFixture]
    public class UserServiceTests
    {
        [SetUp]
        public void Setup()
        {
            UserService.ResetData();
        }

        [Test]
        public void GetAllUsers_InitialState_ReturnsTestData()
        {
            // Act
            var users = UserService.GetAllUsers();

            // Assert
            Assert.That(users, Is.Not.Null);
            Assert.That(users.Count, Is.GreaterThan(0));
        }

        [Test]
        public void CreateUser_ValidUser_AddsToCollection()
        {
            // Arrange
            var initialCount = UserService.GetAllUsers().Count;
            var newUser = new User
            {
                UserId = "USER-TEST001",
                Username = "testuser",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Role = "Utilisateur",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Act
            UserService.CreateUser(newUser);

            // Assert
            var users = UserService.GetAllUsers();
            Assert.That(users.Count, Is.EqualTo(initialCount + 1));
            Assert.That(users.Any(u => u.UserId == "USER-TEST001"), Is.True);
        }

        [Test]
        public void CreateUser_NullUser_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(null));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateUser_DuplicateId_ThrowsServiceException()
        {
            // Arrange
            var user1 = new User { UserId = "DUP-001", Username = "user1", Email = "user1@example.com", FirstName = "User", LastName = "One", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            var user2 = new User { UserId = "DUP-001", Username = "user2", Email = "user2@example.com", FirstName = "User", LastName = "Two", Role = "Admin", IsActive = true, CreatedDate = DateTime.Now };

            // Act
            UserService.CreateUser(user1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(user2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void CreateUser_DuplicateUsername_ThrowsServiceException()
        {
            // Arrange
            var user1 = new User { UserId = "USER-001", Username = "duplicate", Email = "user1@example.com", FirstName = "User", LastName = "One", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            var user2 = new User { UserId = "USER-002", Username = "duplicate", Email = "user2@example.com", FirstName = "User", LastName = "Two", Role = "Admin", IsActive = true, CreatedDate = DateTime.Now };

            // Act
            UserService.CreateUser(user1);

            // Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(user2));
            Assert.That(ex.ErrorCode, Is.EqualTo("DUPLICATE_KEY"));
        }

        [Test]
        public void GetUserById_ExistingId_ReturnsUser()
        {
            // Arrange
            var user = new User { UserId = "FIND-001", Username = "finduser", Email = "find@example.com", FirstName = "Find", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);

            // Act
            var foundUser = UserService.GetUserById("FIND-001");

            // Assert
            Assert.That(foundUser, Is.Not.Null);
            Assert.That(foundUser.UserId, Is.EqualTo("FIND-001"));
            Assert.That(foundUser.Username, Is.EqualTo("finduser"));
        }

        [Test]
        public void GetUserById_NonExistingId_ReturnsNull()
        {
            // Act
            var user = UserService.GetUserById("NONEXISTENT");

            // Assert
            Assert.That(user, Is.Null);
        }

        [Test]
        public void GetUserByUsername_ExistingUsername_ReturnsUser()
        {
            // Arrange
            var user = new User { UserId = "FIND-USER-001", Username = "findbyusername", Email = "findbyusername@example.com", FirstName = "Find", LastName = "ByUsername", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);

            // Act
            var foundUser = UserService.GetUserByUsername("findbyusername");

            // Assert
            Assert.That(foundUser, Is.Not.Null);
            Assert.That(foundUser.Username, Is.EqualTo("findbyusername"));
            Assert.That(foundUser.UserId, Is.EqualTo("FIND-USER-001"));
        }

        [Test]
        public void GetUserByUsername_NonExistingUsername_ReturnsNull()
        {
            // Act
            var user = UserService.GetUserByUsername("nonexistentuser");

            // Assert
            Assert.That(user, Is.Null);
        }

        [Test]
        public void UpdateUser_ExistingUser_UpdatesProperties()
        {
            // Arrange
            var user = new User { UserId = "UPD-001", Username = "updateuser", Email = "original@example.com", FirstName = "Original", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);

            // Act
            user.Email = "updated@example.com";
            user.FirstName = "Updated";
            user.Role = "Admin";
            UserService.UpdateUser(user);

            // Assert
            var updatedUser = UserService.GetUserById("UPD-001");
            Assert.That(updatedUser.Email, Is.EqualTo("updated@example.com"));
            Assert.That(updatedUser.FirstName, Is.EqualTo("Updated"));
            Assert.That(updatedUser.Role, Is.EqualTo("Admin"));
        }

        [Test]
        public void UpdateUser_NonExistingUser_ThrowsServiceException()
        {
            // Arrange
            var user = new User { UserId = "NONEXISTENT", Username = "test", Email = "test@example.com", FirstName = "Test", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.UpdateUser(user));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void DeleteUser_ExistingUser_RemovesFromCollection()
        {
            // Arrange
            var user = new User { UserId = "DEL-001", Username = "deleteuser", Email = "delete@example.com", FirstName = "Delete", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);
            var initialCount = UserService.GetAllUsers().Count;

            // Act
            UserService.DeleteUser("DEL-001");

            // Assert
            var users = UserService.GetAllUsers();
            Assert.That(users.Count, Is.EqualTo(initialCount - 1));
            Assert.That(users.Any(u => u.UserId == "DEL-001"), Is.False);
        }

        [Test]
        public void DeleteUser_NonExistingUser_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.DeleteUser("NONEXISTENT"));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void AuthenticateUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var user = new User { UserId = "AUTH-001", Username = "authuser", Email = "auth@example.com", FirstName = "Auth", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);
            UserService.SetUserPassword("AUTH-001", "password123");

            // Act
            var authenticatedUser = UserService.AuthenticateUser("authuser", "password123");

            // Assert
            Assert.That(authenticatedUser, Is.Not.Null);
            Assert.That(authenticatedUser.Username, Is.EqualTo("authuser"));
        }

        [Test]
        public void AuthenticateUser_InvalidPassword_ReturnsNull()
        {
            // Arrange
            var user = new User { UserId = "AUTH-002", Username = "authuser2", Email = "auth2@example.com", FirstName = "Auth", LastName = "User2", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);
            UserService.SetUserPassword("AUTH-002", "password123");

            // Act
            var authenticatedUser = UserService.AuthenticateUser("authuser2", "wrongpassword");

            // Assert
            Assert.That(authenticatedUser, Is.Null);
        }

        [Test]
        public void AuthenticateUser_NonExistingUser_ReturnsNull()
        {
            // Act
            var authenticatedUser = UserService.AuthenticateUser("nonexistentuser", "password");

            // Assert
            Assert.That(authenticatedUser, Is.Null);
        }

        [Test]
        public void AuthenticateUser_InactiveUser_ReturnsNull()
        {
            // Arrange
            var user = new User { UserId = "INACTIVE-001", Username = "inactiveuser", Email = "inactive@example.com", FirstName = "Inactive", LastName = "User", Role = "Utilisateur", IsActive = false, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);
            UserService.SetUserPassword("INACTIVE-001", "password123");

            // Act
            var authenticatedUser = UserService.AuthenticateUser("inactiveuser", "password123");

            // Assert
            Assert.That(authenticatedUser, Is.Null);
        }

        [Test]
        public void UpdateLastLogin_ExistingUser_UpdatesLastLoginDate()
        {
            // Arrange
            var user = new User { UserId = "LOGIN-001", Username = "loginuser", Email = "login@example.com", FirstName = "Login", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };
            UserService.CreateUser(user);
            var beforeUpdate = DateTime.Now;

            // Act
            UserService.UpdateLastLogin("LOGIN-001");

            // Assert
            var updatedUser = UserService.GetUserById("LOGIN-001");
            Assert.That(updatedUser.LastLoginDate, Is.Not.Null);
            Assert.That(updatedUser.LastLoginDate, Is.GreaterThanOrEqualTo(beforeUpdate));
        }

        [Test]
        public void UpdateLastLogin_NonExistingUser_ThrowsServiceException()
        {
            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.UpdateLastLogin("NONEXISTENT"));
            Assert.That(ex.ErrorCode, Is.EqualTo("NOT_FOUND"));
        }

        [Test]
        public void CreateUser_EmptyUsername_ThrowsServiceException()
        {
            // Arrange
            var user = new User { UserId = "EMPTY-USER-001", Username = "", Email = "empty@example.com", FirstName = "Empty", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(user));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateUser_InvalidEmail_ThrowsServiceException()
        {
            // Arrange
            var user = new User { UserId = "INVALID-EMAIL-001", Username = "invalidemailuser", Email = "invalid-email", FirstName = "Invalid", LastName = "Email", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(user));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateUser_EmptyFirstName_ThrowsServiceException()
        {
            // Arrange
            var user = new User { UserId = "EMPTY-FNAME-001", Username = "emptyfnameuser", Email = "emptyfname@example.com", FirstName = "", LastName = "User", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(user));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }

        [Test]
        public void CreateUser_EmptyLastName_ThrowsServiceException()
        {
            // Arrange
            var user = new User { UserId = "EMPTY-LNAME-001", Username = "emptylnameuser", Email = "emptylname@example.com", FirstName = "Empty", LastName = "", Role = "Utilisateur", IsActive = true, CreatedDate = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<ServiceException>(() => UserService.CreateUser(user));
            Assert.That(ex.ErrorCode, Is.EqualTo("VALIDATION_ERROR"));
        }
    }
}