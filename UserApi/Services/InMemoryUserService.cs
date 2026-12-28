using UserApi.Models;

namespace UserApi.Services;

public sealed class InMemoryUserService : IUserService
{
    private readonly object _lock = new();
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User { Id = 1, Name = "Ada Lovelace", Email = "ada@example.com" },
        [2] = new User { Id = 2, Name = "Grace Hopper", Email = "grace@example.com" }
    };
    private int _nextId = 3;

    public IReadOnlyCollection<User> GetAll()
    {
        lock (_lock)
        {
            return _users.Values
                .Select(Clone)
                .OrderBy(user => user.Id)
                .ToArray();
        }
    }

    public User? GetById(int id)
    {
        lock (_lock)
        {
            return _users.TryGetValue(id, out var user) ? Clone(user) : null;
        }
    }

    public User Create(CreateUserRequest request)
    {
        lock (_lock)
        {
            var user = new User
            {
                Id = _nextId++,
                Name = request.Name.Trim(),
                Email = request.Email.Trim()
            };
            _users[user.Id] = user;
            return Clone(user);
        }
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        lock (_lock)
        {
            if (!_users.TryGetValue(id, out var user))
            {
                return null;
            }

            user.Name = request.Name.Trim();
            user.Email = request.Email.Trim();
            return Clone(user);
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _users.Remove(id);
        }
    }

    private static User Clone(User user)
    {
        return new User
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}
