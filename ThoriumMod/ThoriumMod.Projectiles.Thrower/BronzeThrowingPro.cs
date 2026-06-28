using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Thrower;

public class BronzeThrowingPro : ThrowingAxeProjBase
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (base.Falling && Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(ModContent.BuffType<Petrify>(), 120, false);
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (base.Falling)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 0.35f;
		}
	}

	public override void SafeAI()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (base.Falling)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 10, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 150, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
	}

	public override bool SafeOnTileCollide(Vector2 oldVelocity)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 8; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 32, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 150, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 5; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 10, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 50, default(Color), 1.15f);
			Main.dust[dust2].noGravity = true;
		}
		return true;
	}
}
