using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Depths;

public class WaterChestnut : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 30;
	}

	public override void SetDefaults()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.healLife = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 15, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.potion = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useStyle = 2;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.UseSound = SoundID.Item2;
	}
}
