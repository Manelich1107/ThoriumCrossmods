using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class TerrariumHyperDiscPro : ModProjectile
{
	public Color currentColor = new Color(255, 255, 255, 100);

	public int rColor = 255;

	public bool rColorAllow;

	public int gColor = 128;

	public bool gColorAllow = true;

	public int bColor;

	public bool bColorAllow = true;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 60;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, currentColor * 0.15f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f, (SpriteEffects)0, 0f);
		SpriteEffects effects = (SpriteEffects)(!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f));
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, drawPos, (Rectangle?)null, currentColor * 0.25f, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, effects, 0f);
		}
		return true;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 2;
		height = ((Entity)((ModProjectile)this).Projectile).height / 2;
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 120, false);
	}

	public override void AI()
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		rColor += (rColorAllow ? 10 : (-10));
		gColor += (gColorAllow ? 10 : (-10));
		bColor += (bColorAllow ? 10 : (-10));
		if (rColor >= 255)
		{
			rColorAllow = false;
		}
		else if (rColor <= 0)
		{
			rColorAllow = true;
		}
		if (gColor >= 255)
		{
			gColorAllow = false;
		}
		else if (gColor <= 0)
		{
			gColorAllow = true;
		}
		if (bColor >= 255)
		{
			bColorAllow = false;
		}
		else if (bColor <= 0)
		{
			bColorAllow = true;
		}
		currentColor = new Color(rColor, gColor, bColor, 200);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 45f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			return;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		float accel = 4f;
		Vector2 toPlayer = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center);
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
			if (!((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Hitbox))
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
}
