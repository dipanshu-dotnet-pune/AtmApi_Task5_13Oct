using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class ATMController : Controller
{
    private readonly IHttpClientFactory _clientFactory;

    public ATMController(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    private readonly string apiBaseUrl = "https://localhost:5001/api/atm"; // Adjust to your API URL

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Deposit(string accountNumber, decimal amount)
    {
        var client = _clientFactory.CreateClient();

        var data = new { accountNumber, amount };
        var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");

        var response = await client.PostAsync($"{apiBaseUrl}/deposit", content);
        var responseData = await response.Content.ReadAsStringAsync();

        ViewBag.Response = responseData;
        return View("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Withdraw(string accountNumber, decimal amount)
    {
        var client = _clientFactory.CreateClient();

        var data = new { accountNumber, amount };
        var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");

        var response = await client.PostAsync($"{apiBaseUrl}/withdraw", content);
        var responseData = await response.Content.ReadAsStringAsync();

        ViewBag.Response = responseData;
        return View("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Balance(string accountNumber)
    {
        var client = _clientFactory.CreateClient();

        var response = await client.GetAsync($"{apiBaseUrl}/balance/{accountNumber}");
        var responseData = await response.Content.ReadAsStringAsync();

        ViewBag.Response = responseData;
        return View("Index");
    }

    [HttpGet]
    public async Task<IActionResult> MiniStatement(string accountNumber)
    {
        var client = _clientFactory.CreateClient();

        var response = await client.GetAsync($"{apiBaseUrl}/ministatement/{accountNumber}");
        var responseData = await response.Content.ReadAsStringAsync();

        ViewBag.Response = responseData;
        return View("Index");
    }
}

