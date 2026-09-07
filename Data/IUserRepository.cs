using DotnetAPI.Models;

namespace DotnetAPI.Data
{
    public interface IUserRepository
    {
        bool SaveChanges();
        void AddEntity<T>(T entityToAdd);
        void RemoveEntity<T>(T entityToRemove);
        public IEnumerable<User> GetUsers();
        public User GetSingleUser(int userId);
        public UserJobInfo GetSingleUserJobInfo(int userId);
        public UserSalary GetSingleUserSalary(int userId);




    }
}