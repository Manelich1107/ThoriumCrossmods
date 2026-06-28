using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossBuriedChampion;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ChampionWing : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Sets.Stats[((ModItem)this).Item.wingSlot] = new WingStats(60, -1f, 1f, false, -1f, 1f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.accessory = true;
	}
}
