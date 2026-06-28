using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.BardPro.Riffs;

public class StellarAurora : BardProjectile
{
	private struct AuroraInstance
	{
		public float Depth;

		public float ColorLerp;

		public float CenterOffsetRatio;

		public Vector2 Center;

		public SpriteEffects Flip;
	}

	private const float AuroraHeight = 400f;

	private const float AuroraWidth = 1200f;

	private bool initialized = false;

	private AuroraInstance[] auroras;

	private int shootingStarTimer = 0;

	private int ShootingStarInterval = 8;

	private Color astralRed = new Color(237, 93, 83);

	private Color astralCyan = new Color(66, 189, 181);

	public override string Texture => "Terraria/Images/Projectile_0";

	private static Texture2D AuroraTexture => TextureAssets.Projectile[874].Value;

	public byte RiffType => RiffLoader.RiffType<AureusRiff>();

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
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().activeRiffType == RiffType)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (!initialized)
		{
			SoundStyle item = SoundID.Item4;
			((SoundStyle)(ref item)).Volume = 0.3f;
			((SoundStyle)(ref item)).Pitch = 0.5f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 30; i++)
			{
				Vector2 velocity = Utils.NextVector2Circular(Main.rand, 6f, 6f);
				Color color = (Utils.NextBool(Main.rand) ? astralRed : astralCyan);
				Dust star = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)velocity, 0, color, Utils.NextFloat(Main.rand, 1f, 2f));
				star.noGravity = true;
			}
			auroras = new AuroraInstance[150];
			float randomOffsetMax = 3f / (float)auroras.Length;
			for (int j = 0; j < auroras.Length; j++)
			{
				auroras[j].Depth = Utils.NextFloat(Main.rand, 1f, 2.2f);
				auroras[j].ColorLerp = Utils.NextFloat(Main.rand, 0f, 0.8f);
				auroras[j].CenterOffsetRatio = (float)j / (float)auroras.Length + Utils.NextFloat(Main.rand, randomOffsetMax);
				auroras[j].Flip = (SpriteEffects)(Utils.NextBool(Main.rand) ? 1 : 0);
			}
			initialized = true;
		}
		int targetIndex = ((ModProjectile)this).Projectile.owner;
		if (targetIndex >= 0 && targetIndex < 255 && ((Entity)Main.player[targetIndex]).active)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.player[targetIndex]).Center;
			float time = Main.GlobalTimeWrappedHourly * 1.2f;
			float ellipseW = (float)Main.screenWidth * 0.5f;
			float ellipseH = (float)Main.screenHeight * 0.1f;
			Vector2 screenCenter = default(Vector2);
			((Vector2)(ref screenCenter))._002Ector((float)Main.screenWidth * 0.5f, 0f);
			float drift = 0.00055555557f * MathHelper.Lerp(0.4f, 1f, 1f) * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 0.9f);
			Vector2 ellipseRange = default(Vector2);
			for (int k = 0; k < auroras.Length; k++)
			{
				((Vector2)(ref ellipseRange))._002Ector(ellipseW, ellipseH / auroras[k].Depth);
				auroras[k].Center = ellipseRange * Utils.ToRotationVector2(auroras[k].CenterOffsetRatio * ((float)Math.PI * 2f)) + screenCenter;
				auroras[k].Center.Y -= 220f + (float)Math.Cos(time + auroras[k].CenterOffsetRatio * (float)Math.PI) * 50f;
				auroras[k].CenterOffsetRatio += drift;
			}
			shootingStarTimer++;
			if (shootingStarTimer >= ShootingStarInterval)
			{
				shootingStarTimer = 0;
				SpawnShootingStar();
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	private void SpawnShootingStar()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<NPC> nearbyEnemies = new List<NPC>();
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && !npc.friendly && npc.lifeMax > 5 && !npc.dontTakeDamage && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)npc).Center) < 800f)
			{
				nearbyEnemies.Add(npc);
			}
		}
		if (nearbyEnemies.Count > 0)
		{
			NPC target = nearbyEnemies[Main.rand.Next(nearbyEnemies.Count)];
			Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(Utils.NextFloat(Main.rand, -600f, 600f), (float)(-Main.screenHeight));
			Vector2 toTarget = Vector2.Normalize(((Entity)target).Center - spawnPos);
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			int damage = 35;
			if (PlayerHelper.GetThoriumPlayer(owner) != null)
			{
				float num = damage;
				StatModifier totalDamage = owner.GetTotalDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
				damage = (int)(num * ((StatModifier)(ref totalDamage)).Additive);
			}
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, toTarget * 12f, ModContent.ProjectileType<StellarShootingStar>(), damage, 2f, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 50; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 8f, 8f);
			Color color = (Utils.NextBool(Main.rand) ? astralRed : astralCyan);
			Dust star = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)velocity, 0, color, Utils.NextFloat(Main.rand, 1.5f, 2.5f));
			star.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		if (auroras == null)
		{
			return false;
		}
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D tex = AuroraTexture;
		Vector2 origin = Utils.Size(tex) * 0.5f;
		float time = Main.GlobalTimeWrappedHourly;
		float time2 = time * 0.7f;
		float colorDrift = (float)Math.Cos(time * 1.2f) * 0.15f;
		float brightnessLerp = MathHelper.Lerp(0.75f, 1.25f, (float)Math.Sin(time / 1.8f) * 0.5f + 0.5f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		for (int i = 0; i < auroras.Length; i++)
		{
			float scale = 1.4f / auroras[i].Depth;
			scale += (float)Math.Cos(time2 + auroras[i].CenterOffsetRatio * ((float)Math.PI * 2f)) * 0.2f;
			float colorT = MathHelper.Clamp(auroras[i].ColorLerp + colorDrift, 0f, 1f);
			Color auroraColor = Color.Lerp(astralRed, astralCyan, colorT);
			float yBrightness = MathHelper.Lerp(1.5f, 0.5f, 1f - MathHelper.Clamp((auroras[i].Center.Y + 200f) / 200f, 0f, 1f)) * 1.3f;
			yBrightness *= brightnessLerp;
			yBrightness = Math.Min(yBrightness, 1.6f);
			float fadeOut = MathHelper.Clamp((float)((ModProjectile)this).Projectile.timeLeft / 20f, 0f, 1f);
			auroraColor *= yBrightness * 1.2f * fadeOut;
			spriteBatch.Draw(tex, auroras[i].Center, (Rectangle?)null, auroraColor, (float)Math.PI / 2f, origin, scale, auroras[i].Flip, 0f);
		}
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
