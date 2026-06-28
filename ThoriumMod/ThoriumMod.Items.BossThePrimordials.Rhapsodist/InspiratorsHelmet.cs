using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Rhapsodist;

[LegacyName(new string[] { "RallyHat" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class InspiratorsHelmet : BardItem
{
	public static readonly int InspirationRegeneration = 25;

	public static readonly int PercussionCritDamage = 15;

	public static readonly int MaxInspiration = 5;

	public static readonly int NoteLevel = 1;

	public static readonly int SetEmpowermentLevel = 3;

	public static readonly int SetEmpowermentDuration = 10 + RhapsodistChestWoofer.EmpowermentDuration;

	public static readonly int SetInspirationCost = 20;

	public static readonly int SetRechargeTimeMinutes = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { InspirationRegeneration, PercussionCritDamage, MaxInspiration, NoteLevel });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 24;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
		thoriumPlayer.bardPercussionCritDamage += (float)PercussionCritDamage / 100f;
		thoriumPlayer.bardResourceMax2 += MaxInspiration;
		thoriumPlayer.armInspirator = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<RhapsodistChestWoofer>())
		{
			return legs.type == ModContent.ItemType<RhapsodistBoots>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[4]
		{
			MiscHelper.TenToRoman(SetEmpowermentLevel),
			SetEmpowermentDuration,
			SetInspirationCost,
			SetRechargeTimeMinutes
		});
		player.GetThoriumPlayer().setInspiratorsHelmet = true;
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		foreach (Empowerment empowerment in EmpowermentLoader.GetAllEmpowerments())
		{
			empPool.Add(empowerment.EmpowermentType, Convert.ToByte(SetEmpowermentLevel));
		}
		for (int k = 0; k < 7; k++)
		{
			int dustType = 0;
			float addScale = 0f;
			switch (k)
			{
			case 1:
				dustType = 90;
				break;
			case 2:
				dustType = 6;
				addScale = 0.35f;
				break;
			case 3:
				dustType = 87;
				break;
			case 4:
				dustType = 89;
				break;
			case 5:
				dustType = 229;
				break;
			case 6:
				dustType = 88;
				break;
			case 7:
				dustType = 172;
				break;
			}
			int numDusts = 20;
			for (int i = 0; i < numDusts; i++)
			{
				Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)), (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				Dust obj = Dust.NewDustPerfect(((Entity)player).Center + offset * 5f, dustType, (Vector2?)(offset * 1.75f * (float)k), 0, default(Color), 1f);
				obj.scale = 1.35f + addScale;
				obj.noGravity = true;
			}
		}
	}

	public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
		duration += (short)((SetEmpowermentDuration - RhapsodistChestWoofer.EmpowermentDuration) * 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<InfernoEssence>(), 1);
		obj.AddIngredient(ModContent.ItemType<DeathEssence>(), 1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 1);
		obj.AddTile(412);
		obj.Register();
	}
}
