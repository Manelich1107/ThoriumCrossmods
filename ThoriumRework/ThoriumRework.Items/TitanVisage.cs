using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.Titan;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumRework.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TitanVisage : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 28, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 20;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.15f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.15f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.15f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.healBonus += 6;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.ModItem is TitanBreastplate)
		{
			return legs.ModItem is TitanGreaves;
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = Language.GetTextValue("Mods.ThoriumMod.Items.TitanHeadgear.SetBonus", (object)18);
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += 0.18f;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<TitanicBar>(), 12).AddTile(ModContent.TileType<SoulForgeNew>())
			.Register();
	}
}
