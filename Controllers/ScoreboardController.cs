using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using FirstApp.Models;

namespace FirstApp.Controllers;

public class ScoreboardController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ScoreboardController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("ESPN");
        var response = await client.GetAsync("apis/site/v2/sports/basketball/mens-college-basketball/scoreboard");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = $"Failed to fetch scoreboard data ({response.StatusCode}).";
            return View(new ScoreboardResponse());
        }

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var scoreboard = JsonSerializer.Deserialize<ScoreboardResponse>(json, options) ?? new ScoreboardResponse();

        return View(scoreboard);
    }
}
