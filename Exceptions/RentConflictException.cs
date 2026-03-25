namespace APBD_Cw2_s33218.Exceptions;

public class RentConflictException(int equipmentId, DateTime from , DateTime to)
    :  Exception($"Equipment {equipmentId} is rented {from} to {to}");