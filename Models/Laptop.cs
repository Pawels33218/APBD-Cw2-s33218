using APBD_Cw2_s33218.Enums;
namespace APBD_Cw2_s33218.Models;

public class Laptop(string name, string cpu, int ram ) : Equipment(name,EquipmentType.Laptop)
{
    public string Cpu { get; } = cpu;
    public int Ram { get; } = ram;
}