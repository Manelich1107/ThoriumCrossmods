using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MedicalBag : ThoriumItem
{
	public static readonly int BonusHealing = 1;

	public static readonly int LifeRecovery = 2;

	public static readonly int DurationSeconds = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { BonusHealing, LifeRecovery, DurationSeconds });

	public override void SetStaticDefaults()
	{
		Sets.IsABelt[((ModItem)this).Item.waistSlot] = true;
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accMedicalBag = true;
		thoriumPlayer.headMirror.Set(((ModItem)this).Item);
		thoriumPlayer.healBonus += BonusHealing;
		if (Main.myPlayer != ((Entity)player).whoAmI && Main.netMode != 2)
		{
			Main.LocalPlayer.GetThoriumPlayer().needsOutOfCombatSync = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HeadMirror>(), 1);
		obj.AddIngredient(ModContent.ItemType<Gauze>(), 25);
		obj.AddIngredient(ModContent.ItemType<Syringe>(), 10);
		obj.AddTile(114);
		obj.Register();
	}
}
