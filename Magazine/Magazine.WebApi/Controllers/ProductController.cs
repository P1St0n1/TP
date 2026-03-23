using Magazine.Core.Models;
using Magazine.Core.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Magazine.WebApi.Controllers
{
 
    /// Контроллер для работы с товарами
 
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

     
        /// Конструктор контроллера с внедрением зависимости
     
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

     
        /// Добавляет новый товар
     
        [HttpPost]
        public async Task<ActionResult<Product>> Add([FromBody] Product product)
        {
            try
            {
                var createdProduct = await _productService.AddAsync(product);
                return Ok(createdProduct);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Внутренняя ошибка сервера: {ex.Message}" });
            }
        }

     
        /// Удаляет товар по Id
     
        [HttpDelete("{id}")]
        public async Task<ActionResult<Product>> Remove(Guid id)
        {
            try
            {
                var removedProduct = await _productService.RemoveAsync(id);
                return Ok(removedProduct);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Внутренняя ошибка сервера: {ex.Message}" });
            }
        }

     
        /// Изменяет существующий товар
     
        [HttpPut]
        public async Task<ActionResult<Product>> Edit([FromBody] Product product)
        {
            try
            {
                var updatedProduct = await _productService.EditAsync(product);
                return Ok(updatedProduct);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Внутренняя ошибка сервера: {ex.Message}" });
            }
        }

     
        /// Ищет товар по Id
     
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(Guid id)
        {
            try
            {
                var product = await _productService.SearchAsync(id: id);

                if (product == null)
                {
                    return NotFound(new { message = "Товар не найден" });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Внутренняя ошибка сервера: {ex.Message}" });
            }
        }

     
        /// Ищет товар по названию
     
        [HttpGet("search")]
        public async Task<ActionResult<Product>> GetByName([FromQuery] string name)
        {
            try
            {
                var product = await _productService.SearchAsync(name: name);

                if (product == null)
                {
                    return NotFound(new { message = "Товар не найден" });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Внутренняя ошибка сервера: {ex.Message}" });
            }
        }
    }
}