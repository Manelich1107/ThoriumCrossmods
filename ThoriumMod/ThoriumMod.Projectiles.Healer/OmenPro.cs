using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class OmenPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 24;
		height = 24;
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		((ModProjectile)this).Projectile.damage = (int)((double)((ModProjectile)this).Projectile.damage * 0.9);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(153, 180, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Utils.NextBool(Main.rand, 2))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.1f, 255, default(Color), 1.25f);
			Main.dust[DustID].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.damage <= 1)
		{
			SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			for (int u = 0; u < 25; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 50f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			float num42 = 9f;
			float num43 = 4f;
			Vector2 vector2 = default(Vector2);
			((Vector2)(ref vector2))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.75f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.75f);
			float num44 = ((Entity)player).position.X + (float)(((Entity)player).width / 5) - vector2.X;
			float num45 = ((Entity)player).position.Y + (float)(((Entity)player).height / 5) - vector2.Y;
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
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.15f * (float)((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.ai[0] = 1f;
		return false;
	}
}
