using APBD_Cw2_s33218.Enums;

namespace APBD_Cw2_s33218.Models;

public class Student(string fName, string lName) : User(fName, lName, UserType.Student)
{
    public override int GetMaxRent() => 2;
}