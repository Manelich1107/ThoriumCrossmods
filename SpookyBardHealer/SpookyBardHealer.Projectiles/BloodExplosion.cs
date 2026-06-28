using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class BloodExplosion : ModProjectile
{
	public override string GlowTexture => "SpookyBardHealer/Projectiles/Shockwave";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.ArmorPenetration = 1000;
	}

	public override void AI()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if ((((ModProjectile)this).Projectile.timeLeft + 1) % 2 == 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frame++;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 10 && Main.myPlayer == ((ModProjectile)this).Projectile.owner && !(((ModProjectile)this).Projectile.ai[0] <= 0f))
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center, Vector2.Zero, ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, ((ModProjectile)this).Projectile.ai[0] - 1f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White;
		((Color)(ref lightColor)).A = 0;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		lightColor = Color.DarkRed;
		((Color)(ref lightColor)).A = 0;
		lightColor *= (float)((ModProjectile)this).Projectile.timeLeft * 0.1f;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, MathHelper.SmoothStep(2f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.1f), (SpriteEffects)0, 0f);
		return false;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		float size = MathHelper.SmoothStep(256f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.1f);
		hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - size), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - size), (int)(size * 2f), (int)(size * 2f));
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) > MathHelper.SmoothStep(256f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.1f)))
		{
			return null;
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
