using APBD_Cw2_s33218.Models;

namespace APBD_Cw2_s33218.Services.Rents;

public interface IRentService
{
    public void AddRent(User user, Equipment equipment, DateTime fromDate, DateTime to);
    public void Return(int rentId, DateTime dateTime);
    public void SetPenalty(int rentId, DateTime dateTime);
    public List<Rent> GetUserRents(User user);
    public List<Rent> GetExpiredRents();
    public void CreateRaport();
}