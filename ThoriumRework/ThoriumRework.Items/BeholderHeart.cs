using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumRework.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BeholderHeart : ThoriumItem
{
	public override void SetDefaults()
	{
		base.accDamage = "90 basic damage";
		base.isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 75, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		player.statLifeMax2 += 10;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.healBonus++;
		if (Main.myPlayer == ((Entity)player).whoAmI && thoriumPlayer.totalHealingDarkHeart > 30)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Center.X, ((Entity)player).Center.Y - 50f, 0f, 0f, ModContent.ProjectileType<DarkHeartPro>(), 90, 7.5f, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			if (thoriumPlayer.healBonus > 0)
			{
				player.Heal(thoriumPlayer.healBonus);
			}
			thoriumPlayer.totalHealingDarkHeart = 0;
		}
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<LifeGem>(), 1).AddIngredient(ModContent.ItemType<DarkHeart>(), 1)
			.AddIngredient(ModContent.ItemType<VoidHeart>(), 1)
			.AddTile(134)
			.Register();
	}
}
