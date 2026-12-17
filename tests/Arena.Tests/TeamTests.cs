using Arena.Core;

namespace Arena.Tests;

public class TeamTests
{
    [Fact]
    public void Constructor_ValidName_SetsName()
    {
        // Arrange
        string name = "Neon Wolves";

        // Act
        Team team = new Team(name);

        // Assert
        Assert.Equal(name, team.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("       ")]
    [InlineData(null)]
    public void Constructor_InvalidName_ThrowsArgumentException(string? name)
    {
        // Act and Assert
        Assert.Throws<ArgumentException>(() => new Team(name!));
    }
}