using EcommerseAPIBDD.ReportManager;
using NUnit.Framework;

namespace EcommerseAPIBDD.Hooks
{
    internal class NUnitTestBase
    {
        [OneTimeSetUp]
        public static void BeforeTestRun()
        {
            ReportGenerator.ExtentReporterGenerator();
        }

        [OneTimeTearDown]
        public static void AfterTestRun()
        {
            ReportGenerator.reports!.Flush();
        }

        [SetUp]
        public void BeforeScenario()
        {
            ReportGenerator.GetInstance().CreateTest();
        }
    }
}
