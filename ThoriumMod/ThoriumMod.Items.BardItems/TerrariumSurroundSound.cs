using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "TerrariumSubwoofer" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TerrariumSurroundSound : BardItem
{
	public static readonly int Damage = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Damage });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += (float)Damage / 100f;
		thoriumPlayer.bardRangeBoost += 500;
		thoriumPlayer.accSubwooferTerrarium = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DevilsSubwoofer>(), 1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 8);
		obj.AddTile(412);
		obj.Register();
	}
}
