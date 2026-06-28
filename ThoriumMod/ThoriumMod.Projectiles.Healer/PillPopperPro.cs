using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class PillPopperPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		fadeOutTime = 32;
		fadeOutSpeed = 8;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color * 0.35f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		int dust1 = 90;
		int dust2 = 87;
		float scale1 = 1f;
		float scale2 = 1f;
		if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			dust1 = 88;
			dust2 = 87;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 2f)
		{
			dust1 = 90;
			dust2 = 88;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 3f)
		{
			target.AddBuff(153, 90, false);
			dust1 = 65;
			dust2 = 173;
			scale1 = 1.5f;
		}
		for (int u = 0; u < 5; u++)
		{
			int dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dust1, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), scale1);
			Main.dust[dust3].noGravity = true;
			Main.dust[dust3].noLight = true;
			dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dust2, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), scale2);
			Main.dust[dust3].noGravity = true;
			Main.dust[dust3].noLight = true;
		}
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[1];
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.965f;
		if (((ModProjectile)this).Projectile.timeLeft < 120)
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.rotation += 0.15f;
			}
			else
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.rotation -= 0.15f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		Collision.HitTiles(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
		int dust1 = 90;
		int dust2 = 87;
		float scale1 = 1f;
		float scale2 = 1f;
		if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			dust1 = 88;
			dust2 = 87;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 2f)
		{
			dust1 = 90;
			dust2 = 88;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 3f)
		{
			dust1 = 65;
			dust2 = 173;
			scale1 = 1.5f;
		}
		for (int u = 0; u < 8; u++)
		{
			int dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dust1, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), scale1);
			Main.dust[dust3].noGravity = true;
			Main.dust[dust3].noLight = true;
			dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dust2, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), scale2);
			Main.dust[dust3].noGravity = true;
			Main.dust[dust3].noLight = true;
		}
		return true;
	}
}
