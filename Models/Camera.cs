using APBD_Cw2_s33218.Enums;
namespace APBD_Cw2_s33218.Models;

public class Camera(string name, int iso, string frame) : Equipment(name, EquipmentType.Camera)
{
    public int Iso  { get; } = iso;
    public string Frame { get; } = frame;
}