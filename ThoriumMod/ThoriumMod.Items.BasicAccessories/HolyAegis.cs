using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HolyAegis : ModItem
{
	public static readonly int MaxLife = 20;

	public static readonly int LifeThreshold = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxLife, LifeThreshold });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		player.noKnockback = true;
		player.longInvince = true;
		player.hasPaladinShield = true;
		player.GetThoriumPlayer().accHolyAegis = true;
		if ((float)player.statLife > (float)player.statLifeMax2 * ((float)LifeThreshold / 100f) && Main.netMode == 1 && Main.myPlayer != ((Entity)player).whoAmI)
		{
			Player localPlayer = Main.LocalPlayer;
			if (((Entity)localPlayer).DistanceSQ(((Entity)player).Center) < 160000f)
			{
				localPlayer.AddBuff(43, 30, true, false);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(554, 1);
		obj.AddIngredient(938, 1);
		obj.AddTile(114);
		obj.Register();
	}
}
