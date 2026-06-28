using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class ScrapGuitar2 : BardProjectile
{
	public override string Texture => "CalamityBardHealer/Items/ScrapGuitar";

	public override string GlowTexture => "CalamityBardHealer/Projectiles/Slash_3";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + new Vector2(33.25f - player.gravDir * 0.25f, -17f) * player.Directions;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		((ModProjectile)this).Projectile.rotation = (float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemLocation = Vector2.Zero;
		player.itemTime = (player.itemAnimation = 2);
		float totalTime = player.itemTimeMax;
		float swingTime = ((ModProjectile)this).Projectile.ai[0]++;
		if (swingTime == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = player.compositeFrontArm.rotation;
		}
		if (swingTime < totalTime)
		{
			player.compositeFrontArm.rotation = MathHelper.SmoothStep(player.compositeFrontArm.rotation, -3.926991f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, swingTime / totalTime);
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.SmoothStep(((Entity)((ModProjectile)this).Projectile).Center, player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation + (player.gravDir - 1f) * ((float)Math.PI / 2f)), swingTime / totalTime);
			((Entity)((ModProjectile)this).Projectile).position.X -= (float)Math.Sin((float)Math.PI * swingTime / totalTime) * 17f * (float)((ModProjectile)this).Projectile.spriteDirection;
			((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep(((ModProjectile)this).Projectile.rotation, (float)Math.PI * -3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, swingTime / totalTime);
		}
		else if (swingTime < totalTime * 2f)
		{
			if ((((ModProjectile)this).Projectile.localAI[1] += 1f) == 1f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			swingTime -= totalTime;
			player.compositeFrontArm.rotation = MathHelper.SmoothStep(-3.926991f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, MathHelper.SmoothStep(0f, 1f, swingTime / totalTime));
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation + (player.gravDir - 1f) * ((float)Math.PI / 2f));
			((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep((float)Math.PI * -3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, (float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, MathHelper.SmoothStep(0f, 1f, swingTime / totalTime));
		}
		else if (swingTime < totalTime * 3f)
		{
			swingTime -= totalTime * 2f;
			player.compositeFrontArm.rotation = MathHelper.SmoothStep((float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, ((ModProjectile)this).Projectile.localAI[0], swingTime / totalTime);
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.SmoothStep(player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation + (player.gravDir - 1f) * ((float)Math.PI / 2f)), ((Entity)((ModProjectile)this).Projectile).Center, swingTime / totalTime);
			((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep((float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, ((ModProjectile)this).Projectile.rotation, swingTime / totalTime);
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			target.AddBuff(thorium.Find<ModBuff>("Tuned").Type, 180, false);
		}
		Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().HealInspiration(3, false);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 70f * (float)((Entity)((ModProjectile)this).Projectile).direction * ((ModProjectile)this).Projectile.scale, 32f * ((ModProjectile)this).Projectile.scale * 0.5f, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0);
		if (player.gravDir < 0f)
		{
			spriteEffects = (SpriteEffects)(spriteEffects | 2);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation - (float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 10 : (texture.Width - 10)), (float)((player.gravDir < 0f) ? (texture.Height - 10) : 10)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		float totalTime = player.itemTimeMax;
		float swingTime = ((ModProjectile)this).Projectile.ai[0];
		if (swingTime < totalTime)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 255, 0) * 0.25f * (swingTime / totalTime) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation - (float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 10 : (texture.Width - 10)), (float)((player.gravDir < 0f) ? (texture.Height - 10) : 10)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
			for (int i = 0; i < 3; i++)
			{
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * 2f * (float)i / 3f + Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f) * (float)((ModProjectile)this).Projectile.spriteDirection), default(Vector2)) * (float)Math.Sin((float)Math.PI * swingTime / totalTime) * 8f - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 255, 0) * 0.25f * (swingTime / totalTime) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation - (float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 10 : (texture.Width - 10)), (float)((player.gravDir < 0f) ? (texture.Height - 10) : 10)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
			}
		}
		else if (swingTime < totalTime * 2f)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 255, 0) * (1f - (swingTime - totalTime) / totalTime) * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation - (float)Math.PI * 3f / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * player.gravDir, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 10 : (texture.Width - 10)), (float)((player.gravDir < 0f) ? (texture.Height - 10) : 10)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 255, 0) * MathHelper.Max((float)Math.Sin((float)Math.PI * MathHelper.SmoothStep(0f, 1f, MathHelper.SmoothStep(0f, 1f, (swingTime - totalTime) / totalTime))) - 0.6f, 0f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.85f, spriteEffects, 0f);
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
