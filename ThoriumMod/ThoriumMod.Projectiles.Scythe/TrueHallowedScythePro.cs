using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class TrueHallowedScythePro : ScythePro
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
		dustCount = 3;
		dustType = 205;
		dustOffset = new Vector2(-12f, 12f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		dust.scale = 1.2f;
		dust.alpha = 100;
		if (scytheIndex == 1)
		{
			dust.active = false;
			Dust obj = Dust.NewDustPerfect(position, 88, (Vector2?)null, 0, default(Color), 1.2f);
			obj.velocity *= 0f;
			obj.noGravity = true;
		}
	}
}
