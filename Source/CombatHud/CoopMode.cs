namespace Disfigure.Mods.CombatHud;

internal enum CoopRole
{
    Solo,
    Host,
    Client,
}

internal static class CoopMode
{
    internal static CoopRole CurrentRole()
    {
        if (WavedashCoopWorld.IsClientRun)
        {
            return CoopRole.Client;
        }

        if (WavedashCoopWorld.IsHostRun)
        {
            return CoopRole.Host;
        }

        if (CoopEnemySync.ClientActive)
        {
            return CoopRole.Client;
        }

        if (CoopEnemySync.HostActive)
        {
            return CoopRole.Host;
        }

        return CoopRole.Solo;
    }
}
