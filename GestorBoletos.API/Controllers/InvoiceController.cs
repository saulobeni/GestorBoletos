using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly CreateInvoiceUseCase _createInvoiceUseCase;
    private readonly PayInvoiceUseCase _payInvoiceUseCase;

    public InvoiceController(
        CreateInvoiceUseCase createInvoiceUseCase,
        PayInvoiceUseCase payInvoiceUseCase)
    {
        _createInvoiceUseCase = createInvoiceUseCase;
        _payInvoiceUseCase = payInvoiceUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInvoiceDto dto)
    {
        await _createInvoiceUseCase.Execute(dto);
        return Ok("Invoice created");
    }

    [HttpPost("{id}/pay")]
    public async Task<IActionResult> Pay(Guid id, PayInvoiceDto dto)
    {
        dto.InvoiceId = id;

        await _payInvoiceUseCase.Execute(dto);

        return Ok("Invoice paid");
    }
}
