using Lab01.Core;

namespace Lab01.Tests
{
    [TestClass]
    public class PasswordValidatorTests
    {
        [TestMethod]
        [DataRow("aaaa", false)]
        [DataRow("aaaaa", false)]
        [DataRow("aaaaaa", true)]
        [DataRow("aaaaaabbbbbbb", true)]
        [DataRow("aaaaaabbbbbbbb", false)]
        [DataRow("aaaaaabbbbbbbbb", false)]

        public void Validate_ValidPassword_ReturnsTrue(string password, bool expected)
        {
            // Arrange
            var validator = new PasswordValidator();

            // Act
            bool result = validator.isValid(password);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
