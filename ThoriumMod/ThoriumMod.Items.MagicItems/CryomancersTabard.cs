using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.MagicItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CryomancersTabard : ThoriumItem
{
	public static readonly int Damage = 15;

	public static readonly int CritChance = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Damage, CritChance });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 25, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		player.manaRegenBonus += 5;
		player.manaRegenDelayBonus += 3f;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)Damage / 100f;
		player.GetCritChance(DamageClass.Magic) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Permafrost>(), 26);
		obj.AddTile(134);
		obj.Register();
	}
}
