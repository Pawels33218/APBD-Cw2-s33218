using APBD_Cw2_s33218.Enums;

namespace APBD_Cw2_s33218.Models;

public abstract class User(string fName, string lName, UserType uType)
{
    private static int _nextId = 1;
    public int Id { get; } = _nextId++;
    public string FName { get; } =  fName;
    public string LName { get; } =  lName;
    public UserType UserType { get; } = uType;

    public abstract int GetMaxRent();
}