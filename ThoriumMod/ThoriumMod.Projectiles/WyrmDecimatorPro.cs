using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Omni;

namespace ThoriumMod.Projectiles;

public class WyrmDecimatorPro : ModProjectile
{
	public static readonly ProjectileExtras.FlamethrowerColors colors = new ProjectileExtras.FlamethrowerColors(new Color(80, 160, 15, 200), new Color(120, 160, 15, 70), new Color(80, 160, 15, 100), new Color(40, 80, 40, 100));

	public override string Texture => "Terraria/Images/Projectile_" + (short)85;

	public ref float Timer => ref ((ModProjectile)this).Projectile.localAI[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = Main.projFrames[85];
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(85);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.ArmorPenetration = WyrmDecimator.ArmorPenetration;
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
		target.AddBuff(39, 600, false);
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		int num = (int)Utils.Remap(Timer, 0f, 72f, 10f, 40f, true);
		((Rectangle)(ref hitbox)).Inflate(num, num);
	}

	public override void AI()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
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
			short dustType = (short)(unusedFlag ? 135 : 75);
			Dust dust = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 60f, 60f) * Utils.Remap(Timer, 0f, 72f, 0.5f, 1f, true), 4, 4, (int)dustType, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1f);
			if (Utils.NextBool(Main.rand, 4))
			{
				dust.noGravity = true;
				dust.scale *= 2f;
				dust.velocity *= 1.5f;
			}
			else
			{
				dust.velocity *= 0.5f;
			}
			dust.scale *= 1f;
			dust.velocity *= 1.2f;
			dust.velocity += ((Entity)((ModProjectile)this).Projectile).velocity * 1f * Utils.Remap(Timer, 0f, (float)startSlowdown * 0.75f, 1f, 0.1f, true) * Utils.Remap(Timer, 0f, (float)startSlowdown * 0.1f, 0.1f, 1f, true);
			dust.velocity *= 0.5f;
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

	public override void PostAI()
	{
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
