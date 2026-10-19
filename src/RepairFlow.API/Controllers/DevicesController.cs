using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairFlow.Application.DTOs.Devices;
using RepairFlow.Application.Interfaces;

namespace RepairFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager,Receptionist")]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _service;
    public DevicesController(IDeviceService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<DeviceDto>> Create(CreateDeviceDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceDto>> GetById(int id, CancellationToken ct)
    {
        var d = await _service.GetByIdAsync(id, ct);
        return d is null ? NotFound() : Ok(d);
    }

    [HttpGet("by-customer/{customerId:int}")]
    public async Task<ActionResult<List<DeviceDto>>> GetByCustomer(int customerId, CancellationToken ct)
        => Ok(await _service.GetByCustomerAsync(customerId, ct));
}