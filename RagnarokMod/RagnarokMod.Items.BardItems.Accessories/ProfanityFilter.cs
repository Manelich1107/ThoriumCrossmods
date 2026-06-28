using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Accessories;

public class ProfanityFilter : BardItem
{
	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ModItem modItem = player.HeldItem.ModItem;
		BardItem bardItem = (BardItem)(object)((modItem is BardItem) ? modItem : null);
		if (bardItem != null && (int)bardItem.InstrumentType == 5)
		{
			ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage -= 0.1f;
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.35f;
			thoriumPlayer.bardBuffDuration -= 60;
		}
		else
		{
			ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage2 += 0.15f;
		}
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 5f;
		thoriumPlayer.bardResourceMax2 += 4;
		thoriumPlayer.accAutoTuner = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<AutoTuner>(1).AddIngredient<UnholyEssence>(10)
			.AddTile<ProfanedCrucible>()
			.Register();
	}
}
