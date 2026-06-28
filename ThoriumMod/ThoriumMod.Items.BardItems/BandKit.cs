using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BandKit : BardItem
{
	public static readonly int Damage = 8;

	public static readonly int AttackSpeed = 8;

	public static readonly int InspirationRegeneration = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, AttackSpeed, InspirationRegeneration });

	public override void SetStaticDefaults()
	{
		Sets.IsABelt[((ModItem)this).Item.waistSlot] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 3;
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
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += (float)AttackSpeed / 100f;
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HighQualityReed>(), 1);
		obj.AddIngredient(ModContent.ItemType<CorkGrease>(), 1);
		obj.AddIngredient(ModContent.ItemType<PadOPaper>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
