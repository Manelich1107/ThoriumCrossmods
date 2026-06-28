using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ConduitLeggings : ModItem
{
	public static readonly int Damage = 16;

	public static readonly int DamageReduction = 5;

	public static readonly int MovementSpeed = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, DamageReduction, MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 15;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.martianDamage += (float)Damage / 100f;
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2860, 40);
		obj.AddTile(134);
		obj.Register();
	}
}
