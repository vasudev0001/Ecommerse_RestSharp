using EcommerseAPIBDD.Utilities;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace EcommerseAPIBDD.TestRunner
{
    internal class ProductFeatureRunner
    {
        private static List<JObject> testDataList;
        // Static constructor runs once before any static members are accessed
        static ProductFeatureRunner()
        {
            string projectRoot = FindProjectRoot(Directory.GetCurrentDirectory());
            string filePath = Path.Combine(projectRoot, "TestData", "AddToCartData.json");

            testDataList = TestDataReader.LoadTestData(filePath);
        }

        public static IEnumerable<TestCaseData> JsonData()
        {
            foreach (var data in testDataList!)
            {
                yield return new TestCaseData(data.ToString(Newtonsoft.Json.Formatting.None));
            }
        }

        private static string FindProjectRoot(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "EcommerseAPIBDD.csproj")))
            {
                dir = dir.Parent;
            }
            if (dir == null)
                throw new Exception("Project root not found");
            return dir.FullName;
        }

    }
}
