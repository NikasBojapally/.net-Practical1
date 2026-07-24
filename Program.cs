using System;
namespace student
{
internal class Program
{
static void Main(string[] args)
{
nikasstudents s = new nikasstudents();
s.Acceptstudentdetails();
s.CheckScholarshipEligible();
s.Display();
Console.ReadKey();
}
}
{
class nikasstudents
public int admno;
public string sname, stream;
public double per;
public double fees;
public bool IsScholarship;
const double Scholarship = 0.25;
// Constructor
public nikasstudents()
{
fees = 5000;
}
{
public void Acceptstudentdetails()
Console.Write("Enter Admission Number: ");
admno = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter Student Name: ");
sname = Console.ReadLine();
Console.Write("Enter Stream: ");
stream = Console.ReadLine();
Console.Write("Enter Percentage: ");
per = Convert.ToDouble(Console.ReadLine());
}
{
public void CheckScholarshipEligible()
if (per >= 75)
  {
IsScholarship = true;
fees = fees - (fees * Scholarship);
Eligible"));
}
{
else
IsScholarship = false;
}
}
{
public void Display()
Console.WriteLine(" \ nStudent Details");
Console .WriteLine("Admission No : " + admno);
Console.WriteLine("Name : " + sname);
Console.WriteLine("Stream : " + stream);
Console.WriteLine("Percentage : " + per);
Console.WriteLine("Scholarship : " + (IsScholarship ? "Eligible" : "Not
Console.WriteLine("Fees : " + fees);
}
}
}
