using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IEnumerable<User> GetAll(int page = 1, int pageSize = 20);
    User? GetById(int id);
    User? Create(User user);
    User? Update(int id, User updatedUser);
    bool Delete(int id);
}
