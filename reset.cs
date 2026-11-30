using System;
using System.IO;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;

namespace CopiaMundo
{
    [ApiVersion(2, 1)]
    public class CopiaMundo : TerrariaPlugin
    {
        public override string Name => "CopiaMundo";
        public override string Author => "Asante";
        public override string Description => "Restaura el mundo desde la carpeta molde";
        public override Version Version => new Version(1, 0, 0);

        public CopiaMundo(Main game) : base(game) { }

        public override void Initialize()
        {
            Commands.ChatCommands.Add(new Command("tshock.admin", RestaurarMapa, "restaurarmapa"));
        }

        private void RestaurarMapa(CommandArgs args)
        {
            string origen = "/home/container/molde/world.wld";
            string destino = "/home/container/world.wld";

            if (!File.Exists(origen))
            {
                args.Player.SendErrorMessage("Error: No se encuentra el archivo " + origen);
                return;
            }

            File.Copy(origen, destino, true);
            TShock.Utils.Broadcast("El mundo se reiniciara en 3 segundos...", 255, 255, 0);
            Environment.Exit(0);
        }
    }
}
