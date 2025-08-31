using RestSharp;

namespace EcommerseAPIBDD.Utilities
{
    public class TestContext
    {
        public RestClient? Client { get; set; }
        public string? Token { get; set; }
        public string? UserId { get; set; }
        public string? _ProductId { get; set; }
        public string? OrderId { get; set; }

    }
}
