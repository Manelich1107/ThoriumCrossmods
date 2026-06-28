using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Tiles;

public class ChristmasCenter : SeasonToggleTileBase
{
	public override bool XMas => true;

	public override int DropItem => ModContent.ItemType<global::ThoriumMod.Items.Donate.ChristmasCenter>();

	public override void SetStaticDefaults()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		((ModTile)this).AddMapEntry(new Color(155, 125, 100), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Donate.ChristmasCenter>()).DisplayName);
	}
}
