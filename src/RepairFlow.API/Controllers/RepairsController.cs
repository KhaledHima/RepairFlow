using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepairFlow.Application.DTOs.Repairs;
using RepairFlow.Application.Interfaces;

namespace RepairFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RepairsController : ControllerBase
    {
        private readonly IRepairService _service;
        public RepairsController(IRepairService service) => _service = service;

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Receptionist")]
        public async Task<ActionResult<RepairDto>> Create(CreateRepairDto dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("{id:int}/assign")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<RepairDto>> Assign(int id, AssignTechnicianDto dto, CancellationToken ct)
            => Ok(await _service.AssignTechnicianAsync(id, dto, ct));

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Receptionist,Technician")]
        public async Task<ActionResult<RepairDto>> GetById(int id, CancellationToken ct)
        {
            var r = await _service.GetByIdAsync(id, ct);
            return r is null ? NotFound() : Ok(r);
        }
    }
}
