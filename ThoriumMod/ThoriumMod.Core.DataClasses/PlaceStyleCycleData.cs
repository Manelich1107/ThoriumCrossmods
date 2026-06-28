using System;
using Terraria;

namespace ThoriumMod.Core.DataClasses;

public record struct PlaceStyleCycleData(int Count, Func<Player, int> Get, Action<Player, int> Set)
{
	public void Cycle(Player player)
	{
		int cycle = Get(player);
		bool cycled = false;
		if (player.controlUp && player.releaseUp)
		{
			cycled = true;
			cycle--;
		}
		else if (player.controlDown && player.releaseDown)
		{
			cycled = true;
			cycle++;
		}
		if (cycled)
		{
			cycle = (cycle % Count + Count) % Count;
			player.HeldItem.placeStyle = cycle;
			Set(player, cycle);
		}
	}
}
