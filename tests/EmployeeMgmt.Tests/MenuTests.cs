using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;
using EmployeeMgmt.App;


namespace EmployeeMgmt.Tests
{
    public class MenuTests
    {
        [Fact]
        public async Task InvalidChoiceThenExit_ShowsErrorAndExitsCleanly()
        {
            TextReader oldIn = Console.In;
            TextWriter oldOut = Console.Out;
            StringWriter output = new StringWriter();

            try
            {
                Console.SetIn(new StringReader("abc\n4\n"));
                Console.SetOut(output);

                await Program.Main(new string[0]);

                string text = output.ToString();
                Assert.Contains("=== Employee Management Menu ===", text);
                Assert.Contains("Invalid choice. Please try again.", text);
                Assert.Contains("Goodbye!", text);

                int errorIndex = text.IndexOf("Invalid choice. Please try again.", StringComparison.Ordinal);
                int goodbyeIndex = text.IndexOf("Goodbye!", StringComparison.Ordinal);
                int repromptIndex = text.IndexOf("Enter choice:", errorIndex + 1, StringComparison.Ordinal);


                Assert.True(repromptIndex > errorIndex,
                    "Expected the prompt to appear again after the invalid choice.");
                Assert.True(repromptIndex < goodbyeIndex,
                    "Expected the re-prompt before 'Goodbye!'.");
            }
            finally
            {
                Console.SetIn(oldIn);
                Console.SetOut(oldOut);
            }
        }

        [Fact]
        public async Task InputClosedAtPrompt_ExitsWithoutInvalidChoiceOrReprompt()
        {
            TextReader oldIn = Console.In;
            TextWriter oldOut = Console.Out;
            StringWriter output = new StringWriter();

            try
            {
                Console.SetIn(new StringReader(string.Empty));
                Console.SetOut(output);

                await Program.Main(new string[0]);

                string text = output.ToString();
                Assert.Contains("=== Employee Management Menu ===", text);
                Assert.DoesNotContain("Invalid choice", text);
                Assert.DoesNotContain("Goodbye!", text);
                Assert.Equal(1, CountOccurrences(text, "Enter choice:"));
            }
            finally
            {
                Console.SetIn(oldIn);
                Console.SetOut(oldOut);
            }

        }
        public int CountOccurrences(string text, string substring)
        {
            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(substring, index, StringComparison.Ordinal)) >= 0)
            {
                count++;
                index += substring.Length;
            }

            return count;
        }
    }
}