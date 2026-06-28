using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class MasterMarksmansScouterPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).AIType = 14;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (FindClosestReachableEnemy(out var enemy))
		{
			Texture2D value = ModContent.GetInstance<MasterMarksmansScouterDebuff>().IndicatorTexture.Value;
			Vector2 origin = Utils.Size(value) / 2f;
			Main.EntitySpriteDraw(value, ((Entity)enemy).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.75f, ((ModProjectile)this).Projectile.rotation, origin, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.GetThoriumPlayer().masterMarksmansScouterVision || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 10;
		if (FindClosestReachableEnemy(out var enemy))
		{
			enemy.AddBuff(ModContent.BuffType<MasterMarksmansScouterDebuff>(), 4, true);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.05f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
	}

	private bool FindClosestReachableEnemy(out NPC enemy)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		enemy = null;
		float maxDistSQ = 490000f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
				{
					maxDistSQ = distSQ;
					enemy = npc;
				}
			}
		}
		return enemy != null;
	}
}
