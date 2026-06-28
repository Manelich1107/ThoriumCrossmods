using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class ToxicWavesVortex : BardProjectile
{
	private int sharkronTimer = 0;

	private int SharkronInterval = 8;

	public byte RiffType => RiffLoader.RiffType<ToxicWavesRiff>();

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 416;
		((Entity)((ModProjectile)this).Projectile).height = 416;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.scale = 0.004f;
	}

	public override void AI()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (owner.GetRagnarokModPlayer().activeRiffType == RiffType)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
		}
		Vector2 targetPos = ((Entity)owner).Center + new Vector2(-40f * (float)((Entity)owner).direction, -60f);
		((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, targetPos, 0.15f);
		float time = Main.GlobalTimeWrappedHourly;
		float bob = MathF.Sin(time * 2.2f);
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).Center = ((Entity)projectile2).Center + new Vector2(0f, bob);
		if (((ModProjectile)this).Projectile.scale < 0.66f && ((ModProjectile)this).Projectile.timeLeft > 19)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.scale += 0.006f;
			if (((ModProjectile)this).Projectile.scale > 0.66f)
			{
				((ModProjectile)this).Projectile.scale = 0.66f;
			}
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 5;
			if (((ModProjectile)this).Projectile.alpha < 0)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 19)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.scale -= 1f / 36f;
		}
		Projectile projectile6 = ((ModProjectile)this).Projectile;
		projectile6.rotation -= 0.08f;
		if (Utils.NextBool(Main.rand, 3))
		{
			float angle = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
			float dist = Utils.NextFloat(Main.rand, 40f, 90f) * ((ModProjectile)this).Projectile.scale;
			Vector2 dustPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(dist, 0f), (double)angle, default(Vector2));
			Vector2 dustVel = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).Center - dustPos, Vector2.Zero) * 1.5f;
			Dust d = Dust.NewDustPerfect(dustPos, 43, (Vector2?)dustVel, 0, new Color(55, 195, 0), Utils.NextFloat(Main.rand, 0.8f, 1.5f));
			d.noGravity = true;
		}
		float lightAmt = 1.2f * ((ModProjectile)this).Projectile.scale;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, lightAmt * 0.3f, lightAmt, lightAmt * 0.3f);
		sharkronTimer++;
		if (sharkronTimer >= SharkronInterval && ((ModProjectile)this).Projectile.scale >= 0.3f)
		{
			sharkronTimer = 0;
			SpawnSharkron();
		}
	}

	private void SpawnSharkron()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<NPC> nearbyEnemies = new List<NPC>();
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && !npc.friendly && npc.lifeMax > 5 && !npc.dontTakeDamage && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)npc).Center) < 1000f)
			{
				nearbyEnemies.Add(npc);
			}
		}
		if (nearbyEnemies.Count > 0)
		{
			NPC target = nearbyEnemies[Main.rand.Next(nearbyEnemies.Count)];
			Vector2 spawnPos = ((Entity)target).Center + new Vector2(Utils.NextFloat(Main.rand, -600f, 600f), (float)(-Main.screenHeight));
			Vector2 toTarget = Vector2.Normalize(((Entity)target).Center - new Vector2(0f, 420f) - spawnPos) * 10f;
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			int damage = 1;
			if (PlayerHelper.GetThoriumPlayer(owner) != null)
			{
				damage = 75;
			}
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, toTarget, ModContent.ProjectileType<ToxicSharkron>(), damage, 3f, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 30; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 6f, 6f);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)velocity, 0, new Color(55, 195, 0), Utils.NextFloat(Main.rand, 1f, 2f));
			d.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		float alphaLerp = 1f - (float)((ModProjectile)this).Projectile.alpha / 255f;
		float sc = MathHelper.Lerp(1f, 0f, ((ModProjectile)this).Projectile.localAI[2]);
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		Matrix view = default(Matrix);
		Matrix projection = default(Matrix);
		CalamityUtils.CalculatePerspectiveMatricies(ref view, ref projection);
		float rot = ((ModProjectile)this).Projectile.rotation;
		float scale = ((ModProjectile)this).Projectile.scale * sc;
		for (int i = 2; i >= 0; i--)
		{
			float lerp = (float)i / 3f;
			Color layerColor = Color.Lerp(Color.White, Color.DarkSeaGreen, lerp);
			float layerScale = MathHelper.Lerp(1f, 1.7f, lerp) * scale;
			ApplyVortexShader((i == 0) ? Color.White : layerColor, (i == 0) ? (Color.White * 0.75f) : (layerColor * 0.5f), alphaLerp * MathHelper.Lerp(0.9f, 0.7f, lerp), MathHelper.WrapAngle((0f - rot) / 2f * (float)(i + 1)), BlendState.AlphaBlend);
			Main.EntitySpriteDraw(tex, drawPos, (Rectangle?)tex.Bounds, layerColor, 0f, Utils.Size(tex) / 2f, layerScale, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		return false;
		void ApplyVortexShader(Color primary, Color secondary, float opacity, float circularRot, BlendState blend)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			Main.spriteBatch.End();
			Main.spriteBatch.Begin((SpriteSortMode)1, blend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
			MiscShaderData shader = GameShaders.Misc["CalamityMod:RancorMagicCircle"];
			shader.UseColor(primary);
			shader.UseSecondaryColor(secondary);
			shader.UseSaturation(MathHelper.ToRadians(22.5f * (float)((Entity)owner).direction));
			shader.UseOpacity(opacity * alphaLerp);
			((ShaderData)shader).Shader.Parameters["uDirection"].SetValue((float)((Entity)owner).direction);
			((ShaderData)shader).Shader.Parameters["uCircularRotation"].SetValue(circularRot);
			((ShaderData)shader).Shader.Parameters["uImageSize0"].SetValue(Utils.Size(tex));
			((ShaderData)shader).Shader.Parameters["overallImageSize"].SetValue(Utils.Size(tex));
			((ShaderData)shader).Shader.Parameters["uWorldViewProjection"].SetValue(view * projection);
			shader.Apply((DrawData?)null);
		}
	}
}
