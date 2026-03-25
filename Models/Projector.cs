using APBD_Cw2_s33218.Enums;
namespace APBD_Cw2_s33218.Models;

public class Projector(string name, bool hd, string color) : Equipment(name, EquipmentType.Projector)
{
    public bool IsHd { get; } = hd;
    public string Color { get; } = color;
}