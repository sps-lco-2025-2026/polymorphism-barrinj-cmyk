namespace Work.Lib;

public class Student : Person
{
    public string year { get; set; }

    public Student(string firstname, string lastname, string email, string dob, int year) : base(firstname, lastname, email, dob)
    {
        this.year = year.ToString();
    }

    public Student(string firstname, string lastname, string dob, int year) : base(firstname, lastname, dob)
    {
        this.year = year.ToString();
    }

    public Student (string firstname, string lastname, string dob) : base(firstname, lastname, dob)
    {
        this.year = CalculateYear();
    }

      public Student (string firstname, string lastname, string email, string dob) : base(firstname, lastname, email, dob)
    {
        this.year = CalculateYear();
    }

    private string CalculateYear()
    {
        DateTime dobDateTime = DateTime.Parse(Dob);
        int age = DateTime.Now.Year - dobDateTime.Year;
        return (dobDateTime.Year + 18).ToString();
    }

    public override string username()
    { //add year to username
        return $"{FirstName.ToLower()}.{LastName.ToLower()}{year}";
    }
    public override string ToString()
    {
        return $"Name: {FirstName} {LastName}, Email: {Email}, Dob: {Dob}, Year: {year}";
    }


}