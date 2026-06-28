using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Scythe;

public class RealitySlasherPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		dustCount = 2;
		dustType = 173;
		dustOffset = new Vector2(-16f, 10f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.6f;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<LightCurse>(), 300, false);
	}

	public override void SafeAI()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f) || Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = -5f;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
			if (npc.CanBeChasedBy((object)null, false) && distSQ < 490000f && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				index = i;
			}
		}
		if (index != -1)
		{
			NPC npc2 = Main.npc[index];
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int type = ModContent.ProjectileType<ZRealitySlasherSlash>();
			int damage = (int)((double)((ModProjectile)this).Projectile.damage * 0.75);
			int num = Main.rand.Next(4);
			if (num == 0)
			{
				Projectile.NewProjectile(source, ((Entity)npc2).Center.X, ((Entity)npc2).Center.Y + 40f, 0f, -15f, type, damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			if (num == 1)
			{
				Projectile.NewProjectile(source, ((Entity)npc2).Center.X, ((Entity)npc2).Center.Y - 40f, 0f, 15f, type, damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			if (num == 2)
			{
				Projectile.NewProjectile(source, ((Entity)npc2).Center.X + 40f, ((Entity)npc2).Center.Y, -15f, 0f, type, damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			if (num == 3)
			{
				Projectile.NewProjectile(source, ((Entity)npc2).Center.X - 40f, ((Entity)npc2).Center.Y, 15f, 0f, type, damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}
}
