using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class FungalSpore : BardProjectile
{
	public override string Texture => "CalamityMod/NPCs/Crabulon/CrabShroom";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 16;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 80;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.96f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.02f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < -0.5f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.5f;
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		projectile4.rotation += 0.02f;
		if (((ModProjectile)this).Projectile.timeLeft < 40)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.alpha += 6;
			if (((ModProjectile)this).Projectile.alpha > 255)
			{
				((ModProjectile)this).Projectile.alpha = 255;
			}
		}
		if (Utils.NextBool(Main.rand, 5))
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 6f, 6f), 41, (Vector2?)Vector2.Zero, 100, default(Color), 0.5f);
			d.noGravity = true;
			d.velocity *= 0.1f;
		}
		float lightAmt = 1f - (float)((ModProjectile)this).Projectile.alpha / 255f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f * lightAmt, 0.3f * lightAmt, 0.1f * lightAmt);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 5; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 2f, 2f);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 41, (Vector2?)velocity, 0, default(Color), 0.7f);
			d.noGravity = true;
		}
	}
}
