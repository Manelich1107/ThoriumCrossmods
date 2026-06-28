using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class ThrowerDecoyLog : ThoriumProjectile
{
	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.timeLeft = 600;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override void AI()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!Spawned)
		{
			Spawned = true;
			SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 2)
			{
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				for (int k = 0; k < 3; k++)
				{
					Gore obj = Gore.NewGoreDirect(source, new Vector2(((Entity)player).Center.X - 24f, ((Entity)player).Center.Y - 24f), default(Vector2), Main.rand.Next(61, 64), 0.75f);
					obj.velocity.X += 0.1f;
					obj.velocity.Y += 0.1f;
				}
			}
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.5f;
		player.tankPet = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.tankPetReset = false;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
