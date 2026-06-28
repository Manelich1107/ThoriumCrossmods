using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Electronic;

public class DevourerSineBeam : BardProjectile
{
	private float BeamHalfLength = (Main.screenWidth - 50) / 2;

	private float BeamThickness = 12f;

	private float MaxAmplitude = (float)Main.screenHeight / 4f;

	private float MinAmplitude = 60f;

	private float MinFrequency = 0.4f;

	private float MaxFrequency = 16f;

	private float smoothFrequency = 1f;

	private float smoothAmplitude = 120f;

	private float phaseOffset = 0f;

	private float prevFrequency = 1f;

	private float WaveSpeed = 0.12f;

	private int inspirationTimer;

	private SlotId soundSlot;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)5;

	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
	}

	public override void AI()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		float targetFrequency = MathHelper.Lerp(MinFrequency, MaxFrequency, ((ModProjectile)this).Projectile.ai[0]);
		float targetAmplitude = MathHelper.Lerp(MaxAmplitude, MinAmplitude, ((ModProjectile)this).Projectile.ai[0]);
		float newFrequency = MathHelper.Lerp(smoothFrequency, targetFrequency, 0.05f);
		phaseOffset += (smoothFrequency - newFrequency) * ((float)Math.PI * 2f);
		smoothFrequency = newFrequency;
		smoothAmplitude = MathHelper.Lerp(smoothAmplitude, targetAmplitude, 0.05f);
		prevFrequency = smoothFrequency;
		smoothFrequency = MathHelper.Lerp(smoothFrequency, targetFrequency, 0.05f);
		smoothAmplitude = MathHelper.Lerp(smoothAmplitude, targetAmplitude, 0.05f);
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector = ((Entity)owner).Center - Main.MouseWorld;
		Vector2 val = vector / new Vector2((float)Main.screenWidth * 0.4f, (float)Main.screenHeight * 0.4f);
		float pitcha = ((Vector2)(ref val)).Length();
		if (pitcha > 1f)
		{
			pitcha = 1f;
		}
		pitcha = pitcha * 2f - 1f;
		SoundStyle riffin = ((owner.GetRagnarokModPlayer().riffPlaying || owner.altFunctionUse == 2) ? RagnarokModSounds.none : RagnarokModSounds.devourersine);
		ActiveSound active = default(ActiveSound);
		if (!SoundEngine.TryGetActiveSound(soundSlot, ref active) || !active.IsPlaying)
		{
			SoundStyle val2 = ((SoundStyle)(ref riffin)).WithVolumeScale((((Entity)owner).whoAmI == Main.myPlayer) ? ThoriumConfigClient.Instance.InstrumentSoundVolume : ThoriumConfigClient.Instance.OthersInstrumentSoundVolume);
			val2 = ((SoundStyle)(ref val2)).WithPitchOffset(pitcha);
			soundSlot = SoundEngine.PlaySound(ref val2, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
		}
		else
		{
			active.Pitch = pitcha;
		}
		if (!owner.channel || owner.dead || !((Entity)owner).active)
		{
			if (active != null)
			{
				active.Stop();
			}
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ++inspirationTimer >= 30)
		{
			inspirationTimer = 0;
			if (!BardItem.ConsumeInspiration(owner, 2, true))
			{
				active.Stop();
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			Vector2 screenCenter = default(Vector2);
			((Vector2)(ref screenCenter))._002Ector((float)Main.screenWidth * 0.5f, (float)Main.screenHeight * 0.5f);
			val = Main.MouseScreen - screenCenter;
			float pitch = ((Vector2)(ref val)).Length() / ((Vector2)(ref screenCenter)).Length();
			((ModProjectile)this).Projectile.ai[0] = MathHelper.Clamp(pitch, 0f, 1f);
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		owner.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		owner.SetDummyItemTime(2);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		float pitch = ((ModProjectile)this).Projectile.ai[0];
		float amplitude = MathHelper.Lerp(MaxAmplitude, MinAmplitude, pitch);
		float frequency = MathHelper.Lerp(MinFrequency, MaxFrequency, pitch);
		float waveOffset = (float)Main.GameUpdateCount * WaveSpeed;
		Vector2 npcRelative = Utils.Center(targetHitbox) - ((Entity)owner).Center;
		float xProgress = (npcRelative.X + BeamHalfLength) / (BeamHalfLength * 2f);
		if (xProgress < 0f || xProgress > 1f)
		{
			return null;
		}
		float waveY = (float)Math.Sin(xProgress * ((float)Math.PI * 2f) * frequency + waveOffset) * amplitude;
		float distFromWave = Math.Abs(npcRelative.Y - waveY);
		float hitThickness = amplitude * 0.4f + 20f;
		return (distFromWave <= hitThickness) ? new bool?(true) : ((bool?)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		float pitch = ((ModProjectile)this).Projectile.ai[0];
		float frequency = smoothFrequency;
		float amplitude = smoothAmplitude;
		float waveOffset = (float)Main.GameUpdateCount * WaveSpeed + phaseOffset;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle pixelRect = default(Rectangle);
		((Rectangle)(ref pixelRect))._002Ector(0, 0, 1, 1);
		float visibleStart = 0f - BeamHalfLength;
		float visibleEnd = BeamHalfLength;
		int segments = (int)((visibleEnd - visibleStart) / 2f);
		Main.spriteBatch.End();
		Main.spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		for (int i = 0; i < segments; i++)
		{
			float xOffset = MathHelper.Lerp(visibleStart, visibleEnd, (float)i / (float)segments);
			float xProgress = xOffset / (BeamHalfLength * 2f);
			float wave = (float)Math.Sin(xProgress * ((float)Math.PI * 2f) * smoothFrequency + waveOffset) * smoothAmplitude;
			Vector2 pos = ((Entity)owner).Center + new Vector2(xOffset, wave);
			float intensity = 0.7f + 0.3f * ((wave / amplitude + 1f) * 0.5f);
			float edgeFade = MathHelper.Clamp(1f - Math.Abs(xOffset) / BeamHalfLength, 0f, 1f);
			edgeFade = (float)Math.Pow(edgeFade, 0.30000001192092896);
			Color glowColor = new Color(100, 40, 200) * intensity * 0.4f * edgeFade;
			Main.spriteBatch.Draw(pixel, pos - Main.screenPosition, (Rectangle?)pixelRect, glowColor, 0f, Vector2.Zero, BeamThickness * 4f, (SpriteEffects)0, 0f);
			Color midColor = new Color(160, 70, 255) * intensity * 0.65f * edgeFade;
			Main.spriteBatch.Draw(pixel, pos - Main.screenPosition, (Rectangle?)pixelRect, midColor, 0f, Vector2.Zero, BeamThickness * 2f, (SpriteEffects)0, 0f);
			Color coreColor = new Color(230, 140, 255) * intensity * edgeFade;
			Main.spriteBatch.Draw(pixel, pos - Main.screenPosition, (Rectangle?)pixelRect, coreColor, 0f, Vector2.Zero, BeamThickness, (SpriteEffects)0, 0f);
		}
		Main.spriteBatch.End();
		Main.spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
