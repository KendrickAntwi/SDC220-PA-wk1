/**************************
 * Name: Kendrick Antwi
 * Date: 06/20/2026
 * Assignment: SDC220 Performance Assessment - Classes
 *
 * Employee class.
 * This class represents an employee with a first name, last name,
 * and monthly salary. The monthly salary can only be set if the
 * provided value is greater than or equal to 1000.
 */
public class Employee
{
    //Public properties
    public string FirstName { get; set; }
    public string LastName { get; set; }

    //Monthly Salary - read-only publicly, private set
    public double MonthlySalary { get; private set; }

    //Constructor - initializes all variables
    //Only sets MonthlySalary if the provided salary is >= 1000
    public Employee(string firstName, string lastName, double monthlySalary)
    {
        FirstName = firstName;
        LastName = lastName;

        if (monthlySalary >= 1000)
        {
            MonthlySalary = monthlySalary;
        }
    }

    //Method to update the Monthly Salary
    //Only sets the salary if the provided value is >= 1000
    public void UpdateSalary(double monthlySalary)
    {
        if (monthlySalary >= 1000)
        {
            MonthlySalary = monthlySalary;
        }
    }
}