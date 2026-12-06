using Microsoft.AspNetCore.Identity;
using Moq;
using SharedKernel.Security.Services.Passwords.Abstract;
using SharedKernel.Security.Services.Passwords.Concretes;

namespace SharedKernel.Security.Test.Services.Passwords
{
    public class PasswordSecurityServiceTests
    {
        protected const string PlainPassword = "TestPassword123!";
        protected const string HashedPassword = "generated-password-hash";

        protected readonly Mock<IPasswordHasher<TestUser>> _passwordHasherMock;
        protected readonly IPasswordSecurityService<TestUser> _passwordSecurityService;
        public readonly TestUser _user;
        public class TestUser
        {
        }
        protected PasswordSecurityServiceTests()
        {
            _passwordHasherMock = new Mock<IPasswordHasher<TestUser>>(MockBehavior.Strict);
            _passwordSecurityService = new PasswordSecurityService<TestUser>(_passwordHasherMock.Object);
            _user = new TestUser();
        }



        public class HashPasswordTests : PasswordSecurityServiceTests
        {
            [Fact]
            public void WhenParametersAreValid_ShouldReturnGeneratedPasswordHash()
            {
                _passwordHasherMock
                    .Setup(x => x.HashPassword(_user, PlainPassword))
                    .Returns(HashedPassword);

                var result = _passwordSecurityService.HashPassword(_user, PlainPassword);

                Assert.Equal(HashedPassword, result);

                _passwordHasherMock.Verify(x => x.HashPassword(_user, PlainPassword), Times.Once);
            }

            [Fact]
            public void WhenUserIsNull_ShouldThrowArgumentNullException()
            {
                var exception = Assert.Throws<ArgumentNullException>(() => _passwordSecurityService.HashPassword(null!, PlainPassword));

                Assert.Equal("user", exception.ParamName);

                _passwordHasherMock.Verify(x => x.HashPassword(It.IsAny<TestUser>(), It.IsAny<string>()), Times.Never);
            }

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenPasswordIsNullOrWhiteSpace_ShouldThrowArgumentException(string? password)
            {
                var exception = Assert.ThrowsAny<ArgumentException>(() => _passwordSecurityService.HashPassword(_user, password!));

                Assert.Equal("password", exception.ParamName);

                _passwordHasherMock.Verify(x => x.HashPassword(It.IsAny<TestUser>(), It.IsAny<string>()), Times.Never);
            }
        }

        public class VerifyHashedPasswordTests : PasswordSecurityServiceTests
        {
            [Theory]
            [InlineData(PasswordVerificationResult.Success, true)]
            [InlineData(PasswordVerificationResult.SuccessRehashNeeded, true)]
            [InlineData(PasswordVerificationResult.Failed, false)]
            public void WhenHasherReturnsVerificationResult_ShouldReturnExpectedResult(PasswordVerificationResult verificationResult, bool expectedResult)
            {
                _passwordHasherMock
                    .Setup(x => x.VerifyHashedPassword(_user, HashedPassword, PlainPassword))
                    .Returns(verificationResult);

                var result = _passwordSecurityService.VerifyHashedPassword(_user, HashedPassword, PlainPassword);

                Assert.Equal(expectedResult, result);

                _passwordHasherMock.Verify(x => x.VerifyHashedPassword(
                        _user,
                        HashedPassword,
                        PlainPassword),
                    Times.Once);
            }

            [Fact]
            public void WhenUserIsNull_ShouldThrowArgumentNullException()
            {
                var exception = Assert.Throws<ArgumentNullException>(() => _passwordSecurityService.VerifyHashedPassword(null!, HashedPassword, PlainPassword));

                Assert.Equal("user", exception.ParamName);

                VerifyPasswordHasherWasNotCalled();
            }

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenHashedPasswordIsNullOrWhiteSpace_ShouldThrowArgumentException(string? hashedPassword)
            {
                var exception = Assert.ThrowsAny<ArgumentException>(() => _passwordSecurityService.VerifyHashedPassword(_user, hashedPassword!, PlainPassword));

                Assert.Equal("hashedPassword", exception.ParamName);

                VerifyPasswordHasherWasNotCalled();
            }

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenPlainPasswordIsNullOrWhiteSpace_ShouldThrowArgumentException(string? plainPassword)
            {
                Assert.ThrowsAny<ArgumentException>(() => _passwordSecurityService.VerifyHashedPassword(_user, HashedPassword, plainPassword!));

                VerifyPasswordHasherWasNotCalled();
            }

            private void VerifyPasswordHasherWasNotCalled()
            {
                _passwordHasherMock.Verify(x => x.VerifyHashedPassword(
                        It.IsAny<TestUser>(),
                        It.IsAny<string>(),
                        It.IsAny<string>()),
                    Times.Never);
            }
        }
    }
}