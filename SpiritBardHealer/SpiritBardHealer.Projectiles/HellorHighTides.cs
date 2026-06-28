using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritBardHealer.Projectiles;

public class HellorHighTides : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				4,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 320;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.22f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float f;
			for (f = ((Entity)((ModProjectile)this).Projectile).Top.Y; !Collision.SolidCollision(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, f), 0, 0) && f < ((Entity)((ModProjectile)this).Projectile).Bottom.Y + (float)(((Entity)((ModProjectile)this).Projectile).height * 2); f += 1f)
			{
			}
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI("ClubSmash"), new Vector2((float)((int)((Entity)((ModProjectile)this).Projectile).position.X + 8), ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height), -Vector2.UnitY * 12f, ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, MathHelper.Max(1f, f + 16f), 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < ((Entity)((ModProjectile)this).Projectile).Top.Y)
		{
			return false;
		}
		lightColor = new Color(255, 255, 255, 100) * ((ModProjectile)this).Projectile.Opacity * (MathHelper.Min(15f, (float)((ModProjectile)this).Projectile.timeLeft) / 15f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Top - Main.screenPosition, (Rectangle?)null, lightColor, 0f, new Vector2((float)(texture.Width / 2), 0f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Top + Vector2.UnitY * (float)texture.Height - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height - 1, texture.Width, 1), lightColor, 0f, new Vector2((float)(texture.Width / 2), 0f), ((ModProjectile)this).Projectile.scale * new Vector2(1f, MathHelper.Max(0f, Math.Abs(((ModProjectile)this).Projectile.ai[0] - ((Entity)((ModProjectile)this).Projectile).Top.Y) - (float)texture.Height)), (SpriteEffects)0, 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			return null;
		}
		return false;
	}
}
