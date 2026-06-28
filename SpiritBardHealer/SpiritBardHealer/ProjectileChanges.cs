using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;

namespace SpiritBardHealer;

public class ProjectileChanges : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "SpiritMod")
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			return ((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "FrigidWall";
		}
		return false;
	}

	public override void SetDefaults(Projectile projectile)
	{
		projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
	}

	public override void PostAI(Projectile projectile)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Rectangle hitbox = ((Entity)Main.LocalPlayer).Hitbox;
		if (((Rectangle)(ref hitbox)).Intersects(((Entity)projectile).Hitbox))
		{
			Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)180, true);
			Main.LocalPlayer.AddBuff(ModContent.BuffType<QuickRecovery>(), 180, true, false);
		}
	}
}
