using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SpiritMod;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;

namespace SpiritBardHealer;

public class ItemChanges : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		bool num;
		if (ModLoader.HasMod("SpiritReforged"))
		{
			ModItem modItem = item.ModItem;
			if (modItem != null && ((ModType)modItem).Name.StartsWith("Wayfarer"))
			{
				ModItem modItem2 = item.ModItem;
				if (!(((modItem2 != null) ? ((ModType)modItem2).Mod.Name : null) == "SpiritReforged"))
				{
					ModItem modItem3 = item.ModItem;
					num = ((modItem3 != null) ? ((ModType)modItem3).Mod.Name : null) == "SpiritMod";
					goto IL_0094;
				}
				goto IL_0099;
			}
		}
		ModItem modItem4 = item.ModItem;
		num = ((modItem4 != null) ? ((ModType)modItem4).Mod.Name : null) == "SpiritMod";
		goto IL_0094;
		IL_0099:
		ModItem modItem5 = item.ModItem;
		if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "ElectricGuitar"))
		{
			ModItem modItem6 = item.ModItem;
			if (!(((modItem6 != null) ? ((ModType)modItem6).Name : null) == "Ukelele"))
			{
				ModItem modItem7 = item.ModItem;
				if (!(((modItem7 != null) ? ((ModType)modItem7).Name : null) == "RogueHood"))
				{
					ModItem modItem8 = item.ModItem;
					if (!(((modItem8 != null) ? ((ModType)modItem8).Name : null) == "RoguePlate"))
					{
						ModItem modItem9 = item.ModItem;
						if (!(((modItem9 != null) ? ((ModType)modItem9).Name : null) == "RoguePants"))
						{
							ModItem modItem10 = item.ModItem;
							if (!(((modItem10 != null) ? ((ModType)modItem10).Name : null) == "FrigidHelm"))
							{
								ModItem modItem11 = item.ModItem;
								if (!(((modItem11 != null) ? ((ModType)modItem11).Name : null) == "FrigidChestplate"))
								{
									ModItem modItem12 = item.ModItem;
									if (!(((modItem12 != null) ? ((ModType)modItem12).Name : null) == "FrigidLegs"))
									{
										ModItem modItem13 = item.ModItem;
										if (!(((modItem13 != null) ? ((ModType)modItem13).Name : null) == "WayfarerHead"))
										{
											ModItem modItem14 = item.ModItem;
											if (!(((modItem14 != null) ? ((ModType)modItem14).Name : null) == "WayfarerBody"))
											{
												ModItem modItem15 = item.ModItem;
												if (!(((modItem15 != null) ? ((ModType)modItem15).Name : null) == "WayfarerLegs"))
												{
													goto IL_0204;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		return true;
		IL_0094:
		if (num)
		{
			goto IL_0099;
		}
		goto IL_0204;
		IL_0204:
		ModItem modItem16 = item.ModItem;
		if (((modItem16 != null) ? ((ModType)modItem16).Mod.Name : null) == "ThoriumMod")
		{
			ModItem modItem17 = item.ModItem;
			if (!(((modItem17 != null) ? ((ModType)modItem17).Name : null) == "TerrariumParticleSprinters"))
			{
				ModItem modItem18 = item.ModItem;
				if (!(((modItem18 != null) ? ((ModType)modItem18).Name : null) == "GraniteHelmet"))
				{
					ModItem modItem19 = item.ModItem;
					if (!(((modItem19 != null) ? ((ModType)modItem19).Name : null) == "GraniteChestGuard"))
					{
						ModItem modItem20 = item.ModItem;
						return ((modItem20 != null) ? ((ModType)modItem20).Name : null) == "GraniteGreaves";
					}
				}
			}
			return true;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		ModItem modItem = item.ModItem;
		string text = ((modItem != null) ? ((ModType)modItem).Name : null);
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		default:
			return;
		case 12:
		{
			char c = text[8];
			if (c != 'B')
			{
				if (c != 'H')
				{
					if (c != 'L' || !(text == "WayfarerLegs"))
					{
						return;
					}
					break;
				}
				if (!(text == "WayfarerHead"))
				{
					return;
				}
				goto IL_013d;
			}
			if (!(text == "WayfarerBody"))
			{
				return;
			}
			break;
		}
		case 10:
			switch (text[6])
			{
			default:
				return;
			case 'H':
				if (!(text == "FrigidHelm"))
				{
					return;
				}
				break;
			case 'L':
				if (!(text == "FrigidLegs"))
				{
					return;
				}
				break;
			case 'l':
				if (!(text == "RoguePlate"))
				{
					return;
				}
				break;
			case 'a':
				if (!(text == "RoguePants"))
				{
					return;
				}
				break;
			}
			break;
		case 13:
			if (!(text == "GraniteHelmet"))
			{
				return;
			}
			goto IL_013d;
		case 17:
			if (!(text == "GraniteChestGuard"))
			{
				return;
			}
			goto IL_013d;
		case 14:
			if (!(text == "GraniteGreaves"))
			{
				return;
			}
			goto IL_013d;
		case 16:
			if (!(text == "FrigidChestplate"))
			{
				return;
			}
			break;
		case 9:
			if (!(text == "RogueHood"))
			{
				return;
			}
			break;
		case 11:
		case 15:
			return;
			IL_013d:
			item.defense += 2;
			return;
		}
		item.defense++;
	}

	public override void UpdateEquip(Item item, Player player)
	{
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		string text = ((modItem != null) ? ((ModType)modItem).Name : null);
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		case 10:
			switch (text[6])
			{
			case 'H':
				if (text == "FrigidHelm")
				{
					ref StatModifier damage7 = ref player.GetDamage(DamageClass.Generic);
					damage7 -= 0.15f;
					ref StatModifier damage8 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
					damage8 += 0.2f;
					ThoriumPlayer modPlayer4 = player.GetModPlayer<ThoriumPlayer>();
					modPlayer4.healBonus += 2;
				}
				break;
			case 'L':
				if (text == "FrigidLegs")
				{
					ref StatModifier damage5 = ref player.GetDamage(DamageClass.Generic);
					damage5 -= 0.15f;
					ref StatModifier damage6 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
					damage6 += 0.22f;
				}
				break;
			case 'l':
				if (text == "RoguePlate")
				{
					player.GetCritChance(DamageClass.Throwing) += 5f;
				}
				break;
			case 'a':
				if (text == "RoguePants")
				{
					player.GetAttackSpeed(DamageClass.Throwing) += 0.05f;
				}
				break;
			}
			break;
		case 12:
			switch (text[8])
			{
			case 'H':
				if (text == "WayfarerHead")
				{
					ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
					modPlayer2.inspirationRegenBonus += 0.05f;
					ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
					modPlayer3.bardResourceDropBoost += 0.05f;
				}
				break;
			case 'B':
				if (text == "WayfarerBody")
				{
					ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
					damage2 += 0.05f;
					player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.05f;
				}
				break;
			case 'L':
				if (text == "WayfarerLegs")
				{
					ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
					modPlayer.bardBuffDuration += 60;
				}
				break;
			}
			break;
		case 26:
			if (text == "TerrariumParticleSprinters" && ((Entity)player).velocity.Y != 0f)
			{
				player.runAcceleration *= 2f;
				player.maxRunSpeed *= 1.5f;
			}
			break;
		case 16:
			if (text == "FrigidChestplate")
			{
				player.GetCritChance(DamageClass.Melee) -= 3f;
				player.GetCritChance(DamageClass.Ranged) -= 3f;
				player.GetCritChance(DamageClass.Magic) -= 3f;
				ref StatModifier damage3 = ref player.GetDamage(DamageClass.Generic);
				damage3 -= 0.15f;
				ref StatModifier damage4 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
				damage4 += 0.25f;
				player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 3f;
			}
			break;
		case 13:
			if (!(text == "GraniteHelmet"))
			{
				break;
			}
			goto IL_02d4;
		case 17:
			if (!(text == "GraniteChestGuard"))
			{
				break;
			}
			goto IL_02d4;
		case 14:
			if (!(text == "GraniteGreaves"))
			{
				break;
			}
			goto IL_02d4;
		case 9:
			{
				if (text == "RogueHood")
				{
					ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
					damage += 0.05f;
				}
				break;
			}
			IL_02d4:
			Player.jumpSpeed += 1f;
			break;
		}
	}

	public override string IsArmorSet(Item head, Item body, Item legs)
	{
		ModItem modItem = head.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "GraniteHelmet")
		{
			ModItem modItem2 = body.ModItem;
			if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "GraniteChestGuard")
			{
				ModItem modItem3 = legs.ModItem;
				if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "GraniteGreaves")
				{
					return "Thorium Granite Set";
				}
			}
		}
		ModItem modItem4 = head.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "FrigidHelm")
		{
			ModItem modItem5 = body.ModItem;
			if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "FrigidChestplate")
			{
				ModItem modItem6 = legs.ModItem;
				if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "FrigidLegs")
				{
					return "Spirit Frigid Set";
				}
			}
		}
		ModItem modItem7 = head.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "WayfarerHead")
		{
			ModItem modItem8 = body.ModItem;
			if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "WayfarerBody")
			{
				ModItem modItem9 = legs.ModItem;
				if (((modItem9 != null) ? ((ModType)modItem9).Name : null) == "WayfarerLegs")
				{
					return "Spirit Wayfarer Set";
				}
			}
		}
		return ((GlobalItem)this).IsArmorSet(head, body, legs);
	}

	public override void UpdateArmorSet(Player player, string set)
	{
		switch (set)
		{
		case "Thorium Granite Set":
			player.setBonus = player.setBonus + "\n" + Language.GetTextValue("Mods.SpiritMod.SetBonuses.Granite", (object)Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.UP" : "Key.DOWN"));
			player.GetModPlayer<MyPlayer>().graniteSet = true;
			break;
		case "Spirit Frigid Set":
			player.setBonus = Language.GetTextValue("Mods.SpiritBardHealer.ItemDescriptions.FrigidSetBonus", (object)Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.UP" : "Key.DOWN"));
			break;
		case "Spirit Wayfarer Set":
			if (player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<AquaticAbility>().timer > 0)
			{
				int level = player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<AquaticAbility>().level;
				if (((Entity)player).wet)
				{
					player.moveSpeed += (float)level * 0.02f;
				}
				if (player.breathMax < 200 + 10 * level)
				{
					player.breathMax += 10 * level;
				}
			}
			if (player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<JumpHeight>().timer > 0)
			{
				player.jumpSpeedBoost += (float)(int)player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<JumpHeight>().level * 0.1f;
			}
			if (player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<MovementSpeed>().timer > 0)
			{
				player.moveSpeed += (float)(int)player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<MovementSpeed>().level * 0.02f;
			}
			if (player.wingTimeMax > 0 && player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<FlightTime>().timer > 0)
			{
				player.wingTimeMax += (int)((float)(player.wingTimeMax * player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<FlightTime>().level) * 0.02f);
			}
			player.setBonus = player.setBonus + "\n" + Language.GetTextValue("Mods.SpiritBardHealer.ItemDescriptions.WayfarerSetBonus");
			break;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		ModItem modItem = item.ModItem;
		string newTooltip = Language.GetTextValue("Mods.SpiritBardHealer.ItemDescriptions." + ((modItem != null) ? ((ModType)modItem).Name : null));
		if (string.IsNullOrWhiteSpace(newTooltip) || newTooltip.Contains("Mods.SpiritBardHealer.ItemDescriptions."))
		{
			return;
		}
		int line = -1;
		foreach (TooltipLine l in tooltips)
		{
			if (l.Mod == "Terraria" && l.Name.Contains("Tooltip") && !l.Text.StartsWith("'") && !l.Text.StartsWith("\""))
			{
				line++;
			}
		}
		foreach (TooltipLine m in tooltips)
		{
			if (!(m.Mod == "Terraria") || !(m.Name == "Tooltip" + MathHelper.Max(0f, (float)line)))
			{
				continue;
			}
			if (!string.IsNullOrWhiteSpace(m.Text))
			{
				ModItem modItem2 = item.ModItem;
				if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "FrigidChestplate"))
				{
					if (line == -1)
					{
						m.Text = newTooltip + "\n" + m.Text;
					}
					else
					{
						m.Text = m.Text + "\n" + newTooltip;
					}
					continue;
				}
			}
			m.Text = newTooltip;
		}
	}
}
