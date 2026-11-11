using Microsoft.AspNetCore.Http;
using RepairFlow.Application.DTOs.Customers;
using Microsoft.AspNetCore.Mvc;
using RepairFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RepairFlow.API.Controllers
{

    [Route("api/Customers")]
    [ApiController]
    [Authorize(Roles = "Admin,Manager,Receptionist")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpPost("Create")]
         public async Task<ActionResult<CustomerDto>> Create(CreateCustomerDto dto, CancellationToken ct)
        {
            var created = await _customerService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("GetById/{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id, CancellationToken ct)
        {
            var customer = await _customerService.GetByIdAsync(id, ct);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<CustomerDto>>>GetAll(CancellationToken ct)
        {
            var customers = await _customerService.GetAllAsync(ct);
            return Ok(customers);
        }

        [HttpPost("{id:int}/portal-account")]
        public async Task<IActionResult> CreatePortalAccount(int id, CreatePortalAccountDto dto, CancellationToken ct)
        {
            await _customerService.LinkPortalAccountAsync(id, dto, ct);
            return NoContent();
        }
    }
}
