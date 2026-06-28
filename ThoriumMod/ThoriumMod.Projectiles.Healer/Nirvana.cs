using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class Nirvana : ModProjectile
{
	public bool shift;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 86;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 12;
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			((ModProjectile)this).Projectile.ai[1] = -20f;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
				float speed = 10f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center + 2f * vector, vector, ModContent.ProjectileType<NirvanaLaser>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		if (obj.dead)
		{
			((ModProjectile)this).Projectile.timeLeft = 4;
		}
		if (!shift)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 2;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 2;
		}
		if (((ModProjectile)this).Projectile.alpha > 125 && !shift)
		{
			shift = true;
		}
		if (((ModProjectile)this).Projectile.alpha <= 0)
		{
			shift = false;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 4)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
