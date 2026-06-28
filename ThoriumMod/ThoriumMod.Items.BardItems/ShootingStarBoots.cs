using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "BalladeerBoots" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ShootingStarBoots : BardItem
{
	public static readonly int Damage = 12;

	public static readonly int CritChance = 6;

	public static readonly int MovementSpeed = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, CritChance, MovementSpeed });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 50, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.defense = 22;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += (float)Damage / 100f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += CritChance;
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarFragment>(), 15);
		obj.AddIngredient(3467, 12);
		obj.AddTile(412);
		obj.Register();
	}
}
