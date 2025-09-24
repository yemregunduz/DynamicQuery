namespace DynamicQuery.Tests;

internal class TestEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public decimal Salary { get; set; }

    public TestEntity() { }

    public TestEntity(string name, string surname, int age, string email, bool isActive, decimal salary)
    {
        Name = name;
        Surname = surname;
        Age = age;
        Email = email;
        IsActive = isActive;
        Salary = salary;
    }

    public static List<TestEntity> Entities => new()
    {
        new("Alice", "Jolex", 20, "alice@example.com", true, 2500),
        new("Jane","Alledre", 22, "jane@example.com", true, 4000),
        new("John", "Kartaz", 25, "john@example.com", true, 5000),
        new("Johnny", "Mckenzie", 25, "johnny@example.com", false, 5500),
        new("Jack", "Sparrow", 30, "jack@example.com", true, 7000),
        new("Joan", "Collins", 28, "joan@example.com", true, 6000),
        new("Jill", "Valentine", 32, "jill@example.com", false, 3500),
        new("James", "Bond", 40, "james@example.com", true, 9000),   
        new ("İsmail", "Demir", 30, "ismail@example.com", true, 5000),
        new ("ibrahim", "Yıldız", 25, "ibrahim@example.com", true, 4000),
        new ("Ahmet", "Çelik", 28, "ahmet@example.com", true, 4500),
        new ("Şerife", "Kaya", 32, "serife@example.com", true, 5500)
    };
}