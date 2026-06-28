using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.CalPlayer.Dashes;
using CalamityMod.Items;
using CalamityMod.Items.Armor.GodSlayer;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GodSlayerHeadBard : BardItem
{
	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityDarkBlueBuyPrice;
		((ModItem)this).Item.defense = 22;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<GodSlayerChestplate>() && legs.type == ModContent.ItemType<GodSlayerLeggings>();
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		CalamityPlayer calamityPlayer = CalamityUtils.Calamity(player);
		string hotkey = CalamityUtils.TooltipHotkeyString(CalamityKeybinds.GodSlayerDashHotKey);
		player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus") + "\n" + CalamityUtils.GetTextFromModItem<GodSlayerChestplate>("CommonSetBonus").Format(new object[2]
		{
			hotkey,
			CalamityUtils.FramesToSeconds(GodSlayerChestplate.DashCooldown)
		});
		if (calamityPlayer.godSlayerDashHotKeyPressed || (player.dashDelay != 0 && calamityPlayer.LastUsedDashID == GodslayerArmorDash.ID))
		{
			calamityPlayer.DeferredDashID = GodslayerArmorDash.ID;
			player.dash = 0;
		}
		calamityPlayer.godSlayer = true;
		player.GetRagnarokModPlayer().godslayerBard = true;
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		empPool.Clear();
		switch (player.GetRagnarokModPlayer().godslayerBardcurrentemp)
		{
		case 1:
			empPool.Add<AttackSpeed>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 2:
			empPool.Add<CriticalStrikeChance>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 3:
			empPool.Add<Damage>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 4:
			empPool.Add<FlatDamage>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 5:
			empPool.Add<AquaticAbility>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 6:
			empPool.Add<FlightTime>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 7:
			empPool.Add<JumpHeight>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 8:
			empPool.Add<MovementSpeed>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 9:
			empPool.Add<DamageReduction>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 10:
			empPool.Add<Defense>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 11:
			empPool.Add<InvincibilityFrames>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 12:
			empPool.Add<LifeRegeneration>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 13:
			empPool.Add<ResourceMaximum>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 14:
			empPool.Add<ResourceConsumptionChance>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 15:
			empPool.Add<ResourceGrabRange>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 16:
			empPool.Add<ResourceRegen>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		case 17:
			empPool.Add<EmpowermentProlongation>((byte)player.GetRagnarokModPlayer().godslayerBardcurrentemplevel);
			break;
		}
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.25f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 15f;
		thoriumPlayer.inspirationRegenBonus += 0.15f;
		thoriumPlayer.bardResourceMax2 += 6;
		thoriumPlayer.bardResourceDropBoost += 0.15f;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<CosmiliteBar>(7).AddIngredient<AscendantSpiritEssence>(2)
			.AddTile<CosmicAnvil>()
			.Register();
	}
}
