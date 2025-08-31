using EcommerseAPIBDD.ReportManager;
using Newtonsoft.Json.Linq;
using Reqnroll;
using RestSharp;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;

namespace EcommerseAPIBDD.StepDefinitions
{
    [Binding]
    internal class AddToCart
    {
        private RestRequest? request;
        private RestResponse? response;
        private MyTestContext? context;

        public AddToCart(MyTestContext context)
        {
            this.context = context;
        }

        [When("create a request for product Add to cart button")]
        public void CreateRequestForAddToCartButton()
        {
            request = new RestRequest("/api/ecom/user/add-to-cart", Method.Post);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("create a request for the product add to cart.");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("end point used in the request: /api/ecom/user/add-to-cart");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Http method used to send request: Post");
            request.AddHeader("Authorization", context!.Token!);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Token added to the request.");
            request.AddHeader("Content-Type", "application/json");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("set Content-Type to the: application/json");
        }

        [When("Add product details to add a Add to cart {string}")]
        public async Task AddDetailsToRequist(string jsonPayload)
        {
            request!.AddStringBody(jsonPayload, DataFormat.Json);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Add payload to the request");
            response = await context!.Client!.ExecuteAsync(request!);
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("Send request to add a product to the cart");
        }

        [Then("Validate the Add to cart response status code {int} and message {string}")]
        public void ValidateResponse(int code, string message)
        {
            ReportGenerator.GetInstance().GetExtentTestInstance().Info("--- Response validation ---");
            int statucCode = (int)response!.StatusCode;
            Console.WriteLine($"Status code: {statucCode}");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"Status code: {statucCode}");

            string responseData = response!.Content!;
            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"Response content: {responseData}");
            JObject obj = JObject.Parse(responseData);
            string responseMessage = obj!["message"]!.ToString();
            Console.WriteLine($"Response message: {responseMessage}");
            ReportGenerator.GetInstance().GetExtentTestInstance().Info($"Response message: {responseMessage}");
        }
    }
}
