using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class KinetoscythePro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 8;
		dustCount = 2;
		dustType = 229;
		dustOffset = new Vector2(-24f, 4f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.25f;
		dust.noLight = false;
	}
}
