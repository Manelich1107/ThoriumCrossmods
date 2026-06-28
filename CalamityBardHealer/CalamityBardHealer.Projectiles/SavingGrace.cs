using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class SavingGrace : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Projectiles/Sparkle";

	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 20;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha == 255)
		{
			((ModProjectile)this).Projectile.spriteDirection = (int)((ModProjectile)this).Projectile.ai[0];
		}
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 15;
		}
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += ((ModProjectile)this).Projectile.ai[0];
			if (((ModProjectile)this).Projectile.ai[1] < -9f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[0];
				((ModProjectile)this).Projectile.ai[1] = -9f;
			}
			else if (((ModProjectile)this).Projectile.ai[1] > 9f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f - ((ModProjectile)this).Projectile.ai[0];
				((ModProjectile)this).Projectile.ai[1] = 9f;
			}
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1]) * 0.5f), default(Vector2));
		if (((ModProjectile)this).Projectile.ai[2] < 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			if (((ModProjectile)this).Projectile.timeLeft > 17)
			{
				((ModProjectile)this).Projectile.timeLeft = 17;
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 295 && ((ModProjectile)this).Projectile.ai[2] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float maxRange = 3200f;
			for (int i = 0; i < 255; i++)
			{
				if (i != ((ModProjectile)this).Projectile.owner && !Main.player[i].dead && ((Entity)Main.player[i]).active && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.player[i]).Center, 0, 0) && ((Entity)Main.player[i]).Distance(Main.MouseWorld) < maxRange && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == Main.player[((ModProjectile)this).Projectile.owner].team)
				{
					maxRange = ((Entity)Main.player[i]).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[2] = i + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[2] > 0f)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else
		{
			if (!(((ModProjectile)this).Projectile.ai[2] > 0f))
			{
				return;
			}
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Hitbox))
			{
				int healAmount = 24;
				if (Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1].statLife < Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1].statLifeMax2 / 10)
				{
					healAmount = Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1].statLifeMax2 - Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1].statLife;
				}
				if (HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1], healAmount, 120) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					((ModProjectile)this).Projectile.ai[2] = -1f;
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), 0.5f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		lightColor = ((((ModProjectile)this).Projectile.spriteDirection > 0) ? Color.Cyan : Color.Magenta) * 0.6f;
		((Color)(ref lightColor)).A = 0;
		for (int k = 1; k <= 2; k++)
		{
			for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
			{
				if (i == 0)
				{
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, (Color)((k == 1) ? (lightColor * MathHelper.Lerp(2f, 0.2f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length)) : new Color(150, 150, 150, 0)), Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * ((k == 1) ? 1f : 0.3f), (SpriteEffects)0, 0f);
				}
				else
				{
					Main.EntitySpriteDraw(glowTexture, ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, (Color)((k == 1) ? (lightColor * MathHelper.Lerp(1f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length)) : new Color(150, 150, 150, 0)), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]) + (float)Math.PI / 2f, Utils.Size(glowTexture) / 2f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f * ((k > 1) ? MathHelper.Lerp(0.2f, 0.02f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) : 1f), 1.15f), (SpriteEffects)0, 0f);
				}
			}
		}
		return false;
	}
}
