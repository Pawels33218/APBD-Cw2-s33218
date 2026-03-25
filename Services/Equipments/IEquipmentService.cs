using APBD_Cw2_s33218.Enums;
using APBD_Cw2_s33218.Models;

namespace APBD_Cw2_s33218.Services.Equipments;

public interface IEquipmentService
{
    public void AddEquipment(Equipment equipment);
    public Equipment GetEquipment(int id);
    public List<Equipment> GetAllEquipments();
    public List<Equipment> GetEquipmentsByType(EquipmentType equipmentType);
    public List<Equipment> GetAvailableEquipments();
    public void SetAvailable(int equipmentId);
    public void SetUnavailable(int equipmentId);
    public void DamagedEquipment(int equipmentId);
}