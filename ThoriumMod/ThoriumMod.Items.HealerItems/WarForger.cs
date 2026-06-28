using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class WarForger : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<WarForgeAnvilTrigger>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		list.Insert(index3, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Shields ally and player life by " + (3 + player.GetThoriumPlayer().healBonus) + " up to 25"));
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (Main.HoverItem != ((ModItem)this).Item && (thoriumPlayer.OutOfCombat || player.altFunctionUse == 2))
		{
			mult = 0f;
		}
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 5;
		}
		else
		{
			((ModItem)this).Item.useStyle = 1;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			int anvilType = ModContent.ProjectileType<WarForgeAnvil>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == anvilType)
				{
					projectile.timeLeft = 4;
				}
			}
			Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld.X, Main.MouseWorld.Y, 0f, 1f, anvilType, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).position.X + (float)(((Entity)player).direction * 50), ((Entity)player).position.Y + 16f, 0f, 0f, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}
}
