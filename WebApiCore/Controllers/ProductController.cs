using Microsoft.AspNetCore.Mvc;
using WebApiCore.Model;

namespace WebApiCore.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController([Service] IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet(Name = "GetProduct")]
        public Product Get(int id)
        {
            return _productService.GetProduct(id);
        }
    }
}
