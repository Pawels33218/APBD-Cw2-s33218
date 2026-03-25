namespace APBD_Cw2_s33218.Exceptions;

public class RentNotFoundException(int rentalId)
    : Exception($"Rental with id {rentalId} not found");