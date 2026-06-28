using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BombSquadHelm : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.vanity = true;
	}
}
