namespace Arena.Core;

public class Match
{
    public Team HomeTeam { get; }
    public Team AwayTeam { get; }
    public int? HomeScore { get; private set; }
    public int? AwayScore { get; private set; }

    public Match(Team homeTeam, Team awayTeam)
    {
        if (homeTeam == awayTeam)
        {
            throw new ArgumentException("A team cannot play against itself", nameof(awayTeam));
        }
        HomeTeam = homeTeam;
        AwayTeam = awayTeam;
    }

    public Team? Winner => !IsPlayed || IsDraw ? null
        : (HomeScore > AwayScore ? HomeTeam
        : AwayTeam);
    public bool IsPlayed => AwayScore.HasValue;
    public bool IsDraw => IsPlayed && AwayScore == HomeScore;

    public void SaveScore(int scoreHome, int scoreAway)
    {
        if (scoreHome < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scoreHome), "The score value needs to be 0 or positive");
        }
        if (scoreAway < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scoreAway), "The score value needs to be 0 or positive");
        }
        HomeScore = scoreHome;
        AwayScore = scoreAway;
    }
}
