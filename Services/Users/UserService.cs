using APBD_Cw2_s33218.Models;

namespace APBD_Cw2_s33218.Services.Users;

public class UserService : IUserService
{
    private readonly List<User> _users = [];

    public void AddUser(User user)
    {
        _users.Add(user);
    }
}