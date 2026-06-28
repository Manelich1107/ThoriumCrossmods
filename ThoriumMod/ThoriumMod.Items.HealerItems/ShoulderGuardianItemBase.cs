using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.HealerItems;

public abstract class ShoulderGuardianItemBase : ThoriumItem
{
	public abstract int GuardianBuff { get; }

	public abstract int GuardianProj { get; }

	public static LocalizedText ShoulderGuardianLimitText { get; private set; }

	public sealed override void SetStaticDefaults()
	{
		string category = "Common.Tooltips.";
		if (ShoulderGuardianLimitText == null)
		{
			ShoulderGuardianLimitText = ((ModType)this).Mod.GetLocalization(category + "ShoulderGuardianLimit", (Func<string>)null);
		}
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.shoot = GuardianProj;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		player.AddBuff(GuardianBuff, 3600, true, false);
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && ThoriumCacheHandler.ProjShoulderGuardian.Contains(projectile.type))
			{
				projectile.Kill();
			}
		}
		return SafeShoot(player, source, position, velocity, type, damage, knockback);
	}

	public virtual bool SafeShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return true;
	}
}
