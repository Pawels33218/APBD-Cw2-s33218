namespace APBD_Cw2_s33218.Exceptions;

public class EquipmentUnavailableException(int equipmentId)
    : Exception($"Equipment with id {equipmentId} is unavailable");