using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CelestialLeggings : ThoriumItem
{
	public static readonly int DamageLoss = 20;

	public static readonly int Damage = 20;

	public static readonly int ManaCost = 25;

	public static readonly int MovementSpeed = 20;

	public static readonly int BonusHealing = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { DamageLoss, Damage, ManaCost, BonusHealing, MovementSpeed });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 50, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.defense = 24;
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
		player.manaCost -= (float)ManaCost / 100f;
		player.manaRegenBonus += 5;
		player.manaRegenDelayBonus += 2f;
		thoriumPlayer.healBonus += BonusHealing;
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		color = drawPlayer.GetImmuneAlphaPure(Color.White, shadow);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CelestialFragment>(), 15);
		obj.AddIngredient(3467, 12);
		obj.AddTile(412);
		obj.Register();
	}
}
