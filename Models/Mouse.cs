using APBD_Cw2_s33218.Enums;
namespace APBD_Cw2_s33218.Models;

public class Mouse(string name, bool wireLess, int dpi) : Equipment(name, EquipmentType.Mouse)
{
    public bool WireLess { get; } = wireLess;
    public int DPI { get; } = dpi;
}