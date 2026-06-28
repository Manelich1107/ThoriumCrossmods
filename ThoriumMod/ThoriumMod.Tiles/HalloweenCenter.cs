using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Tiles;

public class HalloweenCenter : SeasonToggleTileBase
{
	public override bool XMas => false;

	public override int DropItem => ModContent.ItemType<global::ThoriumMod.Items.Donate.HalloweenCenter>();

	public override void SetStaticDefaults()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		((ModTile)this).AddMapEntry(new Color(155, 125, 100), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Donate.HalloweenCenter>()).DisplayName);
	}
}
