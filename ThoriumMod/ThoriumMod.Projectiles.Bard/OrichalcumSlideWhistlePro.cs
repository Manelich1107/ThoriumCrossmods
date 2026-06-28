using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class OrichalcumSlideWhistlePro : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
	}

	public override void AI()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int i = 0; i < 3; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity / 3f * (float)i;
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - offset, 86, (Vector2?)Vector2.Zero, 0, default(Color), 1.25f).noGravity = true;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 30f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			WindHomingCommon();
			return;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		float accel = 4f;
		Vector2 toPlayer = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)player).Center);
		float distanceToPlayer = ((Vector2)(ref toPlayer)).Length();
		distanceToPlayer = 9f / distanceToPlayer;
		toPlayer *= distanceToPlayer;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < toPlayer.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X += accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && toPlayer.X > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += accel;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X > toPlayer.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X -= accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && toPlayer.X < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X -= accel;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < toPlayer.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && toPlayer.Y > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += accel;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > toPlayer.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && toPlayer.Y < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y -= accel;
			}
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		if (!(distanceToPlayer > 3000f))
		{
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			if (!((Rectangle)(ref hitbox)).Intersects(((Entity)player).Hitbox))
			{
				return;
			}
		}
		((ModProjectile)this).Projectile.Kill();
		((ModProjectile)this).Projectile.netUpdate = true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.ai[0] = 1f;
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 86, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.25f).noGravity = true;
		}
	}
}
