using Microsoft.AspNetCore.Mvc;
using GestorBoletos.Application.Services;

namespace GestorBoletos.Controllers;

[ApiController]
[Route("customers")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _service;

    public CustomersController(CustomerService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name, string document)
    {
        await _service.Create(name, document);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _service.GetAll();
        return Ok(customers);
    }
}