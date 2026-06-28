using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossMini;

public class MageHand : ThoriumItem
{
	private int uses;

	public override void SetDefaults()
	{
		((ModItem)this).Item.mana = 5;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.useTime = 15;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MageHandPro>();
	}

	public int ExtendTime()
	{
		return ((ModItem)this).Item.useTime + 1;
	}

	public override void HoldItem(Player player)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		int mageHandType = ModContent.ProjectileType<MageHandPro>();
		if (player.ownedProjectileCounts[mageHandType] < 1)
		{
			Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), Main.MouseWorld, Vector2.Zero, mageHandType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.type == mageHandType && projectile.owner == ((Entity)player).whoAmI)
			{
				projectile.timeLeft = ExtendTime() + 10;
			}
		}
	}

	public override void OnConsumeMana(Player player, int manaConsumed)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		uses++;
		int useCycleForCombatText = 2;
		if (uses % useCycleForCombatText == 0)
		{
			CombatText.NewText(player.getRect(), CombatText.HealMana, $"-{manaConsumed * useCycleForCombatText}", false, true);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.type == type && projectile.owner == ((Entity)player).whoAmI)
			{
				projectile.ai[0] = ExtendTime();
				projectile.NetSync();
			}
		}
		return false;
	}
}
