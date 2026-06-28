using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossStarScouter;

namespace ThoriumRework.Projectiles;

public class StarScouterEffects : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override string GlowTexture => "Terraria/Images/Extra_174";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().scout;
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
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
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
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).position = ((Entity)projectile3).position + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * ((npc.ModNPC is StarScouter) ? 30f : ((npc.ModNPC is ScouterCoreBase) ? 16f : 0f)) * npc.scale;
			}
			else
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				((Entity)projectile4).position = ((Entity)projectile4).position + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * ((npc.ModNPC is StarScouter) ? (-4f) : ((npc.ModNPC is ScouterCoreBase) ? 6f : 0f)) * npc.scale;
			}
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>((((ModProjectile)this).Projectile.ai[1] > 1f) ? ((ModProjectile)this).GlowTexture : ((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		float fade = (float)((ModProjectile)this).Projectile.timeLeft * 0.05f;
		_003F val;
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			ModNPC modNPC = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]].ModNPC;
			ScouterCoreBase core = (ScouterCoreBase)(object)((modNPC is ScouterCoreBase) ? modNPC : null);
			if (core != null)
			{
				val = new Color((int)(core.lightColor.X * 255f), (int)(core.lightColor.Y * 255f), (int)(core.lightColor.Z * 255f), 0) * 2f;
				goto IL_00d2;
			}
		}
		val = new Color(189, 48, 255, 0);
		goto IL_00d2;
		IL_00d2:
		lightColor = (Color)val * (float)Math.Sin(fade * (float)Math.PI);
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
		if (((ModProjectile)this).Projectile.ai[1] != 0f)
		{
			return ((ModProjectile)this).Projectile.ai[1] == 1f;
		}
		return true;
	}
}
