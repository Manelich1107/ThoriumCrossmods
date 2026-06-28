using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class MediumRareSteakPro : ModProjectile
{
	public static readonly ProjectileExtras.FlamethrowerColors colors = new ProjectileExtras.FlamethrowerColors(new Color(255, 0, 0, 200), new Color(255, 130, 40, 70), new Color(245, 165, 105, 100), new Color(240, 200, 190, 100));

	public override string Texture => "Terraria/Images/Projectile_" + (short)85;

	public ref float Timer => ref ((ModProjectile)this).Projectile.localAI[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = Main.projFrames[85];
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(85);
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override bool? CanDamage()
	{
		if (Timer >= 54f)
		{
			return false;
		}
		return ((ModProjectile)this).CanDamage();
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		((ModProjectile)this).Projectile.damage = (int)((float)((ModProjectile)this).Projectile.damage * 0.85f);
		target.AddBuff(24, 180, false);
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		int num = (int)Utils.Remap(Timer, 0f, 72f, 10f, 40f, true);
		((Rectangle)(ref hitbox)).Inflate(num, num);
	}

	public override void AI()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		if (Timer == 0f)
		{
			for (int u = 0; u < 4; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity / 2f + Utils.NextVector2Circular(Main.rand, 8f, 8f), 0, 0, 174, 0f, 0f, 0, default(Color), 1.15f);
				Main.dust[dust].velocity = Utils.RotatedByRandom(((Entity)((ModProjectile)this).Projectile).velocity * Utils.NextFloat(Main.rand, 0.5f, 1f), 1.0471975803375244);
				Main.dust[dust].noGravity = true;
			}
		}
		Timer += 1f;
		int startSlowdown = 60;
		int afterSlowdown = 12;
		int lifetime = startSlowdown + afterSlowdown;
		if (Timer >= (float)lifetime)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (Timer >= (float)startSlowdown)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
		}
		bool unusedFlag = false;
		int blackSmokeDust = 50;
		int fireDust = blackSmokeDust;
		if (unusedFlag)
		{
			blackSmokeDust = 0;
			fireDust = startSlowdown;
		}
		if (Timer < (float)fireDust && Utils.NextFloat(Main.rand) < 0.25f)
		{
			short dustType = (short)(unusedFlag ? 174 : 6);
			Dust dust2 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 60f, 60f) * Utils.Remap(Timer, 0f, 72f, 0.5f, 1f, true), 4, 4, (int)dustType, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1f);
			if (Utils.NextBool(Main.rand, 4))
			{
				dust2.noGravity = true;
				dust2.scale *= 2f;
				dust2.velocity *= 1.5f;
			}
			else
			{
				dust2.velocity *= 0.5f;
			}
			dust2.scale *= 1f;
			dust2.velocity *= 1.2f;
			dust2.velocity += ((Entity)((ModProjectile)this).Projectile).velocity * 1f * Utils.Remap(Timer, 0f, (float)startSlowdown * 0.75f, 1f, 0.1f, true) * Utils.Remap(Timer, 0f, (float)startSlowdown * 0.1f, 0.1f, 1f, true);
			dust2.velocity *= 0.5f;
		}
		if (blackSmokeDust > 0 && Timer >= (float)blackSmokeDust && Utils.NextFloat(Main.rand) < 0.5f)
		{
			Vector2 center = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
			Vector2 velocity = Utils.RotatedByRandom(Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - center, Vector2.Zero), 0.19634954631328583) * 7f;
			short dustType2 = 31;
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 50f, 50f) - velocity * 2f, 4, 4, (int)dustType2, 0f, 0f, 150, colors.FadeOut, 1f);
			obj.noGravity = true;
			obj.velocity = velocity;
			obj.scale *= 1.1f + Utils.NextFloat(Main.rand) * 0.2f;
			obj.customData = -0.3f - 0.15f * Utils.NextFloat(Main.rand);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity != oldVelocity)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = oldVelocity * 0.95f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity;
		}
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!((Rectangle)(ref projHitbox)).Intersects(targetHitbox))
		{
			return false;
		}
		return Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, Utils.ToVector2(((Rectangle)(ref targetHitbox)).Center), 0, 0);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		ProjectileExtras.DrawFlamethrowerProjectile(((ModProjectile)this).Projectile, colors);
		return false;
	}
}
