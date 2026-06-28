using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Rarities;

public class DonatorRarity : ModRarity
{
	public override Color RarityColor => new Color(75, 255, 210);

	public static int Get(int fallback)
	{
		if (!ThoriumConfigClient.Instance.ShowDonatorItemColor)
		{
			return fallback;
		}
		return ModContent.RarityType<DonatorRarity>();
	}
}
