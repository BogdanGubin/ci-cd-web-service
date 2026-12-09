using Microsoft.AspNetCore.Http.HttpResults;
using WebApplication1.models;



namespace WebApplication1.Service
{
    public class UserService
    {
        private Dictionary<int, User> USER = new();
        private int Count = 0;

        public Task<Dictionary<int, User>> GetUsers()
        {
            return Task.FromResult(USER);
        }

        public Task<User?> GetUserID(int id)
        {
            return Task.FromResult(USER.GetValueOrDefault(id));
        }

        public Task<User?> AddUser(User user)
        {
            USER.Add(Count++, user);
            return Task.FromResult(user);
        }

        public Task<User?> DeleteUser(int id)
        {
            var user = USER.GetValueOrDefault(id);

            if (user is not null)
            {
                USER.Remove(id);
            }

            return Task.FromResult(user);
        }

        public Task<User?> PutUser(int id, User user)
        {
            if (!USER.ContainsKey(id))
            {
                return Task.FromResult<User?>(null);
            }

            USER[id] = user;
            return Task.FromResult<User?>(user);
        }
    }
}
