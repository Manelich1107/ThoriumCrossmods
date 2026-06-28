using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class SitarWindBurst : BardProjectile
{
	public int collide;

	public int collideMax = 1;

	private const int hitboxOffset = 10;

	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 75;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).AIType = 14;
		((ModProjectile)this).DrawOffsetX = -10;
		((ModProjectile)this).DrawOriginOffsetY = -10;
		fadeOutTime = 30;
		fadeOutSpeed = 7;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(10, 10);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((ModProjectile)this).Projectile.Bounce(oldVelocity, collideMax + Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().bardBounceBonus, ref collide);
	}

	public override void AI()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		int dir = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)dir * 0.25f;
		((ModProjectile)this).Projectile.spriteDirection = dir;
		for (int l = 0; l < 3; l++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 216, 0f, 0f, 0, default(Color), 1f);
			obj.alpha = 125;
			obj.velocity *= 0.3f;
			obj.noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 216, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.5f).noGravity = true;
		}
	}
}
