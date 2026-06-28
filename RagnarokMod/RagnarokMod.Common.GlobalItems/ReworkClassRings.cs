using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.BasicAccessories;

namespace RagnarokMod.Common.GlobalItems;

public class ReworkClassRings : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation)
	{
		return item.type == ModContent.ItemType<OpalRing>() || item.type == ModContent.ItemType<RubyRing>() || item.type == ModContent.ItemType<AmberRing>() || item.type == ModContent.ItemType<TopazRing>() || item.type == ModContent.ItemType<EmeraldRing>() || item.type == ModContent.ItemType<AquamarineRing>() || item.type == ModContent.ItemType<SapphireRing>() || item.type == ModContent.ItemType<AmethystRing>() || item.type == ModContent.ItemType<TheRing>();
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		if (item.type == ModContent.ItemType<OpalRing>())
		{
			player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance).Flat -= 1f;
			ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage += 0.03f;
		}
		else if (item.type == ModContent.ItemType<RubyRing>())
		{
			player.GetDamage(DamageClass.Melee).Flat -= 1f;
			ref StatModifier damage2 = ref player.GetDamage(DamageClass.Melee);
			damage2 += 0.03f;
		}
		else if (item.type == ModContent.ItemType<AmberRing>())
		{
			player.GetDamage(DamageClass.Summon).Flat -= 1f;
			ref StatModifier damage3 = ref player.GetDamage(DamageClass.Summon);
			damage3 += 0.03f;
		}
		else if (item.type == ModContent.ItemType<TopazRing>())
		{
			player.GetDamage(DamageClass.Throwing).Flat -= 1f;
			ref StatModifier damage4 = ref player.GetDamage(DamageClass.Throwing);
			damage4 += 0.03f;
		}
		else if (item.type == ModContent.ItemType<EmeraldRing>())
		{
			player.GetDamage(DamageClass.Ranged).Flat -= 1f;
			ref StatModifier damage5 = ref player.GetDamage(DamageClass.Ranged);
			damage5 += 0.03f;
		}
		else if (item.type == ModContent.ItemType<AquamarineRing>())
		{
			player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance).Flat -= 1f;
			ref StatModifier damage6 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
			damage6 += 0.03f;
		}
		else if (item.type == ModContent.ItemType<SapphireRing>())
		{
			player.GetDamage(DamageClass.Magic).Flat -= 1f;
			ref StatModifier damage7 = ref player.GetDamage(DamageClass.Magic);
			damage7 += 0.03f;
		}
		else if (item.type == ModContent.ItemType<AmethystRing>())
		{
			player.GetArmorPenetration(DamageClass.Generic) += 1f;
		}
		else if (item.type == ModContent.ItemType<TheRing>())
		{
			player.GetDamage(DamageClass.Generic).Flat -= TheRing.FlatDamage;
			player.GetArmorPenetration(DamageClass.Generic) += 1f;
			ref StatModifier damage8 = ref player.GetDamage(DamageClass.Generic);
			damage8 += 0.04f;
		}
	}
}
