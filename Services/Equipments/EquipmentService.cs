using APBD_Cw2_s33218.Enums;
using APBD_Cw2_s33218.Exceptions;
using APBD_Cw2_s33218.Models;
namespace APBD_Cw2_s33218.Services.Equipments;

public class EquipmentService : IEquipmentService
{
    private readonly List<Equipment> _equipments = [];

    public void AddEquipment(Equipment equipment)
    {
        equipment.EquipmentStatus = EquipmentStatus.Unavailable;
        _equipments.Add(equipment);
    }

    public Equipment GetEquipment(int equipmentId)
    {
        return _equipments.FirstOrDefault(x => x.Id == equipmentId)
               ?? throw new EquipmentNotFoundException(equipmentId);
    }

    public List<Equipment> GetAllEquipments()
    {
        return _equipments;
    }

    public List<Equipment> GetEquipmentsByType(EquipmentType type)
    {
        return _equipments.Where(x => x.EquipmentType == type).ToList();
    }

    public List<Equipment> GetAvailableEquipments()
    {
        return _equipments.Where(x => x.EquipmentStatus == EquipmentStatus.Available).ToList();
    }

    public void SetAvailable(int equipmentId)
    {
        GetEquipment(equipmentId).EquipmentStatus = EquipmentStatus.Available;
    }

    public void SetUnavailable(int equipmentId)
    {
        GetEquipment(equipmentId).EquipmentStatus = EquipmentStatus.Unavailable;
    }

    public void DamagedEquipment(int equipmentId)
    {
        if (GetEquipment(equipmentId).Damaged)
        {
            GetEquipment(equipmentId).EquipmentStatus = EquipmentStatus.Unavailable;
        }else
        {
            Console.WriteLine($"Equipment with id {equipmentId} is fine");
        }
    }
}