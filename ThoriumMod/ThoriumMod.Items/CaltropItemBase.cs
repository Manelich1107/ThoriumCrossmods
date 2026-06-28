using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

public abstract class CaltropItemBase : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		isThrower = true;
		isThrowerCaltrop = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		List<Projectile> looseCaltrops = new List<Projectile>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile caltrop = Main.projectile[i];
			if (((Entity)caltrop).active && caltrop.owner == ((Entity)player).whoAmI && caltrop.ModProjectile is ThoriumProjectile { isThrowerCaltrop: not false })
			{
				looseCaltrops.Add(caltrop);
			}
		}
		if (looseCaltrops.Count >= thoriumPlayer.statThrowingCaltropMax)
		{
			Projectile caltropChoice = looseCaltrops[0];
			for (int flag = 1; flag < looseCaltrops.Count; flag++)
			{
				if (looseCaltrops[flag].timeLeft < caltropChoice.timeLeft)
				{
					caltropChoice = looseCaltrops[flag];
				}
			}
			if (((Entity)caltropChoice).active)
			{
				caltropChoice.Kill();
				looseCaltrops.Remove(caltropChoice);
			}
		}
		looseCaltrops.Clear();
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		if (!isThrower || !isThrowerCaltrop)
		{
			return;
		}
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		int index3 = -1;
		for (int m = 0; m < tooltips.Count; m++)
		{
			if (tooltips[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		tooltips.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "ThrowerAmount", "You can have up to [c/faa505:" + modPlayer.statThrowingNeedlesMax + "] caltrops out at once"));
	}
}
