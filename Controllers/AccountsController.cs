using Microsoft.AspNetCore.Mvc;
using SpendlyraApi.Repositories.Models;
using SpendlyraApi.Services;

namespace SpendlyraApi.Controllers;

[ApiController]
[Route("accounts")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _service;

    public AccountsController(IAccountService service)
    {
        _service = service;
    }

    // GET /accounts
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET /accounts/2
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var account = _service.GetById(id);
        if (account == null)
            return NotFound(new { message = "Account not found." });

        return Ok(account);
    }

    // GET /accounts/2/balance
    // The balance is not a stored field: it is calculated on every call.
    [HttpGet("{id:int}/balance")]
    public IActionResult GetBalance(int id)
    {
        var balance = _service.GetBalance(id);
        if (balance == null)
            return NotFound(new { message = "Account not found." });

        return Ok(new { accountId = id, balance = balance });
    }

    // POST /accounts
    [HttpPost]
    public IActionResult Create([FromBody] AccountModel account)
    {
        var created = _service.Create(account, out string error);

        if (created == null)
            return BadRequest(new { message = error });

        return Created("/accounts/" + created.Id, created);
    }

    // PUT /accounts/2
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] AccountModel account)
    {
        if (_service.GetById(id) == null)
            return NotFound(new { message = "Account not found." });

        var updated = _service.Update(id, account, out string error);

        if (updated == null)
            return BadRequest(new { message = error });

        return Ok(updated);
    }

    // DELETE /accounts/2
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (_service.GetById(id) == null)
            return NotFound(new { message = "Account not found." });

        if (_service.Delete(id, out string error) == false)
            return BadRequest(new { message = error });

        return NoContent();
    }
}
