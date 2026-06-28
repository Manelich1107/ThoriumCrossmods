using System;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class CosmicEncore : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Expected O, but got Unknown
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Expected O, but got Unknown
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha == 255)
		{
			Vector2 v = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
			for (int i = 0; i < (int)((Vector2)(ref v)).Length() / 8; i++)
			{
				Color glowColor2 = Main.hslToRgb(Math.Abs(MathHelper.ToRadians((float)i) / 2f) % 1f, 1f, 0.7f, byte.MaxValue);
				((Color)(ref glowColor2)).G = (byte)(0.5f * (float)(int)((Color)(ref glowColor2)).G);
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center - Vector2.Normalize(v) * (float)i * 8f,
					MovementVector = Vector2.Normalize(v) * 0.001f,
					UniqueInfoPiece = (byte)(Main.rgbToHsl(glowColor2).X * 255f)
				}, (int?)null);
			}
			for (int j = 0; j < 20; j++)
			{
				Color glowColor3 = Main.hslToRgb(Math.Abs(MathHelper.ToRadians((float)j) * 18f) % 1f, 1f, 0.7f, byte.MaxValue);
				((Color)(ref glowColor3)).G = (byte)(0.5f * (float)(int)((Color)(ref glowColor3)).G);
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
					MovementVector = Utils.RotatedBy(Vector2.Normalize(v), (double)((float)Math.PI / 10f * (float)j), default(Vector2)) * (float)Main.rand.Next(8, 13),
					UniqueInfoPiece = (byte)(Main.rgbToHsl(glowColor3).X * 255f)
				}, (int?)null);
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 80 && ((ModProjectile)this).Projectile.timeLeft < 160 && Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.timeLeft % 12 == 0)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.Opacity) * 12.5f, Utils.NextVector2CircularEdge(Main.rand, 1f, 1f), ModContent.ProjectileType<CosmicEncoreStar>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			((ModProjectile)this).Projectile.localAI[1] = 0f;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 17;
		}
		Color glowColor4 = Main.hslToRgb(Math.Abs(MathHelper.ToRadians((float)((ModProjectile)this).Projectile.timeLeft) * 4f) % 1f, 1f, 0.7f, byte.MaxValue);
		((Color)(ref glowColor4)).G = (byte)(0.5f * (float)(int)((Color)(ref glowColor4)).G);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, ((Color)(ref glowColor4)).ToVector3());
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2Circular(Main.rand, 4f, 4f), glowColor4, 15, ((ModProjectile)this).Projectile.Opacity * 1.5f, 0.6f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.3f, true, 0f, true, false), false, (GeneralDrawLayer?)null);
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2Circular(Main.rand, 4f, 4f), Color.Lerp(Color.DarkOrange, Color.DarkBlue, Math.Abs(Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).X)), 15, ((ModProjectile)this).Projectile.Opacity * 1.5f, 0.6f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.3f, true, 0f, true, false), false, (GeneralDrawLayer?)null);
		ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
		{
			PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
			MovementVector = Utils.NextVector2CircularEdge(Main.rand, 16f, 16f),
			UniqueInfoPiece = (byte)(Main.rgbToHsl(glowColor4).X * 255f)
		}, (int?)null);
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
