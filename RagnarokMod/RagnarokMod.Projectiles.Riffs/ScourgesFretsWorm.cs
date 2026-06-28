using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.Riffs;

public class ScourgesFretsWorm : BardProjectile
{
	private static Asset<Texture2D> HeadTexture;

	private static Asset<Texture2D> BodyTexture;

	private static Asset<Texture2D> BodyTexture2;

	private static Asset<Texture2D> BodyTexture3;

	private static Asset<Texture2D> BodyTexture4;

	private static Asset<Texture2D> TailTexture;

	private int SegmentCount = 14;

	private float OrbitRadius = 90f;

	private float OrbitSpeed = 0.02f;

	private int SegmentOffset = 31;

	private int FrameCount = 7;

	private int FrameSpeed = 10;

	private float alpha = 0f;

	private int fadetimer = 60;

	private bool dying = false;

	public override string Texture => "CalamityMod/NPCs/DesertScourge/DesertNuisanceHead";

	public override void SetStaticDefaults()
	{
		if (!Main.dedServ)
		{
			HeadTexture = ModContent.Request<Texture2D>("CalamityMod/NPCs/DesertScourge/DesertNuisanceHead", (AssetRequestMode)2);
			BodyTexture = ModContent.Request<Texture2D>("CalamityMod/NPCs/DesertScourge/DesertNuisanceBody", (AssetRequestMode)2);
			BodyTexture2 = ModContent.Request<Texture2D>("CalamityMod/NPCs/DesertScourge/DesertNuisanceBody2", (AssetRequestMode)2);
			BodyTexture3 = ModContent.Request<Texture2D>("CalamityMod/NPCs/DesertScourge/DesertNuisanceBody3", (AssetRequestMode)2);
			BodyTexture4 = ModContent.Request<Texture2D>("CalamityMod/NPCs/DesertScourge/DesertNuisanceBody4", (AssetRequestMode)2);
			TailTexture = ModContent.Request<Texture2D>("CalamityMod/NPCs/DesertScourge/DesertNuisanceTail", (AssetRequestMode)2);
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = int.MaxValue;
	}

	public override void AI()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!dying)
		{
			Fade(fadeIn: true);
		}
		int targetIndex = (int)((ModProjectile)this).Projectile.ai[0];
		if (targetIndex < 0 || targetIndex >= 255 || !((Entity)Main.player[targetIndex]).active || Main.player[targetIndex].dead || Main.player[targetIndex].GetRagnarokModPlayer().activeRiffType != RiffLoader.RiffType<ScourgeRiff>())
		{
			Fade(fadeIn: false);
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[targetIndex]).Center;
	}

	private void Fade(bool fadeIn)
	{
		if (fadetimer > 0 && !fadeIn)
		{
			alpha -= 1f / 60f;
			fadetimer--;
		}
		else if (fadetimer <= 0 && !fadeIn)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (fadetimer > 0 && fadeIn)
		{
			alpha += 1f / 60f;
			fadetimer--;
		}
		else if (fadetimer <= 0 && fadeIn)
		{
			fadetimer = 60;
			dying = true;
		}
	}

	private Vector2 GetSegmentPosition(int segmentIndex, float currentAngle)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		float angle = currentAngle - (float)segmentIndex * ((float)SegmentOffset / OrbitRadius);
		return ((Entity)((ModProjectile)this).Projectile).Center + new Vector2((0f - (float)Math.Cos(angle)) * OrbitRadius, (float)Math.Sin(angle) * OrbitRadius * 0.35f);
	}

	private void DrawSegments(SpriteBatch spriteBatch, bool drawBelow)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		if (HeadTexture == null || !HeadTexture.IsLoaded || BodyTexture == null || !BodyTexture.IsLoaded || TailTexture == null || !TailTexture.IsLoaded)
		{
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float currentAngle = (float)Main.GameUpdateCount * OrbitSpeed + ((ModProjectile)this).Projectile.ai[1];
		Color drawColor = Color.White * alpha;
		int currentFrame = (int)(Main.GameUpdateCount / FrameSpeed) % FrameCount;
		Asset<Texture2D>[] bodyTextures = new Asset<Texture2D>[4] { BodyTexture, BodyTexture2, BodyTexture3, BodyTexture4 };
		Rectangle sourceRect = default(Rectangle);
		Vector2 origin = default(Vector2);
		for (int i = SegmentCount - 1; i >= 0; i--)
		{
			Vector2 segPos = GetSegmentPosition(i, currentAngle);
			Vector2 nextSegPos = GetSegmentPosition(i + 1, currentAngle);
			bool isBelow = segPos.Y >= ((Entity)player).Center.Y + player.gfxOffY;
			if (isBelow == drawBelow)
			{
				Vector2 direction = nextSegPos - segPos;
				float rotation = Utils.ToRotation(direction) - (float)Math.PI / 2f;
				SpriteEffects effects = (SpriteEffects)(!(direction.X > 0f));
				bool isTail = i == SegmentCount - 1;
				bool isPreTail = i == SegmentCount - 2;
				bool isHead = i == 0;
				Texture2D texture = (isHead ? HeadTexture.Value : (isTail ? TailTexture.Value : ((!isPreTail) ? bodyTextures[(i - 1) % 3].Value : bodyTextures[3].Value)));
				bool isAnimatedBody = !isHead && !isTail && (i - 1) % 3 == 0;
				int frameHeight = ((isAnimatedBody || isHead) ? (texture.Height / FrameCount) : texture.Height);
				int frame = ((isAnimatedBody || isHead) ? currentFrame : 0);
				((Rectangle)(ref sourceRect))._002Ector(0, frame * frameHeight, texture.Width, frameHeight);
				((Vector2)(ref origin))._002Ector((float)texture.Width / 2f, (float)frameHeight / 2f);
				spriteBatch.Draw(texture, segPos - Main.screenPosition, (Rectangle?)sourceRect, drawColor, rotation, origin, 0.6f, effects, 0f);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		DrawSegments(Main.spriteBatch, drawBelow: false);
		return false;
	}

	public void DrawBelowPlayer(SpriteBatch spriteBatch)
	{
		DrawSegments(spriteBatch, drawBelow: true);
	}
}
