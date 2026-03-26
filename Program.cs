using APBD_Cw2_s33218.Models;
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

rent.AddRent(u1, e1, new DateTime(2020, 01, 01), new DateTime(2020, 01, 15));
rent.AddRent(u2, e2, new DateTime(2020, 01, 01), new DateTime(2020, 01, 15));
Console.WriteLine("Test wyporzyczenia sprzetu 2 osobom w tym samy czasie");
//rent.AddRent(u2, e1, new DateTime(2020, 01, 01), new DateTime(2020, 01, 15));
Console.WriteLine("Sprawdzenie limitu wyporzyczania ");
rent.AddRent(u2, e3, new DateTime(2020, 01, 01), new DateTime(2020, 01, 15));
rent.AddRent(u2, e4, new DateTime(2020, 01, 01), new DateTime(2020, 01, 15));
//rent.AddRent(u2, e1, new DateTime(2020, 01, 01), new DateTime(2020, 01, 15));

rent.Return(1, new DateTime(2020, 05, 01));
  


    rent.CreateRaport();

