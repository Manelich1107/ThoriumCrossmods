using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.SummonItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LifeBloomMail : ModItem
{
	public static readonly int MaxMinions = 1;

	public static readonly int Damage = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Damage });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		player.maxMinions += MaxMinions;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Summon);
		damage += (float)Damage / 100f;
		player.GetKnockback(DamageClass.Summon).Base += 1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1006, 12);
		obj.AddIngredient(ModContent.ItemType<BioMatter>(), 3);
		obj.AddTile(134);
		obj.Register();
	}
}
