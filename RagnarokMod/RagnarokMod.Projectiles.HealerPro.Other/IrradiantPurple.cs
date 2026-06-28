using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.HealerItems.Other;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class IrradiantPurple : ModProjectile
{
	private int trail = 8;

	private const int Lifetime = 540;

	private const float PullRadius = 300f;

	private int healTimer;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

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
		((Entity)((ModProjectile)this).Projectile).width = 480;
		((Entity)((ModProjectile)this).Projectile).height = 480;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 540;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void AI()
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!((Entity)player).active || player.dead || player.HeldItem.type != ModContent.ItemType<IrradiantInfinity>())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (++healTimer >= 30)
		{
			healTimer = 0;
			for (int i = 0; i < 255; i++)
			{
				Player searchPlayer = Main.player[i];
				if ((((Entity)searchPlayer).active && !searchPlayer.dead && !searchPlayer.hostile) || searchPlayer == player)
				{
					double distance = Vector2.Distance(((Entity)searchPlayer).Center, ((Entity)((ModProjectile)this).Projectile).Center);
					if (distance <= (double)((Entity)((ModProjectile)this).Projectile).width)
					{
						((ModProjectile)this).Projectile.ThoriumHeal(4, 1000f, onHealEffects: true, bonusHealing: true, null, null, ((Entity)searchPlayer).whoAmI);
					}
				}
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 6)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = (((ModProjectile)this).Projectile.frame + 1) % Main.projFrames[((ModProjectile)this).Type];
		}
		Vector2 target = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center + (Main.MouseWorld - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center);
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, (target - ((Entity)((ModProjectile)this).Projectile).Center) * 0.1f, 0.12f);
		if (Main.netMode != 1)
		{
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				NPC npc = Main.npc[j];
				if (((Entity)npc).active && !npc.friendly && !npc.dontTakeDamage && !npc.boss)
				{
					float dist = Vector2.Distance(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center);
					if (dist < 300f && dist > 0f)
					{
						Vector2 pull = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)npc).Center, Vector2.Zero);
						((Entity)npc).velocity = ((Entity)npc).velocity + pull * 0.2f * (1f - dist / 300f) * 5f;
					}
				}
			}
		}
		float time = (float)Main.GameUpdateCount * 0.15f;
		if (((ModProjectile)this).Projectile.timeLeft < 30)
		{
			float collapseProgress = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 30f;
			float collapseEase = collapseProgress * collapseProgress;
			((ModProjectile)this).Projectile.scale = MathHelper.Lerp(1f, 0.15f, collapseEase);
			for (int k = 0; k < (int)(8f * collapseProgress + 2f); k++)
			{
				float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float dist2 = Utils.NextFloat(Main.rand, 150f, 350f) * (1f - collapseProgress);
				Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle) * dist2;
				Vector2 inward = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - spawnPos, Vector2.Zero);
				float speed = MathHelper.Lerp(6f, 20f, collapseProgress);
				int dustType = (Utils.NextBool(Main.rand) ? 62 : 86);
				Dust dust = Dust.NewDustPerfect(spawnPos, dustType, (Vector2?)(inward * speed), 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
				dust.noGravity = true;
			}
			if (Utils.NextBool(Main.rand, 2))
			{
				Dust core = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 10f, 10f), 62, (Vector2?)Vector2.Zero, 0, default(Color), Utils.NextFloat(Main.rand, 2f, 3.5f));
				core.noGravity = true;
			}
		}
		else
		{
			float pulse = 1f + MathF.Sin(time) * 0.1f + MathF.Sin(time * 2.3f) * 0.05f;
			((ModProjectile)this).Projectile.scale = pulse;
		}
		float lifeProgress = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 540f;
		Vector2 tangent = default(Vector2);
		for (int l = 0; l < 3; l++)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				float angle2 = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
				float dist3 = Utils.NextFloat(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.3f, (float)((Entity)((ModProjectile)this).Projectile).width * 0.8f);
				Vector2 spawnPos2 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(angle2) * dist3;
				Vector2 inward2 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - spawnPos2, Vector2.Zero);
				((Vector2)(ref tangent))._002Ector(0f - inward2.Y, inward2.X);
				int dustType2 = (Utils.NextBool(Main.rand) ? 62 : 86);
				Dust dust2 = Dust.NewDustPerfect(spawnPos2, dustType2, (Vector2?)(inward2 * 3f + tangent * 2f), 0, default(Color), Utils.NextFloat(Main.rand, 1.2f, 1.8f));
				dust2.noGravity = true;
				dust2.fadeIn = 0.6f;
			}
		}
		if (Utils.NextBool(Main.rand, 3))
		{
			Vector2 sparkPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			Dust spark = Dust.NewDustPerfect(sparkPos, 62, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 2f, 5f)), 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
			spark.noGravity = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 90)
		{
			float deathUrgency = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 90f;
			for (int m = 0; m < (int)(5f * deathUrgency); m++)
			{
				Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 3f, 10f * deathUrgency);
				int dustType3 = (Utils.NextBool(Main.rand) ? 62 : 60);
				Dust chaos = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 30f, 30f), dustType3, (Vector2?)vel, 0, default(Color), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
				chaos.noGravity = true;
			}
		}
		float lightIntensity = ((ModProjectile)this).Projectile.scale * (0.6f + lifeProgress * 0.4f);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.4f * lightIntensity, 0.15f * lightIntensity, 0.7f * lightIntensity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D texture = TextureAssets.Projectile[ModContent.ProjectileType<NoProj>()].Value;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Rectangle sourceRect = default(Rectangle);
		((Rectangle)(ref sourceRect))._002Ector(0, ((ModProjectile)this).Projectile.frame * frameHeight, texture.Width, frameHeight);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width / 2f, (float)frameHeight / 2f);
		float drawScale = (float)((Entity)((ModProjectile)this).Projectile).width / (float)texture.Width * ((ModProjectile)this).Projectile.scale;
		float time = Main.GlobalTimeWrappedHourly;
		float lifeProgress = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 540f;
		float vi = 0.7f + lifeProgress * 0.3f;
		float collapseProgress = ((((ModProjectile)this).Projectile.timeLeft < 30) ? (1f - (float)((ModProjectile)this).Projectile.timeLeft / 30f) : 0f);
		float coreBoost = 1f + collapseProgress * 3f;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		float pulse = 1f + MathF.Sin(time * 4f) * 0.1f;
		Texture2D glow = TextureAssets.Extra[89].Value;
		Vector2 glowOrigin = Utils.Size(glow) * 0.5f;
		float glowW = glow.Width;
		Color outerColor = Color.Lerp(new Color(60, 15, 120), new Color(120, 20, 80), lifeProgress);
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, outerColor * 0.1f * vi, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 2f * pulse / glowW, (SpriteEffects)0, 0f);
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(140, 40, 200) * 0.15f * vi, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 1f * pulse / glowW, (SpriteEffects)0, 0f);
		Color coreColor = Color.Lerp(new Color(180, 80, 255), new Color(255, 200, 255), collapseProgress);
		sb.Draw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, coreColor * 0.2f * vi * coreBoost, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 0.4f * pulse / glowW, (SpriteEffects)0, 0f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (!(((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero))
			{
				float t = 1f - (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Vector2 trailPos = ((ModProjectile)this).Projectile.oldPos[k] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f - Main.screenPosition;
				sb.Draw(glow, trailPos, (Rectangle?)null, new Color(80, 15, 140) * 0.3f * t * vi, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * t / glowW, (SpriteEffects)0, 0f);
				sb.Draw(glow, trailPos, (Rectangle?)null, new Color(180, 60, 255) * 0.5f * t * vi, 0f, glowOrigin, (float)((Entity)((ModProjectile)this).Projectile).width * 0.4f * t / glowW, (SpriteEffects)0, 0f);
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.9f * vi);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(80, 10, 160));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(180, 60, 255));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int i = 0; i < 6; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 6f + time * ((float)Math.PI * 2f) * 0.5f;
			Color dc = Color.White * 0.8f * vi;
			((Color)(ref dc)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle) * 4f, (Rectangle?)null, dc, angle + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, ((ModProjectile)this).Projectile.scale * 3f, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		CalamityUtils.EnterShaderRegion(sb, (BlendState)null, (Effect)null, (Matrix?)null);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.5f * vi);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(180, 20, 30));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 60, 80));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int j = 0; j < 4; j++)
		{
			float angle2 = (float)Math.PI * 2f * (float)j / 4f - time * ((float)Math.PI * 2f) * 0.8f;
			Color dc2 = Color.White * 0.6f * vi;
			((Color)(ref dc2)).A = 0;
			Main.EntitySpriteDraw(vortexNoise, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle2) * 3f, (Rectangle?)null, dc2, angle2 + (float)Math.PI / 2f, Utils.Size(vortexNoise) * 0.5f, ((ModProjectile)this).Projectile.scale * 2f, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(sb, (Matrix?)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			SoundEngine.PlaySound(ref RagnarokModSounds.PurpleExplode, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<IrradiantExplosion>(), ((ModProjectile)this).Projectile.damage, 10f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
