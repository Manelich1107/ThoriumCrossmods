using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class FacundoYPanfilo : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 480;
		((ModProjectile)this).Projectile.penetrate = 7;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
	}

	public override void AI()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < -1f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1];
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).position = ((Entity)projectile).position + ((((Entity)npc).position - ((Entity)npc).oldPosition) / (float)((ModProjectile)this).Projectile.MaxUpdates - ((Entity)((ModProjectile)this).Projectile).velocity);
			((ModProjectile)this).Projectile.frame = 2;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		else if (((ModProjectile)this).Projectile.ai[0] > -1f)
		{
			if (((Entity)Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]]).active && Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]].ai[2] > 0f)
			{
				Projectile p = Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]];
				if (((Entity)((ModProjectile)this).Projectile).Distance(((Entity)p).Center) > 160f)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					((Entity)projectile2).velocity = ((Entity)projectile2).velocity + Vector2.Normalize(((Entity)p).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.35f;
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
				}
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)p).Center);
			}
			else
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			if (++projectile4.frameCounter >= 16)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			((ModProjectile)this).Projectile.frame = ((ModProjectile)this).Projectile.frameCounter / 4;
		}
		if (((ModProjectile)this).Projectile.ai[0] > -1f && ((Entity)Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]]).active && Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]].ai[0] == -1f)
		{
			Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]].ai[0] = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 11; i++)
		{
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 8f, 8f) * ((ModProjectile)this).Projectile.scale, 5, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale);
			obj.velocity = Utils.NextVector2Circular(Main.rand, 2f, 2f);
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale + 1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] > -1f && ((Entity)Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]]).active)
		{
			Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]].ai[0] = -2f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		bool other = ((ModProjectile)this).Projectile.ai[1] > 0f;
		if (((ModProjectile)this).Projectile.ai[0] > -1f && ((Entity)Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]]).active)
		{
			Texture2D chain = (Texture2D)ModContent.Request<Texture2D>("SpookyBardHealer/Projectiles/FacundoYPanfilo_Chain", (AssetRequestMode)2);
			Projectile p = Main.projectile[(int)((ModProjectile)this).Projectile.ai[0]];
			float toTwin = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)p).Center);
			int height = chain.Height / 2;
			int maxDist = (int)(((Entity)p).Distance(((Entity)((ModProjectile)this).Projectile).Center) / (float)height / 2f);
			for (int i = 0; i <= maxDist; i++)
			{
				Vector2 towardTwin = Vector2.Lerp(((Entity)p).Center, ((Entity)((ModProjectile)this).Projectile).Center, 0.5f) + Utils.ToRotationVector2(toTwin) * (float)height * (float)i;
				int stretch = ((i == maxDist) ? (height - (int)((Entity)((ModProjectile)this).Projectile).Distance(towardTwin)) : 0);
				Main.EntitySpriteDraw(chain, towardTwin - Main.screenPosition, (Rectangle?)new Rectangle(0, (i % 2 != 0) ? height : 0, chain.Width, height - stretch), Lighting.GetColor((int)(towardTwin.X / 16f), (int)(towardTwin.Y / 16f)), toTwin - (float)Math.PI / 2f, new Vector2((float)chain.Width * 0.5f, 0f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(other ? "SpookyBardHealer/Projectiles/Panfilo" : "SpookyBardHealer/Projectiles/Facundo", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(other ? 14 : 12), (float)(other ? 34 : 22)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
