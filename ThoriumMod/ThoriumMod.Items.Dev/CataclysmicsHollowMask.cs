using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CataclysmicsHollowMask : DevItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		return true;
	}

	public override void ArmorSetShadows(Player player)
	{
		if (player.neck == EquipLoader.GetEquipSlot(((ModType)this).Mod, "CataclysmicsGarb", (EquipType)11))
		{
			player.armorEffectDrawShadowSubtle = true;
		}
	}
}
