namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactPhoneNumberTests
    {
        private static IEnumerable<object[]> All_TestData()
        {
            yield return new object[] { "", "" };
            yield return new object[] { null!, "" };
            yield return new object[] { "15551hello234567", "********" };

            yield return new object[] { "+15551234567", "************" };
            yield return new object[] { "+441632960961", "*************" };
            yield return new object[] { "+8613712345678", "**************" };

            yield return new object[] { "+1 (555) 123-4567", "*****************" };
            yield return new object[] { "+1 555 123 4567", "***************" };
            yield return new object[] { "+1-555-123-4567", "***************" };
            yield return new object[] { "+44 1632 960961", "***************" };
            yield return new object[] { "+44-1632-960961", "***************" };
            yield return new object[] { "+86 137 1234 5678", "*****************" };
            yield return new object[] { "+81-3-1234-5678", "***************" };

            yield return new object[] { "5551234567", "**********" };
            yield return new object[] { "(555) 123-4567", "**************" };
            yield return new object[] { "555-123-4567", "************" };
            yield return new object[] { "555.123.4567", "************" };
            yield return new object[] { "555 123 4567", "************" };
            yield return new object[] { "555123456", "*********" };
            yield return new object[] { "555 123 456", "***********" };
            yield return new object[] { "(555) 123-456", "*************" };
            yield return new object[] { "555-123-456", "***********" };
            yield return new object[] { "555.123.456", "***********" };

            yield return new object[] { "+33 1 23 45 67 89", "*****************" };
            yield return new object[] { "+49 30 123456", "*************" };
            yield return new object[] { "+91-9876543210", "**************" };
            yield return new object[] { "+81-90-1234-5678", "****************" };
            yield return new object[] { "+61 2 1234 5678", "***************" };
            yield return new object[] { "+55 11 91234-5678", "*****************" };
            yield return new object[] { "+27 21 123 4567", "***************" };
            yield return new object[] { "+34 612 34 56 78", "****************" };
            yield return new object[] { "+39 06 1234 5678", "****************" };
            yield return new object[] { "+7 495 123-45-67", "****************" };

            yield return new object[] { "4111 1111 1111 1111", "*******************" };
            yield return new object[] { "2023/06/15", "**********" };
            yield return new object[] { "email@example.com", "********" };
            yield return new object[] { "100.100.100.100", "***************" };
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334", "********" };
            yield return new object[] { "00:1A:2B:FF:FE:3C:4D:5E", "********" };
            yield return new object[] { "abc123 !@#", "********" };
        }

        private static IEnumerable<object[]> FixedLength_TestData()
        {
            yield return new object[] { "", "" };
            yield return new object[] { null!, "" };
            yield return new object[] { "15551hello234567", "********" };

            yield return new object[] { "+15551234567", "********" };
            yield return new object[] { "+441632960961", "********" };
            yield return new object[] { "+8613712345678", "********" };

            yield return new object[] { "+1 (555) 123-4567", "********" };
            yield return new object[] { "+1 555 123 4567", "********" };
            yield return new object[] { "+1-555-123-4567", "********" };
            yield return new object[] { "+44 1632 960961", "********" };
            yield return new object[] { "+44-1632-960961", "********" };
            yield return new object[] { "+86 137 1234 5678", "********" };
            yield return new object[] { "+81-3-1234-5678", "********" };

            yield return new object[] { "5551234567", "********" };
            yield return new object[] { "(555) 123-4567", "********" };
            yield return new object[] { "555-123-4567", "********" };
            yield return new object[] { "555.123.4567", "********" };
            yield return new object[] { "555 123 4567", "********" };
            yield return new object[] { "555123456", "********" };
            yield return new object[] { "555 123 456", "********" };
            yield return new object[] { "(555) 123-456", "********" };
            yield return new object[] { "555-123-456", "********" };
            yield return new object[] { "555.123.456", "********" };

            yield return new object[] { "+33 1 23 45 67 89", "********" };
            yield return new object[] { "+49 30 123456", "********" };
            yield return new object[] { "+91-9876543210", "********" };
            yield return new object[] { "+81-90-1234-5678", "********" };
            yield return new object[] { "+61 2 1234 5678", "********" };
            yield return new object[] { "+55 11 91234-5678", "********" };
            yield return new object[] { "+27 21 123 4567", "********" };
            yield return new object[] { "+34 612 34 56 78", "********" };
            yield return new object[] { "+39 06 1234 5678", "********" };
            yield return new object[] { "+7 495 123-45-67", "********" };

            yield return new object[] { "4111 1111 1111 1111", "********" };
            yield return new object[] { "2023/06/15", "********" };
            yield return new object[] { "email@example.com", "********" };
            yield return new object[] { "100.100.100.100", "********" };
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334", "********" };
            yield return new object[] { "00:1A:2B:FF:FE:3C:4D:5E", "********" };
            yield return new object[] { "abc123 !@#", "********" };
        }

        private static IEnumerable<object[]> Full_TestData()
        {
            yield return new object[] { "", "" };
            yield return new object[] { null!, "" };
            yield return new object[] { "15551hello234567", "********" };

            yield return new object[] { "+15551234567", "+***********" };
            yield return new object[] { "+441632960961", "+************" };
            yield return new object[] { "+8613712345678", "+*************" };

            yield return new object[] { "+1 (555) 123-4567", "+* (***) ***-****" };
            yield return new object[] { "+1 555 123 4567", "+* *** *** ****" };
            yield return new object[] { "+1-555-123-4567", "+*-***-***-****" };
            yield return new object[] { "+44 1632 960961", "+** **** ******" };
            yield return new object[] { "+44-1632-960961", "+**-****-******" };
            yield return new object[] { "+86 137 1234 5678", "+** *** **** ****" };
            yield return new object[] { "+81-3-1234-5678", "+**-*-****-****" };

            yield return new object[] { "5551234567", "**********" };
            yield return new object[] { "(555) 123-4567", "(***) ***-****" };
            yield return new object[] { "555-123-4567", "***-***-****" };
            yield return new object[] { "555.123.4567", "***.***.****" };
            yield return new object[] { "555 123 4567", "*** *** ****" };
            yield return new object[] { "555123456", "*********" };
            yield return new object[] { "555 123 456", "*** *** ***" };
            yield return new object[] { "(555) 123-456", "(***) ***-***" };
            yield return new object[] { "555-123-456", "***-***-***" };
            yield return new object[] { "555.123.456", "***.***.***" };

            yield return new object[] { "+33 1 23 45 67 89", "+** * ** ** ** **" };
            yield return new object[] { "+49 30 123456", "+** ** ******" };
            yield return new object[] { "+91-9876543210", "+**-**********" };
            yield return new object[] { "+81-90-1234-5678", "+**-**-****-****" };
            yield return new object[] { "+61 2 1234 5678", "+** * **** ****" };
            yield return new object[] { "+55 11 91234-5678", "+** ** *****-****" };
            yield return new object[] { "+27 21 123 4567", "+** ** *** ****" };
            yield return new object[] { "+34 612 34 56 78", "+** *** ** ** **" };
            yield return new object[] { "+39 06 1234 5678", "+** ** **** ****" };
            yield return new object[] { "+7 495 123-45-67", "+* *** ***-**-**" };
            yield return new object[] { "\u0660\u0662\u0661 \u0665\u0665\u0665 \u0661\u0662\u0663\u0664", "********" };
            yield return new object[] { "\U0001D7CE\U0001D7D0\U0001D7CF \U0001D7D3\U0001D7D3\U0001D7D3 \U0001D7CF\U0001D7D0\U0001D7D1\U0001D7D2", "********" };
            yield return new object[] { "\u24EA\u2461\u2460 \u2464\u2464\u2464 \u2460\u2461\u2462\u2463", "********" };

            yield return new object[] { "4111 1111 1111 1111", "**** **** **** ****" };
            yield return new object[] { "2023/06/15", "****/**/**" };
            yield return new object[] { "email@example.com", "********" };
            yield return new object[] { "100.100.100.100", "***.***.***.***" };
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334", "********" };
            yield return new object[] { "00:1A:2B:FF:FE:3C:4D:5E", "********" };
            yield return new object[] { "abc123 !@#", "********" };
        }

        private static IEnumerable<object[]> ShowLastFour_TestData()
        {
            yield return new object[] { "", "" };
            yield return new object[] { null!, "" };
            yield return new object[] { "15551hello234567", "********" };

            yield return new object[] { "911", "***" };
            yield return new object[] { "12", "**" };
            yield return new object[] { "1-2", "*-*" };
            yield return new object[] { "5", "*" };

            yield return new object[] { "1 2 3", "* * *" };
            yield return new object[] { "(555)", "(***)" };
            yield return new object[] { "1234", "1234" };
            yield return new object[] { "12 34", "12 34" };

            yield return new object[] { "+15551234567", "+*******4567" };
            yield return new object[] { "+441632960961", "+********0961" };
            yield return new object[] { "+8613712345678", "+*********5678" };

            yield return new object[] { "+1 (555) 123-4567", "+* (***) ***-4567" };
            yield return new object[] { "+1 555 123 4567", "+* *** *** 4567" };
            yield return new object[] { "+1-555-123-4567", "+*-***-***-4567" };
            yield return new object[] { "+44 1632 960961", "+** **** **0961" };
            yield return new object[] { "+44-1632-960961", "+**-****-**0961" };
            yield return new object[] { "+86 137 1234 5678", "+** *** **** 5678" };
            yield return new object[] { "+81-3-1234-5678", "+**-*-****-5678" };

            yield return new object[] { "5551234567", "******4567" };
            yield return new object[] { "(555) 123-4567", "(***) ***-4567" };
            yield return new object[] { "555-123-4567", "***-***-4567" };
            yield return new object[] { "555.123.4567", "***.***.4567" };
            yield return new object[] { "555 123 4567", "*** *** 4567" };
            yield return new object[] { "555123456", "*****3456" };
            yield return new object[] { "555 123 456", "*** **3 456" };
            yield return new object[] { "(555) 123-456", "(***) **3-456" };
            yield return new object[] { "555-123-456", "***-**3-456" };
            yield return new object[] { "555.123.456", "***.**3.456" };

            yield return new object[] { "+33 1 23 45 67 89", "+** * ** ** 67 89" };
            yield return new object[] { "+49 30 123456", "+** ** **3456" };
            yield return new object[] { "+91-9876543210", "+**-******3210" };
            yield return new object[] { "+81-90-1234-5678", "+**-**-****-5678" };
            yield return new object[] { "+61 2 1234 5678", "+** * **** 5678" };
            yield return new object[] { "+55 11 91234-5678", "+** ** *****-5678" };
            yield return new object[] { "+27 21 123 4567", "+** ** *** 4567" };
            yield return new object[] { "+34 612 34 56 78", "+** *** ** 56 78" };
            yield return new object[] { "+39 06 1234 5678", "+** ** **** 5678" };
            yield return new object[] { "+7 495 123-45-67", "+* *** ***-45-67" };
            yield return new object[] { "\u0660\u0662\u0661 \u0665\u0665\u0665 \u0661\u0662\u0663\u0664", "********" };
            yield return new object[] { "\U0001D7CE\U0001D7D0\U0001D7CF \U0001D7D3\U0001D7D3\U0001D7D3 \U0001D7CF\U0001D7D0\U0001D7D1\U0001D7D2", "********" };
            yield return new object[] { "\u24EA\u2461\u2460 \u2464\u2464\u2464 \u2460\u2461\u2462\u2463", "********" };

            yield return new object[] { "4111 1111 1111 1111", "**** **** **** 1111" };
            yield return new object[] { "2023/06/15", "****/06/15" };
            yield return new object[] { "email@example.com", "********" };
            yield return new object[] { "100.100.100.100", "***.***.**0.100" };
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334", "********" };
            yield return new object[] { "00:1A:2B:FF:FE:3C:4D:5E", "********" };
            yield return new object[] { "abc123 !@#", "********" };
        }

        [TestMethod]
        [DynamicData(nameof(All_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_All_ShouldReturnRedactedPhoneNumber_String(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            string result = redactor.RedactPhoneNumber(input, new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.All });

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DynamicData(nameof(All_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_All_ShouldReturnRedactedPhoneNumber_ReadOnlySpan(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            var result = redactor.RedactPhoneNumber(input.AsSpan(), new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.All });

            // Assert
            Assert.AreEqual(expected, result.ToString());
        }

        [TestMethod]
        [DynamicData(nameof(FixedLength_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_FixedLength_ShouldReturnRedactedPhoneNumber_String(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            string result = redactor.RedactPhoneNumber(input, new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.FixedLength });

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DynamicData(nameof(FixedLength_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_FixedLength_ShouldReturnRedactedPhoneNumber_ReadOnlySpan(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            var result = redactor.RedactPhoneNumber(input.AsSpan(), new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.FixedLength });

            // Assert
            Assert.AreEqual(expected, result.ToString());
        }

        [TestMethod]
        [DynamicData(nameof(Full_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_Full_ShouldReturnRedactedPhoneNumber_String(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            string result = redactor.RedactPhoneNumber(input, new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.Full });

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DynamicData(nameof(Full_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_Full_ShouldReturnRedactedPhoneNumber_ReadOnlySpan(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            var result = redactor.RedactPhoneNumber(input.AsSpan(), new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.Full });

            // Assert
            Assert.AreEqual(expected, result.ToString());
        }

        [TestMethod]
        [DynamicData(nameof(ShowLastFour_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_ShowLastFour_ShouldReturnRedactedPhoneNumber_String(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            string result = redactor.RedactPhoneNumber(input, new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.ShowLastFour });

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DynamicData(nameof(ShowLastFour_TestData), DynamicDataSourceType.Method)]
        public void RedactPhoneNumber_ShowLastFour_ShouldReturnRedactedPhoneNumber_ReadOnlySpan(string input, string expected)
        {
            // Arrange
            var redactor = new Redactor();

            // Act
            var result = redactor.RedactPhoneNumber(input.AsSpan(), new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.ShowLastFour });

            // Assert
            Assert.AreEqual(expected, result.ToString());
        }
    }
}
