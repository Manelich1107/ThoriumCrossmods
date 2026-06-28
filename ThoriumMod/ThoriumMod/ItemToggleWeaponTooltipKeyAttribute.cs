using Terraria.ModLoader.Config;

namespace ThoriumMod;

public class ItemToggleWeaponTooltipKeyAttribute : TooltipKeyAttribute
{
	public ItemToggleWeaponTooltipKeyAttribute()
		: base("$Mods.ThoriumMod.Configs.Common.Tooltips.Weapon")
	{
	}
}
