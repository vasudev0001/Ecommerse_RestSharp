using EcommerseAPIBDD.ReportManager;
using Reqnroll;

namespace EcommerseAPIBDD.Hooks
{
    [Binding]
    internal class BeforeRun
    {
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            ReportGenerator.ExtentReporterGenerator();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ReportGenerator.reports!.Flush();
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            ReportGenerator.GetInstance().CreateTest();
        }
    }
}
