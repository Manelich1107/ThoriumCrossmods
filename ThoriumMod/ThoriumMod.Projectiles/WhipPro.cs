using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class WhipPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 12f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			float num42 = 25f;
			float num43 = 5f;
			Vector2 vector2 = default(Vector2);
			((Vector2)(ref vector2))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num44 = ((Entity)player).position.X + (float)(((Entity)player).width / 2) - vector2.X;
			float num45 = ((Entity)player).position.Y + (float)(((Entity)player).height / 2) - vector2.Y;
			float num46 = (float)Math.Sqrt(num44 * num44 + num45 * num45);
			if (num46 > 3000f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			if (num46 > 0f)
			{
				num46 = num42 / num46;
			}
			num44 *= num46;
			num45 *= num46;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < num44)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && num44 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num43;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.X > num44)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && num44 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num43;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num45)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && num45 > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num43;
				}
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num45)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num43;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && num45 < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num43;
				}
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Rectangle rectangle = ((ModProjectile)this).Projectile.getRect();
				Rectangle value2 = player.getRect();
				if (((Rectangle)(ref rectangle)).Intersects(value2))
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
			((Vector2)(ref velocity)).Normalize();
		}
		Vector2 vector4 = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)player).Center;
		((Vector2)(ref vector4)).Normalize();
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.ai[1] = 20f;
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, "ThoriumMod/Projectiles/WhipPro_Chain");
	}
}
