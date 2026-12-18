using GearKeeper.Core.DTOs;
using GearKeeper.Core.Interfaces;
using GearKeeper.Core.Models.Equipment;

namespace GearKeeper.Core.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _repository;

    public EquipmentService(IEquipmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EquipmentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var equipment = await _repository.GetAllAsync(cancellationToken);
        return equipment.Select(ToResponse).ToList();
    }

    public async Task<EquipmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var equipment = await _repository.GetByIdAsync(id, cancellationToken);
        return equipment is null ? null : ToResponse(equipment);
    }

    public async Task<EquipmentResponse> CreateAsync(CreateEquipmentRequest request, CancellationToken cancellationToken)
    {
        var equipment = new Equipment
        {
            Name = request.Name,
            Description = request.Description,
            Condition = request.Condition
        };

        await _repository.AddAsync(equipment, cancellationToken);
        return ToResponse(equipment);
    }

    public async Task<EquipmentResponse?> UpdateAsync(int id, UpdateEquipmentRequest request, CancellationToken cancellationToken)
    {
        var equipment = await _repository.GetByIdAsync(id, cancellationToken);
        if (equipment is null)
        {
            return null;
        }

        equipment.Name = request.Name;
        equipment.Description = request.Description;
        equipment.Condition = request.Condition;

        await _repository.SaveChangesAsync(cancellationToken);
        return ToResponse(equipment);
    }

    private static EquipmentResponse ToResponse(Equipment equipment) =>
        new(equipment.Id, equipment.Name, equipment.Description, equipment.Condition);
}