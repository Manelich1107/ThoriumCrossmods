using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class DissTrack : BardItem
{
	public static readonly int InspirationRegeneration = 10;

	public static readonly int AccDamage = 50;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { InspirationRegeneration });

	public override void SetBardDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
		thoriumPlayer.accDissTrack = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<MixTape>(), 1);
		obj.AddIngredient(ModContent.ItemType<CursedCloth>(), 12);
		obj.AddTile(134);
		obj.Register();
	}
}
