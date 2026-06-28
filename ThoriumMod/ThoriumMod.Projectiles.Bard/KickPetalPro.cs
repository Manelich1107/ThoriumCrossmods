using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

/// <summary>
/// ai0 is the rotation index, ai1 is controlled from outside (BardProjectile/Item) to activate it
/// </summary>
public class KickPetalPro : BardProjectile
{
	public float pulse1;

	public float pulse2;

	public float rot;

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1600;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 5;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			return Color.White * 0.2f;
		}
		return Color.White * 0.75f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.55f);
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * ((((ModProjectile)this).Projectile.ai[1] == 0f) ? 0.1f : 0.35f), ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + pulse1, (SpriteEffects)0, 0f);
		return true;
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] = 0f;
		for (int k = 0; k < 20; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<PollenDust>(), Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 125, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void AI()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.GetThoriumPlayer().accKickPedal.Active)
		{
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		rot += 0.035f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Utils.RotatedBy(new Vector2(0f, 60f), (double)(rot + (float)Index * ((float)Math.PI * 2f / (float)player.ownedProjectileCounts[((ModProjectile)this).Projectile.type])), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation -= 0.035f;
		if (pulse2 == 0f)
		{
			pulse1 += 0.04f;
			if ((double)pulse1 >= 0.4)
			{
				pulse2 = 1f;
			}
		}
		else if (pulse2 == 1f)
		{
			pulse1 -= 0.04f;
			if (pulse1 <= 0f)
			{
				pulse2 = 0f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.friendly = false;
			return;
		}
		((ModProjectile)this).Projectile.friendly = true;
		for (int l = 0; l < 255; l++)
		{
			Player target = Main.player[l];
			if (((Entity)target).active && ((Entity)target).whoAmI != ((Entity)player).whoAmI && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 900f)
			{
				if (Main.myPlayer == ((Entity)target).whoAmI)
				{
					target.AddBuff(63, 180, true, false);
				}
				for (int k = 0; k < 20; k++)
				{
					int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<PollenDust>(), Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 125, default(Color), 1.25f);
					Main.dust[dust].noGravity = true;
				}
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
	}
}
