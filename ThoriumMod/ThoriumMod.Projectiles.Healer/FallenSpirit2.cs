using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class FallenSpirit2 : ModProjectile
{
	public float channelMax = 300f;

	public int storedTimer;

	public int highestHealBonus;

	public ref float ChannelTimer => ref ((ModProjectile)this).Projectile.ai[1];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.light = 0.15f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3900;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
		if (ProgressBarVisibleForLocalPlayer())
		{
			Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
			Rectangle frame = Utils.Frame(value, 1, 2, 0, 0, 0, 0);
			Vector2 origin = Utils.Size(frame) / 2f;
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
			pos.Y += 30f;
			pos.X -= 9f;
			Main.EntitySpriteDraw(value, pos, (Rectangle?)frame, Color.White * 0.6f, 0f, origin, 1f, (SpriteEffects)0, 0f);
			frame = Utils.Frame(value, 1, 2, 0, 1, 0, 0);
			float fill = ChannelTimer / channelMax;
			frame.Width = (int)((float)(frame.Width - 16) * fill + 16f);
			Main.EntitySpriteDraw(value, pos, (Rectangle?)frame, Color.White * 0.6f, 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
	}

	private bool ProgressBarVisibleForLocalPlayer()
	{
		Player healer = Main.LocalPlayer;
		Player diedPlayer = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer != ((Entity)diedPlayer).whoAmI)
		{
			if (!healer.hostile || (healer.team == diedPlayer.team && healer.team != 0))
			{
				return healer.GetThoriumPlayer().revivify;
			}
			return false;
		}
		return true;
	}

	public override void AI()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		Player diedPlayer = Main.player[((ModProjectile)this).Projectile.owner];
		int alphaAmount = (int)(200f * (ChannelTimer / channelMax));
		((ModProjectile)this).Projectile.alpha = 200 - alphaAmount;
		int type = ModContent.ProjectileType<RevivifyPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile aura = Main.projectile[i];
			Player healer = Main.player[aura.owner];
			if (((Entity)aura).active && aura.type == type && (!healer.hostile || (healer.team == diedPlayer.team && healer.team != 0)) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)aura).Center) < 2500f)
			{
				int healBonus = healer.GetThoriumPlayer().healBonus;
				if (highestHealBonus < healBonus)
				{
					highestHealBonus = healBonus;
				}
				float channelIncrease = 1f * healer.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance);
				ChannelTimer += channelIncrease;
				if (ChannelTimer % 30f == 0f)
				{
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
		}
		float delay = 4f;
		if (!diedPlayer.dead || !((Entity)diedPlayer).active)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			if (((ModProjectile)this).Projectile.localAI[0] > delay * 4f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		if (Main.myPlayer == ((Entity)diedPlayer).whoAmI)
		{
			if (ChannelTimer >= channelMax && diedPlayer.dead && storedTimer == 0)
			{
				storedTimer = diedPlayer.respawnTimer;
				diedPlayer.respawnTimer = 0;
			}
			if (ChannelTimer >= channelMax + delay && !diedPlayer.dead)
			{
				int healAmount = Revivify.ReviveRatio + highestHealBonus;
				diedPlayer.statLife = (int)((float)(diedPlayer.statLifeMax2 * healAmount) / 100f);
				diedPlayer.AddBuff(ModContent.BuffType<Mortality>(), storedTimer, true, false);
				diedPlayer.DoSpecialTeleport(((Entity)((ModProjectile)this).Projectile).Center, ThoriumTeleportType.Revivify, broadcast: true);
				diedPlayer.SetImmune(180, 0);
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 5)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
