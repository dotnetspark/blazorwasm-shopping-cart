using blazorwasm_shopping_cart.Models;

// Services/ProductService.cs - Service to manage your product data
namespace blazorwasm_shopping_cart.Services
{
    public class ProductService
    {
        private List<Product>? _cachedProducts;

        public async Task<List<Product>> GetAllProductsAsync()
        {
            // Cache products in memory to avoid recreating them every time
            if (_cachedProducts == null)
            {
                _cachedProducts = await LoadProductsAsync();
            }

            return _cachedProducts;
        }

        private async Task<List<Product>> LoadProductsAsync()
        {
            // Simulate async load - replace with your actual product loading logic
            await Task.Delay(1);

            return new List<Product>
            {
                new() { Id = 1, Name = "Premium Wireless Headphones", Price = 299.99m, Image = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=300&h=300&fit=crop", Rating = 4.8, Reviews = 124, Category = "Electronics" },
                new() { Id = 2, Name = "Smart Fitness Watch", Price = 199.99m, Image = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=300&h=300&fit=crop", Rating = 4.6, Reviews = 89, Category = "Wearables" },
                new() { Id = 3, Name = "Minimalist Laptop Stand", Price = 79.99m, Image = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=300&h=300&fit=crop", Rating = 4.9, Reviews = 156, Category = "Accessories" },
                new() { Id = 4, Name = "Professional Camera Lens", Price = 549.99m, Image = "https://images.unsplash.com/photo-1606983340126-99ab4feaa64a?w=300&h=300&fit=crop", Rating = 4.7, Reviews = 203, Category = "Photography" },
                new() { Id = 5, Name = "Ergonomic Office Chair", Price = 399.99m, Image = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=300&h=300&fit=crop", Rating = 4.5, Reviews = 67, Category = "Furniture" },
                new() { Id = 6, Name = "Bluetooth Speaker", Price = 129.99m, Image = "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=300&h=300&fit=crop", Rating = 4.4, Reviews = 91, Category = "Electronics" },
                new() { Id = 7, Name = "Mechanical Gaming Keyboard", Price = 159.99m, Image = "https://images.unsplash.com/photo-1541140532154-b024d705b90a?w=300&h=300&fit=crop", Rating = 4.7, Reviews = 203, Category = "Electronics" },
                new() { Id = 8, Name = "4K Webcam", Price = 89.99m, Image = "https://images.unsplash.com/photo-1587825140708-dfaf72ae4b04?w=300&h=300&fit=crop", Rating = 4.3, Reviews = 156, Category = "Electronics" },
                new() { Id = 9, Name = "Wireless Mouse", Price = 49.99m, Image = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=300&h=300&fit=crop", Rating = 4.5, Reviews = 89, Category = "Electronics" },
                new() { Id = 10, Name = "Standing Desk", Price = 299.99m, Image = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=300&h=300&fit=crop", Rating = 4.6, Reviews = 124, Category = "Furniture" }
            };
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            var products = await GetAllProductsAsync();
            return products.FirstOrDefault(p => p.Id == id);
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            var products = await GetAllProductsAsync();
            return products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}

// Program.cs - Register services
// Add these to your DI container:
// builder.Services.AddSingleton<ProductService>();
// builder.Services.AddSingleton<SearchService>();