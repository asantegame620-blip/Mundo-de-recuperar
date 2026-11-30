using System;
using System.IO;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;

[ApiVersion(2, 1)]
public class CopiaMundo : TerrariaPlugin
{
    public override string Name => "CopiaMundo";
    public override Version Version => new Version(1, 0);
    public override string Author => "Admin";

    public CopiaMundo(Main game) : base(game) { }

    public override void Initialize()
    {
        Commands.ChatCommands.Add(new Command("tshock.admin", CopiarYApagar, "restaurarmapa"));
    }

    private void CopiarYApagar(CommandArgs args)
    {
        File.Copy("/home/container/molde/Caos.wld", "/home/container/Caos.wld", true);
        TShock.Utils.Broadcast("El mundo se reiniciara en 3 segundos...", 255, 200, 0);
        Environment.Exit(0);
    }
}
