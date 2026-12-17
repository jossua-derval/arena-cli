namespace Arena.Core;

public class Team
{
    public string Name { get; }
    public Team(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException($"Invalid team name {nameof(name)}");
        }
        Name = name;

    }

}