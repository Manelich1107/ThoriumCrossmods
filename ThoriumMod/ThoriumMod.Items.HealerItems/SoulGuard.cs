using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SoulGuard : ThoriumItem
{
	public static readonly int DamageReduction = ProtectiveEnergy.DamageReduction;

	public static readonly int HealAmount = GraveGoods.HealAmount;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { DamageReduction, HealAmount });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		player.aggro -= 400;
		int aegisBuff = ModContent.BuffType<ProtectiveEnergy>();
		player.AddBuff(aegisBuff, 30, true, false);
		player.GetThoriumPlayer().graveGoods = true;
		if (Main.netMode == 1 && Main.myPlayer != ((Entity)player).whoAmI)
		{
			Player localPlayer = Main.LocalPlayer;
			if (((Entity)localPlayer).DistanceSQ(((Entity)player).Center) < 160000f)
			{
				localPlayer.AddBuff(aegisBuff, 30, true, false);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 5);
		obj.AddIngredient(ModContent.ItemType<GraveGoods>(), 1);
		obj.AddIngredient(ModContent.ItemType<TurnUndead>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
