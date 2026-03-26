using APBD_Cw2_s33218.Models;
using APBD_Cw2_s33218.Services;
using APBD_Cw2_s33218.Services.Equipments;
using APBD_Cw2_s33218.Services.Rents;
using APBD_Cw2_s33218.Services.Users;

var e1 = new Laptop("Dell", "Intel", 4);
var e2 = new Laptop("Macbook", "AMD", 64);
var e3 = new Mouse("Ryzer", true, 16000);
var e4 = new Camera("Canon", 123, "Hight");
var e5 = new Projector("Toshiba", false, "white");
var e6 = new Projector("Asus" , true, "black");
var u1 = new Employee("Adrian", "Koc");
var u2 = new Employee("Ewa", "Tama");
var u3 = new Employee("Kuba", "Kowalski");
var u4 = new Student("Jacek", "Placek");
var u5 = new Student("Cezary", "Jacobs");

IEquipmentService equipment = new EquipmentService();
equipment.AddEquipment(e1);
equipment.AddEquipment(e2);
equipment.AddEquipment(e3);
equipment.AddEquipment(e4);
equipment.AddEquipment(e5);

IUserService  user = new UserService();
user.AddUser(u1);
user.AddUser(u2);
user.AddUser(u3);
user.AddUser(u4);
user.AddUser(u5);

IRentService  rent = new RentService();


    Console.WriteLine("Test of limits: try to rent same equipment by two users");
    rent.AddRent(u3, e6, new DateTime(2025, 01, 01), new DateTime(2025, 02, 01));
    //rent.AddRent(u5, e1, new DateTime(2025, 01, 01), new DateTime(2025, 02, 01));

    Console.WriteLine("Test of limits: try to rent more than ");
    rent.AddRent(u5, e2, new DateTime(2025, 01, 20), new DateTime(2025, 02, 01));
    rent.AddRent(u5, e3, new DateTime(2025, 01, 11), new DateTime(2025, 03, 01));
    //rent.AddRent(u5, e4, new DateTime(2025, 01, 01), new DateTime(2025, 02, 01));
    
    Console.WriteLine("Test of limits: try to return");
    rent.Return(1, new DateTime(2025, 01, 06));
    rent.Return(2, new DateTime(2025, 05, 06));
    //rent.AddRent(u5, e4, new DateTime(2025, 01, 01), new DateTime(2025, 02, 01));
    rent.CreateRaport();

