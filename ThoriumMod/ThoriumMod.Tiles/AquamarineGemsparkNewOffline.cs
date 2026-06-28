using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class AquamarineGemsparkNewOffline : AquamarineGemsparkBase
{
	public override bool Offline => true;

	public override int OtherType => ModContent.TileType<AquamarineGemsparkNew>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).AddMapEntry(new Color(22, 133, 137), (LocalizedText)null);
	}
}
