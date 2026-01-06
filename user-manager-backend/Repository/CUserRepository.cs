using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using user_manager_backend.Data;
using user_manager_backend.Models;


namespace user_manager_backend.Repository

{
    public class CUserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public CUserRepository(ApplicationDbContext context) 
        {
            this._context = context;
        }

        public void CreateUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void DeleteUser(int userID)
        {
            var user = _context.Users.Find(userID);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }


        }

        public User GetUserByID(int userId)
        {
            var user = _context.Users.FirstOrDefault(x => x.Id == userId);
            return user;
        }

        public List<User> GetUsers()
        {
            List<User> users = _context.Users.ToList();
            return users;
        }

        public void UpdateUser(User user)
        {
            _context.Entry(user).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}
