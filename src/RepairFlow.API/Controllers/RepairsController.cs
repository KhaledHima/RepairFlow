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

        [HttpPost("{id:int}/start-repair")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<RepairDto>> StartRepair(int id, CancellationToken ct)
    => Ok(await _service.StartRepairAsync(id, ct));

        [HttpPost("{id:int}/send-to-testing")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<RepairDto>> SendToTesting(int id, CancellationToken ct)
            => Ok(await _service.SendToTestingAsync(id, ct));

        [HttpPost("{id:int}/complete-testing")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<RepairDto>> CompleteTesting(int id, CompleteTestingDto dto, CancellationToken ct)
            => Ok(await _service.CompleteTestingAsync(id, dto, ct));

        [HttpPost("{id:int}/delays")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<RepairDto>> LogDelay(int id, LogDelayDto dto, CancellationToken ct)
            => Ok(await _service.LogDelayAsync(id, dto, ct));

        [HttpPost("{id:int}/diagnoses")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<ActionResult<DiagnosisDto>> AddDiagnosis(int id, CreateDiagnosisDto dto, CancellationToken ct)
        {
            var created = await _service.AddDiagnosisAsync(id, dto, ct);
            return CreatedAtAction(nameof(GetDiagnoses), new { id }, created);
        }

        [HttpGet("{id:int}/diagnoses")]
        [Authorize(Roles = "Admin,Manager,Receptionist,Technician")]
        public async Task<ActionResult<List<DiagnosisDto>>> GetDiagnoses(int id, CancellationToken ct)
            => Ok(await _service.GetDiagnosesAsync(id, ct));

        [HttpPost("{id:int}/hand-over")]
        [Authorize(Roles = "Admin,Manager,Receptionist")]
        public async Task<ActionResult<RepairDto>> HandOver(int id, CancellationToken ct)
            => Ok(await _service.HandOverAsync(id, ct));

        [HttpPost("{id:int}/cancel")]
        [Authorize(Roles = "Admin,Manager,Receptionist,Customer")]
        public async Task<ActionResult<RepairDto>> Cancel(int id, CancelRepairDto dto, CancellationToken ct)
            => Ok(await _service.CancelAsync(id, dto, ct));

        [HttpGet("{id:int}/history")]
        public async Task<ActionResult<List<RepairHistoryEntryDto>>> GetHistory(int id, CancellationToken ct)
            => Ok(await _service.GetHistoryAsync(id, ct));
    }
}
