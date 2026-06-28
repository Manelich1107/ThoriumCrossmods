using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.HealerItems.Other;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class IrradiantBlue : ModProjectile
{
	private SlotId soundSlot;

	private int trail = 8;

	private float DamageThreshold = 20000f;

	private const float MaxScale = 2f;

	private const float PullRadius = 200f;

	private const float PullStrength = 0.15f;

	private const int StationaryLifetime = 300;

	private const int sideLength = 80;

	private const int MaxFollowTime = 600;

	private int followTimer;

	private int healTimer;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	private bool IsStationary => ((ModProjectile)this).Projectile.ai[0] == 1f;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = trail;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.oldPos = (Vector2[])(object)new Vector2[trail];
		((ModProjectile)this).Projectile.oldRot = new float[trail];
		((Entity)((ModProjectile)this).Projectile).width = 80;
		((Entity)((ModProjectile)this).Projectile).height = 80;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 9999;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		DamageThreshold *= ((StatModifier)(ref Main.player[((ModProjectile)this).Projectile.owner].GetDamage(((ModProjectile)this).Projectile.DamageType))).Additive;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.damage /= 4;
		soundSlot = SoundEngine.PlaySound(ref RagnarokModSounds.Blue, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override void AI()
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		bool dying = !((Entity)Main.player[((ModProjectile)this).Projectile.owner]).active || Main.player[((ModProjectile)this).Projectile.owner].dead || Main.player[((ModProjectile)this).Projectile.owner].HeldItem.type != ModContent.ItemType<IrradiantInfinity>();
		if (dying)
		{
			followTimer = Math.Max(followTimer, 480);
			((ModProjectile)this).Projectile.damage = 0;
		}
		if (++healTimer >= 30)
		{
			healTimer = 0;
			Player player = default(Player);
			for (int i = 0; i < 255; i++)
			{
				((ModProjectile)this).Projectile.TryGetOwner(ref player);
				Player searchPlayer = Main.player[i];
				if ((((Entity)searchPlayer).active && !searchPlayer.dead && !searchPlayer.hostile) || searchPlayer == player)
				{
					double distance = Vector2.Distance(((Entity)searchPlayer).Center, ((Entity)((ModProjectile)this).Projectile).Center);
					if (distance <= (double)((Entity)((ModProjectile)this).Projectile).width)
					{
						((ModProjectile)this).Projectile.ThoriumHeal(2, 1000f, onHealEffects: true, bonusHealing: true, null, null, ((Entity)searchPlayer).whoAmI);
					}
				}
			}
		}
		ActiveSound val = default(ActiveSound);
		if (!SoundEngine.TryGetActiveSound(soundSlot, ref val))
		{
			soundSlot = SoundEngine.PlaySound(ref RagnarokModSounds.Blue, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		else
		{
			ActiveSound s = default(ActiveSound);
			SoundEngine.TryGetActiveSound(soundSlot, ref s).ToString();
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 6)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = (((ModProjectile)this).Projectile.frame + 1) % Main.projFrames[((ModProjectile)this).Type];
		}
		if (!IsStationary && !dying)
		{
			Vector2 target = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center + (Main.MouseWorld - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, (target - ((Entity)((ModProjectile)this).Projectile).Center) * 0.08f, 0.15f);
			if (Main.netMode != 1)
			{
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					NPC npc = Main.npc[j];
					if (((Entity)npc).active && !npc.friendly && !npc.dontTakeDamage && !npc.boss)
					{
						float dist = Vector2.Distance(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center);
						if (dist < 200f && dist > 0f)
						{
							Vector2 pull = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)npc).Center, Vector2.Zero);
							((Entity)npc).velocity = ((Entity)npc).velocity + pull * 0.15f * (1f - dist / 200f) * 5f;
						}
					}
				}
			}
			if (++followTimer >= 600)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			else if (((ModProjectile)this).Projectile.ai[1] >= DamageThreshold)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				followTimer = 0;
			}
			if (followTimer > 480)
			{
				((ModProjectile)this).Projectile.alpha = (int)((float)(255 * (followTimer - 480)) / 120f);
			}
			else
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
		}
		else
		{
			if (dying)
			{
				((ModProjectile)this).Projectile.ai[2] = Math.Max(((ModProjectile)this).Projectile.ai[2], 240f);
				((ModProjectile)this).Projectile.damage = 0;
			}
			Vector2 target2 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center + (Main.MouseWorld - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, (target2 - ((Entity)((ModProjectile)this).Projectile).Center) * 0.08f, 0.05f);
			((ModProjectile)this).Projectile.ai[2] += 1f;
			if (Main.netMode != 1 && !dying)
			{
				for (int k = 0; k < Main.maxNPCs; k++)
				{
					NPC npc2 = Main.npc[k];
					if (((Entity)npc2).active && !npc2.friendly && !npc2.dontTakeDamage && !npc2.boss)
					{
						float dist2 = Vector2.Distance(((Entity)npc2).Center, ((Entity)((ModProjectile)this).Projectile).Center);
						if (dist2 < 200f && dist2 > 0f)
						{
							Vector2 pull2 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)npc2).Center, Vector2.Zero);
							((Entity)npc2).velocity = ((Entity)npc2).velocity + pull2 * 0.15f * (1f - dist2 / 200f) * 5f;
						}
					}
				}
			}
			if (((ModProjectile)this).Projectile.ai[2] > 240f)
			{
				((ModProjectile)this).Projectile.alpha = (int)(255f * (((ModProjectile)this).Projectile.ai[2] - 240f) / 60f);
			}
			if (((ModProjectile)this).Projectile.ai[2] >= 300f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		float progress = Math.Min(((ModProjectile)this).Projectile.ai[1] / DamageThreshold, 1f);
		((ModProjectile)this).Projectile.scale = 1f + 2.05f * progress;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = (int)(53.333332f * ((ModProjectile)this).Projectile.scale));
		if (Utils.NextBool(Main.rand, 2))
		{
			float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			float dist3 = Utils.NextFloat(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.4f, (float)((Entity)((ModProjectile)this).Projectile).width * 0.7f);
			Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist3;
			Vector2 inward = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - spawnPos, Vector2.Zero);
			Vector2 tangent = default(Vector2);
			((Vector2)(ref tangent))._002Ector(0f - inward.Y, inward.X);
			Dust dust = Dust.NewDustPerfect(spawnPos, 56, (Vector2?)(inward * 2f + tangent * 1.5f), 0, default(Color), ((ModProjectile)this).Projectile.scale * 0.6f);
			dust.noGravity = true;
			dust.fadeIn = 0.8f;
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust glow = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.3f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.3f), 56, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale * 0.4f);
			glow.noGravity = true;
			glow.velocity *= 0.1f;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f * ((ModProjectile)this).Projectile.scale, 0.4f * ((ModProjectile)this).Projectile.scale, 0.8f * ((ModProjectile)this).Projectile.scale);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (!IsStationary)
		{
			((ModProjectile)this).Projectile.ai[1] += damageDone;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D texture = TextureAssets.Projectile[ModContent.ProjectileType<NoProj>()].Value;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Rectangle sourceRect = default(Rectangle);
		((Rectangle)(ref sourceRect))._002Ector(0, ((ModProjectile)this).Projectile.frame * frameHeight, texture.Width, frameHeight);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width / 2f, (float)frameHeight / 2f);
		float drawScale = (float)((Entity)((ModProjectile)this).Projectile).width / ((ModProjectile)this).Projectile.scale;
		float alpha = 1f - (float)((ModProjectile)this).Projectile.alpha / 255f;
		float time = Main.GlobalTimeWrappedHourly;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		float pulse = 1f + MathF.Sin(time * 5f) * 0.12f;
		Texture2D glow = TextureAssets.Extra[89].Value;
		Vector2 glowOrigin = Utils.Size(glow) * 0.5f;
		float glowW = glow.Width;
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(20, 60, 180) * 0.15f * alpha, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 1.6f * pulse / glowW, (SpriteEffects)0, 0f);
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(60, 140, 255) * 0.2f * alpha, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 0.8f * pulse / glowW, (SpriteEffects)0, 0f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (!(((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero))
			{
				float t = 1f - (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Vector2 trailPos = ((ModProjectile)this).Projectile.oldPos[k] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f - Main.screenPosition;
				sb.Draw(glow, trailPos, (Rectangle?)null, new Color(15, 40, 180) * 0.3f * t * alpha, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * t / glowW, (SpriteEffects)0, 0f);
				sb.Draw(glow, trailPos, (Rectangle?)null, new Color(60, 140, 255) * 0.5f * t * alpha, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 0.4f * t / glowW, (SpriteEffects)0, 0f);
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.8f * alpha);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(20, 80, 200));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(100, 180, 255));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		float vortexScale = (float)((Entity)((ModProjectile)this).Projectile).width / 80f * 0.8f;
		for (int i = 0; i < 5; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 5f + time * ((float)Math.PI * 2f) * 0.6f;
			Color dc = Color.White * alpha * 0.7f;
			((Color)(ref dc)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle) * 3f, (Rectangle?)null, dc, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, vortexScale, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		ActiveSound sound = default(ActiveSound);
		if (SoundEngine.TryGetActiveSound(soundSlot, ref sound))
		{
			sound.Stop();
		}
		for (int i = 0; i < 25; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 25f;
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 56, (Vector2?)(Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 4f, 10f)), 0, default(Color), ((ModProjectile)this).Projectile.scale * 0.8f);
			d.noGravity = true;
		}
		for (int j = 0; j < 10; j++)
		{
			Dust d2 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 56, 0f, 0f, 0, default(Color), 1f);
			d2.velocity *= 3f;
			d2.noGravity = true;
			d2.scale = 1.8f;
		}
	}
}
