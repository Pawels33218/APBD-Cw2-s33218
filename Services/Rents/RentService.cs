using APBD_Cw2_s33218.Enums;
using APBD_Cw2_s33218.Exceptions;
using APBD_Cw2_s33218.Models;

namespace APBD_Cw2_s33218.Services.Rents;

public class RentService : IRentService
{
    private readonly List<Rent>  _rents = [];

    public void AddRent(User user, Equipment equipment, DateTime from, DateTime to)
    {
        if(equipment.EquipmentStatus != EquipmentStatus.Unavailable)
            throw new EquipmentUnavailableException(equipment.Id);
        int activeUserRent = _rents.Count(r => r.User == user);
        
        if(activeUserRent >= user.GetMaxRent())
            throw new TooManyRentsException(activeUserRent);
        bool rentalConflict = _rents.Any(r => r.Equipment == equipment);
        if (rentalConflict)
        {
            throw new RentConflictException(equipment.Id, from, to);
        }
        var newRent = new Rent(equipment, user, from, to);
        _rents.Add(newRent);
    }

    public void Return(int rentalId, DateTime dateTime)
    {
        var rent = _rents.FirstOrDefault(r => r.Id == rentalId);
        if(rent == null)
            throw new RentNotFoundException(rentalId);

        rent.Equipment.EquipmentStatus = EquipmentStatus.Available;
        SetPenalty(rentalId, dateTime);
        rent.IsEnd = true;
        
    }

    public void SetPenalty(int rentalId, DateTime dateTime)
    {
        var rent = _rents.FirstOrDefault(r => r.Id == rentalId);
        if(rent == null)
            throw new RentNotFoundException(rentalId);
        if (dateTime > rent.To)
        {
            var delay = (dateTime - rent.To).TotalDays;
            decimal penalty = (decimal)(2*delay);
            rent.Penalty = penalty;
            Console.WriteLine("Penalty: " + rent.Penalty);
        }
        else
        {
            Console.WriteLine("Great, you don't get any penalty");
        }
       
    }
    
    public List<Rent> GetUserRents(User user)
    {
        return _rents.Where(r => r.User == user).ToList();
    }
    public List<Rent> GetExpiredRents()
    {
        return _rents.Where(r => r.Expired).ToList();
    }

    public void CreateRaport()
    {
        Console.WriteLine("Raport");
        foreach (var rental in _rents)
        {
            Console.WriteLine($"id: {rental.Id} | " +
                              $"user: {rental.User.FName} {rental.User.LName}" +
                              $"equipment: {rental.Equipment.Id} - {rental.Equipment.EquipmentType}-{rental.Equipment.Name} | " +
                              $"Status: {rental.Equipment.EquipmentStatus} | " +
                              $"Rent days: {rental.RentDays.ToString()} | " +
                              $"extra penalty: {rental.Penalty} | " +
                              $"is ended?: {rental.IsEnd} |");
        }
    }
}