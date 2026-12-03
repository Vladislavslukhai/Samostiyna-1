using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Tournament
{
    private sealed class TeamStats
    {
        public string Name { get; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }

        public int MatchesPlayed => Wins + Draws + Losses;
        public int Points => Wins * 3 + Draws;

        public TeamStats(string name) => Name = name;
    }

    public static void Tally(Stream inStream, Stream outStream)
    {
        var teams = new Dictionary<string, TeamStats>();

        using (var reader = new StreamReader(inStream, leaveOpen: true))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');
                if (parts.Length != 3)
                {
                    continue;
                }

                TeamStats team1 = GetOrCreateTeam(teams, parts[0]);
                TeamStats team2 = GetOrCreateTeam(teams, parts[1]);

                switch (parts[2])
                {
                    case "win":
                        team1.Wins++;
                        team2.Losses++;
                        break;
                    case "loss":
                        team1.Losses++;
                        team2.Wins++;
                        break;
                    case "draw":
                        team1.Draws++;
                        team2.Draws++;
                        break;
                }
            }
        }

        var lines = new List<string>
        {
            $"{"Team",-30} | {"MP",2} | {"W",2} | {"D",2} | {"L",2} | {"P",2}"
        };

        var sortedTeams = teams.Values
            .OrderByDescending(t => t.Points)
            .ThenBy(t => t.Name, StringComparer.Ordinal);

        foreach (TeamStats team in sortedTeams)
        {
            lines.Add($"{team.Name,-30} | {team.MatchesPlayed,2} | {team.Wins,2} | {team.Draws,2} | {team.Losses,2} | {team.Points,2}");
        }

        using var writer = new StreamWriter(outStream, leaveOpen: true);
        writer.Write(string.Join("\n", lines));
    }

    private static TeamStats GetOrCreateTeam(Dictionary<string, TeamStats> teams, string name)
    {
        if (!teams.TryGetValue(name, out TeamStats? stats))
        {
            stats = new TeamStats(name);
            teams[name] = stats;
        }

        return stats;
    }
}