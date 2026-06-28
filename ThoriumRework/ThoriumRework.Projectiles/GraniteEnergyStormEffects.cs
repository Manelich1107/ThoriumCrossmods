using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class GraniteEnergyStormEffects : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override string GlowTexture => "Terraria/Images/Extra_174";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().ges;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.9f;
		if (!(((ModProjectile)this).Projectile.ai[0] < 0f))
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center;
			if (((ModProjectile)this).ShouldUpdatePosition())
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).position = ((Entity)projectile2).position + ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
			}
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>((((ModProjectile)this).Projectile.ai[1] > 0f) ? ((ModProjectile)this).GlowTexture : ((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		float fade = (float)((ModProjectile)this).Projectile.timeLeft * 0.05f;
		lightColor = new Color(183, 247, 255, 0) * (float)Math.Sin(fade * (float)Math.PI);
		if (((ModProjectile)this).ShouldUpdatePosition())
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, (((ModProjectile)this).Projectile.scale + ((ModProjectile)this).Projectile.ai[2]) * new Vector2(0.065f, 0.135f) * 0.25f * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length(), (SpriteEffects)0, 0f);
		}
		else
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, (((ModProjectile)this).Projectile.scale + ((ModProjectile)this).Projectile.ai[2]) * MathHelper.SmoothStep((((ModProjectile)this).Projectile.ai[1] == 2f) ? 1f : 0f, (((ModProjectile)this).Projectile.ai[1] == 2f) ? 0f : 1f, fade), (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[1] == 0f;
	}
}
