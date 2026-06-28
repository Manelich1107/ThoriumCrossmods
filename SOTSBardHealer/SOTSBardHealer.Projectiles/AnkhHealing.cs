using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS.Dusts;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class AnkhHealing : ModProjectile
{
	public override string Texture => "SOTS/Projectiles/Pyramid/GhastDrop";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[(int)((ModProjectile)this).Projectile.ai[0]];
		if (!((Entity)player).active || player.dead)
		{
			player = Main.player[((ModProjectile)this).Projectile.owner];
		}
		Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
		if (((Rectangle)(ref hitbox)).Intersects(((Entity)player).Hitbox) && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], player, 12, 180))
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(player.MountedCenter - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			float dustRotation = ((i == 0) ? ((ModProjectile)this).Projectile.rotation : Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]));
			Dust.NewDustPerfect(((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f, ModContent.DustType<CopyDust4>(), (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(1f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * 1.5f).rotation = dustRotation;
			int spid = (int)(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() / 4f);
			if (spid > 0 && i > 0)
			{
				for (int j = 0; j < spid; j++)
				{
					Dust.NewDustPerfect(Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[i], ((ModProjectile)this).Projectile.oldPos[i - 1], (float)j / (float)spid) + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f, ModContent.DustType<CopyDust4>(), (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(MathHelper.Lerp(1f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), MathHelper.Lerp(1f, 0.1f, (float)(i - 1) / (float)((ModProjectile)this).Projectile.oldPos.Length), (float)j / (float)spid) * 1.5f).rotation = dustRotation;
				}
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset, (Rectangle?)null, Color.White, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.5f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[j] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color white = Color.White;
				float num = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[j] - ((ModProjectile)this).Projectile.oldPos[j - 1]);
				Vector2 val3 = new Vector2(2f, (float)texture.Height) * 0.5f;
				Vector2 val4 = ((ModProjectile)this).Projectile.oldPos[j - 1] - ((ModProjectile)this).Projectile.oldPos[j];
				Main.EntitySpriteDraw(texture, val, val2, white, num, val3, new Vector2(((Vector2)(ref val4)).Length(), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.5f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}
}
