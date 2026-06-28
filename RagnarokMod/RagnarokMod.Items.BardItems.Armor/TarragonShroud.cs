using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TarragonShroud : BardItem
{
	private readonly Mod calamity = ModLoader.GetMod("CalamityMod");

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 12;
		((Entity)((ModItem)this).Item).height = 12;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
		((ModItem)this).Item.defense = 13;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus");
		CalamityPlayer calamityPlayer = CalamityUtils.Calamity(player);
		calamityPlayer.tarraSet = true;
		player.GetRagnarokModPlayer().tarraBard = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		ModItem tarragonb = default(ModItem);
		calamity.TryFind<ModItem>("TarragonBreastplate", ref tarragonb);
		ModItem tarragonl = default(ModItem);
		calamity.TryFind<ModItem>("TarragonLeggings", ref tarragonl);
		return body.type == tarragonb.Type && legs.type == tarragonl.Type;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		player.endurance += 0.05f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.2f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 15f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.15f;
		thoriumPlayer.inspirationRegenBonus += 0.25f;
		thoriumPlayer.bardResourceMax2 += 4;
		thoriumPlayer.bardResourceDropBoost += 0.15f;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<UelibloomBar>(), 7);
		recipe.AddIngredient(ModContent.ItemType<DivineGeode>(), 6);
		recipe.AddTile(412);
		recipe.Register();
	}
}
