using baseballSimCS1;

// Usage: baseballSimCS1 [seed] [games] [--averages]
// Or set SIM_SEED / SIM_GAMES. With no seed, one is picked and printed so the game can be replayed.
// --averages plays the games silently and prints only their combined averages.
bool averagesOnly = args.Contains("--averages");
args = args.Where(a => a != "--averages").ToArray();

int? seedArg = ParseInt(args.Length > 0 ? args[0] : Environment.GetEnvironmentVariable("SIM_SEED"));
int games = ParseInt(args.Length > 1 ? args[1] : Environment.GetEnvironmentVariable("SIM_GAMES")) ?? 1;
if (games < 1) games = 1;

int baseSeed = seedArg ?? Random.Shared.Next();

List<TeamStats> teamGames = new();

for (int i = 0; i < games; i++)
{
    // Game i uses baseSeed + i, so any single game can be replayed on its own.
    int seed = unchecked(baseSeed + i);
    Rng.Init(seed);

    if (averagesOnly)
    {
        BoxScore boxScore = new Game().Simulate();
        teamGames.Add(boxScore.Away);
        teamGames.Add(boxScore.Home);
        continue;
    }

    if (i > 0) Console.WriteLine();
    Console.WriteLine($"=== Game {i + 1} of {games} | SEED {seed} ===");
    new Game(new ConsolePrinter().Print).Simulate();
}

if (averagesOnly)
{
    double plateAppearances = teamGames.Sum(t => t.PlateAppearances);
    Console.WriteLine($"Averages over {games} {(games == 1 ? "game" : "games")} (first seed {baseSeed}), per team:");
    Console.WriteLine($"  Runs/game: {teamGames.Average(t => t.Runs):F2}");
    Console.WriteLine($"  Hits/game: {teamGames.Average(t => t.Hits):F2}");
    Console.WriteLine($"  K%:  {100 * teamGames.Sum(t => t.Strikeouts) / plateAppearances:F1}");
    Console.WriteLine($"  BB%: {100 * teamGames.Sum(t => t.Walks) / plateAppearances:F1}");
    Console.WriteLine($"  HBP%: {100 * teamGames.Sum(t => t.HitByPitches) / plateAppearances:F1}");
}

static int? ParseInt(string? value) =>
    int.TryParse(value?.Trim(), out int n) ? n : null;
