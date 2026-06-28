using Terraria;
using Terraria.ModLoader;

namespace SOTSBardHealer.Items;

public class RingofRest : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<SecretsOfThoriumPlayer>().CritInspirationsteal += Main.rand.Next(2) + 1;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("InspirationShard").Type, 1).AddIngredient(sots.Find<ModItem>("FragmentOfInferno").Type, 2)
				.AddIngredient(thorium.Find<ModItem>("SoulofPlight").Type, 5)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type)
				.Register();
		}
	}
}
