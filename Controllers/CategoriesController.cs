using Microsoft.AspNetCore.Mvc;
using SpendlyraApi.Repositories.Models;
using SpendlyraApi.Services;

namespace SpendlyraApi.Controllers;

[ApiController]
[Route("categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    // GET /categories
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET /categories/3
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var category = _service.GetById(id);
        if (category == null)
            return NotFound(new { message = "Category not found." });

        return Ok(category);
    }

    // GET /categories/3/budget/2026/9
    // How much of the monthly budget was already used.
    [HttpGet("{id:int}/budget/{year:int}/{month:int}")]
    public IActionResult GetBudget(int id, int year, int month)
    {
        if (month < 1 || month > 12)
            return BadRequest(new { message = "Invalid month." });

        // The year is checked like the month: both come from the
        // route and both can arrive as anything.
        if (year < 2000 || year > 2100)
            return BadRequest(new { message = "Invalid year." });

        var report = _service.GetBudget(id, year, month);

        if (report == null)
            return NotFound(new { message = "Category not found." });

        return Ok(report);
    }

    // POST /categories
    [HttpPost]
    public IActionResult Create([FromBody] CategoryModel category)
    {
        var created = _service.Create(category, out string error);

        if (created == null)
            return BadRequest(new { message = error });

        return Created("/categories/" + created.Id, created);
    }

    // PUT /categories/3
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] CategoryModel category)
    {
        if (_service.GetById(id) == null)
            return NotFound(new { message = "Category not found." });

        var updated = _service.Update(id, category, out string error);

        if (updated == null)
            return BadRequest(new { message = error });

        return Ok(updated);
    }

    // DELETE /categories/3
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (_service.GetById(id) == null)
            return NotFound(new { message = "Category not found." });

        // Exists but is still in use: that is not a 404, it is a
        // refusal with a reason.
        if (_service.Delete(id, out string error) == false)
            return BadRequest(new { message = error });

        return NoContent();
    }
}
