using DotnetAPI.Models;

namespace DotnetAPI.Data
{
    
    public class UserRepository : IUserRepository
    {
            
        DataContextEF _eF;

        // Controller implementation
        public UserRepository(IConfiguration config)
        {
            _eF = new DataContextEF(config);
        }


        public bool SaveChanges()
        {
            return _eF.SaveChanges() > 0;
        }

        public void AddEntity<T>(T entityToAdd) 
        {
            if (entityToAdd != null)
            {
                _eF.Add(entityToAdd);
            }
        }

        public void RemoveEntity<T>(T entityToRemove) 
        {
            if (entityToRemove != null)
            {
                _eF.Remove(entityToRemove);
            }
        }
     
        public IEnumerable<User> GetUsers()
        {
            IEnumerable<User> users = _eF.Users.ToList<User>();
            return users;
        }

    public User GetSingleUser(int userId)
    {
        User? user = _eF.Users
        .Where(u => u.UserId == userId)
        .FirstOrDefault();

        if (user != null)
        {
            return user;
        }
        throw new Exception("User not found");
    }
        
    public UserSalary GetSingleUserSalary(int userId)
    {
        UserSalary? userSalary = _eF.UserSalary
        .Where(us => us.UserId == userId)
        .FirstOrDefault();

        if (userSalary != null)
        {
            return userSalary;
        }
        throw new Exception("User salary not found");
    }
        
    public UserJobInfo GetSingleUserJobInfo(int userId)
    {
        UserJobInfo? userJobInfo = _eF.UserJobInfo
        .Where(uj => uj.UserId == userId)
        .FirstOrDefault();

        if (userJobInfo != null)
        {
            return userJobInfo;
        }
        throw new Exception("User job info not found");
    }
        



    }
}

