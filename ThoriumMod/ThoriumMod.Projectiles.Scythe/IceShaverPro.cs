using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class IceShaverPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(76f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 15;
		dustType = 161;
		dustCount = 1;
		dustOffset = new Vector2(-12f, 4f);
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(44, 60, false);
		}
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.alpha = 50;
	}
}
