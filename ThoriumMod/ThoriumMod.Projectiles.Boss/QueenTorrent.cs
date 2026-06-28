using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossQueenJellyfish;

namespace ThoriumMod.Projectiles.Boss;

public class QueenTorrent : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 12;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 160;
		((Entity)((ModProjectile)this).Projectile).height = 160;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 75;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 540;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			return Color.White * 0.15f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			return Color.White * 0.25f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			return Color.White * 0.3f;
		}
		return Color.White * 0.5f;
	}

	public override void AI()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<QueenJellyfish>()])
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (!((Entity)target).active || target.dead)
			{
				continue;
			}
			float distance = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center);
			if (!(distance < 250000f))
			{
				continue;
			}
			if (distance > 2500f)
			{
				int dust6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 176, (float)(-6 * Utils.ToDirectionInt(((Entity)target).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X)), 0f, 100, default(Color), 1f);
				Main.dust[dust6].noGravity = true;
			}
			float num3 = 0.02f;
			if (distance < 40000f)
			{
				num3 = 0.03f;
			}
			if (distance < 2500f)
			{
				num3 = 0.04f;
			}
			if (((Entity)target).Center.X > ((Entity)((ModProjectile)this).Projectile).Center.X)
			{
				if (((Entity)target).velocity.X > -3f)
				{
					((Entity)target).velocity.X -= num3;
				}
			}
			else if (((Entity)target).velocity.X < 3f)
			{
				((Entity)target).velocity.X += num3;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 12)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
