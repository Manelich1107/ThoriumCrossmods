using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles;

public class LovegunPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.extraUpdates = 10;
	}

	public override void AI()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft >= 286)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.02f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.005f;
		}
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && ((Entity)target).whoAmI != ((ModProjectile)this).Projectile.owner && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 900f)
			{
				target.AddBuff(119, 600, true, false);
			}
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			bool kill = false;
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target2 = Main.npc[u];
				if (target2.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target2).Center) < 900f)
				{
					target2.AddBuff(119, 600, false);
					kill = true;
				}
			}
			if (kill)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft >= 286)
		{
			return;
		}
		for (int num363 = 0; num363 < 2; num363++)
		{
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 4, 4, ModContent.DustType<LoveDust>(), 0f, 0f, 0, Color.White, 0.75f);
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
		if (Utils.NextBool(Main.rand, 3))
		{
			for (int j = 0; j < 2; j++)
			{
				int num367 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 4, 4, ModContent.DustType<LoveDust>(), ((Entity)((ModProjectile)this).Projectile).velocity.X * (0.5f + Utils.NextFloat(Main.rand, -0.25f, 0.25f)), ((Entity)((ModProjectile)this).Projectile).velocity.Y * (0.5f + Utils.NextFloat(Main.rand, -0.25f, 0.25f)), 0, Color.White, 0.5f);
				Dust obj2 = Main.dust[num367];
				obj2.velocity *= 0f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int k = 0; k < 8; k++)
		{
			Gore.NewGoreDirect(source, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, 331, 0.5f + Utils.NextFloat(Main.rand, 0f, 0.75f)).velocity = new Vector2(Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f));
		}
	}
}
