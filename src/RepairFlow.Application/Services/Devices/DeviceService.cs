using RepairFlow.Application.DTOs.Devices;
using RepairFlow.Application.Exceptions;
using RepairFlow.Application.Interfaces;
using RepairFlow.Domain.Entities;

namespace RepairFlow.Application.Services.Devices;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _repo;
    public DeviceService(IDeviceRepository repo) => _repo = repo;

    public async Task<DeviceDto> CreateAsync(CreateDeviceDto dto, CancellationToken ct)
    {
        if (!await _repo.CustomerExistsAsync(dto.CustomerId, ct))
            throw new NotFoundException($"Customer {dto.CustomerId} was not found.");

        if (!await _repo.DeviceTypeExistsAsync(dto.DeviceTypeId, ct))
            throw new NotFoundException($"Device type {dto.DeviceTypeId} was not found.");

        if (!string.IsNullOrWhiteSpace(dto.SerialNumber) &&
            await _repo.SerialNumberExistsAsync(dto.SerialNumber, ct))
            throw new BusinessRuleException("A device with this serial number is already registered.");

        var device = new Device
        {
            CustomerId = dto.CustomerId,
            DeviceTypeId = dto.DeviceTypeId,
            Brand = dto.Brand,
            Model = dto.Model,
            SerialNumber = dto.SerialNumber
        };

        await _repo.AddAsync(device, ct);
        await _repo.SaveChangesAsync(ct);

        var saved = await _repo.GetByIdAsync(device.Id, ct);
        return Map(saved!);
    }

    public async Task<DeviceDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var d = await _repo.GetByIdAsync(id, ct);
        return d is null ? null : Map(d);
    }

    public async Task<List<DeviceDto>> GetByCustomerAsync(int customerId, CancellationToken ct)
    {
        var devices = await _repo.GetByCustomerIdAsync(customerId, ct);
        return devices.Select(Map).ToList();
    }

    private static DeviceDto Map(Device d) => new()
    {
        Id = d.Id,
        CustomerId = d.CustomerId,
        DeviceType = d.DeviceType.Name,
        Brand = d.Brand,
        Model = d.Model,
        SerialNumber = d.SerialNumber
    };
}