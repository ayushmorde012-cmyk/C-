using hr;
using emp;
public class Program{
    public static void Main(string[] args){
        Employee emp1= new Employee();
        Employee emp2= new Employee(2,"Harshad",10000);
        emp1.showinfo();
        emp2.showinfo();
       
    //    inheritance
        Developer d = new Developer();
        d.Display();
        d.ShowRole();
    }
 }
