namespace GestionEmployes.Patterns;

// sealed : non héritable (équivalent de final en Java)
public sealed class AppConfig
{
    // Lazy garantit une création unique, au premier accès, même en multi-thread
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());

    public static AppConfig Instance => _instance.Value;

    // Constructeur privé : impossible de faire new AppConfig() ailleurs
    private AppConfig() { }

    public decimal PrimeParEmploye { get; } = 10_000m;
    public decimal TauxParNiveau { get; } = 0.05m;
    public decimal IndemniteStagiaire { get; } = 75_000m;

    public int NiveauMin { get; } = 1;
    public int NiveauMax { get; } = 3;
}