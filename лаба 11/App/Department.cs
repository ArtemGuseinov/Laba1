using System;
namespace Lab10.Library;

public class Department
{
    private string name = "";

    public string Name
    {
        get => name;
        set => name = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Название отдела не должно быть пустым.");
    }

    public Department(string name) => Name = name;
    public Department(Department other) : this(other.Name) { }
    public override bool Equals(object? obj) => obj is Department other && Name == other.Name;
    public override int GetHashCode() => Name.GetHashCode();
}
