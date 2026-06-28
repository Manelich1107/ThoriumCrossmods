using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class PaganGraspPro2 : ThoriumProjectile
{
	private UnifiedRandom rng;

	public override string Texture => "ThoriumMod/Empty";

	public UnifiedRandom Rng
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (rng == null)
			{
				rng = new UnifiedRandom(RandomSeed / (1 + ((ModProjectile)this).Projectile.identity));
			}
			return rng;
		}
	}

	public int RandomSeed
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(153, 600, false);
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void AI()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -1.25f, 1.25f);
		((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -1.25f, 1.25f);
		Vector2 center10 = ((Entity)((ModProjectile)this).Projectile).Center;
		((ModProjectile)this).Projectile.scale = 1f - ((ModProjectile)this).Projectile.localAI[0];
		((Entity)((ModProjectile)this).Projectile).width = (int)(20f * ((ModProjectile)this).Projectile.scale);
		((Entity)((ModProjectile)this).Projectile).height = ((Entity)((ModProjectile)this).Projectile).width;
		((Entity)((ModProjectile)this).Projectile).position.X = center10.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = center10.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		if ((double)((ModProjectile)this).Projectile.localAI[0] < 0.1)
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.01f;
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.025f;
		}
		if (((ModProjectile)this).Projectile.localAI[0] >= 0.95f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 16f)
		{
			((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Normalize();
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 16f;
		}
		if (((ModProjectile)this).Projectile.scale < 1f)
		{
			for (int num890 = 0; (float)num890 < ((ModProjectile)this).Projectile.scale * 4f; num890++)
			{
				int num891 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 100, default(Color), 0.75f);
				Main.dust[num891].position = (Main.dust[num891].position + ((Entity)((ModProjectile)this).Projectile).Center) / 2f;
				Main.dust[num891].noGravity = true;
				Dust obj = Main.dust[num891];
				obj.velocity *= 0.1f;
				Dust obj2 = Main.dust[num891];
				obj2.velocity -= ((Entity)((ModProjectile)this).Projectile).velocity * (1.3f - ((ModProjectile)this).Projectile.scale);
				Main.dust[num891].fadeIn = 100 + ((ModProjectile)this).Projectile.owner;
				Dust obj3 = Main.dust[num891];
				obj3.scale += ((ModProjectile)this).Projectile.scale * 0.5f;
			}
		}
	}
}
