using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ArenaMastersBrazierSystem : ModSystem
{
	public override void ResetNearbyTileEffects()
	{
		Main.LocalPlayer.GetModPlayer<ArenaMastersBrazierPlayer>().honey = false;
	}
}
