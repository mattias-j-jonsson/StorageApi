using Microsoft.AspNetCore.Mvc;
using StorageApi.Models;

namespace StorageApi.Controllers;

[ApiController]
[Route("Products")]
public class ProductsController : Controller
{
    [HttpGet]
    public IEnumerable<Product> Get()
    {
        return new List<Product>();
    }
}