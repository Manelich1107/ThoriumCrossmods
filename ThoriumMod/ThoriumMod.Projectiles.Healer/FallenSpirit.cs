using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class FallenSpirit : ModProjectile
{
	public float channelMax = 240f;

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
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
		if (ProgressBarVisibleForLocalPlayer())
		{
			Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
			Rectangle frame = Utils.Frame(texture, 1, 3, 0, 0, 0, 0);
			Vector2 origin = Utils.Size(frame) / 2f;
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
			pos.Y += 30f;
			pos.X -= 9f;
			Main.EntitySpriteDraw(texture, pos, (Rectangle?)frame, Color.White * 0.6f, 0f, origin, 1f, (SpriteEffects)0, 0f);
			frame = ((ChannelTimer >= channelMax) ? Utils.Frame(texture, 1, 3, 0, 2, 0, 0) : Utils.Frame(texture, 1, 3, 0, 1, 0, 0));
			float fill = ChannelTimer / channelMax;
			frame.Width = (int)((float)(frame.Width - 16) * fill + 16f);
			Main.EntitySpriteDraw(texture, pos, (Rectangle?)frame, Color.White * 0.6f, 0f, origin, 1f, (SpriteEffects)0, 0f);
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
				return healer.GetThoriumPlayer().redeem;
			}
			return false;
		}
		return true;
	}

	public override void AI()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		Player diedPlayer = Main.player[((ModProjectile)this).Projectile.owner];
		int alphaAmount = (int)(200f * (ChannelTimer / channelMax));
		((ModProjectile)this).Projectile.alpha = 200 - alphaAmount;
		int type = ModContent.ProjectileType<RedeemerStaffPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile aura = Main.projectile[i];
			Player healer = Main.player[aura.owner];
			if (((Entity)aura).active && aura.type == type && (!healer.hostile || (healer.team == diedPlayer.team && healer.team != 0)) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)aura).Center) < 2500f)
			{
				float channelIncrease = 1f * healer.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance);
				ChannelTimer += channelIncrease;
			}
		}
		if (!diedPlayer.dead || !((Entity)diedPlayer).active)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			if (((ModProjectile)this).Projectile.localAI[0] > 8f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		if (ChannelTimer >= channelMax)
		{
			ChannelTimer = channelMax;
			if (!diedPlayer.dead && Main.myPlayer == ((Entity)diedPlayer).whoAmI)
			{
				diedPlayer.DoSpecialTeleport(((Entity)((ModProjectile)this).Projectile).Center, ThoriumTeleportType.RedeemersStaff, broadcast: true);
				diedPlayer.SetImmune(120, 0);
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
