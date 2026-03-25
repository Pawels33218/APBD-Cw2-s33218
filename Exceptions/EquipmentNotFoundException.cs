namespace APBD_Cw2_s33218.Exceptions;

public class EquipmentNotFoundException(int equipmentId)

    : Exception($"Equipment with id {equipmentId} not found");