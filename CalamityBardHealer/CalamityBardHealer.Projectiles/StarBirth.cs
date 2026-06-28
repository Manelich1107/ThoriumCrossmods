using System;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class StarBirth : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CatalystMod");
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Expected O, but got Unknown
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			}
			else
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < 60f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player target = enumerator.Current;
				if (((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) < 240f && !target.dead && ((ModProjectile)this).Projectile.localAI[2] <= 0f && target.statLife < target.statLifeMax2)
				{
					if (HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], target, 13, 120))
					{
						((ModProjectile)this).Projectile.localAI[2] = 20f;
					}
					GeneralParticleHandler.SpawnParticle((Particle)new MediumMistParticle(((Entity)target).Center, Utils.NextVector2Circular(Main.rand, 16f, 16f), Color.Aquamarine, Color.Blue, Utils.NextFloat(Main.rand, 0.9f, 1.2f), 160f, Utils.NextFloat(Main.rand, 0.03f, -0.03f)), false, (GeneralDrawLayer?)null);
				}
			}
		}
		if (((ModProjectile)this).Projectile.localAI[2] > 0f)
		{
			((ModProjectile)this).Projectile.localAI[2] -= 1f;
		}
		if (((ModProjectile)this).Projectile.timeLeft > 80 && ((ModProjectile)this).Projectile.timeLeft < 160 && Main.myPlayer == ((ModProjectile)this).Projectile.owner && (((ModProjectile)this).Projectile.localAI[1] += 1f) > 15f)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, ((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[0]) * 2.5f, Vector2.Zero, ModContent.ProjectileType<StarBirthStar>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			((ModProjectile)this).Projectile.localAI[1] = 0f;
		}
		int dustType = 6;
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			dustType = catalyst.Find<ModDust>("MonoDust2").Type;
		}
		if (((ModProjectile)this).Projectile.timeLeft % ((ModProjectile)this).Projectile.MaxUpdates == 0)
		{
			for (int i = 0; i < 2; i++)
			{
				if (!Utils.NextBool(Main.rand, 3))
				{
					float mult = (float)i * 0.5f;
					Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, ((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[0]) * 4f + ((Entity)((ModProjectile)this).Projectile).velocity * mult, dustType, (Vector2?)null, 0, default(Color), 1f);
					dust.noGravity = true;
					dust.velocity *= 0.1f;
					dust.scale = 1.6f;
					dust.fadeIn = 0.1f;
					dust.alpha = 100;
					dust.color = ((!Utils.NextBool(Main.rand, 3)) ? new Color(255, 233, 2, 50) : new Color(220, 95, 210, 50));
					if (((Entity)((ModProjectile)this).Projectile).oldVelocity != Vector2.Zero)
					{
						dust.velocity -= Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).oldVelocity);
					}
				}
			}
		}
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, Color.Lerp(Color.DarkViolet, Color.DarkBlue, Utils.RotatedBy(Vector2.UnitX, (double)((float)((ModProjectile)this).Projectile.timeLeft / 20f * (float)Math.PI), default(Vector2)).X), 20, ((ModProjectile)this).Projectile.ai[0] / 10f * 1.2f, 0.6f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.1f, true, 0f, true, false), false, (GeneralDrawLayer?)null);
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, Color.Lerp(Color.DarkOrange, Color.DarkGoldenrod, Utils.RotatedBy(Vector2.UnitX, (double)((float)((ModProjectile)this).Projectile.timeLeft / 30f * (float)Math.PI), default(Vector2)).X), 20, ((ModProjectile)this).Projectile.ai[0] / 12f * 1.2f, 0.4f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f) * 0.3f, true, 0f, true, false), false, (GeneralDrawLayer?)null);
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
