using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Scythe;

public class BoneBatonPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 12;
		dustCount = 2;
		dustType = 55;
		dustOffset = new Vector2(-14f, 4f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, dustCount))
		{
			dust.noLight = false;
		}
		Dust obj = Dust.NewDustPerfect(dust.position, 127, (Vector2?)null, 100, default(Color), 1.25f);
		obj.velocity = new Vector2(Utils.NextFloat(Main.rand, -0.4f, 0.4f), Utils.NextFloat(Main.rand, -0.4f, 0.4f));
		obj.noLight = true;
		obj.noGravity = true;
	}

	public override void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(ModContent.BuffType<Singed>(), 180, false);
			target.AddBuff(323, 180, false);
			IEntitySource source_OnHit = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			Vector2 vector = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 5f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			float baseSpeed = ((Vector2)(ref vector)).Length();
			double randomAngle = Math.Atan2(vector.X, vector.Y);
			float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
			int type = ModContent.ProjectileType<zBoneBatonPro2>();
			Projectile.NewProjectile(source_OnHit, ((Entity)target).Center.X, ((Entity)target).Center.Y, baseSpeed * 1.15f * randomSpeed * (float)Math.Sin(randomAngle), baseSpeed * 1.15f * randomSpeed * (float)Math.Cos(randomAngle), type, (int)((double)((ModProjectile)this).Projectile.damage * 0.5), 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
