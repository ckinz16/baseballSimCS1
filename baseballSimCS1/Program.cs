using baseballSimCS1;

// Usage: baseballSimCS1 [seed] [games]
// Or set SIM_SEED / SIM_GAMES. With no seed, one is picked and printed so the game can be replayed.
int? seedArg = ParseInt(args.Length > 0 ? args[0] : Environment.GetEnvironmentVariable("SIM_SEED"));
int games = ParseInt(args.Length > 1 ? args[1] : Environment.GetEnvironmentVariable("SIM_GAMES")) ?? 1;
if (games < 1) games = 1;

int baseSeed = seedArg ?? Random.Shared.Next();

for (int i = 0; i < games; i++)
{
    // Game i uses baseSeed + i, so any single game can be replayed on its own.
    int seed = unchecked(baseSeed + i);
    Rng.Init(seed);
    Score.Reset();

    Console.WriteLine($"=== Game {i + 1} of {games} | SEED {seed} ===");
    Game game = new();
    game.PlayBall();
    Console.WriteLine($"FINAL (seed {seed}): {Score.GetScoreStr()}");
    Console.WriteLine();
}

static int? ParseInt(string? value) =>
    int.TryParse(value?.Trim(), out int n) ? n : null;
