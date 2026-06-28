using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Waters;

namespace ThoriumMod.Tiles;

public class AquamarineGemsparkNew : AquamarineGemsparkBase
{
	public override bool Offline => false;

	public override int OtherType => ModContent.TileType<AquamarineGemsparkNewOffline>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).AddMapEntry(new Color(0, 234, 234), (LocalizedText)null);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.4f;
		g = 0.65f;
		b = 0.65f;
	}

	public override void ChangeWaterfallStyle(ref int style)
	{
		style = ((ModWaterfallStyle)ModContent.GetInstance<AquamarineWaterfallStyle>()).Slot;
	}
}
