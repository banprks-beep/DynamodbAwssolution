using Amazon.DynamoDBv2.DataModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DynamodbAws.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IDynamoDBContext _context;
        public ProductsController(IDynamoDBContext context)
        {
            _context = context;
        }
        [HttpGet("{id}/{name}")]
        public async Task<IActionResult> Get(string id, string name)
        {
            var product = await _context.LoadAsync<Product>(id,name);
            if (product == null) { return NotFound(); }
            return Ok(product);

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.ScanAsync<Product>(new List<ScanCondition>()).GetRemainingAsync();
            return Ok(products);
        }
        [HttpPost]
        public async Task<IActionResult> Create (Product request)
        {
            var product = await _context.LoadAsync<Product> (request.Id, request.Name);
            if (product != null)  return BadRequest($"Id{request.Id} with Name{request.Name} already exist"); 
            await _context.SaveAsync(request);
            return Ok(product);

        }

        [HttpDelete("{id}/{name}")]
        public async Task<IActionResult> Delete(string id, string name)
        {
            var product = await _context.LoadAsync<Product>(id, name);
            if (product ==null) { return NotFound(); }
            await _context.DeleteAsync(product);
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(Product request)
        {
            var product = await _context.LoadAsync<Product>(request.Id, request.Name);
            if (product == null)  return NotFound();
            await _context.SaveAsync(request);
            return Ok(request);
        }
    }
}
