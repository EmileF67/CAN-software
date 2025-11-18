public class Person
{
    // Champ privé
    private string name;

    // Propriété publique
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    // Autre syntaxe : propriété automatique
    public int Age { get; set; }

    // Constructeur
    public Person(string name, int age)
    {
        this.name = name;
        this.Age = age;
    }

    // Méthode
    public void Greet()
    {
        Console.WriteLine($"Bonjour, je m'appelle {Name} et j'ai {Age} ans.");
    }
}
