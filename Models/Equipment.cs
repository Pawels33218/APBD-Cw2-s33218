using APBD_Cw2_s33218.Enums;

namespace APBD_Cw2_s33218.Models;

public abstract class Equipment(string name, EquipmentType equipmentType)
{
    private static int _nextId = 1;
    public int Id { get; } = _nextId++;
    public string Name { get; } =  name;
    public EquipmentType EquipmentType { get; } = equipmentType;
    public EquipmentStatus EquipmentStatus { get; set; } = EquipmentStatus.Available;
    public bool Damaged { get; set; } = false;
}