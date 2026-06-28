using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Items;

public class FanDonations : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 74;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.consumable = false;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 4;
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<ThoriumPlayer>().loudener = true;
		player.GetModPlayer<ThoriumPlayer>().pebblePick = true;
		player.GetModPlayer<ThoriumPlayer>().impulseAmp = true;
		player.GetModPlayer<ThoriumPlayer>().concussion = true;
		player.GetModPlayer<ThoriumPlayer>().accWaxyRosin = true;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardStringPierceDamage += 0.25f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardResourceMax2 += 5;
	}

	public override void AddRecipes()
	{
		Mod thorium = ModLoader.GetMod("ThoriumMod");
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<PickShapedPebble>(), 1).AddIngredient(ModContent.ItemType<Loudener>(), 1)
			.AddIngredient(ModContent.ItemType<ConcussiveInstrument>(), 1)
			.AddIngredient(ModContent.ItemType<ImpulseAmplifier>(), 1)
			.AddIngredient(thorium.Find<ModItem>("FanLetter").Type, 1)
			.AddIngredient(thorium.Find<ModItem>("WaxyRosin").Type, 1)
			.AddIngredient(thorium.Find<ModItem>("BloomWeave").Type, 5)
			.AddTile(114)
			.Register();
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<PickShapedPebble>(), 1).AddIngredient(ModContent.ItemType<Loudener>(), 1)
			.AddIngredient(ModContent.ItemType<ConcussiveInstrument>(), 1)
			.AddIngredient(ModContent.ItemType<ImpulseAmplifier>(), 1)
			.AddIngredient(thorium.Find<ModItem>("FanLetter2").Type, 1)
			.AddIngredient(thorium.Find<ModItem>("WaxyRosin").Type, 1)
			.AddIngredient(thorium.Find<ModItem>("BloomWeave").Type, 5)
			.AddTile(114)
			.Register();
	}
}
