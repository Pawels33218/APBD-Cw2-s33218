namespace APBD_Cw2_s33218.Exceptions;

public class TooManyRentsException(int userId)
    : Exception($"Too Many rents for user {userId}");