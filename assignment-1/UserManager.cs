using System;
using System.Collections.Generic;
using System.Linq;

class User 
{
    public long Id { get; set; }
    public string UserName { get; set; }
}

class UserManager 
{
    private Dictionary<long, User> userMap;
    
    public UserManager(IEnumerable<User> allUsers) 
    {
        userMap = allUsers.ToDictionary(user => user.Id, user => user);
    }
    
    public User FindUser(long id) 
    {
        return userMap.TryGetValue(id, out User user) ? user : null;
    }
}

class Program 
{
    static void Main() 
    {
        var users = new List<User>
        {
            new User { Id = 1, UserName = "Somchai" },
            new User { Id = 2, UserName = "Somrak" },
            new User { Id = 3, UserName = "Somjai" }
        };
        
        var manager = new UserManager(users);
        
        var found = manager.FindUser(2);
        Console.WriteLine(found != null ? found.UserName : "Not found");
    }
}