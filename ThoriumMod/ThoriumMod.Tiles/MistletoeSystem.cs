using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class MistletoeSystem : ModSystem
{
	public override void ResetNearbyTileEffects()
	{
		Main.LocalPlayer.GetModPlayer<MistletoePlayer>().mistletoe = false;
	}
}
