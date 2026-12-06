namespace ZeroRedact.UnitTest.Redactors
{
    // Tests to ensure that the redactors aren't manipulating the input data itself
    // https://stackoverflow.com/a/10779478
    // https://x.com/dotMorten/status/1848485810556879026
    [TestClass]
    public class CheckForOverwriteTests
    {
        [TestMethod]
        public void CheckForOverwrite_RedactDate_All()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.All
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_FixedLength()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.FixedLength
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_Full()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.Full
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_Day()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.Day
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_Month()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.Month
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_Year()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.Year
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_DayAndMonth()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.DayAndMonth
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_MonthAndYear()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.MonthAndYear
            });

            // Assert
            Assert.AreEqual(expected, input);
        }

        [TestMethod]
        public void CheckForOverwrite_RedactDate_DayAndYear()
        {
            // Arrange
            var redactor = new Redactor();
            var input = new DateOnly(2023, 12, 31);
            var expected = new DateOnly(2023, 12, 31);

            // Act
            _ = redactor.RedactDate(input, new DateRedactorOptions
            {
                RedactorType = DateRedaction.DayAndYear
            });

            // Assert
            Assert.AreEqual(expected, input);
        }
    }
}
