using PublicApiGenerator;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace ZeroRedact.UnitTest.PublicApi
{
    [TestClass]
    public class PublicApiTest
    {
        [TestMethod]
        public void CheckForPublicApiChanges()
        {
            // Arrange
            var verifiedPath = GetSnapshotPath("verified");
            var receivedPath = GetSnapshotPath("received");
            var expected = File.ReadAllText(verifiedPath).ReplaceLineEndings("\n");
            var options = new ApiGeneratorOptions
            {
                ExcludeAttributes =
                [
                    typeof(InternalsVisibleToAttribute).FullName!,
                    typeof(TargetFrameworkAttribute).FullName!
                ]
            };

            // Act
            var result = typeof(Redactor).Assembly.GeneratePublicApi(options).ReplaceLineEndings("\n");

            // Assert
            if (result != expected)
            {
                File.WriteAllText(receivedPath, result);
            }
            else
            {
                File.Delete(receivedPath);
            }

            Assert.AreEqual(expected, result, $"The public API changed. If the change is intended, replace {verifiedPath} with {receivedPath}.");
        }

        private static string GetSnapshotPath(string kind, [CallerFilePath] string sourceFile = "")
            => Path.Combine(Path.GetDirectoryName(sourceFile)!, $"PublicApiTest.CheckForPublicApiChanges.{kind}.txt");
    }
}
