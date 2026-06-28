using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LunaticsHood : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(-12);
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "LunaticsRobe", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "LunaticsLeggings", (EquipType)2);
		}
		return false;
	}

	public override void UpdateVanitySet(Player player)
	{
		player.GetThoriumPlayer().setVanityLunaticEnable = true;
	}
}
