namespace Work.Lib;

public class Teacher : Person
{
    public string subject {get; set;}
    public Teacher(string firstname, string lastname, string email, string dob, string subject) : base(firstname, lastname, email, dob)
    {
        this.subject = subject;
    }
    public Teacher(string firstname, string lastname, string dob, string subject) : base(firstname, lastname, dob)
    {
        this.subject = subject;
    }

    public override string username()
    { 
        return $"{FirstName.ToLower()}.{LastName.ToLower()}.{subject.ToLower()}";
    }
    public override string ToString()
    {
        return $"Name: {FirstName} {LastName}, Email: {Email}, Dob: {Dob}, Subject: {subject}";
    }
}