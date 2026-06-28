using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Items;

public class InspirationRegenerationPotion : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraPotions;
	}

	public override void SetDefaults()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = Item.CommonMaxStack;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item3;
		((ModItem)this).Item.buffType = ModContent.BuffType<Inspired>();
		((ModItem)this).Item.buffTime = 7200;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(126, 1).AddIngredient(thorium.Find<ModItem>("ManaBerry").Type, 2)
				.AddIngredient(thorium.Find<ModItem>("Opal").Type, 1)
				.AddTile(13)
				.Register();
		}
	}
}
