namespace APBD_Cw2_s33218.Models;

public class Rent(Equipment equipment, User user, DateTime from, DateTime to)
{
    private static int _nextId = 1;
    
    public int Id { get; } = _nextId++;
    public Equipment Equipment { get; } =  equipment;
    public User User { get; } =   user;
    public DateTime From { get; } = from >= to ? throw new ArgumentException("Invalid date") : from;
    public DateTime To { get; } = to;
    public int RentDays { get; } = to.Day - from.Day;
    public decimal Penalty { get; set; }
    public bool Expired => Penalty > 0;
    public bool IsEnd { get; set; } = false;
}