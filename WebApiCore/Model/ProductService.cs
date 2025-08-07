namespace WebApiCore.Model
{
    public interface IProductService
    {
        public Product GetProduct(int id);
    }

    public class ProductService : IProductService
    {
        public Product GetProduct(int id)
        {
            return new Product
            {
                Id = id,
                Name = "Test"
            };
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ProductQuery
    {
        public Product GetProducts(int id, [Service] IProductService service) => service.GetProduct(id);
    }
}
