using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public UserService()
    {
        // Pre-seed with sample users
        _users.Add(new User
        {
            Id = _nextId++,
            FirstName = "John",
            LastName = "Smith",
            Email = "john.smith@techhive.com",
            Department = "HR",
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        });

        _users.Add(new User
        {
            Id = _nextId++,
            FirstName = "Sarah",
            LastName = "Johnson",
            Email = "sarah.johnson@techhive.com",
            Department = "IT",
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        });

        _users.Add(new User
        {
            Id = _nextId++,
            FirstName = "Michael",
            LastName = "Brown",
            Email = "michael.brown@techhive.com",
            Department = "Finance",
            Role = "Viewer",
            CreatedAt = DateTime.UtcNow
        });
    }

    public IEnumerable<User> GetAll(int page = 1, int pageSize = 20)
    {
        return _users.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public User? GetById(int id)
    {
        // Null-safe: FirstOrDefault returns null if not found, no dereference risk
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public User? Create(User user)
    {
        // Duplicate email guard
        if (_users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return null; // Signal duplicate email to controller
        }

        user.Id = _nextId++;
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
        return user;
    }

    public User? Update(int id, User updatedUser)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return null;
        }

        // Duplicate email guard (excluding current user)
        bool emailTaken = _users.Any(u =>
            u.Id != id &&
            u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase));
        if (emailTaken)
        {
            throw new InvalidOperationException("Email already in use.");
        }

        user.FirstName = updatedUser.FirstName;
        user.LastName = updatedUser.LastName;
        user.Email = updatedUser.Email;
        user.Department = updatedUser.Department;
        user.Role = updatedUser.Role;

        return user;
    }

    public bool Delete(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return false;
        }

        _users.Remove(user);
        return true;
    }
}
