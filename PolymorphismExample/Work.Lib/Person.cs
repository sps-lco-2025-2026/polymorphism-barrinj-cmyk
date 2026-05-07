using System.Dynamic;
using System.Security.Cryptography;

namespace Work.Lib;

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Dob { get; set; }
    private int _age;

    public Person(string firstname, string lastname, string email, string dob)
    {
        FirstName = firstname;
        LastName = lastname;
        Email = email;
        Dob = dob;
        _age = CalculateAge();
    }

    internal int CalculateAge()
    {
        DateTime dobDateTime = DateTime.Parse(Dob);
        int age = DateTime.Now.Year - dobDateTime.Year;
        if (dobDateTime > DateTime.Now.AddYears(-age)) age--;
        return age;
    }
        public Person(string firstname, string lastname, string dob)
    {
        FirstName = firstname;
        LastName = lastname;
        Email = "";
        Dob = dob;
    }


    public override string ToString()
    {
        return $"Name: {FirstName} {LastName}, Email: {Email}, Dob: {Dob}";
    }

    public bool isAdult()
    {
        DateTime dobDateTime = DateTime.Parse(Dob);
        int age = DateTime.Now.Year - dobDateTime.Year;
        if (dobDateTime > DateTime.Now.AddYears(-age)) age--;
        return age >= 18;
    }

    internal bool isValidDob()
    {        
        DateTime dobDateTime;
        return DateTime.TryParse(Dob, out dobDateTime);
    }

    public bool isValidData()
    {
        return !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName) && isValidDob();
    }

    public bool isBirthday()
    {
        DateTime dobDateTime = DateTime.Parse(Dob);
        return dobDateTime.Month == DateTime.Now.Month && dobDateTime.Day == DateTime.Now.Day;
    }

    public string chineseSign()
    {
        DateTime dobDateTime = DateTime.Parse(Dob);
        int year = dobDateTime.Year;
        string[] signs = { "Monkey", "Rooster", "Dog", "Pig", "Rat", "Ox", "Tiger", "Rabbit", "Dragon", "Snake", "Horse", "Goat" };
        return signs[year % 12];
    }

    public virtual string username()
    { 
        DateTime dobDateTime = DateTime.Parse(Dob);
        return $"{FirstName.ToLower()}.{LastName.ToLower()}{dobDateTime:yyyyMMdd}";
    } 

}
