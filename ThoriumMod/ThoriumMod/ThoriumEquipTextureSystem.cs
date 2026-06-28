using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.EquipTextureDyeHandler;

namespace ThoriumMod;

[Autoload(/*Could not decode attribute arguments.*/)]
public class ThoriumEquipTextureSystem : ModSystem
{
	/// <summary>
	/// Equip textures registered to one slot but should inherit another slots dye
	/// </summary>
	internal static Dictionary<EquipSlotPair, EquipType> EquipTextureToDesiredDyeSlot;

	private static Dictionary<int, Action<int>> PostAddActions;

	public override void OnModLoad()
	{
		EquipTextureToDesiredDyeSlot = new Dictionary<EquipSlotPair, EquipType>();
		PostAddActions = new Dictionary<int, Action<int>>();
		MapEquipTextureToDyeSlot(EquipLoader.AddEquipTexture(((ModType)this).Mod, "ThoriumMod/Items/BardItems/TrackPlayer_Face", (EquipType)12, (ModItem)null, "TrackPlayer_Face", (EquipTexture)null), (EquipType)12, (EquipType)8);
	}

	public override void PostSetupContent()
	{
		foreach (KeyValuePair<int, Action<int>> pair in PostAddActions)
		{
			pair.Value(pair.Key);
		}
		PostAddActions.Clear();
	}

	public override void OnModUnload()
	{
		EquipTextureToDesiredDyeSlot = null;
		PostAddActions = null;
	}

	public static void MapEquipTextureToDyeSlot(int slot, EquipType equipSlotType, EquipType dyeSlotType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			EquipTextureToDesiredDyeSlot.Add(new EquipSlotPair(slot, equipSlotType), dyeSlotType);
		}
	}

	private static void PostAddAction(int slot, [NotNull] Action<int> action)
	{
		if (!Main.dedServ)
		{
			PostAddActions.Add(slot, action);
		}
	}
}
