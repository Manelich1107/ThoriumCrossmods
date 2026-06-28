using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS.Dusts;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SOTSBardHealer.Projectiles;

public class GoopwoodWiggle : BardProjectile
{
	public override string Texture => "SOTS/Projectiles/Slime/Fusion1";

	public override string GlowTexture => "SOTS/Projectiles/Slime/Fusion2";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 1;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 92;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 45;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 18))
		{
			Dust obj = Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CopyDust4>(), 0f, 0f, 0, default(Color), 1f)];
			obj.color = ((((ModProjectile)this).Projectile.ai[2] != 0f) ? new Color(130, 110, 250, 40) : new Color(250, 100, 190, 40));
			obj.noGravity = true;
			obj.fadeIn = 0.1f;
			int alpha = 255 - (int)(255f * ((float)((ModProjectile)this).Projectile.timeLeft / 60f));
			alpha = ((alpha > 255) ? 255 : alpha);
			alpha = ((alpha >= 0) ? alpha : 0);
			obj.alpha = alpha;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if ((((ModProjectile)this).Projectile.ai[1] += 1f) >= 60f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (!((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false) && ((ModProjectile)this).Projectile.timeLeft % 10 == 0)
			{
				bool wiggle = ((ModProjectile)this).Projectile.timeLeft % 4 == 0;
				if (((ModProjectile)this).Projectile.ai[2] != 0f)
				{
					wiggle = !wiggle;
				}
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
				{
					wiggle = !wiggle;
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((wiggle ? (-0.2f) : 0.2f) * ((float)Math.PI / 4f)), default(Vector2));
			}
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.tileCollide = false;
		float accel = 3f;
		Vector2 toPlayer = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)player).Center);
		float distanceToPlayer = ((Vector2)(ref toPlayer)).Length();
		distanceToPlayer = 9f / distanceToPlayer;
		toPlayer *= distanceToPlayer;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < toPlayer.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && toPlayer.X > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + accel;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X > toPlayer.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && toPlayer.X < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - accel;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < toPlayer.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && toPlayer.Y > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + accel;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > toPlayer.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - accel;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && toPlayer.Y < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - accel;
			}
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		if (!(distanceToPlayer > 3000f))
		{
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			if (!((Rectangle)(ref hitbox)).Intersects(((Entity)player).Hitbox))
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

	public override void OnKill(int timeLeft)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Dust obj = Main.dust[Dust.NewDust(((ModProjectile)this).Projectile.oldPos[k] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f, 0, 0, ModContent.DustType<CopyDust4>(), 0f, 0f, 0, default(Color), 1f)];
			obj.color = ((((ModProjectile)this).Projectile.ai[2] != 0f) ? new Color(130, 110, 250, 40) : new Color(250, 100, 190, 40)) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			obj.noGravity = true;
			obj.fadeIn = 0.1f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>((((ModProjectile)this).Projectile.ai[2] != 0f) ? ((ModProjectile)this).GlowTexture : ((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		Color color = default(Color);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			((Color)(ref color))._002Ector(110, 110, 110, 0);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin;
			color = ((ModProjectile)this).Projectile.GetAlpha(color) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.5f;
			for (int j = 0; j < 5; j++)
			{
				float x = (float)Main.rand.Next(-10, 11) * 0.1f;
				float y = (float)Main.rand.Next(-10, 11) * 0.1f;
				if (!((Vector2)(ref ((ModProjectile)this).Projectile.oldPos[k])).Equals(((Entity)((ModProjectile)this).Projectile).position))
				{
					Main.spriteBatch.Draw(texture, drawPos + new Vector2(x, y), (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, (float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length, (SpriteEffects)0, 0f);
				}
			}
		}
		return false;
	}
}
