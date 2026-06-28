using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles;

public class NoProj : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)0;

	public override void SetBardDefaults()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = default(Vector2);
	}
}
