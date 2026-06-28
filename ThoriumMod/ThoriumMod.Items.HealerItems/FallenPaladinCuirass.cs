using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class FallenPaladinCuirass : ThoriumItem
{
	public static readonly int DamageLoss = 30;

	public static readonly int Damage = 30;

	public static readonly float DamageReduction = 15f;

	public static readonly int CritChance = 8;

	public static readonly int BonusHealing = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { DamageLoss, Damage, CritChance, DamageReduction, BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 32;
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
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += CritChance;
		thoriumPlayer.thoriumEndurance += DamageReduction / 100f;
		thoriumPlayer.healBonus += BonusHealing;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 6);
		obj.AddTile(134);
		obj.Register();
	}
}
