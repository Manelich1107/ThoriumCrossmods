using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "HallowedPaladinBreastplate" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SacredBreastplate : ThoriumItem
{
	public static readonly int DamageLoss = 20;

	public static readonly int Damage = 15;

	public static readonly int ManaCost = 14;

	public static readonly int BonusHealing = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { DamageLoss, Damage, ManaCost, BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 12;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)DamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += (float)(DamageLoss + Damage) / 100f;
		player.manaRegenBonus += 3;
		player.manaRegenDelayBonus += 2f;
		player.manaCost -= (float)ManaCost / 100f;
		thoriumPlayer.healBonus += BonusHealing;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HallowedCharm>(), 12);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddTile(134);
		obj.Register();
	}
}
