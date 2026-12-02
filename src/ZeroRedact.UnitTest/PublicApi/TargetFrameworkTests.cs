using System.Reflection;
using System.Runtime.Versioning;

namespace ZeroRedact.UnitTest.PublicApi
{
    [TestClass]
    public class TargetFrameworkTests
    {
        [TestMethod]
        public void TargetFrameworkAttribute_ShouldMatchTheFrameworkBeingBuilt()
        {
            // Arrange
            var expected = typeof(TargetFrameworkTests).Assembly.GetCustomAttribute<TargetFrameworkAttribute>();

            // Act
            var result = typeof(Redactor).Assembly.GetCustomAttribute<TargetFrameworkAttribute>();

            // Assert
            Assert.AreEqual(expected!.FrameworkName, result!.FrameworkName);
        }
    }
}
