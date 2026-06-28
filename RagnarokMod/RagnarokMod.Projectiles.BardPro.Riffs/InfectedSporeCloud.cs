using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riffs;

public class InfectedSporeCloud : BardProjectile
{
	private const float BaseRadius = 200f;

	private const float MaxRadius = 300f;

	private const float GrowthRate = 0.3f;

	private const int PulseInterval = 50;

	private const int PustuleInterval = 150;

	private const int MaxPustules = 3;

	private float currentRadius;

	private int pulseTimer;

	private int pustuleTimer;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	public override string Texture => ((ModProjectile)ModContent.GetInstance<NoProj>()).Texture;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		currentRadius = 200f;
	}

	private bool RiffIsActive()
	{
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		return ((Entity)owner).active && !owner.dead && owner.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<HiveMindRiff>();
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (!RiffIsActive())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 600;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center;
		if (currentRadius < 300f)
		{
			currentRadius += 0.3f;
			if (currentRadius > 300f)
			{
				currentRadius = 300f;
			}
		}
		if (Main.netMode != 1)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (((Entity)npc).active && !npc.friendly && !npc.dontTakeDamage)
				{
					float dist = Vector2.Distance(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center);
					if (dist < currentRadius && !npc.boss)
					{
						((Entity)npc).velocity = ((Entity)npc).velocity * 0.97f;
					}
				}
			}
		}
		pulseTimer++;
		if (pulseTimer >= 50)
		{
			pulseTimer = 0;
			SpawnSporePulse();
		}
		pustuleTimer++;
		int activePustules = 0;
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			if (((Entity)Main.projectile[j]).active && Main.projectile[j].type == ModContent.ProjectileType<InfectedPustule>() && Main.projectile[j].owner == ((ModProjectile)this).Projectile.owner)
			{
				activePustules++;
			}
		}
		if (pustuleTimer >= 150 && activePustules < 3)
		{
			pustuleTimer = 0;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				SpawnPustule();
			}
		}
		SpawnAmbientSpores();
		float lightScale = currentRadius / 300f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f * lightScale, 0.3f * lightScale, 0.05f * lightScale);
	}

	private void SpawnSporePulse()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		int count = 24;
		for (int i = 0; i < count; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / (float)count + Utils.NextFloat(Main.rand, -0.1f, 0.1f);
			Vector2 dir = Utils.ToRotationVector2(angle);
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + dir * currentRadius * 0.3f;
			Vector2 vel = dir * Utils.NextFloat(Main.rand, 3f, 6f);
			int dustType = (Utils.NextBool(Main.rand, 3) ? 24 : 75);
			Dust pulse = Dust.NewDustPerfect(pos, dustType, (Vector2?)vel, 80, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2f));
			pulse.noGravity = true;
			pulse.fadeIn = 1f;
		}
	}

	private void SpawnPustule()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		float offsetX = Utils.NextFloat(Main.rand, (0f - currentRadius) * 0.7f, currentRadius * 0.7f);
		float offsetY = Utils.NextFloat(Main.rand, (0f - currentRadius) * 0.4f, currentRadius * 0.4f);
		Vector2 spawnPos = ((Entity)owner).Center + new Vector2(offsetX, offsetY);
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, Vector2.Zero, ModContent.ProjectileType<InfectedPustule>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}

	private void SpawnAmbientSpores()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		Vector2 tangent = default(Vector2);
		for (int i = 0; i < 2; i++)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float dist = Utils.NextFloat(Main.rand, 20f, currentRadius * 0.9f);
				Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist;
				((Vector2)(ref tangent))._002Ector(0f - MathF.Sin(angle), MathF.Cos(angle));
				Vector2 vel = tangent * Utils.NextFloat(Main.rand, 0.5f, 2f) + new Vector2(0f, Utils.NextFloat(Main.rand, -0.5f, 0.3f));
				int dustType = (Utils.NextBool(Main.rand, 3) ? 24 : 75);
				Dust spore = Dust.NewDustPerfect(pos, dustType, (Vector2?)vel, 120, default(Color), Utils.NextFloat(Main.rand, 0.6f, 1.2f));
				spore.noGravity = true;
			}
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			float angle2 = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			Vector2 pos2 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle2) * currentRadius * Utils.NextFloat(Main.rand, 0.7f, 1f);
			Dust wisp = Dust.NewDustPerfect(pos2, 75, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -0.3f, 0.3f), Utils.NextFloat(Main.rand, -1.5f, -0.5f)), 150, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.4f));
			wisp.noGravity = true;
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float dist = Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, Utils.ToVector2(((Rectangle)(ref targetHitbox)).Center));
		return dist < currentRadius;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(39, 180, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		float time = Main.GlobalTimeWrappedHourly;
		float radiusRatio = currentRadius / 300f;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		float breathe = 1f + MathF.Sin(time * 2.5f) * 0.15f;
		float outerSize = currentRadius * 2.2f * breathe;
		sb.Draw(pixel, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)PixelRect, new Color(30, 8, 40) * 0.06f * radiusRatio, 0f, PixelOriginCenter, new Vector2(outerSize), (SpriteEffects)0, 0f);
		float midSize = currentRadius * 1.6f * breathe;
		sb.Draw(pixel, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)PixelRect, new Color(20, 50, 10) * 0.05f * radiusRatio, 0f, PixelOriginCenter, new Vector2(midSize), (SpriteEffects)0, 0f);
		float innerSize = currentRadius * 0.6f;
		float innerPulse = 1f + MathF.Sin(time * 5f) * 0.1f;
		sb.Draw(pixel, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)PixelRect, new Color(40, 80, 15) * 0.08f * radiusRatio * innerPulse, 0f, PixelOriginCenter, new Vector2(innerSize), (SpriteEffects)0, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.4f * radiusRatio);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(30, 10, 50));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(60, 140, 20));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int i = 0; i < 4; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 4f + time * ((float)Math.PI * 2f) * 0.3f;
			Color dc = Color.White * 0.5f * radiusRatio;
			((Color)(ref dc)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle) * 3f, (Rectangle?)null, dc, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, 0.6f * radiusRatio, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 30; i++)
		{
			float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			float dist = Utils.NextFloat(Main.rand, 20f, currentRadius);
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist;
			Vector2 vel = Utils.SafeNormalize(pos - ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero) * Utils.NextFloat(Main.rand, 2f, 6f);
			int dustType = (Utils.NextBool(Main.rand) ? 75 : 24);
			Dust d = Dust.NewDustPerfect(pos, dustType, (Vector2?)vel, 100, default(Color), Utils.NextFloat(Main.rand, 1f, 2f));
			d.noGravity = true;
		}
	}
}
