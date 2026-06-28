using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

[LegacyName(new string[] { "SorcerorsMirror" })]
public class SorcerersMirror : ModItem
{
	public override void SetDefaults()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.mana = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.UseSound = SoundID.Item6;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
	}

	public override bool CanUseItem(Player player)
	{
		return !player.HasBuff(ModContent.BuffType<ChaosState>());
	}

	public override bool? UseItem(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			DoTeleport(player);
		}
		return true;
	}

	public static void DoTeleport(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (Main.netMode == 0)
			{
				player.BeforeThoriumTeleportEffects(Vector2.Zero, ThoriumTeleportType.SorcerersMirror);
				player.TeleportationPotion();
			}
			else if (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)
			{
				NetMessage.SendData(73, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
			player.DoSpecialTeleport(default(Vector2), ThoriumTeleportType.SorcerersMirror, broadcast: true);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(50, 1);
		obj.AddIngredient(502, 12);
		obj.AddIngredient(501, 30);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(3199, 1);
		obj2.AddIngredient(502, 12);
		obj2.AddIngredient(501, 30);
		obj2.AddTile(ModContent.TileType<SoulForgeNew>());
		obj2.Register();
	}
}
