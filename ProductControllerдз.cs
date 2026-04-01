using HomeworkServer.Model;
using HomeworkServer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HomeworkServer.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductController(ProductRepository repository) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        var products = repository.GetAll();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = repository.GetById(id);


        if (product == null)
        {
            return NotFound(new { Message = $"Продукт с ID {id} не найден" });
        }

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Product product)
    {
        repository.Add(product);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut]
    public IActionResult Update([FromBody] Product product)
    {

        var existingProduct = repository.GetById(product.Id);
        if (existingProduct == null)
        {
            return NotFound(new { Message = $"Невозможно обновить: продукт с ID {product.Id} не найден" });
        }

        repository.Update(product);
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = repository.GetById(id);
        if (product == null)
        {
            return NotFound(new { Message = $"Невозможно удалить: продукт с ID {id} не найден" });
        }

        repository.Delete(id);
        return NoContent(); 
    }

    [HttpDelete]
    public IActionResult DeleteAll()
    {
        repository.DeleteAll();
        return NoContent();
    }
}