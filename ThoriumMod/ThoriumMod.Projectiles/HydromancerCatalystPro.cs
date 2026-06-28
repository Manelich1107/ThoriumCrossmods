using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class HydromancerCatalystPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override void AI()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.12f;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((Entity)((ModProjectile)this).Projectile).position.Y += -40f;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if ((!player.channel || player.noItems || player.CCed) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)player).velocity.X * 0.01f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			player.ChangeDir(1);
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			player.ChangeDir(-1);
		}
		if (Utils.NextBool(Main.rand, 6))
		{
			int num268 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(6, 10) * 0.1f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 99, 0f, 0f, 50, default(Color), 1.25f);
			Dust dust50 = Main.dust[num268];
			dust50.position.X = dust50.position.X - 4f;
			Main.dust[num268].noGravity = true;
			Dust obj = Main.dust[num268];
			obj.velocity *= 0.2f;
			Main.dust[num268].velocity.Y = (0f - (float)Main.rand.Next(7, 13)) * 0.15f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 8f))
		{
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float maxDistSQ = 422500f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.CanBeChasedBy((object)null, false) && !(((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center) > maxDistSQ))
				{
					Vector2 pos = ((Entity)((ModProjectile)this).Projectile).position;
					Vector2 pos2 = ((Entity)player).position;
					bool can = false;
					if (Collision.CanHit(pos, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
					{
						can = true;
					}
					else if (Collision.CanHit(pos2, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
					{
						can = true;
						pos = pos2;
					}
					if (can)
					{
						Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), pos + ((Entity)((ModProjectile)this).Projectile).Size / 2f, Vector2.Zero, ModContent.ProjectileType<HydromancerGrasp>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
						break;
					}
				}
			}
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
	}
}
