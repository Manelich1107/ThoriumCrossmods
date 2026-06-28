using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class CandleCoveStorm : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_238";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 17;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 17;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), Main.screenPosition + new Vector2((float)Main.rand.Next(Main.screenWidth + 1), (float)Main.rand.Next(42)), Vector2.UnitY * 16f, ModContent.ProjectileType<CandleCoveRain>(), ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Top;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return false;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 15)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 3;
		for (int i = -2; i < 42; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				Main.EntitySpriteDraw(texture, new Vector2((float)(i * texture.Width) * 0.8f + (float)Math.Sin((float)Math.PI * Main.GlobalTimeWrappedHourly + (float)j) * (float)texture.Width, (float)(j * texture.Height / Main.projFrames[238] / 2) + (float)Math.Sin((float)Math.PI * Main.GlobalTimeWrappedHourly + (float)i) * 1.5f), (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[238] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[238]), Color.White * ((ModProjectile)this).Projectile.Opacity, 0f, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[238])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		return false;
	}
}
