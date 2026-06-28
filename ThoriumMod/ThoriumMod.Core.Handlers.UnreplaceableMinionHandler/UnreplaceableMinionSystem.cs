using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.UnreplaceableMinionHandler;

/// <summary>
/// This class is used to conditionally reset and then set the minion flag from projectiles added to the <see cref="F:ThoriumMod.ThoriumCacheHandler.ProjUnreplaceableMinion" /> cache
/// in order to prevent them from being sacrificed when the player uses a summon item. 
/// </summary>
public class UnreplaceableMinionSystem : ModSystem
{
	public override void OnModLoad()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		On_Player.FreeUpPetsAndMinions += new hook_FreeUpPetsAndMinions(Player_FreeUpPetsAndMinions);
	}

	private void Player_FreeUpPetsAndMinions(orig_FreeUpPetsAndMinions orig, Player self, Item sItem)
	{
		bool atleastOne = false;
		HashSet<int> toReset = ThoriumCacheHandler.ProjUnreplaceableMinion;
		if (Sets.MinionSacrificable[sItem.shoot])
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.owner == ((Entity)self).whoAmI && proj.minion && toReset.Contains(proj.type))
				{
					atleastOne = true;
					proj.minion = false;
				}
			}
		}
		orig.Invoke(self, sItem);
		if (!atleastOne)
		{
			return;
		}
		for (int j = 0; j < Main.maxProjectiles; j++)
		{
			Projectile proj2 = Main.projectile[j];
			if (((Entity)proj2).active && proj2.owner == ((Entity)self).whoAmI && !proj2.minion && toReset.Contains(proj2.type))
			{
				proj2.minion = true;
			}
		}
	}
}
