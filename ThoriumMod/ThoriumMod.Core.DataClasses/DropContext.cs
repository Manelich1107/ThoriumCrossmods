using System;

namespace ThoriumMod.Core.DataClasses;

/// <summary>
/// The context in which an item should be dropped
/// </summary>
[Flags]
public enum DropContext
{
	OnTileCollide = 1,
	OnHitNPC = 2,
	Kill = 4
}
