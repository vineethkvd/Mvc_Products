using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TopSpeedWeb.Models;

public class HomeController : Controller
{
    private static readonly HttpClient client = new HttpClient();
    private const string ApiUrl = "https://dummyjson.com/products";

    public async Task<List<Product>> LoadProductsFromApi()
    {
        var response = await client.GetStringAsync(ApiUrl);
        var productResponse = JsonSerializer.Deserialize<ProductResponse>(response);
        return productResponse?.Products ?? new List<Product>();
    }

    public async Task<IActionResult> HomePage()
    {
        var products = await LoadProductsFromApi();
        return View(products);
    }

    public async Task<IActionResult> ProductDetails(int id)
    {
        try
        {
            var response = await client.GetStringAsync($"{ApiUrl}/{id}");
            var product = JsonSerializer.Deserialize<Product>(response);

            if (product == null)
            {
                TempData["Error"] = "Product not found";
                return RedirectToAction("HomePage");
            }

            return View(product);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading product: {ex.Message}";
            return RedirectToAction("HomePage");
        }
    }
}