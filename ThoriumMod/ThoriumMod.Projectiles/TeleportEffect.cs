using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles;

/// <summary>
/// Purely visual projectile, additionally uses ai1 for teleport type
/// </summary>
public class TeleportEffect : OrbitingDustPro
{
	public bool pulse;

	public override string Texture => "ThoriumMod/Empty";

	public byte TeleportType => (byte)((ModProjectile)this).Projectile.ai[1];

	public override int RotatingCount => 8;

	public override float Rotation => -0.1f;

	public override int DustCount => 3;

	public override bool RotationAffectedByDirection => false;

	public override int Distance
	{
		get
		{
			int distance = 90;
			switch (TeleportType)
			{
			case 3:
				distance = 80;
				break;
			case 5:
				distance = 80;
				break;
			}
			return distance;
		}
	}

	public override int DustType
	{
		get
		{
			int dustType = -1;
			switch (TeleportType)
			{
			case 1:
				dustType = 87;
				break;
			case 2:
				dustType = 6;
				break;
			case 3:
				dustType = 90;
				break;
			case 4:
				dustType = 86;
				break;
			case 5:
				dustType = 132;
				break;
			case 6:
				dustType = 88;
				break;
			}
			return dustType;
		}
	}

	public static int Spawn(IEntitySource_HasAttachedEntity source, ThoriumTeleportType tpType = ThoriumTeleportType.None)
	{
		return OrbitingDustPro.Spawn(source, ModContent.ProjectileType<TeleportEffect>(), (int)tpType);
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.timeLeft = 30;
	}

	public override void SafeAI(Entity target)
	{
		if (flyOut < 15 && !pulse)
		{
			flyOut += 3;
		}
		else
		{
			flyOut -= 3;
		}
		if (flyOut == 12)
		{
			pulse = true;
		}
	}

	public override void ModifyDust(Dust dust)
	{
		dust.noLight = false;
		if (TeleportType == 5)
		{
			dust.scale = 0.8f;
		}
	}
}
