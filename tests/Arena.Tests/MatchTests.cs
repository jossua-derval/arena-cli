using Arena.Core;

namespace Arena.Tests;

public class MatchTests
{
    [Fact]
    public void Constructor_SameTeam_ThrowsArgumentException()
    {
        // Arrange
        string name = "Wolves";
        Team team = new Team(name);

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Match(team, team));

        // Assert
        Assert.Equal("awayTeam", exception.ParamName);
    }

    [Fact]
    public void Constructor_NewMatch_IsNotPlayed()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");

        // Act
        Match match = new Match(homeTeam, awayTeam);

        // Assert
        Assert.Null(match.AwayScore);
        Assert.Null(match.HomeScore);
        Assert.Null(match.Winner);
        Assert.False(match.IsPlayed);
    }

    [Fact]
    public void SaveScore_NegativeHomeScore_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => match.SaveScore(-1, 2));

        // Assert
        Assert.Equal("scoreHome", exception.ParamName);
    }

    [Fact]
    public void SaveScore_NegativeAwayScore_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => match.SaveScore(2, -1));

        // Assert
        Assert.Equal("scoreAway", exception.ParamName);
    }

    [Fact]
    public void SaveScore_ValidScore_SetsScores()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        match.SaveScore(13, 9);

        // Assert
        Assert.True(match.IsPlayed);
        Assert.Equal(13, match.HomeScore);
        Assert.Equal(9, match.AwayScore);
    }

    [Fact]
    public void SaveScore_HomeScoreHigher_WinnerIsHomeTeam()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        match.SaveScore(13, 9);

        // Assert
        Assert.Same(homeTeam, match.Winner);
    }

    [Fact]
    public void SaveScore_AwayScoreHigher_WinnerIsAwayTeam()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        match.SaveScore(9, 13);

        // Assert
        Assert.Same(awayTeam, match.Winner);
    }

    [Fact]
    public void SaveScore_EqualScores_IsDrawWithNoWinner()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        match.SaveScore(10, 10);

        // Assert
        Assert.True(match.IsDraw);
        Assert.Null(match.Winner);
    }

    [Fact]
    public void SaveScore_ZeroZero_IsDraw()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);

        // Act
        match.SaveScore(0, 0);

        // Assert
        Assert.True(match.IsDraw);
        Assert.True(match.IsPlayed);
    }

    [Fact]
    public void SaveScore_AlreadyPlayed_ReplacesScore()
    {
        // Arrange
        Team homeTeam = new Team("Wolves");
        Team awayTeam = new Team("Bears");
        Match match = new Match(homeTeam, awayTeam);
        match.SaveScore(13, 9);

        // Act
        match.SaveScore(9, 13);

        // Assert
        Assert.Equal(9, match.HomeScore);
        Assert.Equal(13, match.AwayScore);
        Assert.Same(awayTeam, match.Winner);
    }
}
