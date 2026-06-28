using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class SpiritBreakerPro : ModProjectile
{
	public static readonly ProjectileExtras.FlamethrowerColors colors = new ProjectileExtras.FlamethrowerColors(new Color(160, 204, 257, 200), new Color(180, 234, 257, 200), new Color(79, 163, 247, 100), new Color(80, 80, 120, 100));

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
		((ModProjectile)this).Projectile.ArmorPenetration = SpiritBreaker.ArmorPenetration;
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
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.damage = (int)((float)((ModProjectile)this).Projectile.damage * 0.85f);
		target.AddBuff(324, 600, false);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (hit.Crit && thoriumPlayer.itemSpiritBreakerCooldown <= 0 && target.IsHostile())
		{
			thoriumPlayer.itemSpiritBreakerCooldown = 12;
			player.HealLife(2);
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 229, 0f, 0f, 100, default(Color), 1f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-50, 51);
				int num8 = Main.rand.Next(-50, 51);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.065f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.065f;
			}
		}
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
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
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
			short dustType = (short)(unusedFlag ? 135 : 229);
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
