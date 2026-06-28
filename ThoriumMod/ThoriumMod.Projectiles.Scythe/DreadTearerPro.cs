using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class DreadTearerPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 8;
		dustCount = 2;
		dustType = 75;
		dustOffset = new Vector2(-24f, 8f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		dust.alpha = 100;
		dust.scale = 1.2f + Utils.NextFloat(Main.rand);
		dust.velocity = new Vector2(Utils.NextFloat(Main.rand, -0.4f, 0.4f), Utils.NextFloat(Main.rand, -0.4f, 0.4f));
		dust.noLight = false;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (target.IsHostile())
		{
			IEntitySource source_OnHit = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			target.AddBuff(39, 120, false);
			Projectile.NewProjectile(source_OnHit, ((Entity)player).Center.X, ((Entity)player).Center.Y, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), ModContent.ProjectileType<DreadParticle>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.25f), 4f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
