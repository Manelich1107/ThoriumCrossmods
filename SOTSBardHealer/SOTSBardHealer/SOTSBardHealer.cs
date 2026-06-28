using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SOTS;
using SOTS.Void;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Prefixes.BardPrefixes;

namespace SOTSBardHealer;

public class SOTSBardHealer : Mod
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static hook_SpawnFastRunParticles _003C_003E9__0_0;

		internal void _003CLoad_003Eb__0_0(orig_SpawnFastRunParticles orig, Player self)
		{
			if (self.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode == -1)
			{
				orig.Invoke(self);
			}
		}
	}

	public override void Load()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		object obj = _003C_003Ec._003C_003E9__0_0;
		if (obj == null)
		{
			hook_SpawnFastRunParticles val = delegate(orig_SpawnFastRunParticles orig, Player self)
			{
				if (self.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode == -1)
				{
					orig.Invoke(self);
				}
			};
			_003C_003Ec._003C_003E9__0_0 = val;
			obj = (object)val;
		}
		On_Player.SpawnFastRunParticles += (hook_SpawnFastRunParticles)obj;
	}

	public static int VoidCost(Player player, Item item, int baseCost)
	{
		int finalCost = (int)((float)baseCost * VoidPlayer.ModPlayer(player).voidCost * item.GetGlobalItem<PrefixItem>().voidCostMultiplier);
		ModItem modItem = item.ModItem;
		ThoriumItem healer = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		if (healer != null && healer.isHealer)
		{
			finalCost /= player.GetModPlayer<ThoriumPlayer>().radiantLifeCost;
		}
		if (finalCost < 1)
		{
			finalCost = 1;
		}
		return finalCost;
	}

	public static void HandleVoidPrefix(List<TooltipLine> tooltips, Item item, int voidAmt)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		if (voidAmt > 1 && item.GetGlobalItem<PrefixItem>().voidCostMultiplier != 1f)
		{
			float mult = (float)(int)(item.GetGlobalItem<PrefixItem>().voidCostMultiplier * (float)voidAmt) / (float)voidAmt;
			int voidCostTooltip = (int)(100f * (mult - 1f));
			if (voidCostTooltip != 0)
			{
				string sign = ((voidCostTooltip > 0) ? "+" : "");
				TooltipLine line = new TooltipLine(ModLoader.GetMod("SOTSBardHealer"), "PrefixVoidCost", sign + voidCostTooltip + Language.GetTextValue("Mods.SOTS.Prefixes.CosVoid.DisplayName"))
				{
					IsModifier = true,
					IsModifierBad = (voidCostTooltip > 0)
				};
				tooltips.Add(line);
			}
		}
	}

	public static void HandleVoidPrefix(Item item)
	{
		if (item.prefix == ModContent.PrefixType<Fabled>())
		{
			item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 0.8f;
		}
		else if (item.prefix == ModContent.PrefixType<Loud>())
		{
			item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 1.1f;
		}
		else if (item.prefix == ModContent.PrefixType<OffKey>())
		{
			item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 1.2f;
		}
		else if (item.prefix == ModContent.PrefixType<Vibrant>())
		{
			item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 0.9f;
		}
		else if (item.prefix == ModContent.PrefixType<Buzzing>())
		{
			item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 1.15f;
		}
	}
}
