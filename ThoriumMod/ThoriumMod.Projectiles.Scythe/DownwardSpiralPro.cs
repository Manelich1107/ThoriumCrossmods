using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class DownwardSpiralPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(100f);
		dustType = 37;
		dustOffset = new Vector2(-14f, 4f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.noLight = false;
	}
}
