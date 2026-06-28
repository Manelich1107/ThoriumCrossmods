using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Core;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AphelionSun : ModProjectile
{
	private const string HeatMapPath = "CalamityMod/ExtraTextures/GreyscaleGradients/Neurons";

	private const float OrbitRadius = 250f;

	private const float SpawnInFrames = 30f;

	private const float QuadHalfSize = 90f;

	private const float BaseOrbitSpeed = 0.012f;

	private const int LingerFrames = 60;

	private const int ShrinkFrames = 90;

	private float _collapseTimer;

	private bool _dying;

	private int _dyingTimer;

	private float _spinTime;

	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	private static Texture2D HeatMap => ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Neurons", (AssetRequestMode)1).Value;

	private static Effect SunEffect => RagnarokShaders.AphelionSun.Value;

	private float PhaseAngle
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	private float SpawnTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	private bool Collapsing => ((ModProjectile)this).Projectile.ai[2] == 1f;

	private float SpawnProgress => Math.Min(SpawnTimer / 30f, 1f);

	private float CurrentOrbitRadius => _dying ? MathHelper.Lerp(250f, 150f, MathHelper.Clamp((float)(_dyingTimer - 60) / 90f, 0f, 1f)) : 250f;

	private float LingerShrinkAlpha => (_dyingTimer < 60) ? 1f : (1f - MathHelper.Clamp((float)(_dyingTimer - 60) / 90f, 0f, 1f));

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 180;
		((Entity)((ModProjectile)this).Projectile).height = 180;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 16;
	}

	public override void AI()
	{
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		int pid = (int)((ModProjectile)this).Projectile.ai[0];
		bool parentAlive = pid >= 0 && pid < Main.maxProjectiles && ((Entity)Main.projectile[pid]).active && Main.projectile[pid].type == ModContent.ProjectileType<AphelionPro>();
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		SpawnTimer = Math.Min(SpawnTimer + 1f, 30f);
		if (_dying)
		{
			_dyingTimer++;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale -= 0.1f;
			if (((ModProjectile)this).Projectile.scale <= 0f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			((ModProjectile)this).Projectile.timeLeft = 3;
			PhaseAngle += 0.012f;
			float orbitAngle = PhaseAngle + ((ModProjectile)this).Projectile.ai[1] + Utils.ToRotation(Main.screenPosition - ((Entity)owner).Center);
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + Utils.ToRotationVector2(orbitAngle) * CurrentOrbitRadius;
			((ModProjectile)this).Projectile.rotation = orbitAngle;
			_spinTime += 0.0024f;
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer && Main.mouseRight)
			{
				_dying = false;
				((ModProjectile)this).Projectile.ai[2] = 1f;
			}
			if (_dyingTimer >= 150)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (Collapsing)
		{
			_collapseTimer += 1f;
			((ModProjectile)this).Projectile.timeLeft = 3;
			float t = Math.Min(_collapseTimer / 180f, 1f);
			float spiralSpeed = MathHelper.Lerp(0.036f, 1f, MathF.Pow(t, 2f)) * (float)((Entity)owner).direction;
			float inwardT = MathF.Pow(t, 4f);
			float spiralRadius = MathHelper.Lerp(250f, 0f, inwardT);
			PhaseAngle += spiralSpeed;
			_spinTime += spiralSpeed * 0.5f;
			float orbitAngle2 = PhaseAngle + ((ModProjectile)this).Projectile.ai[1] + Utils.ToRotation(Main.screenPosition - ((Entity)owner).Center);
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + Utils.ToRotationVector2(orbitAngle2) * spiralRadius;
			((ModProjectile)this).Projectile.rotation = orbitAngle2;
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(1.5f, 0.9f, 0.2f));
			if (!(spiralRadius < 20f) && !(_collapseTimer >= 180f))
			{
				return;
			}
			if (((ModProjectile)this).Projectile.ai[1] == 0f && Main.netMode != 1)
			{
				if (((Entity)Main.LocalPlayer).Distance(((Entity)owner).Center) < 2000f)
				{
					CalamityUtils.Calamity(Main.LocalPlayer).GeneralScreenShakePower = 15f;
				}
				SoundStyle item = SoundID.Item62;
				((SoundStyle)(ref item)).Pitch = -0.25f;
				((SoundStyle)(ref item)).Volume = 2f;
				SoundEngine.PlaySound(ref item, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)owner).Center, Vector2.Zero, ModContent.ProjectileType<AphelionSupernova>(), ((ModProjectile)this).Projectile.damage * 5, 10f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			if (pid >= 0 && pid < Main.maxProjectiles)
			{
				Projectile parent = Main.projectile[pid];
				if (((Entity)parent).active && parent.type == ModContent.ProjectileType<AphelionPro>())
				{
					parent.localAI[2] += 1f;
				}
			}
			((ModProjectile)this).Projectile.Kill();
		}
		else if (!parentAlive)
		{
			_dying = true;
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = 3;
			PhaseAngle += 0.012f * (float)((Entity)owner).direction;
			_spinTime += 0.0024f;
			float cursor = Utils.ToRotation(Main.screenPosition - ((Entity)owner).Center);
			float orbit = PhaseAngle + ((ModProjectile)this).Projectile.ai[1] + cursor;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + Utils.ToRotationVector2(orbit) * 250f;
			((ModProjectile)this).Projectile.rotation = orbit;
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(1.3f, 0.8f, 0.15f) * SpawnProgress);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Dragonfire>(), 600, false);
		target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 600, false);
		target.AddBuff(ModContent.BuffType<Daybroken>(), 600, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		if (SpawnProgress <= 0f)
		{
			return false;
		}
		SpriteBatch sb = Main.spriteBatch;
		Effect effect = SunEffect;
		Texture2D heat = HeatMap;
		Color val = new Color(180, 225, 255);
		Vector3 mainCol = ((Color)(ref val)).ToVector3();
		val = new Color(150, 185, 255);
		Vector3 darkCol = ((Color)(ref val)).ToVector3();
		val = new Color(100, 120, 255);
		Vector3 subtractAccent = ((Color)(ref val)).ToVector3();
		float pulse = 0.1f * MathF.Sin((float)Main.GameUpdateCount * 0.04f);
		float coronaIntensity = 0.3f + Math.Abs(pulse);
		effect.Parameters["globalTime"].SetValue(Main.GlobalTimeWrappedHourly);
		effect.Parameters["spinTime"].SetValue(_spinTime % ((float)Math.PI * 2f));
		effect.Parameters["coronaIntensityFactor"].SetValue(coronaIntensity);
		effect.Parameters["mainColor"].SetValue(mainCol);
		effect.Parameters["darkerColor"].SetValue(darkCol);
		effect.Parameters["subtractiveAccentFactor"].SetValue(subtractAccent);
		Main.graphics.GraphicsDevice.Textures[1] = (Texture)(object)heat;
		Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;
		Main.graphics.GraphicsDevice.Textures[2] = (Texture)(object)heat;
		Main.graphics.GraphicsDevice.SamplerStates[2] = SamplerState.LinearWrap;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(heat) * 0.5f;
		Vector2 scale = default(Vector2);
		((Vector2)(ref scale))._002Ector(90f / (float)heat.Width * ((ModProjectile)this).Projectile.scale, 90f / (float)heat.Height * ((ModProjectile)this).Projectile.scale);
		sb.End();
		sb.Begin((SpriteSortMode)1, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, effect, Main.GameViewMatrix.TransformationMatrix);
		effect.CurrentTechnique.Passes[0].Apply();
		sb.Draw(heat, drawPos, (Rectangle?)null, Color.Blue * SpawnProgress, 0f, origin, scale * 3f, (SpriteEffects)0, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)1, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, effect, Main.GameViewMatrix.TransformationMatrix);
		effect.Parameters["coronaIntensityFactor"].SetValue(coronaIntensity * 1.4f);
		effect.CurrentTechnique.Passes[0].Apply();
		sb.Draw(heat, drawPos, (Rectangle?)null, Color.Blue * (SpawnProgress * 0.5f), 0f, origin, scale * 3f, (SpriteEffects)0, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		if (Main.netMode != 2)
		{
		}
	}
}
