using Macrocosm.Common.Players;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace MacroBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TyphiumChestplate : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.defense = 9;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.techPointsMax++;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.15f;
		MacrocosmPlayer modPlayer2 = player.GetModPlayer<MacrocosmPlayer>();
		modPlayer2.SpaceProtection += 1f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (head.ModItem is TyphiumHood && body.ModItem is TyphiumChestplate)
		{
			return legs.ModItem is TyphiumLeggings;
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<TyphiumBar>(16).AddTile(412)
			.Register();
	}
}
