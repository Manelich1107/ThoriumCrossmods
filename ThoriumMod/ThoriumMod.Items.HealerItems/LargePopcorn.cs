using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class LargePopcorn : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PopcornPro>();
		((ModItem)this).Item.shootSpeed = 7f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		List<Projectile> list = new List<Projectile>();
		int popcornType = ModContent.ProjectileType<PopcornPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile otherProj = Main.projectile[i];
			if (((Entity)otherProj).active && otherProj.owner == ((Entity)player).whoAmI && otherProj.type == popcornType)
			{
				list.Add(Main.projectile[i]);
			}
		}
		int num = 0;
		while (list.Count > (3 + player.GetThoriumPlayer().healBonus) * 3)
		{
			if (++num >= Main.maxProjectiles)
			{
				return false;
			}
			Projectile popcorn = list[0];
			for (int j = 1; j < list.Count; j++)
			{
				if (list[j].timeLeft < popcorn.timeLeft)
				{
					popcorn = list[j];
				}
			}
			popcorn.Kill();
			list.Remove(popcorn);
		}
		int numberProjectiles = 3 + player.GetThoriumPlayer().healBonus;
		for (int k = 0; k < numberProjectiles; k++)
		{
			Vector2 perturbedSpeed = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(25f));
			float scale = 1f - Utils.NextFloat(Main.rand) * 0.3f;
			perturbedSpeed *= scale;
			if (Utils.NextFloat(Main.rand) < 0.1f)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, perturbedSpeed.X * 0.95f, perturbedSpeed.Y * 0.95f, ModContent.ProjectileType<PopcornKernal>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			if (Utils.NextFloat(Main.rand) < 0.8f)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, perturbedSpeed.X, perturbedSpeed.Y, popcornType, damage, knockback, ((Entity)player).whoAmI, 0f, (float)Main.rand.Next(0, 4), 0f);
			}
			else
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, perturbedSpeed.X, perturbedSpeed.Y, popcornType, damage, knockback, ((Entity)player).whoAmI, 0f, (float)(4 + Main.rand.Next(0, 2)), 0f);
			}
		}
		return false;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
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
		list.Insert(index3, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Heals ally and player life by 1"));
		list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Throws out [c/5aff5a:" + (3 + player.GetThoriumPlayer().healBonus) + "] eatable popcorn kernels"));
		list.Insert(index3 + 2, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Up to [c/5aff5a:" + (3 + player.GetThoriumPlayer().healBonus) * 3 + "] kernels may be out at once"));
		list.Insert(index3 + 3, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Popcorn does not apply on heal effects, but briefly grants life recovery"));
	}
}
