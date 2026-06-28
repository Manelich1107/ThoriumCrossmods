using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class KarmicHolder : ThoriumItem
{
	public static readonly int LifeStep = 100;

	public static readonly int TotalLife = 500;

	public static readonly int DamageStep = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { LifeStep, TotalLife, DamageStep, LifeStep });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.karmicHolder = true;
		if (((Entity)player).whoAmI == Main.myPlayer && thoriumPlayer.healStreak >= 0)
		{
			int type = ModContent.ProjectileType<KarmicHolderPro>();
			if (player.ownedProjectileCounts[type] < 1)
			{
				Projectile.NewProjectile(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3783, 2);
		obj.AddIngredient(ModContent.ItemType<PharaohsBreath>(), 6);
		obj.AddIngredient(408, 25);
		obj.AddTile(114);
		obj.Register();
	}
}
