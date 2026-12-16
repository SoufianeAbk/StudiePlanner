namespace StudiePlanner.Identity;

/// <summary>De drie rollen van de applicatie.</summary>
public static class Rollen
{
    public const string Student = "Student";
    public const string Begeleider = "Begeleider";
    public const string Admin = "Admin";

    // Rollen die de planning van alle studenten mogen raadplegen
    public const string BegeleiderOfAdmin = $"{Begeleider},{Admin}";

    public static readonly string[] Alle = [Student, Begeleider, Admin];
}
