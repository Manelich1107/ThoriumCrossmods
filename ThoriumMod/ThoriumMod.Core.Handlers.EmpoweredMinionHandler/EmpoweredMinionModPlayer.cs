using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.EmpoweredMinionHandler;

public class EmpoweredMinionModPlayer : ModPlayer
{
	private Dictionary<int, int> HighestDamagePerProjectile { get; set; }

	/// <summary>
	/// Projectile types registered here will count towards <see cref="M:ThoriumMod.Core.Handlers.EmpoweredMinionHandler.EmpoweredMinionModPlayer.TryGetHighestDamage(System.Int32,System.Int32@)" /> if they are active
	/// </summary>
	public static HashSet<int> CounterProjectiles { get; private set; }

	public override void Load()
	{
		CounterProjectiles = new HashSet<int>();
	}

	public override void Unload()
	{
		CounterProjectiles = null;
	}

	public override void Initialize()
	{
		HighestDamagePerProjectile = new Dictionary<int, int>();
		ResetProjectileCaches();
	}

	public override void ResetEffects()
	{
		ResetProjectileCaches();
	}

	public override void UpdateDead()
	{
		ResetProjectileCaches();
		UpdateProjectileCaches();
	}

	public override void PreUpdateBuffs()
	{
		UpdateProjectileCaches();
	}

	/// <summary>
	/// Use this to fetch the currently highest damage of any owned active projectile of that type. Useful for minions to assign originalDamage to
	/// </summary>
	public bool TryGetHighestDamage(int projType, out int damage)
	{
		if (HighestDamagePerProjectile.TryGetValue(projType, out damage))
		{
			return damage > 0;
		}
		return false;
	}

	private void ResetProjectileCaches()
	{
		foreach (int proj in CounterProjectiles)
		{
			HighestDamagePerProjectile[proj] = 0;
		}
	}

	private void UpdateProjectileCaches()
	{
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			Projectile projectile = Main.projectile[j];
			if (!((Entity)projectile).active || projectile.owner != ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				continue;
			}
			int type = projectile.type;
			if (CounterProjectiles.Contains(type))
			{
				int originalDamage = projectile.originalDamage;
				if (HighestDamagePerProjectile.TryGetValue(type, out var damage) && damage < originalDamage)
				{
					HighestDamagePerProjectile[type] = originalDamage;
				}
			}
		}
	}
}
