using System;
using System.Collections.Generic;
using System.Reflection;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class ItemChangesEternityModeOnly : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("FargowiltasSouls");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) != "ThoriumMod")
		{
			return false;
		}
		if (ItemChanges.AppliesToItem(item))
		{
			ModItem modItem2 = item.ModItem;
			return ((modItem2 != null) ? ((ModType)modItem2).Name : null) == "RealitySlasher";
		}
		ModItem m = item.ModItem;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			if (!n.StartsWith("Staffof") && item.CountsAsClass(DamageClass.Melee) && item.damage > 0 && item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.useStyle == 1 && !item.noMelee)
			{
				return !item.noUseGraphic;
			}
			return false;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		if (item.CountsAsClass(DamageClass.Melee) && item.damage > 0 && item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.useStyle == 1 && !item.noMelee && !item.noUseGraphic)
		{
			Array.Resize(ref SwordGlobalItem.AllowedModdedSwords, SwordGlobalItem.AllowedModdedSwords.Length + 1);
			SwordGlobalItem.AllowedModdedSwords[SwordGlobalItem.AllowedModdedSwords.Length - 1] = item.type;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		if (!WorldSavingSystem.EternityMode)
		{
			return;
		}
		ModItem m = item.ModItem;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		List<object[]> statChanges = new List<object[]>();
		if (n == null)
		{
			goto IL_0305;
		}
		int length = n.Length;
		if (length <= 11)
		{
			if (length != 7)
			{
				if (length != 11 || !(n == "DoomFireAxe"))
				{
					goto IL_0305;
				}
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)2,
					"DamagePositive",
					150
				});
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)2,
					"ScalePositive",
					75
				});
			}
			else
			{
				if (!(n == "Glacier"))
				{
					goto IL_0305;
				}
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)2,
					"DamagePositive",
					150
				});
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)2,
					"ScalePositive",
					30
				});
			}
		}
		else if (length != 14)
		{
			if (length != 19 || !(n == "TerrariansLastKnife"))
			{
				goto IL_0305;
			}
			statChanges.Add(new object[4]
			{
				tooltips,
				(object)(EModeChange)2,
				"DamagePositive",
				33
			});
			statChanges.Add(new object[4]
			{
				tooltips,
				(object)(EModeChange)2,
				"ScalePositive",
				25
			});
		}
		else
		{
			char c = n[0];
			if ((uint)c <= 80u)
			{
				if (c != 'C')
				{
					if (c != 'P' || (!(n == "PinkPhasesaber") && !(n == "PinkPhaseblade")))
					{
						goto IL_0305;
					}
				}
				else if (!(n == "CyanPhasesaber") && !(n == "CyanPhaseblade"))
				{
					goto IL_0305;
				}
			}
			else if (c != 'R')
			{
				if (c != 'W' || !(n == "WhirlpoolSaber"))
				{
					goto IL_0305;
				}
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)2,
					"DamagePositive",
					50
				});
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)2,
					"ScalePositive",
					30
				});
			}
			else
			{
				if (!(n == "RealitySlasher"))
				{
					goto IL_0305;
				}
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)1,
					"Damage",
					50
				});
				statChanges.Add(new object[4]
				{
					tooltips,
					(object)(EModeChange)1,
					"ZenithHitRate",
					Language.GetTextValue("Mods.FargowiltasSouls.NPCs.MutantBoss.DisplayName")
				});
			}
		}
		goto IL_0330;
		IL_0330:
		if (statChanges.Count <= 0)
		{
			return;
		}
		try
		{
			foreach (object[] statChange in statChanges)
			{
				typeof(EmodeItemBalance).GetMethod("ItemBalance", BindingFlags.Static | BindingFlags.NonPublic, new Type[4]
				{
					tooltips.GetType(),
					typeof(EModeChange),
					typeof(string),
					(statChange[3] is string) ? typeof(string) : typeof(int)
				}).Invoke(null, statChange);
			}
			return;
		}
		catch
		{
			return;
		}
		IL_0305:
		statChanges.Add(new object[4]
		{
			tooltips,
			(object)(EModeChange)2,
			"ScalePositive",
			30
		});
		goto IL_0330;
	}

	public override void ModifyItemScale(Item item, Player player, ref float scale)
	{
		if (!WorldSavingSystem.EternityMode)
		{
			return;
		}
		ModItem m = item.ModItem;
		if (m != null)
		{
			switch (((ModType)m).Name)
			{
			case "DoomFireAxe":
				scale += 0.75f;
				break;
			case "TerrariansLastKnife":
				scale += 0.25f;
				break;
			default:
				scale += 0.3f;
				break;
			case "PinkPhasesaber":
				break;
			case "PinkPhaseblade":
				break;
			case "CyanPhasesaber":
				break;
			case "CyanPhaseblade":
				break;
			}
		}
	}

	public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldSavingSystem.EternityMode)
		{
			return;
		}
		ModItem m = item.ModItem;
		if (m != null)
		{
			switch (((ModType)m).Name)
			{
			case "TerrariansLastKnife":
				damage += 0.33f;
				break;
			case "WhirlpoolSaber":
				damage += 0.5f;
				break;
			case "DoomFireAxe":
			case "Glacier":
				damage += 1.5f;
				break;
			case "RealitySlasher":
				damage /= 2f;
				break;
			}
		}
	}
}
