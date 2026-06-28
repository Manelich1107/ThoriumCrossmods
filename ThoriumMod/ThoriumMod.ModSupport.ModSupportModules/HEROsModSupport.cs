using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class HEROsModSupport : ModSupportModule
{
	/// <summary>
	/// Godmode toggle mirrored from HEROs Mod if it's enabled, causing various resources to not be consumed.
	/// Also only valid on the local player due to other mod's deficiency
	/// </summary>
	public static bool GodModeEnabled { get; private set; }

	public HEROsModSupport()
		: base("HEROsMod")
	{
	}

	public override void Unload()
	{
		GodModeEnabled = false;
	}

	public override void PostSetupContent()
	{
		AddToCategory("Bard", "Weapons", (Item item) => item.damage > 0 && item.ModItem is BardItem);
		AddToCategory("Healer", "Weapons", (Item item) => item.ModItem is ThoriumItem && item.damage > 0 && (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) || item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance)));
		AddToCategory("Healer", "Tools", (Item item) => item.ModItem is ThoriumItem thoriumItem && ((thoriumItem.healType != HealType.None && item.damage == 0 && (thoriumItem.healAmount > 0 || thoriumItem.healBonusMax != 0)) || item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance)));
		base.OtherMod.Call(new object[2]
		{
			"RegisterGodModeCallback",
			new Action<bool>(HEROsModGodMode)
		});
	}

	private static void HEROsModGodMode(bool enabled)
	{
		GodModeEnabled = enabled;
	}

	/// <summary>
	/// Attempts to add a subcategory to Recipe Browser
	/// </summary>
	/// <param name="name">The displayed subcategory name</param>
	/// <param name="category">The parent category</param>
	/// <param name="predicate">The condition at which an item is listed in this subcategory</param>
	private void AddToCategory(string name, string category, Predicate<Item> predicate)
	{
		if (!Main.dedServ)
		{
			base.OtherMod.Call(new object[4] { "AddItemCategory", name, category, predicate });
		}
	}
}
