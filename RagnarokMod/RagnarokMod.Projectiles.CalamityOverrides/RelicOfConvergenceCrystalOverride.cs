using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.Dusts;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.HealerItems.CalamityOverrides;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.CalamityOverrides;

public class RelicOfConvergenceCrystalOverride : ModProjectile
{
	public int SoundInterval = 25;

	public int TotalCrystalsToDraw = 3;

	public int CrystalsDrawTime = 40;

	public float MaxCrystalOffsetRadius = 80f;

	public float MaxDustOffsetRadius = 70f;

	public List<bool> healList = new List<bool>(new bool[255]);

	public float completion;

	public float fade;

	public int killTimer;

	public Vector2 mousePos;

	public bool playSound = true;

	public override string Texture => "CalamityMod/Projectiles/Typeless/RelicOfConvergenceCrystal";

	public ref float time => ref ((ModProjectile)this).Projectile.ai[0];

	private Player Owner => Main.player[((ModProjectile)this).Projectile.owner];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 125;
	}

	public override void AI()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Expected O, but got Unknown
		completion = Utils.GetLerpValue(120f, 0f, (float)((ModProjectile)this).Projectile.timeLeft, true);
		fade = MathHelper.Lerp(fade, 0f, 0.04f);
		if (((ModProjectile)this).Projectile.timeLeft >= 5)
		{
			mousePos = CalamityUtils.ClampedMouseWorld(Owner);
		}
		if (Owner.channel)
		{
			killTimer = 18;
		}
		if (killTimer <= 0)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (CalamityUtils.Calamity(Owner).profanedSoulRelicBuff)
		{
			((ModProjectile)this).Projectile.extraUpdates = 1;
		}
		killTimer--;
		UpdatePlayerVisuals(Owner);
		if (((ModProjectile)this).Projectile.soundDelay <= 0)
		{
			SoundStyle soundStyle = SoundID.DD2_WitherBeastCrystalImpact;
			((SoundStyle)(ref soundStyle)).Volume = 0.5f * (float)((time >= (float)CrystalsDrawTime) ? 1 : 2);
			((SoundStyle)(ref soundStyle)).Pitch = 0.5f * completion;
			SoundEngine.PlaySound(ref soundStyle, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			if (time >= (float)CrystalsDrawTime)
			{
				((SoundStyle)(ref soundStyle))._002Ector("CalamityMod/Sounds/Item/NullHit", 0, (SoundType)0);
				((SoundStyle)(ref soundStyle)).Volume = 0.4f;
				((SoundStyle)(ref soundStyle)).Pitch = -0.3f + 0.7f * completion;
				SoundEngine.PlaySound(ref soundStyle, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				float numberOfDusts = 10f;
				for (int i = 0; (float)i < numberOfDusts; i++)
				{
					GeneralParticleHandler.SpawnParticle((Particle)new VelChangingSpark(((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedByRandom(Vector2.One, 100.0) * Utils.NextFloat(Main.rand, 9f, 18f), Utils.DirectionFrom(mousePos, ((Entity)((ModProjectile)this).Projectile).Center) * 35f, "CalamityMod/Particles/BloomCircle", 25, Utils.NextFloat(Main.rand, 0.1f, 0.35f) * completion, Color.Lerp(Color.Orange, Color.Orchid, completion), new Vector2(1f, 1f), true, false, 0f, false, 0.15f, 0.04f), false, (GeneralDrawLayer?)null);
				}
			}
			((ModProjectile)this).Projectile.soundDelay = (int)((float)SoundInterval * ((time >= (float)CrystalsDrawTime) ? (1f - 0.9f * completion) : 0.5f));
			fade = 1f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 5)
		{
			SoundStyle soundStyle2 = default(SoundStyle);
			for (int playerIndex = 0; playerIndex < 255; playerIndex++)
			{
				Player player = Main.player[playerIndex];
				if (Utils.DistanceSQ(((Entity)player).Center, mousePos) < 19044f && player.team == Owner.team && !healList[playerIndex])
				{
					healList[playerIndex] = true;
					int totalHealValue = RelicOfConvergenceOverride.HealValue + PlayerHelper.GetThoriumPlayer(Owner).healBonus * RelicOfConvergenceOverride.BonusHealMultiplier;
					int trueHealValue = (int)((float)totalHealValue * ((((Entity)player).whoAmI == ((Entity)Owner).whoAmI) ? 1f : 1.5f) * (CalamityUtils.Calamity(Owner).profanedSoulRelicBuff ? 1.25f : 1f));
					((ModProjectile)this).Projectile.ThoriumHeal(trueHealValue, 30f, onHealEffects: true, bonusHealing: false, delegate
					{
					}, null, -1, ignoreHealer: false);
					if (playSound)
					{
						((SoundStyle)(ref soundStyle2))._002Ector("CalamityMod/Sounds/Custom/ProfanedGuardians/GuardianHeal", 0, (SoundType)0);
						((SoundStyle)(ref soundStyle2)).Volume = 1f;
						((SoundStyle)(ref soundStyle2)).MaxInstances = -1;
						SoundEngine.PlaySound(ref soundStyle2, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
						playSound = false;
					}
					for (int j = 0; j < 5; j++)
					{
						GeneralParticleHandler.SpawnParticle((Particle)new CustomSpark(((Entity)player).Center + Utils.NextVector2Circular(Main.rand, 15f, 15f), -Vector2.UnitY * Utils.NextFloat(Main.rand, 0.2f, 3f), "CalamityMod/Particles/HealingPlus", false, Main.rand.Next(35, 51), Utils.NextFloat(Main.rand, 1.1f, 1.9f), Color.Lerp(Color.Orchid, Color.White, (float)j * 0.1f), Vector2.One, true, true, 0f, false, false, 0.1f, 1f, 1f, false, false, 0f, 3f), false, (GeneralDrawLayer?)null);
					}
				}
			}
		}
		if (time >= (float)CrystalsDrawTime)
		{
			GeneratePassiveDust(Owner);
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Color val = Color.Lerp(Color.Orange, Color.Orchid, completion);
			Lighting.AddLight(center, ((Color)(ref val)).ToVector3() * (2.5f * (completion - 0.375f) + fade));
		}
		time += 1f;
	}

	public void UpdatePlayerVisuals(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vel = Utils.DirectionTo(((Entity)player).Center, mousePos);
		float rot = Utils.ToRotation(vel) + ((((Entity)player).direction == -1) ? MathHelper.ToRadians(270f) : MathHelper.ToRadians(-90f));
		player.ChangeDir(MathF.Sign(vel.X));
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + vel * 15f;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, rot);
		player.SetCompositeArmBack(true, (CompositeArmStretchAmount)0, rot);
	}

	public void GeneratePassiveDust(Player player)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		float radius = MathHelper.Lerp(0f, 200f, completion - 0.375f);
		for (float angle = 0f; angle <= (float)Math.PI * 2f; angle += MathHelper.ToRadians(Utils.NextFloat(Main.rand, 6f, 8f)))
		{
			Vector2 drawPos = mousePos + Utils.ToRotationVector2(angle) * radius;
			Color useColor = Color.Lerp(Color.Orange, Color.Orchid, completion) * (completion - 0.25f);
			float particleScale = 0.01f + fade * 0.08f + completion * 0.08f;
			GeneralParticleHandler.SpawnParticle((Particle)new CustomSpark(drawPos, Utils.DirectionTo(mousePos, drawPos), "CalamityMod/Particles/SmallBloom", false, 4, particleScale, useColor, new Vector2(0.5f + completion, (2f - completion) * 7f - completion * 7f), true, false, 0f, false, false, 0f, 1f, 1f, false, false, 0f, 3f), false, (GeneralDrawLayer?)null);
			if (Utils.NextBool(Main.rand, 70))
			{
				Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * radius, ModContent.DustType<LightDust>(), (Vector2?)null, 0, default(Color), 1f);
				dust.position = mousePos + Utils.ToRotationVector2(angle) * radius;
				dust.scale = Utils.NextFloat(Main.rand, 1.4f, 1.9f) * completion;
				dust.noGravity = false;
				dust.velocity = new Vector2(0f, Utils.NextFloat(Main.rand, 1f, 5f));
				dust.color = useColor;
			}
			if (((ModProjectile)this).Projectile.timeLeft == 5)
			{
				Dust dust2 = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * radius, ModContent.DustType<LightDust>(), (Vector2?)null, 0, default(Color), 1f);
				dust2.position = drawPos;
				dust2.scale = Utils.NextFloat(Main.rand, 1.6f, 1.9f);
				dust2.noGravity = !Utils.NextBool(Main.rand, 5);
				dust2.velocity = Utils.DirectionTo(mousePos, drawPos) * Utils.NextFloat(Main.rand, 2f, 4f);
				dust2.color = Color.Orchid;
				dust2.noLightEmittence = true;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		float num = time / (float)CrystalsDrawTime;
		Texture2D crystalTexture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		for (int i = 0; i < TotalCrystalsToDraw; i++)
		{
			float num2 = (float)Math.PI * 2f / (float)TotalCrystalsToDraw * (float)i + time / 10f;
			float radius = MathHelper.Lerp(MaxCrystalOffsetRadius, 0f, time / (float)CrystalsDrawTime);
			Vector2 drawPositionOffset = Utils.ToRotationVector2(num2) * radius;
			Vector2 drawPosition = ((time >= (float)CrystalsDrawTime) ? ((Entity)((ModProjectile)this).Projectile).Center : (((Entity)((ModProjectile)this).Projectile).Center + drawPositionOffset + Utils.NextVector2Circular(Main.rand, 12f, 12f)));
			Projectile projectile = ((ModProjectile)this).Projectile;
			Color color = Color.Lerp(Color.Orchid, Color.Goldenrod, fade);
			((Color)(ref color)).A = 0;
			Color backglowColor = color * completion * 0.5f;
			Color white = Color.White;
			color = Color.White;
			((Color)(ref color)).A = 0;
			Color lightColor2 = Color.Lerp(white, color, fade * 0.5f) * MathHelper.Clamp(completion * 1.5f, (time >= (float)CrystalsDrawTime) ? 0.8f : 0f, 1f);
			float backglowArea = 4f * completion + fade * 3f;
			Texture2D texture = crystalTexture;
			float x = drawPosition.X;
			float y = drawPosition.Y;
			CalamityUtils.DrawProjectileWithBackglow(projectile, backglowColor, lightColor2, backglowArea, texture, (Rectangle?)null, (SpriteEffects)0, x, y);
		}
		return false;
	}
}
