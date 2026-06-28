using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class AsterionConstellation : ModProjectile, ILocalizedModType, IModType
{
	public class ConstellationSegment
	{
		public Vector2 Center;

		public ConstellationSegment(Vector2 center)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			Center = center;
		}
	}

	private const float RegenRadius = 400f;

	private const float FrostRadius = 400f;

	private const int StarburstDrainInterval = 12;

	private const int PulseInterval = 60;

	private int _pulseTimer = 0;

	private float _pulseFade = 0f;

	private const int SpawnTime = 60;

	private int _spawnTimer = 0;

	public List<ConstellationSegment> Segments = new List<ConstellationSegment>();

	private static Asset<Texture2D> GlowTex;

	public override string Texture => "CalamityMod/Particles/Sparkle";

	private float SpawnProgress => MathHelper.Clamp((float)_spawnTimer / 60f, 0f, 1f);

	private static Texture2D GetGlowTex()
	{
		if (GlowTex == null)
		{
			GlowTex = ModContent.Request<Texture2D>("CalamityMod/Particles/BloomCircle", (AssetRequestMode)2);
		}
		return GlowTex.Value;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void OnSpawn(IEntitySource source)
	{
		BuildSegments();
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (_spawnTimer < 60)
		{
			_spawnTimer++;
			if (Utils.NextBool(Main.rand, 3))
			{
				float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float dist = Utils.NextFloat(Main.rand, 20f, 80f) * SpawnProgress;
				Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist, 56, (Vector2?)(Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 0.5f, 2f)), 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.5f));
				d.noGravity = true;
			}
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 1f;
		_pulseFade = MathHelper.Max(_pulseFade - 1f / 60f, 0f);
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			if (((ModProjectile)this).Projectile.timeLeft > 60)
			{
				((ModProjectile)this).Projectile.timeLeft = 60;
			}
			return;
		}
		if (CalamityUtils.Calamity(owner).StratusStarburst > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 60)
		{
			((ModProjectile)this).Projectile.timeLeft = 60;
			return;
		}
		if (Main.GameUpdateCount % 12 == 0 && CalamityUtils.Calamity(owner).StratusStarburst > 0)
		{
			CalamityPlayer obj = CalamityUtils.Calamity(owner);
			obj.StratusStarburst--;
			CalamityUtils.Calamity(owner).StratusStarburstResetTimer = (int)MathHelper.Max((float)CalamityUtils.Calamity(owner).StratusStarburstResetTimer, 240f);
		}
		if (++_pulseTimer >= 60)
		{
			_pulseTimer = 0;
			_pulseFade = 1f;
			for (int i = 0; i < 255; i++)
			{
				Player p = Main.player[i];
				if (((Entity)p).active && !p.dead && Vector2.Distance(((Entity)p).Center, ((Entity)((ModProjectile)this).Projectile).Center) <= 400f)
				{
					((ModProjectile)this).Projectile.ThoriumHeal(3, 1000f, onHealEffects: true, bonusHealing: true, null, null, ((Entity)p).whoAmI);
				}
			}
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				NPC npc = Main.npc[j];
				if (((Entity)npc).active && !npc.friendly && !npc.dontTakeDamage && Vector2.Distance(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center) <= 400f)
				{
					npc.AddBuff(ModContent.BuffType<Voidfrost>(), 120, false);
				}
			}
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.25f, 0.5f);
	}

	private void BuildSegments()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Segments.Add(new ConstellationSegment(((Entity)((ModProjectile)this).Projectile).Center + new Vector2(-120f, 60f)));
		Segments.Add(new ConstellationSegment(((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, -120f)));
		Segments.Add(new ConstellationSegment(((Entity)((ModProjectile)this).Projectile).Center + new Vector2(120f, 60f)));
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		if (Segments.Count < 3)
		{
			return false;
		}
		float spawnFade = SpawnProgress;
		float deathFade = MathHelper.Clamp((float)((ModProjectile)this).Projectile.timeLeft / 60f, 0f, 1f);
		float twinkle = ((_spawnTimer < 60) ? (0.6f + 0.4f * MathF.Sin(Main.GlobalTimeWrappedHourly * 12f + (float)((Entity)((ModProjectile)this).Projectile).whoAmI)) : 1f);
		float totalFade = spawnFade * deathFade * twinkle;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Main.spriteBatch.End();
		Main.spriteBatch.Begin((SpriteSortMode)1, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Texture2D tex = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Texture2D glowTex = GetGlowTex();
		Color connectionColor = new Color(120, 200, 255) * ((MathF.Sin(Main.GlobalTimeWrappedHourly) + 1f) * 0.125f + 0.75f) * totalFade;
		Color starColor = new Color(160, 220, 255) * totalFade;
		CalamityUtils.DrawLineBetter(Main.spriteBatch, Segments[0].Center, Segments[1].Center, connectionColor, 2f);
		CalamityUtils.DrawLineBetter(Main.spriteBatch, Segments[1].Center, Segments[2].Center, connectionColor, 2f);
		for (int i = 0; i < Segments.Count; i++)
		{
			ConstellationSegment seg = Segments[i];
			float phase = (float)i * ((float)Math.PI * 2f) / (float)Segments.Count;
			float starTwinkle = 0.8f + 0.2f * MathF.Sin(Main.GlobalTimeWrappedHourly * 6f + phase);
			Main.spriteBatch.Draw(glowTex, seg.Center - Main.screenPosition, (Rectangle?)null, starColor * starTwinkle, 0f, Utils.Size(glowTex) * 0.5f, 0.2f * totalFade * starTwinkle, (SpriteEffects)0, 0f);
			Main.spriteBatch.Draw(tex, seg.Center - Main.screenPosition, (Rectangle?)null, Color.White * totalFade * starTwinkle, 0f, Utils.Size(tex) * 0.5f, 0.75f * totalFade * starTwinkle, (SpriteEffects)0, 0f);
		}
		if (_pulseFade > 0f)
		{
			float ringExpand = 1f - _pulseFade;
			CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseOpacity(0.1f * _pulseFade);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseSaturation(0.1f);
			CalamityUtils.SetShaderTexture(GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"], ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Neurons", (AssetRequestMode)2), 1);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].Apply((DrawData?)null);
			Texture2D ringTex = ModContent.Request<Texture2D>("CalamityMod/Particles/HigResThinCircle", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(ringTex, drawPos, (Rectangle?)null, new Color(120, 200, 255) * _pulseFade * 0.75f, 0f, Utils.Size(ringTex) * 0.5f, 800f * ringExpand / (float)ringTex.Width, (SpriteEffects)0, 0f);
			CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
			CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseOpacity(0.5f * _pulseFade);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseSaturation(0.2f);
			CalamityUtils.SetShaderTexture(GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"], ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/MeltyNoiseHighContrast", (AssetRequestMode)2), 1);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].Apply((DrawData?)null);
			Texture2D bloomTex = ModContent.Request<Texture2D>("CalamityMod/Particles/BloomCircle", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(bloomTex, drawPos, (Rectangle?)null, new Color(100, 180, 255) * _pulseFade * 0.35f, 0f, Utils.Size(bloomTex) * 0.5f, 800f * ringExpand / (float)bloomTex.Width, (SpriteEffects)0, 0f);
			CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		}
		Main.spriteBatch.End();
		Main.spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
