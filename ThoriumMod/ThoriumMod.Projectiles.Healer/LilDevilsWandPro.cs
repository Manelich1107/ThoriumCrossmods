using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LilDevilsWandPro : ShoulderGuardianProBase
{
	public override int FrameSpeed => 5;

	public override Vector3 LightColor => new Vector3(0.5f, 0.1f, 0.1f);

	public override void SafeSetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SafeSetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.ContinuouslyUpdateDamageStats = true;
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 34;
	}

	public override void CheckActive(Player player)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionLilDevilsWand = false;
		}
		if (modPlayer.minionLilDevilsWand)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void SafeAI(Player player)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		int interval = (int)(30f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		((ModProjectile)this).Projectile.ai[1] = -interval;
		((ModProjectile)this).Projectile.frameCounter = 0;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		float minDistSQ = 90000f;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distSQ < minDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
				{
					minDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			NPC npc2 = Main.npc[index];
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 vector = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)npc2).Center);
			float speed = 8f;
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector * speed, ModContent.ProjectileType<LilDevilsWandPro2>(), ((ModProjectile)this).Projectile.damage, 3f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
