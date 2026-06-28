using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class DoomsdayCatharsis : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Items/DoomsdayCatharsis";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 76;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.scale = 2f;
	}

	public override void AI()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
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
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(((ModProjectile)this).Projectile.ai[1], ((ModProjectile)this).Projectile.ai[2]);
		if (Main.myPlayer == ((Entity)player).whoAmI && ((ModProjectile)this).Projectile.timeLeft > 80 && ((ModProjectile)this).Projectile.timeLeft < 100 && ((ModProjectile)this).Projectile.timeLeft % 5 == 0)
		{
			int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)((Entity)((ModProjectile)this).Projectile).width / 2f, ((Entity)((ModProjectile)this).Projectile).velocity, ModContent.ProjectileType<DoomsdayToot>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, ((ModProjectile)this).Projectile.ai[0], 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((ModProjectile)this).Projectile.rotation < -(float)Math.PI / 2f || ((ModProjectile)this).Projectile.rotation > (float)Math.PI / 2f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += (float)Math.PI;
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		else
		{
			((ModProjectile)this).Projectile.spriteDirection = 1;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		lightColor *= MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Vector2 scaleMultiplier = Vector2.One;
		if (((ModProjectile)this).Projectile.timeLeft > 120)
		{
			((Vector2)(ref scaleMultiplier))._002Ector(MathHelper.SmoothStep(0.8f, 1f, (float)(((ModProjectile)this).Projectile.timeLeft - 135) / 45f), MathHelper.SmoothStep(1.2f, 1f, (float)(((ModProjectile)this).Projectile.timeLeft - 120) / 60f));
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 90)
		{
			((Vector2)(ref scaleMultiplier))._002Ector(MathHelper.SmoothStep(1.2f, 0.8f, (float)(((ModProjectile)this).Projectile.timeLeft - 90) / 45f), MathHelper.SmoothStep(0.8f, 1.2f, (float)(((ModProjectile)this).Projectile.timeLeft - 90) / 30f));
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 60)
		{
			((Vector2)(ref scaleMultiplier))._002Ector(MathHelper.SmoothStep(1f, 1.2f, (float)(((ModProjectile)this).Projectile.timeLeft - 45) / 45f), MathHelper.SmoothStep(1f, 0.8f, (float)(((ModProjectile)this).Projectile.timeLeft - 60) / 30f));
		}
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			center.Y += MathHelper.SmoothStep(0f, (float)(Main.screenHeight / 2) - ((ModProjectile)this).Projectile.ai[2] + (float)texture.Height, MathHelper.Max(0f, (float)(((ModProjectile)this).Projectile.timeLeft - 150)) / 30f);
		}
		Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, MathHelper.SmoothStep(((ModProjectile)this).Projectile.rotation, (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection - (float)Math.PI / 2f, MathHelper.Max(0f, (float)(((ModProjectile)this).Projectile.timeLeft - 150)) / 30f), Utils.Size(texture) / 2f, scaleMultiplier * ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		if (((ModProjectile)this).Projectile.timeLeft < 80)
		{
			return false;
		}
		lightColor = Color.Gold * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		if (((ModProjectile)this).Projectile.timeLeft > 100)
		{
			lightColor *= MathHelper.SmoothStep(1f, 0f, (float)(((ModProjectile)this).Projectile.timeLeft - 100) / 80f);
		}
		else
		{
			lightColor *= MathHelper.SmoothStep(0f, 1f, (float)(((ModProjectile)this).Projectile.timeLeft - 80) / 20f);
		}
		((Color)(ref lightColor)).A = 0;
		Main.EntitySpriteDraw(texture, center, (Rectangle?)null, lightColor, MathHelper.SmoothStep(((ModProjectile)this).Projectile.rotation, (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection - (float)Math.PI / 2f, MathHelper.Max(0f, (float)(((ModProjectile)this).Projectile.timeLeft - 150)) / 30f), Utils.Size(texture) / 2f, scaleMultiplier * ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
