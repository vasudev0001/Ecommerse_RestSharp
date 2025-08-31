using Newtonsoft.Json.Linq;

namespace EcommerseAPIBDD.Utilities
{
    internal class TestDataReader
    {
        public static List<JObject> LoadTestData(string filePath)
        {
            string json = File.ReadAllText(filePath);
            var jsonArray = JArray.Parse(json);

            var list = new List<JObject>();

            foreach (var item in jsonArray)
            {
                list.Add((JObject)item);
            }

            return list;
        }
    }
}
