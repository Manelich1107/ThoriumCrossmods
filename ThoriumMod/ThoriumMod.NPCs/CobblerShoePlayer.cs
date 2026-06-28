using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public class CobblerShoePlayer : ModPlayer
{
	public bool hasShoeInInventory;

	public bool hasShoeEquipped;

	public bool HasShoe
	{
		get
		{
			if (!hasShoeInInventory)
			{
				return hasShoeEquipped;
			}
			return true;
		}
	}

	public override void ResetEffects()
	{
		hasShoeInInventory = false;
		hasShoeEquipped = false;
	}
}
