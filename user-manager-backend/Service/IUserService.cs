using user_manager_backend.Models;
namespace user_manager_backend.Service

{
    public interface IUserService
    {
        public List<User> GetUsers(string? name);
        public void CreateUser(User user);
        public void UpdateUser(User user);
        public void DeleteUser(int id);
        public User? GetUserById(int id);


    }
}
