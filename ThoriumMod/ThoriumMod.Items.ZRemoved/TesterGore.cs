using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ZRemoved;

public class TesterGore : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.useStyle = 4;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			Gore.NewGore(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y - 20f), Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("BloodDroplet").Type, 1f);
		}
		return true;
	}
}
