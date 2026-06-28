using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Waters;

namespace ThoriumMod.Tiles;

public class OpalGemsparkNew : OpalGemsparkBase
{
	public override bool Offline => false;

	public override int OtherType => ModContent.TileType<OpalGemsparkNewOffline>();

	public override void SafeSetStaticDefaults()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).AddMapEntry(new Color(255, 175, 200), (LocalizedText)null);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.8f;
		g = 0.4f;
		b = 0.75f;
	}

	public override void ChangeWaterfallStyle(ref int style)
	{
		style = ((ModWaterfallStyle)ModContent.GetInstance<OpalWaterfallStyle>()).Slot;
	}
}
