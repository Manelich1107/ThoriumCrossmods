using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class ArchangelHeart : ThoriumItem
{
	public static readonly int MaxLifeAndMana = 20;

	public static readonly int MaxLife = MaxLifeAndMana;

	public static readonly int MaxMana = MaxLifeAndMana;

	public static readonly int HealingSpeed = 15;

	public static readonly int BonusHealing = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { MaxLifeAndMana, HealingSpeed, BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += (float)HealingSpeed / 100f;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accArchangelHeart = true;
		thoriumPlayer.healBonus += BonusHealing;
		player.statManaMax2 += MaxMana;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ClericEmblem>(), 1);
		obj.AddIngredient(ModContent.ItemType<CrystalArcanite>(), 1);
		obj.AddIngredient(ModContent.ItemType<SeraphimIdol>(), 1);
		obj.AddIngredient(548, 5);
		obj.AddIngredient(549, 5);
		obj.AddIngredient(547, 5);
		obj.AddTile(114);
		obj.Register();
	}
}
