using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SlagPro : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 25;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 20;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(24, 120, false);
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.25f, 0.05f);
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.15f;
		if (((ModProjectile)this).Projectile.ai[0] == -1f)
		{
			if (((ModProjectile)this).Projectile.ai[1] < 3f)
			{
				ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)1, new ParticleOrchestraSettings
				{
					PositionInWorld = new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f)
				}, (int?)((ModProjectile)this).Projectile.owner);
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 10f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return ((ModProjectile)this).TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (((ModProjectile)this).Projectile.ai[0] != -1f)
		{
			((ModProjectile)this).Projectile.friendly = true;
			((ModProjectile)this).Projectile.ai[0] = -1f;
			((ModProjectile)this).Projectile.timeLeft = 80;
			((ModProjectile)this).Projectile.extraUpdates = 0;
		}
		return false;
	}
}
