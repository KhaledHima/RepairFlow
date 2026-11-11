using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepairFlow.Application.DTOs.Estimates;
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
        private readonly IEstimateService _estimates;
        public RepairsController(IRepairService service, IEstimateService estimates) 
        {
            _service = service;
            _estimates = estimates;
        }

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
        [Authorize]
        public async Task<ActionResult<RepairDto>> GetById(int id, CancellationToken ct)
        {
            var r = await _service.GetByIdAsync(id, ct);
            return r is null ? NotFound() : Ok(r);
        }

        [HttpPost("{id:int}/start-diagnosis")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<RepairDto>> StartDiagnosis(int id, CancellationToken ct)
             => Ok(await _service.StartDiagnosisAsync(id, ct));


        [HttpPost("{id:int}/estimates")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<EstimateDto>> CreateEstimate(int id, CreateEstimateDto dto, CancellationToken ct)
        {
            var created = await _estimates.CreateAsync(id, dto, ct);
            return CreatedAtAction(nameof(GetEstimates), new { id }, created);
        }


        [HttpGet("{id:int}/estimates")]
        public async Task<ActionResult<List<EstimateDto>>> GetEstimates(int id, CancellationToken ct)
            => Ok(await _estimates.GetByRepairAsync(id, ct));


        [HttpPost("{id:int}/approve")]
        [Authorize(Roles = "Admin,Manager,Receptionist,Customer")]
        public async Task<ActionResult<EstimateDto>> Approve(int id, CancellationToken ct)
            => Ok(await _estimates.ApproveAsync(id, ct));


        [HttpPost("{id:int}/reject")]
        [Authorize(Roles = "Admin,Manager,Receptionist,Customer")]
        public async Task<ActionResult<EstimateDto>> Reject(int id, RejectEstimateDto dto, CancellationToken ct)
            => Ok(await _estimates.RejectAsync(id, dto, ct));


        [HttpPost("{id:int}/request-new-estimate")]
        [Authorize(Roles = "Admin,Manager,Receptionist,Customer")]
        public async Task<ActionResult<RepairDto>> RequestNewEstimate(int id, CancellationToken ct)
            => Ok(await _service.RequestNewEstimateAsync(id, ct));
    }
}
