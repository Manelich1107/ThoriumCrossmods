using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class BuffaloLauncherClusterPro : ThoriumProjectile
{
	public int size = 50;

	public int explosion = -1;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			explosion = 2;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 176)
		{
			((ModProjectile)this).Projectile.tileCollide = true;
			((ModProjectile)this).Projectile.friendly = true;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 0.15f : (-0.15f));
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCHit2, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 26, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 100, default(Color), 1.25f).noGravity = true;
		}
		if (explosion > -1 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int explosionRadius = explosion;
			Vector2 compareSpot = ((Entity)((ModProjectile)this).Projectile).Center;
			int minTileX = (int)(compareSpot.X / 16f - (float)explosionRadius);
			int maxTileX = (int)(compareSpot.X / 16f + (float)explosionRadius);
			int minTileY = (int)(compareSpot.Y / 16f - (float)explosionRadius);
			int maxTileY = (int)(compareSpot.Y / 16f + (float)explosionRadius);
			Utils.ClampWithinWorld(ref minTileX, ref minTileY, ref maxTileX, ref maxTileY, false, 0, 0);
			bool explodeWalls = ((ModProjectile)this).Projectile.ShouldWallExplode(compareSpot, explosionRadius, minTileX, maxTileX, minTileY, maxTileY);
			((ModProjectile)this).Projectile.ExplodeTiles(compareSpot, explosionRadius, minTileX, maxTileX, minTileY, maxTileY, explodeWalls);
		}
	}
}
