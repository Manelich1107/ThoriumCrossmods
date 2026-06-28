using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.NPCs;
using CalamityMod.Projectiles.BaseProjectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class MiniDoGHead : BaseWormProjectile
{
	private float fadeInTimer = 0f;

	private int orbitTime = 0;

	private const float STATE_ORBIT = 0f;

	private const float STATE_HOMING = 1f;

	public float JawOpeningAmount = 0f;

	private bool spawned = false;

	private Asset<Texture2D> JawsAsset;

	private Asset<Texture2D> JawGlowAsset;

	private Asset<Texture2D> GlowTexAsset;

	private bool reachedMaxPower = false;

	private List<Asset<Texture2D>> internalTexAssetsGlow = new List<Asset<Texture2D>>();

	public override string Texture => "CalamityMod/Projectiles/Summon/VoidEaterMarionetteHead";

	public override string GlowTexture => "CalamityMod/Projectiles/Summon/VoidEaterMarionetteHeadGlow";

	public override List<string> SegmentTextures => new List<string> { "CalamityMod/Projectiles/Summon/VoidEaterMarionetteBody", "CalamityMod/Projectiles/Summon/VoidEaterMarionetteTail" };

	public override int SegmentCount => 16;

	public override List<float> SegmentTypePositionOffsets => new List<float> { 54f, 38f, 52f };

	private ref float State => ref ((ModProjectile)this).Projectile.ai[1];

	private ref float OrbitAngle => ref ((ModProjectile)this).Projectile.ai[0];

	public List<Asset<Texture2D>> SegmentTextureAssetsGlow
	{
		get
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			if (internalTexAssetsGlow.Count == 0)
			{
				for (int i = 0; i < ((BaseWormProjectile)this).SegmentTextures.Count; i++)
				{
					internalTexAssetsGlow.Add(ModContent.Request<Texture2D>(((BaseWormProjectile)this).SegmentTextures[i] + "Glow", (AssetRequestMode)2));
					if (base.SegmentTypeDrawOffsets.Count <= i)
					{
						base.SegmentTypeDrawOffsets.Add(Vector2.Zero);
					}
				}
			}
			return internalTexAssetsGlow;
		}
	}

	public override void SetDefaults()
	{
		((BaseWormProjectile)this).SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 9999;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
	}

	public override void AI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!((Entity)player).active || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (!spawned && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			spawned = true;
		}
		if (State == 0f)
		{
			HandleOrbit(player);
		}
		else
		{
			HandleHoming();
		}
		((BaseWormProjectile)this).UpdateSegments();
	}

	private void HandleOrbit(Player player)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		orbitTime++;
		if (!reachedMaxPower && orbitTime >= 300)
		{
			reachedMaxPower = true;
			OnMaxChargeReached();
		}
		fadeInTimer = Math.Min(fadeInTimer + 1f, 90f);
		((ModProjectile)this).Projectile.Opacity = fadeInTimer / 180f;
		foreach (BaseWormSegment seg in base.Segments)
		{
			seg.Opacity = ((ModProjectile)this).Projectile.Opacity;
		}
		OrbitAngle += 0.15f * (float)((Entity)player).direction;
		float orbitRadius = 120f;
		Vector2 desiredCenter = ((Entity)player).Center + new Vector2((float)Math.Cos(OrbitAngle) * orbitRadius, (float)Math.Sin(OrbitAngle) * orbitRadius);
		((Entity)((ModProjectile)this).Projectile).velocity = desiredCenter - ((Entity)((ModProjectile)this).Projectile).Center;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		JawOpeningAmount = MathHelper.Lerp(JawOpeningAmount, 0f, 0.1f);
	}

	private void OnMaxChargeReached()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = default(SoundStyle);
		((SoundStyle)(ref val))._002Ector("CalamityMod/Sounds/Custom/DevourerAttack", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.3f;
		((SoundStyle)(ref val)).PitchVariance = 0.4f;
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		SpawnExplosionDust(((Entity)((ModProjectile)this).Projectile).Center);
	}

	private void HandleHoming()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPCIgnoreTiles(800f);
		if (npc != null)
		{
			JawOpeningAmount = MathHelper.Lerp(JawOpeningAmount, 0.75f, 0.1f);
			((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 25f, 0.3f);
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		}
		else
		{
			JawOpeningAmount = MathHelper.Lerp(JawOpeningAmount, 0f, 0.1f);
			((ModProjectile)this).Projectile.timeLeft = Math.Min(((ModProjectile)this).Projectile.timeLeft, 60);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (State == 1f)
		{
			target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 300, false);
			target.AddBuff(ModContent.BuffType<WhisperingDeath>(), 300, false);
			TriggerDeathSequence();
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 180, false);
		}
	}

	private void TriggerDeathSequence()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = new SoundStyle("CalamityMod/Sounds/NPCKilled/DevourerDeath", (SoundType)0);
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		SpawnExplosionDust(((Entity)((ModProjectile)this).Projectile).Center);
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			int key = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			MiniDoGDeathRenderer.SegmentSnapshots[key] = base.Segments.Select((BaseWormSegment s) => new SegmentSnapshot(s.Center, s.rotation, s.segmentType, s.Opacity)).ToList();
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<MiniDoGDeathRenderer>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)key, 0f, 0f);
		}
	}

	public override void OnKill(int timeLeft)
	{
		if (State == 1f && !MiniDoGDeathRenderer.SegmentSnapshots.ContainsKey(((Entity)((ModProjectile)this).Projectile).whoAmI))
		{
			TriggerDeathSequence();
		}
	}

	public void ReleaseToHoming()
	{
		State = 1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.damage *= Math.Min(orbitTime, 300) / 30;
	}

	private static void SpawnExplosionDust(Vector2 center)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 40; i++)
		{
			Vector2 speed = Utils.NextVector2CircularEdge(Main.rand, 8f, 8f);
			Dust dust = Dust.NewDustDirect(center, 16, 16, 173, speed.X, speed.Y, 100, default(Color), 1.5f);
			dust.noGravity = true;
		}
		for (int j = 0; j < 20; j++)
		{
			Vector2 speed2 = Utils.NextVector2Circular(Main.rand, 5f, 5f);
			Dust dust2 = Dust.NewDustDirect(center, 16, 16, 229, speed2.X, speed2.Y, 100, default(Color), 1.2f);
			dust2.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		for (int i = base.Segments.Count - 1; i >= 0; i--)
		{
			((BaseWormProjectile)this).DrawSegment(ref lightColor, base.Segments[i]);
		}
		Texture2D jawTex = CalamityUtils.GetTextureEfficient(ref JawsAsset, "CalamityMod/Projectiles/Summon/VoidEaterMarionetteJaw").Value;
		Texture2D jawGlowTex = CalamityUtils.GetTextureEfficient(ref JawGlowAsset, "CalamityMod/Projectiles/Summon/VoidEaterMarionetteJawGlow").Value;
		Main.spriteBatch.Draw(TextureAssets.Projectile[((ModProjectile)this).Type].Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(TextureAssets.Projectile[((ModProjectile)this).Type].Value) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 1f);
		Vector2 jawOffset = new Vector2(10f, -18f) * 0.5f;
		Main.spriteBatch.Draw(jawTex, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(jawOffset, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation - JawOpeningAmount, Utils.Size(jawTex) / 2f - jawOffset, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 1f);
		if (State == 1f)
		{
			Main.spriteBatch.Draw(jawGlowTex, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(jawOffset, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation - JawOpeningAmount, Utils.Size(jawTex) / 2f - jawOffset, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 1f);
		}
		jawOffset.X *= -1f;
		Main.spriteBatch.Draw(jawTex, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(jawOffset, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + JawOpeningAmount, Utils.Size(jawTex) / 2f - jawOffset, ((ModProjectile)this).Projectile.scale, (SpriteEffects)1, 1f);
		if (State == 1f)
		{
			Main.spriteBatch.Draw(jawGlowTex, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(jawOffset, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation + JawOpeningAmount, Utils.Size(jawTex) / 2f - jawOffset, ((ModProjectile)this).Projectile.scale, (SpriteEffects)1, 1f);
		}
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = base.Segments.Count - 1; i >= 0; i--)
		{
			BaseWormSegment seg = base.Segments[i];
			if (Utils.IndexInRange<Asset<Texture2D>>(SegmentTextureAssetsGlow, seg.segmentType))
			{
				Texture2D tex = SegmentTextureAssetsGlow[seg.segmentType].Value;
				Main.spriteBatch.Draw(tex, seg.Center - Main.screenPosition, (Rectangle?)null, Color.White * seg.Opacity, seg.rotation, Utils.Size(tex) / 2f + base.SegmentTypeDrawOffsets[seg.segmentType], ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 1f);
			}
		}
		if (State == 1f)
		{
			Main.EntitySpriteDraw(CalamityUtils.GetTextureEfficient(ref GlowTexAsset, ((ModProjectile)this).GlowTexture).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(CalamityUtils.GetTextureEfficient(ref GlowTexAsset, ((ModProjectile)this).GlowTexture)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
	}
}
