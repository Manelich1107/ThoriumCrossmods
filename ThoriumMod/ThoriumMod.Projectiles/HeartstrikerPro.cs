using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class HeartstrikerPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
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
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (!(((ModProjectile)this).Projectile.ai[1] >= 12f))
			{
				return;
			}
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.ai[1] = 0f;
			((ModProjectile)this).Projectile.netUpdate = true;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				int type = ModContent.ProjectileType<HeartstrikerPro2>();
				int damage = (int)((float)((ModProjectile)this).Projectile.damage * 0.75f);
				float kb = 2f;
				float numberProjectiles = 3f;
				float rotation = MathHelper.ToRadians(15f);
				for (int i = 0; (float)i < numberProjectiles; i++)
				{
					Vector2 perturbedSpeed = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 0.5f;
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, perturbedSpeed, type, damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
			return;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - 1.57f;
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
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.ai[1] = 20f;
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
	}
}
