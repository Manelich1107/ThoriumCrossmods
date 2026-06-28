using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

/// <summary>
/// Base class for shoulder guardians. Does not utilize any ai arrays
/// </summary>
public abstract class ShoulderGuardianProBase : ThoriumProjectile
{
	public virtual bool TiltWhenFarAway => true;

	public virtual int FrameSpeed => 0;

	public virtual Vector3 LightColor => Vector3.Zero;

	public sealed override void SetStaticDefaults()
	{
		ThoriumCacheHandler.ProjShoulderGuardian.Add(((ModProjectile)this).Projectile.type);
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.minionSlots = 1f;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.netImportant = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public abstract void CheckActive(Player player);

	public virtual void SafeAI(Player player)
	{
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		CheckActive(player);
		SafeAI(player);
		if (LightColor != Vector3.Zero)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, LightColor);
		}
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		Vector2 relativeToPlayer = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		relativeToPlayer.X += 40 * ((Entity)((ModProjectile)this).Projectile).direction;
		relativeToPlayer.Y -= 40f;
		float length = ((Vector2)(ref relativeToPlayer)).Length();
		if (length > 1000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		float inertia = 3f;
		float speed = 4f;
		if (length > 200f)
		{
			speed += (length - 200f) * 0.1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		if (length < speed)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.25f;
			speed = length;
		}
		if (relativeToPlayer.X != 0f || relativeToPlayer.Y != 0f)
		{
			((Vector2)(ref relativeToPlayer)).Normalize();
			relativeToPlayer *= speed;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + relativeToPlayer) / inertia;
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 6f)
		{
			if (TiltWhenFarAway)
			{
				float rot = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
				if (Math.Abs(((ModProjectile)this).Projectile.rotation - rot) >= 3.14f)
				{
					if (rot < ((ModProjectile)this).Projectile.rotation)
					{
						Projectile projectile2 = ((ModProjectile)this).Projectile;
						projectile2.rotation -= 6.28f;
					}
					else
					{
						Projectile projectile3 = ((ModProjectile)this).Projectile;
						projectile3.rotation += 6.28f;
					}
				}
				((ModProjectile)this).Projectile.rotation = (((ModProjectile)this).Projectile.rotation * 4f + rot) / 5f;
			}
		}
		else
		{
			if (((ModProjectile)this).Projectile.rotation > 3.14f)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.rotation -= 6.28f;
			}
			if (Math.Abs(((ModProjectile)this).Projectile.rotation) < 0.01f)
			{
				((ModProjectile)this).Projectile.rotation = 0f;
			}
			else
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				projectile5.rotation *= 0.9f;
			}
		}
		if (FrameSpeed > 0)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > FrameSpeed)
			{
				Projectile projectile7 = ((ModProjectile)this).Projectile;
				projectile7.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
