using Macrocosm.Common.Players;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace MacroBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ApolliumChestplate : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.defense = 10;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardBuffDuration += 180;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.15f;
		MacrocosmPlayer modPlayer2 = player.GetModPlayer<MacrocosmPlayer>();
		modPlayer2.SpaceProtection += 1f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (head.ModItem is ApolliumCloche && body.ModItem is ApolliumChestplate)
		{
			return legs.ModItem is ApolliumLeggings;
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<ApolliumBar>(16).AddTile(412)
			.Register();
	}
}
