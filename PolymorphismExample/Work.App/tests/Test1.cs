namespace Tests;

using System.Net.NetworkInformation;
using Work.Lib;
[TestClass]
public sealed class Tests
{
    [TestMethod]
    public void Persons()
    {
        Person p1 = new Person("John", "Doe", "john.doe@example.com", "01/01/2000");
        Assert.AreEqual("John", p1.FirstName);
        Assert.AreEqual("Doe", p1.LastName);
        Assert.AreEqual("john.doe@example.com", p1.Email);
        Assert.AreEqual("01/01/2000", p1.Dob);
        Assert.IsTrue(p1.isAdult());
        Assert.IsTrue(p1.isValidData());
        Person p2 = new Person("Jane", "Smith", "15/08/2010");
        Assert.AreEqual("Jane", p2.FirstName);
        Assert.AreEqual("Smith", p2.LastName);
        Assert.AreEqual("", p2.Email);
        Assert.AreEqual("15/08/2010", p2.Dob);
        Assert.IsFalse(p2.isAdult());
        Assert.IsTrue(p2.isValidData());
    }

    [TestMethod]
    public void Students()
    {
        Student s1 = new Student("Alice", "Johnson", "alicejohnson@example.com", "01/01/2000", 2018);
        Assert.AreEqual("Alice", s1.FirstName);
        Assert.AreEqual("Johnson", s1.LastName);
        Assert.AreEqual("alicejohnson@example.com", s1.Email);
        Assert.AreEqual("01/01/2000", s1.Dob);
        Assert.IsTrue(s1.isAdult());
        Assert.IsTrue(s1.isValidData());
        Assert.AreEqual("2018", s1.year);
        Student s2 = new Student("Bob", "Smith", "15/08/2010");
        Assert.AreEqual("Bob", s2.FirstName);
        Assert.AreEqual("Smith", s2.LastName);
        Assert.AreEqual("", s2.Email);
        Assert.AreEqual("15/08/2010", s2.Dob);
        Assert.IsFalse(s2.isAdult());
        Assert.IsTrue(s2.isValidData());
        Assert.AreEqual(2028, int.Parse(s2.year));
    }

    [TestMethod]
    public void Teachers()
    {
        Teacher t1 = new Teacher("Erica", "Brown", "erica.brown@example.com", "01/01/1980", "Maths");
        Assert.AreEqual("Erica", t1.FirstName);
        Assert.AreEqual("Brown", t1.LastName);
        Assert.AreEqual("erica.brown@example.com", t1.Email);
        Assert.AreEqual("01/01/1980", t1.Dob);
        Assert.IsTrue(t1.isAdult());
        Assert.IsTrue(t1.isValidData());
        Assert.AreEqual("Maths", t1.subject);
        Teacher t2 = new Teacher("David", "Wilson", "15/08/1990", "History");
        Assert.AreEqual("David", t2.FirstName);
        Assert.AreEqual("Wilson", t2.LastName);
        Assert.AreEqual("", t2.Email);
        Assert.AreEqual("15/08/1990", t2.Dob);
        Assert.IsTrue(t2.isAdult());
        Assert.IsTrue(t2.isValidData());
        Assert.AreEqual("History", t2.subject);
    }
}
