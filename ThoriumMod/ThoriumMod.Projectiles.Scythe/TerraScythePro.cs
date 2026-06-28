using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class TerraScythePro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		dustCount = 2;
		dustType = 107;
		dustOffset = new Vector2(-8f, 20f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.3f;
	}

	public override void SafeAI()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 10f))
		{
			return;
		}
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(750f, absoluteDistance: false);
		if (npc != null)
		{
			Vector2 vector = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 12f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 107, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, vector.X, vector.Y + Utils.NextFloat(Main.rand, -1.25f, 1.25f), ModContent.ProjectileType<ZTerraScythePro>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
	}
}
