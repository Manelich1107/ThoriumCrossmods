using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Terrarium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TerrariumDefender : ThoriumItem
{
	public static readonly int MaxLife = 20;

	public static readonly int LifeThreshold = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxLife, LifeThreshold });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.accessory = true;
		accessoryType = AccessoryType.OmniShield;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if ((float)player.statLife <= (float)player.statLifeMax2 * ((float)LifeThreshold / 100f))
		{
			player.AddBuff(ModContent.BuffType<TerrariumDefenderBuff>(), 10, true, false);
			player.lifeRegen += 20;
			player.statDefense += 20;
		}
		else if (Main.netMode == 1 && Main.myPlayer != ((Entity)player).whoAmI)
		{
			Player localPlayer = Main.LocalPlayer;
			if (((Entity)localPlayer).DistanceSQ(((Entity)player).Center) < 160000f)
			{
				localPlayer.AddBuff(43, 30, true, false);
			}
		}
		player.GetThoriumPlayer().accTerrariumDefender = true;
		player.noKnockback = true;
		player.longInvince = true;
		player.hasPaladinShield = true;
		player.fireWalk = true;
		player.buffImmune[20] = true;
		player.buffImmune[22] = true;
		player.buffImmune[23] = true;
		player.buffImmune[30] = true;
		player.buffImmune[31] = true;
		player.buffImmune[32] = true;
		player.buffImmune[33] = true;
		player.buffImmune[35] = true;
		player.buffImmune[36] = true;
		player.buffImmune[46] = true;
		player.buffImmune[47] = true;
		player.buffImmune[156] = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 12);
		obj.AddIngredient(1613, 1);
		obj.AddIngredient(ModContent.ItemType<HolyAegis>(), 1);
		obj.AddIngredient(1253, 1);
		obj.AddTile(412);
		obj.Register();
	}
}
