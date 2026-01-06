using user_manager_backend.Models;
using user_manager_backend.Repository;
namespace user_manager_backend.Service
{
    public class CUserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public CUserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void CreateUser(User user)
        {
            _userRepository.CreateUser(user);
        }

        public void DeleteUser(int id)
        {
            _userRepository.DeleteUser(id);
        }

        public User? GetUserById(int id)
        {
           return _userRepository.GetUserByID(id);
        }

        public List<User> GetUsers(string? name)
        {
            List<User> users = _userRepository.GetUsers().ToList();
            if (!string.IsNullOrWhiteSpace(name)) {
                return  users.Where(u => u.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return users;
        }

        public void UpdateUser(User user)
        {
            _userRepository.UpdateUser(user);
        }
    }
}
