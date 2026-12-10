namespace TodoListApp.WebApp.Models;

/// <summary>
/// Holds the demo current-user identifier used until authentication is introduced (EP07).
/// </summary>
public static class DemoUser
{
    /// <summary>
    /// The hardcoded current-user identifier used for demos before Identity is added.
    /// </summary>
    public const string Assignee = "seed-user-1";

    /// <summary>
    /// A second seed user identifier used only in seed data (not the current demo user).
    /// </summary>
    public const string OtherUser = "seed-user-2";
}
