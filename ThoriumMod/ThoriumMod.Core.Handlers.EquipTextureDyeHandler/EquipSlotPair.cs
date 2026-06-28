using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.EquipTextureDyeHandler;

/// <summary>
/// Used to identify an EquipTexture by its Slot and EquipType
/// </summary>
public class EquipSlotPair
{
	public int Slot { get; private set; }

	public EquipType EquipType { get; private set; }

	public EquipSlotPair(int slot, EquipType equipType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Slot = slot;
		EquipType = equipType;
	}

	public override bool Equals(object obj)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!(obj is EquipSlotPair other))
		{
			return false;
		}
		if (Slot == other.Slot)
		{
			return EquipType == other.EquipType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new { Slot, EquipType }.GetHashCode();
	}
}
