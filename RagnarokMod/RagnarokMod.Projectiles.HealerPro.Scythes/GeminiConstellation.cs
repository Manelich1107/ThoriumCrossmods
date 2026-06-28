using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class GeminiConstellation : ModProjectile, ILocalizedModType, IModType
{
	private const int StarburstDrainInterval = 12;

	private const int FireInterval = 12;

	private const float FireRange = 800f;

	private const int SpawnTime = 60;

	private int _spawnTimer = 0;

	private int _fireTimer = 0;

	private int _nextStarIndex = 0;

	private float _pulseFade = 0f;

	private Vector2 _beamStarPos;

	private Vector2 _beamTargetPos;

	private float _beamFade = 0f;

	private const float BeamFadeDuration = 28f;

	private int _lastFiredStarIndex = -1;

	private float _ringFade = 0f;

	private float _ringRadius = 0f;

	private const float RingMaxRadius = 55f;

	private Vector2 _beamStarPos2;

	private Vector2 _beamTargetPos2;

	private float _beamFade2 = 0f;

	private int _lastFiredStarIndex2 = -1;

	private float _ringFade2 = 0f;

	private float _ringRadius2 = 0f;

	private int _fireCount = 0;

	public List<Vector2> Stars = new List<Vector2>();

	private static readonly (int, int)[] Connections = new(int, int)[16]
	{
		(0, 1),
		(1, 2),
		(1, 3),
		(1, 5),
		(5, 6),
		(6, 7),
		(7, 8),
		(5, 9),
		(3, 4),
		(4, 10),
		(4, 11),
		(4, 12),
		(12, 13),
		(13, 15),
		(12, 14),
		(14, 16)
	};

	public override string Texture => "CalamityMod/Particles/Sparkle";

	private float SpawnProgress => MathHelper.Clamp((float)_spawnTimer / 60f, 0f, 1f);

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
		BuildStars();
	}

	private void BuildStars()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Stars.Add(center + new Vector2(0f, -160f));
		Stars.Add(center + new Vector2(-60f, -100f));
		Stars.Add(center + new Vector2(-120f, -150f));
		Stars.Add(center + new Vector2(-100f, -75f));
		Stars.Add(center + new Vector2(-160f, -70f));
		Stars.Add(center + new Vector2(20f, 0f));
		Stars.Add(center + new Vector2(80f, 30f));
		Stars.Add(center + new Vector2(110f, 30f));
		Stars.Add(center + new Vector2(140f, 15f));
		Stars.Add(center + new Vector2(60f, 100f));
		Stars.Add(center + new Vector2(-200f, -120f));
		Stars.Add(center + new Vector2(-210f, 0f));
		Stars.Add(center + new Vector2(-100f, 50f));
		Stars.Add(center + new Vector2(-20f, 80f));
		Stars.Add(center + new Vector2(-100f, 120f));
		Stars.Add(center + new Vector2(40f, 150f));
		Stars.Add(center + new Vector2(0f, 200f));
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (_beamFade > 0f)
		{
			_beamFade = MathHelper.Max(_beamFade - 1f / 28f, 0f);
		}
		if (_ringFade > 0f)
		{
			_ringFade = MathHelper.Max(_ringFade - 1f / 28f, 0f);
			_ringRadius = 55f * (1f - _ringFade);
		}
		if (_beamFade2 > 0f)
		{
			_beamFade2 = MathHelper.Max(_beamFade2 - 1f / 28f, 0f);
		}
		if (_ringFade2 > 0f)
		{
			_ringFade2 = MathHelper.Max(_ringFade2 - 1f / 28f, 0f);
			_ringRadius2 = 55f * (1f - _ringFade2);
		}
		if (_spawnTimer < 60)
		{
			_spawnTimer++;
			if (Utils.NextBool(Main.rand, 3))
			{
				float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float dist = Utils.NextFloat(Main.rand, 20f, 100f) * SpawnProgress;
				Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist, 56, (Vector2?)(Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 0.5f, 2f)), 0, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.5f));
				d.noGravity = true;
			}
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 1f;
		_pulseFade = MathHelper.Max(_pulseFade - 1f / 12f, 0f);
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
		_fireTimer++;
		if (_fireTimer >= 12 && Stars.Count > 0)
		{
			_fireTimer = 0;
			FireFromStar(_nextStarIndex);
			_nextStarIndex = Main.rand.Next(Stars.Count);
			FireFromStar(_nextStarIndex);
			_nextStarIndex = Main.rand.Next(Stars.Count);
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.25f, 0.5f);
	}

	private void FireFromStar(int starIndex)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		if (starIndex < 0 || starIndex >= Stars.Count || Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		Vector2 starPos = Stars[starIndex];
		NPC closest = null;
		float closestDist = 800f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && !npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5)
			{
				float dist = Vector2.Distance(starPos, ((Entity)npc).Center);
				if (dist < closestDist)
				{
					closestDist = dist;
					closest = npc;
				}
			}
		}
		if (closest != null)
		{
			Vector2 direction = Vector2.Normalize(((Entity)closest).Center - starPos);
			if (_fireCount % 2 == 0)
			{
				_beamStarPos = starPos;
				_beamTargetPos = ((Entity)closest).Center;
				_beamFade = 1f;
				_lastFiredStarIndex = starIndex;
				_ringFade = 1f;
				_ringRadius = 0f;
			}
			else
			{
				_beamStarPos2 = starPos;
				_beamTargetPos2 = ((Entity)closest).Center;
				_beamFade2 = 1f;
				_lastFiredStarIndex2 = starIndex;
				_ringFade2 = 1f;
				_ringRadius2 = 0f;
			}
			_fireCount++;
			_pulseFade = 0.8f;
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), starPos, direction * 42f, ModContent.ProjectileType<GeminiMoonlightRay>(), ((ModProjectile)this).Projectile.damage / 4, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)((Entity)closest).whoAmI, 0f, 0f);
			SoundStyle item = SoundID.Item84;
			((SoundStyle)(ref item)).Volume = 0.45f;
			((SoundStyle)(ref item)).Pitch = 0.5f;
			SoundEngine.PlaySound(ref item, (Vector2?)starPos, (SoundUpdateCallback)null);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Stars.Count; i++)
		{
			for (int j = 0; j < 6; j++)
			{
				Dust d = Dust.NewDustPerfect(Stars[i], 56, (Vector2?)Utils.NextVector2Circular(Main.rand, 4f, 4f), 0, default(Color), Utils.NextFloat(Main.rand, 1f, 2f));
				d.noGravity = true;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		float spawnFade = SpawnProgress;
		float deathFade = MathHelper.Clamp((float)((ModProjectile)this).Projectile.timeLeft / 60f, 0f, 1f);
		float twinkle = ((_spawnTimer < 60) ? (0.6f + 0.4f * MathF.Sin(Main.GlobalTimeWrappedHourly * 12f + (float)((Entity)((ModProjectile)this).Projectile).whoAmI)) : 1f);
		float totalFade = spawnFade * deathFade * twinkle;
		SpriteBatch sb = Main.spriteBatch;
		Texture2D invis = ModContent.Request<Texture2D>("CalamityMod/Projectiles/InvisibleProj", (AssetRequestMode)2).Value;
		sb.End();
		Color val;
		if (_beamFade > 0f)
		{
			float beamAngle = Utils.ToRotation(_beamTargetPos - _beamStarPos);
			float fadeEased = _beamFade * _beamFade;
			Effect effect = ((ShaderData)((EffectManager<Filter>)(object)Filters.Scene)["CalamityMod:SpreadTelegraph"].GetShader()).Shader;
			effect.Parameters["centerOpacity"].SetValue(0.9f * fadeEased);
			effect.Parameters["mainOpacity"].SetValue(fadeEased);
			effect.Parameters["halfSpreadAngle"].SetValue(MathHelper.ToRadians(0.5f));
			EffectParameter obj = effect.Parameters["edgeColor"];
			val = new Color(80, 160, 255);
			obj.SetValue(((Color)(ref val)).ToVector3());
			EffectParameter obj2 = effect.Parameters["centerColor"];
			val = Color.White;
			obj2.SetValue(((Color)(ref val)).ToVector3());
			effect.Parameters["edgeBlendLength"].SetValue(0.055f);
			effect.Parameters["edgeBlendStrength"].SetValue(11f);
			sb.Begin((SpriteSortMode)1, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, effect, Main.GameViewMatrix.TransformationMatrix);
			float beamLength = Vector2.Distance(_beamStarPos, _beamTargetPos) * 9f;
			Main.EntitySpriteDraw(invis, _beamStarPos - Main.screenPosition, (Rectangle?)null, Color.White, beamAngle, new Vector2((float)invis.Width * 0.5f, (float)invis.Height * 0.5f), beamLength, (SpriteEffects)0, 0f);
			sb.End();
		}
		if (_beamFade2 > 0f)
		{
			float beamAngle2 = Utils.ToRotation(_beamTargetPos2 - _beamStarPos2);
			float fadeEased2 = _beamFade2 * _beamFade2;
			Effect effect2 = ((ShaderData)((EffectManager<Filter>)(object)Filters.Scene)["CalamityMod:SpreadTelegraph"].GetShader()).Shader;
			effect2.Parameters["centerOpacity"].SetValue(0.9f * fadeEased2);
			effect2.Parameters["mainOpacity"].SetValue(fadeEased2);
			effect2.Parameters["halfSpreadAngle"].SetValue(MathHelper.ToRadians(0.5f));
			EffectParameter obj3 = effect2.Parameters["edgeColor"];
			val = new Color(80, 160, 255);
			obj3.SetValue(((Color)(ref val)).ToVector3());
			EffectParameter obj4 = effect2.Parameters["centerColor"];
			val = Color.White;
			obj4.SetValue(((Color)(ref val)).ToVector3());
			effect2.Parameters["edgeBlendLength"].SetValue(0.055f);
			effect2.Parameters["edgeBlendStrength"].SetValue(11f);
			sb.Begin((SpriteSortMode)1, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, effect2, Main.GameViewMatrix.TransformationMatrix);
			float beamLength2 = Vector2.Distance(_beamStarPos2, _beamTargetPos2) * 9f;
			Main.EntitySpriteDraw(invis, _beamStarPos2 - Main.screenPosition, (Rectangle?)null, Color.White, beamAngle2, new Vector2((float)invis.Width * 0.5f, (float)invis.Height * 0.5f), beamLength2, (SpriteEffects)0, 0f);
			sb.End();
		}
		sb.Begin((SpriteSortMode)1, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Texture2D tex = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Color connectionColor = new Color(120, 200, 255) * ((MathF.Sin(Main.GlobalTimeWrappedHourly) + 1f) * 0.125f + 0.75f) * totalFade;
		(int, int)[] connections = Connections;
		for (int i = 0; i < connections.Length; i++)
		{
			var (a, b) = connections[i];
			CalamityUtils.DrawLineBetter(sb, Stars[a], Stars[b], connectionColor, 2f);
		}
		for (int j = 0; j < Stars.Count; j++)
		{
			float phase = (float)j * ((float)Math.PI * 2f) / (float)Stars.Count;
			float starTwinkle = 0.8f + 0.2f * MathF.Sin(Main.GlobalTimeWrappedHourly * 6f + phase);
			sb.Draw(tex, Stars[j] - Main.screenPosition, (Rectangle?)null, Color.White * totalFade * starTwinkle, 0f, Utils.Size(tex) * 0.5f, 0.75f * totalFade * starTwinkle, (SpriteEffects)0, 0f);
		}
		if (_ringFade > 0f && _lastFiredStarIndex >= 0 && _lastFiredStarIndex < Stars.Count)
		{
			Vector2 ringCenter = Stars[_lastFiredStarIndex];
			Color ringColor = new Color(160, 220, 255) * (_ringFade * _ringFade * totalFade);
			for (int s = 0; s < 24; s++)
			{
				float a2 = (float)s * ((float)Math.PI * 2f) / 24f;
				float a3 = (float)(s + 1) * ((float)Math.PI * 2f) / 24f;
				CalamityUtils.DrawLineBetter(sb, ringCenter + Utils.ToRotationVector2(a2) * _ringRadius, ringCenter + Utils.ToRotationVector2(a3) * _ringRadius, ringColor, 1.5f * _ringFade);
			}
		}
		if (_ringFade2 > 0f && _lastFiredStarIndex2 >= 0 && _lastFiredStarIndex2 < Stars.Count)
		{
			Vector2 ringCenter2 = Stars[_lastFiredStarIndex2];
			Color ringColor2 = new Color(160, 220, 255) * (_ringFade2 * _ringFade2 * totalFade);
			for (int k = 0; k < 24; k++)
			{
				float a4 = (float)k * ((float)Math.PI * 2f) / 24f;
				float a5 = (float)(k + 1) * ((float)Math.PI * 2f) / 24f;
				CalamityUtils.DrawLineBetter(sb, ringCenter2 + Utils.ToRotationVector2(a4) * _ringRadius2, ringCenter2 + Utils.ToRotationVector2(a5) * _ringRadius2, ringColor2, 1.5f * _ringFade2);
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
