using Macrocosm.Common.Players;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace MacroBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AsclepiteChestplate : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.defense = 15;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 6;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.35f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.25f;
		MacrocosmPlayer modPlayer2 = player.GetModPlayer<MacrocosmPlayer>();
		modPlayer2.SpaceProtection += 1f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (head.ModItem is AsclepiteHelmet && body.ModItem is AsclepiteChestplate)
		{
			return legs.ModItem is AsclepiteLeggings;
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<AsclepiteBar>(16).AddTile(412)
			.Register();
	}
}
