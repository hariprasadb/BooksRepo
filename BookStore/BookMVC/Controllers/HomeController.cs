using BookMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace BookMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private HttpClient _httpClient;

        public HomeController(IHttpClientFactory httpClientFactory,ILogger<HomeController> logger)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient("booksAPIClient");

        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("/Books");
            var content = await response.Content.ReadAsStringAsync();
            var bookList = JsonSerializer.Deserialize<List<Book>>(content,
                new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
            return View(bookList);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
