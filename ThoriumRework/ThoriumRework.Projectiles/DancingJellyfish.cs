using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class DancingJellyfish : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().jelly;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		bool colliding = Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height) || ((Entity)((ModProjectile)this).Projectile).wet;
		if (colliding && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else if (!colliding && ((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.5f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			if (colliding)
			{
				((ModProjectile)this).Projectile.ai[0] -= 1f;
			}
			else
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.9f;
			}
			if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 0.5f)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			if (((ModProjectile)this).Projectile.ai[0] == 3f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += ((((((Entity)((ModProjectile)this).Projectile).velocity.X != 0f) ? Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X) : ((Entity)((ModProjectile)this).Projectile).whoAmI) % 2 == 0) ? 2 : (-2));
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.5f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.5f;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.95f;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.alpha -= 15;
		}
		int type = 64;
		type = ((((ModProjectile)this).Projectile.ai[1] == 1f) ? 63 : ((((ModProjectile)this).Projectile.ai[1] != 2f) ? 64 : 103));
		Projectile projectile7 = ((ModProjectile)this).Projectile;
		if (++projectile7.frameCounter > 4)
		{
			bool shock = ((ModProjectile)this).Projectile.ai[0] == 2f;
			Projectile projectile8 = ((ModProjectile)this).Projectile;
			if (++projectile8.frame > (shock ? (Main.npcFrameCount[type] - 1) : 3))
			{
				((ModProjectile)this).Projectile.frame = (shock ? 3 : 0);
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color val = (Color)(type switch
		{
			63 => Color.Blue, 
			103 => Color.Green, 
			_ => Color.Pink, 
		}) * ((ModProjectile)this).Projectile.Opacity;
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		int type = 64;
		type = ((((ModProjectile)this).Projectile.ai[1] == 1f) ? 63 : ((((ModProjectile)this).Projectile.ai[1] != 2f) ? 64 : 103));
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/NPC_" + type, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.npcFrameCount[type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.npcFrameCount[type]), lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width, (float)(texture.Height / Main.npcFrameCount[type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
