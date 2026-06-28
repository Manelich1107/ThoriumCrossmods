using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SpringHookPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projHook[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override bool? CanUseGrapple(Player player)
	{
		int hooksOut = 0;
		for (int l = 0; l < 1000; l++)
		{
			if (((Entity)Main.projectile[l]).active && Main.projectile[l].owner == Main.myPlayer && Main.projectile[l].type == ((ModProjectile)this).Projectile.type)
			{
				hooksOut++;
			}
		}
		if (hooksOut > 0)
		{
			return false;
		}
		return true;
	}

	public override void AI()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector15 = default(Vector2);
		((Vector2)(ref vector15))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		float num167 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) - vector15.X;
		float num168 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height / 2) - vector15.Y;
		float num169 = (float)Math.Sqrt(num167 * num167 + num168 * num168);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (num169 > 250f)
			{
				((ModProjectile)this).Projectile.ai[0] = 2f;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 5f)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 8f)
			{
				((ModProjectile)this).Projectile.ai[1] = 8f;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 10f)
			{
				((ModProjectile)this).Projectile.ai[1] = 15f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.3f;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
			else
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 4)
			{
				Player obj = Main.player[((ModProjectile)this).Projectile.owner];
				((Entity)obj).velocity = Vector2.Zero;
				Vector2 vector16 = ((Entity)obj).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float speed = 12f;
				float mag = ((Vector2)(ref vector16)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector16 *= mag;
				}
				((Entity)obj).velocity.X = vector16.X;
				((Entity)obj).velocity.Y = vector16.Y;
				obj.fallStart = (int)(((Entity)obj).position.Y / 16f);
				SoundEngine.PlaySound(ref SoundID.Item56, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.ai[0] = 2f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(num168, num167) - 1.57f;
			if (num169 < 50f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			num169 = 20f / num169;
			num167 *= num169;
			num168 *= num169;
			((Entity)((ModProjectile)this).Projectile).velocity.X = num167 * 1.5f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = num168 * 1.5f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
			else
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((Entity)((ModProjectile)this).Projectile).velocity = oldVelocity;
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
	}
}
