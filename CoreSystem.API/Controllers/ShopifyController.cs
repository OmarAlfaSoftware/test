using CoreSystem.BL.Services;
using CoreSystem.Shared.Config;
using Microsoft.AspNetCore.Mvc;

namespace CoreSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShopifyController : ControllerBase
    {
        //private readonly ShopifyService _shopifyService;
        //private readonly SupplierServices _supplierServices;
        //private readonly CategoryService _categoryServices;
        //public ShopifyController(SupplierServices supplierSetrvices, CategoryService categoryServices)
        //{
        //    _supplierServices = supplierSetrvices;
        //    _categoryServices = categoryServices;
        //    // You can replace with config-based token/domain loading
        //    _shopifyService = new ShopifyService(
        //        MarketplaceAuthSettings.Shopify.StoreName,
        //        MarketplaceAuthSettings.Shopify.ApiToken,
        //        _supplierServices, categoryServices
        //    );
        //}

        //// GET: api/shopify/products
        //[HttpGet("products")]
        //public async Task<IActionResult> GetAllProducts()
        //{
        //    var (products, vendors) = await _shopifyService.GetAllProductsAsync();
        //    return Ok(new { products, vendors });
        //}

        //// GET: api/shopify/orders
        //[HttpGet("orders")]
        //public async Task<IActionResult> GetAllOrders()
        //{
        //    var orders = await _shopifyService.GetAllOrdersAsync();
        //    return Ok(orders);
        //}

        //// GET: api/shopify/customers
        //[HttpGet("customers")]
        //public async Task<IActionResult> GetAllCustomers()
        //{
        //    var customers = await _shopifyService.GetAllCustomersAsync();
        //    return Ok(customers);
        //}

        //// POST: api/shopify/products
        //[HttpPost("products")]
        //public async Task<IActionResult> CreateProduct([FromBody] ProductDTO product)
        //{
        //    var (success, result, error) = await _shopifyService.CreateShopifyProductAsync(product);
        //    if (!success)
        //        return BadRequest(error);
        //    return Ok(result);
        //}

        //// PUT: api/shopify/products/{productId}
        //[HttpPut("products/{productId}")]
        //public async Task<IActionResult> UpdateProduct(long productId, [FromBody] ProductDTO product)
        //{
        //    var (success, result, error) = await _shopifyService.UpdateShopifyProductAsync(productId, product);
        //    if (!success)
        //        return BadRequest(error);
        //    return Ok(result);
        //}

        //// POST: api/shopify/customers
        //[HttpPost("customers")]
        //public async Task<IActionResult> CreateCustomer([FromBody] CustomerDTO customer)
        //{
        //    var (success, shopifyId, error) = await _shopifyService.CreateCustomerInShopifyAsync(customer);
        //    if (!success)
        //        return BadRequest(error);
        //    return Ok(new { shopifyCustomerId = shopifyId });
        //}

        //// PUT: api/shopify/customers
        //[HttpPut("customers")]
        //public async Task<IActionResult> UpdateCustomer([FromBody] CustomerDTO customer)
        //{
        //    var (success, error) = await _shopifyService.UpdateCustomerInShopifyAsync(customer);
        //    if (!success)
        //        return BadRequest(error);
        //    return Ok("Customer updated successfully");
        //}

        //// DELETE: api/shopify/customers/{shopifyCustomerId}
        //[HttpDelete("customers/{shopifyCustomerId}")]
        //public async Task<IActionResult> DeleteCustomer(string shopifyCustomerId)
        //{
        //    var (success, error) = await _shopifyService.DeleteCustomerInShopifyAsync(shopifyCustomerId);
        //    if (!success)
        //        return BadRequest(error);
        //    return Ok("Customer deleted successfully");
        //}

        //// GET: api/shopify/collections
        //[HttpGet("collections")]
        //public async Task<IActionResult> GetCollections()
        //{
        //    var collections = await _shopifyService.FetchShopifyCollectionsAsync();
        //    return Ok(collections);
        //}
    }
}
