using Microsoft.Xna.Framework;

namespace ThoriumMod.ModSupport.ModSupportModules;

public struct PotionVatInfo(int itemType, Color potionColor, bool isDecorative)
{
	public int itemType = itemType;

	public Color potionColor = potionColor;

	public bool isDecorative = isDecorative;
}
