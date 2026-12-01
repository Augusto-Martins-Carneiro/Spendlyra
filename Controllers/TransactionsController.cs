using Microsoft.AspNetCore.Mvc;
using SpendlyraApi.Repositories.Models;
using SpendlyraApi.Services;

namespace SpendlyraApi.Controllers;

// Presentation layer: receives the HTTP request and returns the
// response. No business rule and no database access here.
[ApiController]
[Route("transactions")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _service;

    // Depends on the interface, never on the concrete class.
    public TransactionsController(ITransactionService service)
    {
        _service = service;
    }

    // GET /transactions
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());                                   // 200
    }

    // GET /transactions/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var transaction = _service.GetById(id);
        if (transaction == null)
            return NotFound(new { message = "Transaction not found." });  // 404

        return Ok(transaction);                                          // 200
    }

    // POST /transactions
    [HttpPost]
    public IActionResult Create([FromBody] TransactionModel transaction)
    {
        var created = _service.Create(transaction, out string error);

        if (created == null)
            return BadRequest(new { message = error });                   // 400

        // 201 with the Location header pointing at the new resource.
        return Created("/transactions/" + created.Id, created);
    }

    // PUT /transactions/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] TransactionModel transaction)
    {
        // Checked first so a missing id answers 404 and a broken
        // rule answers 400. Two different problems, two codes.
        if (_service.GetById(id) == null)
            return NotFound(new { message = "Transaction not found." });  // 404

        var updated = _service.Update(id, transaction, out string error);

        if (updated == null)
            return BadRequest(new { message = error });                   // 400

        return Ok(updated);                                              // 200
    }

    // DELETE /transactions/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
            return NotFound(new { message = "Transaction not found." });  // 404

        return NoContent();                                              // 204
    }
}
