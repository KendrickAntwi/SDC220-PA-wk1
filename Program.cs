/******************************************************************
 * Name: Kendrick Antwi
 * Date: 06/20/2026
 * Assignment: SDC220 Performance Assessment - Classes
 *
 * Main application class.
 * This program demonstrates the use of constructors, class methods,
 * and class properties using an Employee class. It creates two
 * Employee instances, displays their information, updates their
 * details, and displays the updated information.
 */
public class Program
{
    static void Main(string[] args)
    {
        //Print a header line
        Console.WriteLine("Kendrick Antwi - Week 1 PA Classes");

        //Create two Employee instances
        //Using an invalid salary (less than 1000) for employee 1
        Employee emp1 = new Employee("John", "Jones", 760.00);
        Employee emp2 = new Employee("Jane", "Jamison", 3100.00);

        //Print initial information for each employee
        Console.WriteLine("\nInitial information for each employee");

        Console.WriteLine("Name: {0} {1}", emp1.FirstName, emp1.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}", emp1.MonthlySalary);

        Console.WriteLine("\nName: {0} {1}", emp2.FirstName, emp2.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}", emp2.MonthlySalary);

        //Update employee information
        //Update last name of employee 1
        emp1.LastName = "Smith";

        //Update first name of employee 2
        emp2.FirstName = "Janey";

        //Update salary of both employees
        emp1.UpdateSalary(3500.00);
        emp2.UpdateSalary(4300.00);

        //Print updated information for each employee
        Console.WriteLine("\nUpdated information for each employee");

        Console.WriteLine("Name: {0} {1}", emp1.FirstName, emp1.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}", emp1.MonthlySalary);

        Console.WriteLine("\nName: {0} {1}", emp2.FirstName, emp2.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}", emp2.MonthlySalary);
    }
}