using EcommerseAPIBDD.Hooks;
using EcommerseAPIBDD.StepDefinitions;
using EcommerseAPIBDD.TestRunner;
using NUnit.Framework;
using MyTestContext = EcommerseAPIBDD.Utilities.TestContext;


namespace EcommerseAPIBDD.Test
{
    internal class ProductFeatureExecution : NUnitTestBase
    {
        
        [Test, TestCaseSource(typeof(ProductFeatureRunner), nameof(ProductFeatureRunner.JsonData))]
        public async Task ExecuteProductFeature(string sendOrderPayload)
        {
            MyTestContext context = new MyTestContext();

            AddProduct s = new AddProduct(context);
            AddToCart c = new AddToCart(context);

            await s.LoginToApplication();
            c.CreateRequestForAddToCartButton();
            await c.AddDetailsToRequist(sendOrderPayload);
            c.ValidateResponse(200, "Product Added To Cart");
        }
    }
}
