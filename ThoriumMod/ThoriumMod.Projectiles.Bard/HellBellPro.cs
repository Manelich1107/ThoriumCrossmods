using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class HellBellPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.alpha = 150;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.friendly = true;
		fadeInTime = 2;
		fadeOutTime = 8;
		fadeOutSpeed = 32;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit)
		{
			HitInfo = BitsByte.op_Implicit((byte)1);
			target.AddBuff(323, 90, false);
			target.AddBuff(ModContent.BuffType<Singed>(), 90, false);
		}
	}

	public override void BardHitNPCEffect(NPC target, BitsByte hitInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (BitsByte.op_Implicit(hitInfo) == 1)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 127, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 1f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item35, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
	}

	public override void AI()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		float num = 50f;
		int num5 = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)Math.PI * 6f / num * (float)num5;
		float num9 = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)num5;
		Vector2 vector = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(num9 + ((num5 == -1) ? ((float)Math.PI) : 0f)) * 24f;
		Dust dust = Dust.NewDustPerfect(vector - new Vector2(5f), 6, (Vector2?)((Entity)((ModProjectile)this).Projectile).velocity, 50, default(Color), 1.4f);
		dust.velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(dust.position) * 0.1f + dust.velocity * 0.1f;
		dust.noGravity = true;
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] >= num - 8f && ((ModProjectile)this).Projectile.ai[0] < num - 2f)
		{
			for (int i = 0; i < 5; i++)
			{
				dust = Dust.NewDustPerfect(vector - new Vector2(5f), 6, (Vector2?)((Entity)((ModProjectile)this).Projectile).velocity, 50, default(Color), 1f);
				Dust obj = dust;
				obj.velocity *= 1.2f;
				dust.noGravity = true;
				Dust obj2 = dust;
				obj2.scale += 0.1f;
			}
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity / 1.02f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, (float)Main.rand.Next(-6, 7), (float)Main.rand.Next(-6, 7), 0, default(Color), 1.2f).noGravity = true;
		}
	}
}
