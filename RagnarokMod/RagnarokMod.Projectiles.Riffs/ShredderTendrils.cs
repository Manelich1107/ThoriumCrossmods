using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.Riffs;

public class ShredderTendrils : BardProjectile
{
	private const int TendrilCount = 6;

	private const int SegmentsPerTendril = 12;

	private const float TendrilLength = 320f;

	private const float SegmentSpacing = 26.666666f;

	private float[] tendrilSeeds = new float[6];

	private bool initialized = false;

	private float growProgress = 0f;

	private const int GrowTime = 30;

	private const int RetractTime = 20;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override string Texture => $"Terraria/Images/Item_{836}";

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
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override void AI()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		if (!initialized)
		{
			for (int i = 0; i < 6; i++)
			{
				tendrilSeeds[i] = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			}
			SoundStyle val = new SoundStyle("CalamityMod/Sounds/NPCKilled/PerfHiveDeath", (SoundType)0);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			for (int j = 0; j < 80; j++)
			{
				float speed = Utils.NextFloat(Main.rand, 2f, 15f);
				Vector2 velocity = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * speed;
				Dust blood = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 5, (Vector2?)velocity, 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 3.5f));
				blood.noGravity = Utils.NextBool(Main.rand, 2);
				blood.fadeIn = Utils.NextFloat(Main.rand, 0.5f, 1.5f);
			}
			for (int k = 0; k < 12; k++)
			{
				Vector2 velocity2 = Utils.NextVector2Circular(Main.rand, 12f, 12f);
				Dust gore = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 115, (Vector2?)velocity2, 0, default(Color), Utils.NextFloat(Main.rand, 2f, 4f));
				gore.noGravity = true;
			}
			initialized = true;
		}
		if (growProgress < 1f)
		{
			growProgress += 1f / 30f;
			if (growProgress > 1f)
			{
				growProgress = 1f;
			}
		}
		bool shouldRetract = false;
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<ShredderRiff>())
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
		}
		else
		{
			shouldRetract = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 20)
		{
			shouldRetract = true;
		}
		if (shouldRetract && growProgress > 0f)
		{
			growProgress -= 0.075f;
			if (growProgress <= 0f)
			{
				growProgress = 0f;
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		int targetIndex = (int)((ModProjectile)this).Projectile.ai[0];
		if (targetIndex >= 0 && targetIndex < 255 && ((Entity)Main.player[targetIndex]).active)
		{
			if (Main.player[targetIndex].GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<ShredderRiff>())
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[targetIndex]).Center;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = new SoundStyle("CalamityMod/Sounds/NPCKilled/PerfHiveDeath", (SoundType)0);
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 120; i++)
		{
			float speed = Utils.NextFloat(Main.rand, 5f, 18f);
			Vector2 velocity = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * speed;
			Dust blood = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 5, (Vector2?)velocity, 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 4f));
			blood.noGravity = Utils.NextBool(Main.rand);
			blood.fadeIn = Utils.NextFloat(Main.rand, 1f, 2f);
		}
		for (int j = 0; j < 40; j++)
		{
			Vector2 velocity2 = Utils.NextVector2Circular(Main.rand, 15f, 15f);
			Dust spark = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 115, (Vector2?)velocity2, 0, default(Color), Utils.NextFloat(Main.rand, 2f, 4.5f));
			spark.noGravity = true;
		}
		for (int k = 0; k < 30; k++)
		{
			Vector2 velocity3 = Utils.NextVector2CircularEdge(Main.rand, 10f, 8f);
			Dust droplet = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 5, (Vector2?)velocity3, 0, default(Color), Utils.NextFloat(Main.rand, 2f, 3f));
			droplet.noGravity = false;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D fleshTexture = TextureAssets.Item[836].Value;
		float time = (float)Main.GameUpdateCount * 0.02f;
		float easedGrowth = (float)Math.Pow(growProgress, 0.5);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Vector2 baseDir = default(Vector2);
		for (int tendrilIndex = 0; tendrilIndex < 6; tendrilIndex++)
		{
			float baseAngle = (float)Math.PI * 2f * (float)tendrilIndex / 6f;
			float seed = tendrilSeeds[tendrilIndex];
			((Vector2)(ref baseDir))._002Ector((float)Math.Cos(baseAngle), (float)Math.Sin(baseAngle));
			Vector2 prevPos = ((Entity)((ModProjectile)this).Projectile).Center;
			for (int segmentIndex = 0; segmentIndex < 12; segmentIndex++)
			{
				float progress = (float)segmentIndex / 12f + 0.01f;
				if (progress > easedGrowth)
				{
					break;
				}
				float twitch1 = (float)Math.Sin(time * 1.2f + seed + (float)segmentIndex * 0.2f) * 4f;
				float twitch2 = (float)Math.Sin(time * 1.8f - seed + (float)segmentIndex * 0.3f) * 4f;
				float twitch3 = (float)Math.Sin(time * 2.5f + seed * 1.5f + (float)segmentIndex * 0.4f) * 4f;
				float totalTwitch = (twitch1 + twitch2 + twitch3) * progress * easedGrowth;
				float jitterX = (float)Math.Sin((seed + (float)segmentIndex) * 17.3f) * 3f;
				float jitterY = (float)Math.Cos((seed + (float)segmentIndex) * 23.7f) * 3f;
				Vector2 segmentDir = Utils.RotatedBy(baseDir, (double)totalTwitch, default(Vector2));
				float lengthMult = 1f + (float)Math.Sin(time * 0.8f + seed + progress * (float)Math.PI) * 0.05f;
				Vector2 segmentPos = prevPos + segmentDir * 26.666666f * lengthMult * easedGrowth + new Vector2(jitterX, jitterY) * easedGrowth;
				float alpha = (1f - progress * 0.2f) * easedGrowth;
				float baseThickness = MathHelper.Lerp(36f, 8f, progress);
				float thicknessVariation = (float)Math.Sin((seed + (float)segmentIndex) * 11.4f) * 2f;
				float thickness = (baseThickness + thicknessVariation) * easedGrowth;
				Vector2 diff = segmentPos - prevPos;
				float rotation = Utils.ToRotation(diff);
				float distance = ((Vector2)(ref diff)).Length();
				Color fleshColor = Color.Lerp(new Color(160, 20, 20), new Color(120, 15, 15), progress) * alpha;
				float step = Math.Max(thickness * 0.4f, 8f);
				for (float d = 0f; d < distance; d += step)
				{
					Vector2 pos = prevPos + diff * (d / distance);
					float scale = thickness / (float)fleshTexture.Width;
					spriteBatch.Draw(fleshTexture, pos - Main.screenPosition, (Rectangle?)null, fleshColor, rotation, Utils.Size(fleshTexture) / 2f, scale, (SpriteEffects)0, 0f);
				}
				prevPos = segmentPos;
			}
		}
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
