using APBD_Cw2_s33218.Enums;

namespace APBD_Cw2_s33218.Models;

public class Employee(string fName, string lName) : User(fName, lName, UserType.Employee)
{
    public override int GetMaxRent() => 5;
}