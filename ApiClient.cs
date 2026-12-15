namespace LostTechWeb
{
    public static class ApiClient
    {
        public static readonly HttpClient Client = new()
        {
            BaseAddress = new Uri("http://172.16.0.13:5000/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        static ApiClient()
        {
            // Только для индивидуального режима
            Client.DefaultRequestHeaders.Add(
                "X-Student-Id", "student20");
        }
    }

}
