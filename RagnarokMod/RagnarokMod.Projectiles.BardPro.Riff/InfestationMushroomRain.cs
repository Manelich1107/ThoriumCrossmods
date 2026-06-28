using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class InfestationMushroomRain : BardProjectile
{
	public override string Texture => "CalamityMod/NPCs/Crabulon/CrabShroom";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 16;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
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
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.04f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 4f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 4f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.99f;
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.03f;
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 8f, 8f), 41, (Vector2?)Vector2.Zero, 0, default(Color), 0.6f);
			d.noGravity = true;
			d.velocity *= 0.2f;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0.4f, 0.15f);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 3f, 3f);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 41, (Vector2?)velocity, 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.2f));
			d.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return true;
	}
}
