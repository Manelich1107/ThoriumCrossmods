using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class IllumiteOrb : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 100;
		((Entity)((ModProjectile)this).Projectile).height = 100;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.scale = 0.7f;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.light = 0.3f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = -22f;
		((ModProjectile)this).Projectile.frameCounter = 0;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		float maxDistSQ = 62500f;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distSQ > 1444f && distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
				{
					maxDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 vector = ((Entity)Main.npc[index]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 15f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<IllumiteBeam>(), ((ModProjectile)this).Projectile.damage, 4f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
