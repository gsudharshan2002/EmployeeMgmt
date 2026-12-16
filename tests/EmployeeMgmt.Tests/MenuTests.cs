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
            }
            finally
            {
                Console.SetIn(oldIn);
                Console.SetOut(oldOut);
            }
        }
    }
}