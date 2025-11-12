namespace WhaleTracker.Domain.Institution;

public enum Institution
{
    BlackRock,
    Vanguard,
    StateStreet
}

public static class InstitutionExtensions
{
    private static readonly Dictionary<Institution, string> CikMap = new()
    {
        { Institution.BlackRock, "0001086364" },
        { Institution.Vanguard, "0000102909" },
        { Institution.StateStreet, "0001067983" }
    };

    public static string GetCik(this Institution institution) 
        => CikMap[institution];
}