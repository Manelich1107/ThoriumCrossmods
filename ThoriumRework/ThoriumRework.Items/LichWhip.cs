using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class LichWhip : ModItem
{
	private int comboCounter;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 3, false));
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToWhip(ModContent.ProjectileType<global::ThoriumRework.Projectiles.LichWhip>(), 72, 2f, 9f, 30);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.rare = 6;
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			if (ModContent.GetInstance<CompatConfig>().masterDropsAreNonExclusive)
			{
				((ModItem)this).Item.expert = true;
			}
			else
			{
				((ModItem)this).Item.master = true;
			}
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = -1; i <= 1; i++)
			{
				float rotateBy = -(float)Math.PI / 20f;
				if (i == 0)
				{
					rotateBy = (float)Math.PI / 20f;
				}
				else if (i > 0)
				{
					rotateBy = 0f;
				}
				Vector2 shootDir = Vector2.Normalize(Utils.RotatedBy(velocity, (double)rotateBy, default(Vector2))) + ((Entity)player).Center;
				int z = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)rotateBy, default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, 0f, ((((Entity)player).direction > 0) ? (((Entity)player).Center.X < shootDir.X) : (((Entity)player).Center.X > shootDir.X)) ? (0f - (float)comboCounter + 1f) : ((float)comboCounter), 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (++comboCounter > 1)
		{
			comboCounter = 0;
		}
		return false;
	}

	public override bool MeleePrefix()
	{
		return true;
	}
}
