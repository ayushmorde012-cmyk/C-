using System;
namespace UserClass;  
// export
public class User
{
    // By default the variables are private
    int id;
    String name;
    String email;
    String password;
    String address;
    double rating;
    //  public int id
    // {
    //     get{return id;}
    //     set{id=value}
    
    // } getter & Setter

    public User(int id,String name,String email,String password,String address,double rating)
    {
       this.id=id;
       this.name=name;
       this.email=email;
       this.password=password;
       this.address=address;
       this.rating=rating; 
    }
    public void Accept()
    {
        Console.WriteLine("Enter the id:");
        id=int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the Name:");
        name=Console.ReadLine();

        Console.WriteLine("Enter the email:");
        email=Console.ReadLine();

        Console.WriteLine("Enter the Password:");
        password=Console.ReadLine();

        Console.WriteLine("Enter the address:");
        address=Console.ReadLine();

        Console.WriteLine("Enter the rating:");
        rating=double.Parse(Console.ReadLine());
        
    }
    public void Display()
    {
        Console.WriteLine("ID:" +id);
        Console.WriteLine("e-mail:" +email);
        Console.WriteLine("Password:" +password);
        Console.WriteLine("Address:" +address);
        Console.WriteLine("Rating:" +rating);
    }



}