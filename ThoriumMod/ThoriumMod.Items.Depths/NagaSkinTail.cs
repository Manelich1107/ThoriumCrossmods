using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Depths;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NagaSkinTail : ModItem
{
	public static readonly int Damage = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Damage });

	public override void SetStaticDefaults()
	{
		Sets.HidesBottomSkin[((ModItem)this).Item.legSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 10;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		player.ignoreWater = true;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)Damage / 100f;
		player.GetThoriumPlayer().wetSpeed += 0.15f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AbyssalChitin>(), 12);
		obj.AddTile(134);
		obj.Register();
	}
}
