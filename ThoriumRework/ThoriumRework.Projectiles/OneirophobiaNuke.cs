using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Projectiles;

public class OneirophobiaNuke : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_657";

	public override string GlowTexture => "ThoriumRework/Projectiles/Sparkle";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.ArmorPenetration = 1000;
	}

	public override void AI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if ((((ModProjectile)this).Projectile.ai[0] -= 1f) == 0f)
		{
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), 16f, 12f, 40, 3200f, "Lucid Nuke"));
			SoundStyle val = default(SoundStyle);
			((SoundStyle)(ref val))._002Ector("Terraria/Sounds/Item_74", (SoundType)0);
			((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
			((SoundStyle)(ref val)).Pitch = -0.9f;
			((SoundStyle)(ref val)).Volume = 3f;
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.ai[0] < -20f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] > 1f)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		float scale = 1f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/VisualShockwave", (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			scale += ((ModProjectile)this).Projectile.ai[0] * 0.05f;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(188, 109, 219, 0), new Color(224, 166, 234, 0), (0f - ((ModProjectile)this).Projectile.ai[0]) * 0.05f) * MathHelper.Min(1f, scale * 2f), Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, (0f - ((ModProjectile)this).Projectile.ai[0]) * 0.25f, (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(188, 109, 219, 0), (float)Math.PI * 2f * Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, scale * 2f, (SpriteEffects)1, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(188, 109, 219, 0), (float)Math.PI * 2f * (0f - Main.GlobalTimeWrappedHourly), Utils.Size(texture) * 0.5f, scale * 2f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(224, 166, 234, 0), (float)Math.PI * Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, scale * 1.5f, (SpriteEffects)1, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(224, 166, 234, 0), (float)Math.PI * (0f - Main.GlobalTimeWrappedHourly), Utils.Size(texture) * 0.5f, scale * 1.5f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0), (float)Math.PI / 2f * Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, scale, (SpriteEffects)1, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0), (float)Math.PI / 2f * (0f - Main.GlobalTimeWrappedHourly), Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(188, 109, 219, 0), (float)Math.PI * 2f * Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, scale * 3f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(188, 109, 219, 0), (float)Math.PI * 2f * (0f - Main.GlobalTimeWrappedHourly), Utils.Size(texture) * 0.5f, scale * 3f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(224, 166, 234, 0), (float)Math.PI * 2f * Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, scale * 2f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(224, 166, 234, 0), (float)Math.PI * 2f * (0f - Main.GlobalTimeWrappedHourly), Utils.Size(texture) * 0.5f, scale * 2f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0), (float)Math.PI * 2f * Main.GlobalTimeWrappedHourly, Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0), (float)Math.PI * 2f * (0f - Main.GlobalTimeWrappedHourly), Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
		{
			float size = (0f - ((ModProjectile)this).Projectile.ai[0]) * 0.5f * 64f;
			hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - size), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - size), (int)(size * 2f), (int)(size * 2f));
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) <= (0f - ((ModProjectile)this).Projectile.ai[0]) * 0.5f * 64f) && !(((ModProjectile)this).Projectile.ai[0] > 0f))
		{
			return false;
		}
		return null;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] > 0f;
	}
}
