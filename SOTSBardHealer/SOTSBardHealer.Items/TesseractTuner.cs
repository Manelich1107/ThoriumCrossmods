using SOTS.Void;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;
using ThoriumRework;

namespace SOTSBardHealer.Items;

[ExtendsFromMod(new string[] { "ThoriumRework" })]
[JITWhenModsEnabled(new string[] { "ThoriumRework" })]
public class TesseractTuner : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("ThoriumRework"))
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 48;
		((ModItem)this).Item.rare = 11;
		((ModItem)this).Item.value = Item.sellPrice(0, 25, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumRework", ref thorium))
		{
			thorium.Call(new object[4] { "SetActiveAccessories", player, "Loudener", true });
			thorium.Call(new object[4] { "SetActiveAccessories", player, "Impulse Amplifier", true });
			thorium.Call(new object[4] { "SetActiveAccessories", player, "Pick-Shaped Pebble", true });
			thorium.Call(new object[4] { "SetActiveAccessories", player, "Concussive Instrument", true });
		}
		PlayerHelper.GetThoriumPlayer(player).accWaxyRosin = true;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.bardStringPierceDamage += 0.25f;
		VoidPlayer obj = VoidPlayer.ModPlayer(player);
		obj.voidMeterMax2 += PlayerHelper.GetThoriumPlayer(player).bardResourceMax2;
		obj.voidRegenSpeed += PlayerHelper.GetThoriumPlayer(player).inspirationRegenBonus - 1f;
		player.GetModPlayer<SecretsOfThoriumPlayer>().HypersonicTuner = true;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod rework = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("ThoriumRework", ref rework))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<HypersonicTuner>(), 1).AddIngredient(rework.Find<ModItem>("FanDonations").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("OceanEssence").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("DeathEssence").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("InfernoEssence").Type, 1)
				.AddTile(412)
				.Register();
		}
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		if (!(incomingItem.ModItem is SubsonicTuner) && !(incomingItem.ModItem is InfrasonicTuner))
		{
			return !(incomingItem.ModItem is HypersonicTuner);
		}
		return false;
	}
}
