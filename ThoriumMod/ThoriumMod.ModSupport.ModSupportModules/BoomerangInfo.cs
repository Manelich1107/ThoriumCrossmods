using System;
using Terraria;

namespace ThoriumMod.ModSupport.ModSupportModules;

public struct BoomerangInfo
{
	public int[] projectileTypes;

	public int numBoomerangs;

	public Func<Player, Item, int, bool> canUseItemFunc;

	/// <summary>
	/// numBoomerangs -1 for infinite
	/// </summary>
	public BoomerangInfo(int[] projectileTypes, int numBoomerangs, Func<Player, Item, int, bool> canUseItemFunc = null)
	{
		this.projectileTypes = projectileTypes;
		this.numBoomerangs = numBoomerangs;
		this.canUseItemFunc = canUseItemFunc;
	}

	/// <inheritdoc cref="M:ThoriumMod.ModSupport.ModSupportModules.BoomerangInfo.#ctor(System.Int32[],System.Int32,System.Func{Terraria.Player,Terraria.Item,System.Int32,System.Boolean})" />
	public BoomerangInfo(int projectileType, int numBoomerangs, Func<Player, Item, int, bool> canUseItemFunc = null)
		: this(new int[1] { projectileType }, numBoomerangs, canUseItemFunc)
	{
	}
}
