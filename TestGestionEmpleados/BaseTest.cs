using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System.IO;
using NUnit.Framework.Interfaces;

namespace TestGestionEmpleados
{
    [TestFixture]
    public class BaseTest
    {
        protected IWebDriver driver;
        protected ExtentReports extent;
        protected ExtentTest test;

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            var reportDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Reports");
            Directory.CreateDirectory(reportDir);

            var htmlReporter = new ExtentSparkReporter(reportDir);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            driver = new ChromeDriver(options);

            test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var errorMessage = TestContext.CurrentContext.Result.Message;

            if (status == TestStatus.Failed)
            {
                string screenshot = CaptureScreenshot(TestContext.CurrentContext.Test.Name);
                test.Fail("El test Fallo").Info(errorMessage);
                test.AddScreenCaptureFromPath(screenshot);
            }
            else if (status == TestStatus.Passed)
            {
                test.Pass("Test Passed");
            }

            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }

        private string CaptureScreenshot(string testName)
        {
            string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
            Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, $"{testName}.png");
            ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(path);
            return path;
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            extent.Flush();
        }
    }
}
