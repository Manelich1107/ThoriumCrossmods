using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class HolyGoat : ModProjectile
{
	public int bubbleFrameCounter;

	public int bubbleFrame;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(198);
		((ModProjectile)this).Projectile.light = 0.35f;
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 48;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Bubble3_4Frame", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, 4, 0, bubbleFrame, 0, 0);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
		Vector2 drawOrigin = Utils.Size(frame) / 2f;
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 100) * 0.25f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f, (SpriteEffects)0, 0f);
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].hornet = false;
		return true;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.75f, 0.5f, 0.25f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.lightPetGoat = false;
		}
		if (modPlayer.lightPetGoat)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 250000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		if (((ModProjectile)this).Projectile.localAI[0] >= 10f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		Vector2 vector103 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		vector103.X += 40 * ((Entity)((ModProjectile)this).Projectile).direction;
		vector103.Y -= 40f;
		float num886 = ((Vector2)(ref vector103)).Length();
		if (num886 > 1000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		float num887 = 3f;
		float num888 = 4f;
		if (num886 > 200f)
		{
			num888 += (num886 - 200f) * 0.1f;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		if (num886 < num888)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.25f;
			num888 = num886;
		}
		if (vector103.X != 0f || vector103.Y != 0f)
		{
			((Vector2)(ref vector103)).Normalize();
			vector103 *= num888;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (num887 - 1f) + vector103) / num887;
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 6f)
		{
			float num889 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
			if ((double)Math.Abs(((ModProjectile)this).Projectile.rotation - num889) >= 3.14)
			{
				if (num889 < ((ModProjectile)this).Projectile.rotation)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					projectile2.rotation -= 6.28f;
				}
				else
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.rotation += 6.28f;
				}
			}
			((ModProjectile)this).Projectile.rotation = (((ModProjectile)this).Projectile.rotation * 4f + num889) / 5f;
		}
		else
		{
			if ((double)((ModProjectile)this).Projectile.rotation > 3.14)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.rotation -= 6.28f;
			}
			if ((double)((ModProjectile)this).Projectile.rotation > -0.01 && (double)((ModProjectile)this).Projectile.rotation < 0.01)
			{
				((ModProjectile)this).Projectile.rotation = 0f;
				return;
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.rotation *= 0.9f;
		}
	}

	public override void PostAI()
	{
		bubbleFrameCounter++;
		if (bubbleFrameCounter > 6)
		{
			bubbleFrame++;
			bubbleFrameCounter = 0;
		}
		if (bubbleFrame >= 4)
		{
			bubbleFrame = 0;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 5)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
