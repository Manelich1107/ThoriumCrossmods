using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class RecipeBrowserSupport : ModSupportModule
{
	public const string IconPath = "ThoriumMod/ModSupport/ModSupportModules/RecipeBrowserIcons/";

	public RecipeBrowserSupport()
		: base("RecipeBrowser")
	{
	}

	public override void PostSetupContent()
	{
		AddToCategory("Bard", "Weapons", "ThoriumMod/ModSupport/ModSupportModules/RecipeBrowserIcons/FilterBardWeaponIcon", (Item item) => item.damage > 0 && item.ModItem is BardItem);
		AddToCategory("Healer", "Weapons", "ThoriumMod/ModSupport/ModSupportModules/RecipeBrowserIcons/FilterHealerWeaponIcon", (Item item) => item.ModItem is ThoriumItem && item.damage > 0 && (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) || item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance)));
		AddToCategory("Healer", "Tools", "ThoriumMod/ModSupport/ModSupportModules/RecipeBrowserIcons/FilterHealerToolIcon", (Item item) => item.ModItem is ThoriumItem thoriumItem && ((thoriumItem.healType != HealType.None && item.damage == 0 && (thoriumItem.healAmount > 0 || thoriumItem.healBonusMax != 0)) || item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance)));
	}

	/// <summary>
	/// Attempts to add a subcategory to Recipe Browser
	/// </summary>
	/// <param name="name">The displayed subcategory name</param>
	/// <param name="category">The parent category</param>
	/// <param name="texture">The 24x24 path to texture within the mod</param>
	/// <param name="predicate">The condition at which an item is listed in this subcategory</param>
	private void AddToCategory(string name, string category, string texture, Predicate<Item> predicate)
	{
		if (!Main.dedServ)
		{
			base.OtherMod.Call(new object[5]
			{
				"AddItemCategory",
				name,
				category,
				(base.OtherMod.Version >= new Version(0, 10, 5)) ? ((object)ModContent.Request<Texture2D>(texture, (AssetRequestMode)2)) : ((object)ModContent.Request<Texture2D>(texture, (AssetRequestMode)1).Value),
				predicate
			});
		}
	}
}
