using System.Security.Cryptography;

public class Admin : IUser
{
    public string name { get; set; }
    public int age { get; set; }
    public int socialSecurityNumber { get; set; }
    public Admin(string name, int age, int socialSecurityNumber )
    {
        this.name = name;
        this.age = age;
        this.socialSecurityNumber = socialSecurityNumber;

    }

    public void View() //has to return a user which is choosen by the admin
    {
        
    }

    public void Create() //has to create a new user 
    {
        
    }

    public void Delete() //delete users and media
    {
        
    }

    public void UpdateInfo() //update user information
    {
        
    }

}