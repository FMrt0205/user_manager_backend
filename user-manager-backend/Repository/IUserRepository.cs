
using user_manager_backend.Data;
using user_manager_backend.Models;


namespace user_manager_backend.Repository


{
    
    public interface IUserRepository
    {
        public List<User> GetUsers();
        public User GetUserByID(int userId);
        public void CreateUser(User user);
        public void DeleteUser(int userID);
        public void UpdateUser(User user);


    }
}
