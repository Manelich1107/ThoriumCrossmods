using System.Collections.Generic;
using System.Linq;
using System.Text;
using CalamityMod;
using CalamityMod.Items.Accessories.Wings;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer;

public class WingsChanges : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			if (item.type != thorium.Find<ModItem>("DragonWings").Type && item.type != thorium.Find<ModItem>("FleshWings").Type && item.type != thorium.Find<ModItem>("DreadWings").Type && item.type != thorium.Find<ModItem>("DemonBloodWings").Type && item.type != thorium.Find<ModItem>("TitanWings").Type && item.type != thorium.Find<ModItem>("CelestialCarrier").Type && item.type != thorium.Find<ModItem>("ShootingStarTurboTuba").Type && item.type != thorium.Find<ModItem>("WhiteDwarfThrusters").Type && item.type != thorium.Find<ModItem>("TerrariumWings").Type && item.type != thorium.Find<ModItem>("ChampionWing").Type && item.type != thorium.Find<ModItem>("DridersGrace").Type)
			{
				ModItem m = item.ModItem;
				if (m != null)
				{
					if (!(((ModType)m).Name == "SubspaceWings") || !(((ModType)m).Mod.Name == "ThoriumMod"))
					{
						if (((ModType)m).Name.StartsWith("ZephyrWings"))
						{
							return ((ModType)m).Mod.Name == "ThoriumRework";
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "ChampionWing")
		{
			Sets.Stats[item.wingSlot] = new WingStats(120, 7.2f, 1f, false, -1f, 1f);
		}
		item.StatsModifiedBy.Add(((ModType)this).Mod);
	}

	public override void VerticalWingSpeeds(Item item, Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "ChampionWing")
		{
			ascentWhenFalling = 0.5f;
			ascentWhenRising = 0.15f;
			maxCanAscendMultiplier = 1f;
			maxAscentMultiplier = 1.5f;
			constantAscend = 0.1f;
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "TerrariumWings")
		{
			ascentWhenFalling = 0.75f;
			ascentWhenRising = 0.15f;
			maxCanAscendMultiplier = 1f;
			maxAscentMultiplier = 1.805f;
			constantAscend = 0.125f;
		}
	}

	public override void UpdateEquip(Item item, Player player)
	{
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (!(((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ThoriumMod"))
		{
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "DragonWings")
		{
			ModItem modItem3 = player.armor[0].ModItem;
			if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "DragonMask")
			{
				ModItem modItem4 = player.armor[1].ModItem;
				if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "DragonBreastplate")
				{
					ModItem modItem5 = player.armor[2].ModItem;
					if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "DragonGreaves")
					{
						player.GetModPlayer<ThorlamityPlayer>().dragonWings = true;
					}
				}
			}
		}
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "FleshWings")
		{
			ModItem modItem7 = player.armor[0].ModItem;
			if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "FleshMask")
			{
				ModItem modItem8 = player.armor[1].ModItem;
				if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "FleshBody")
				{
					ModItem modItem9 = player.armor[2].ModItem;
					if (((modItem9 != null) ? ((ModType)modItem9).Name : null) == "FleshLegs")
					{
						player.GetModPlayer<ThorlamityPlayer>().fleshWings = true;
					}
				}
			}
		}
		ModItem modItem10 = item.ModItem;
		if (((modItem10 != null) ? ((ModType)modItem10).Name : null) == "DreadWings")
		{
			ModItem modItem11 = player.armor[0].ModItem;
			if (((modItem11 != null) ? ((ModType)modItem11).Name : null) == "DreadSkull")
			{
				ModItem modItem12 = player.armor[1].ModItem;
				if (((modItem12 != null) ? ((ModType)modItem12).Name : null) == "DreadChestPlate")
				{
					ModItem modItem13 = player.armor[2].ModItem;
					if (((modItem13 != null) ? ((ModType)modItem13).Name : null) == "DreadGreaves")
					{
						player.GetModPlayer<ThorlamityPlayer>().dreadWings = true;
					}
				}
			}
		}
		ModItem modItem14 = item.ModItem;
		if (((modItem14 != null) ? ((ModType)modItem14).Name : null) == "DemonBloodWings")
		{
			ModItem modItem15 = player.armor[0].ModItem;
			if (((modItem15 != null) ? ((ModType)modItem15).Name : null) == "DemonBloodHelmet")
			{
				ModItem modItem16 = player.armor[1].ModItem;
				if (((modItem16 != null) ? ((ModType)modItem16).Name : null) == "DemonBloodBreastPlate")
				{
					ModItem modItem17 = player.armor[2].ModItem;
					if (((modItem17 != null) ? ((ModType)modItem17).Name : null) == "DemonBloodGreaves")
					{
						player.GetModPlayer<ThorlamityPlayer>().demonBloodWings = true;
					}
				}
			}
		}
		ModItem modItem18 = item.ModItem;
		if (((modItem18 != null) ? ((ModType)modItem18).Name : null) == "TitanWings")
		{
			ModItem modItem19 = player.armor[0].ModItem;
			if (!(((modItem19 != null) ? ((ModType)modItem19).Name : null) == "TitanHelmet"))
			{
				ModItem modItem20 = player.armor[0].ModItem;
				if (!(((modItem20 != null) ? ((ModType)modItem20).Name : null) == "TitanHeadgear"))
				{
					ModItem modItem21 = player.armor[0].ModItem;
					if (!(((modItem21 != null) ? ((ModType)modItem21).Name : null) == "TitanMask"))
					{
						goto IL_039e;
					}
				}
			}
			ModItem modItem22 = player.armor[1].ModItem;
			if (((modItem22 != null) ? ((ModType)modItem22).Name : null) == "TitanBreastplate")
			{
				ModItem modItem23 = player.armor[2].ModItem;
				if (((modItem23 != null) ? ((ModType)modItem23).Name : null) == "TitanGreaves")
				{
					ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
					modPlayer.thoriumEndurance += 0.15f;
					ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
					damage += 0.15f;
				}
			}
		}
		goto IL_039e;
		IL_039e:
		ModItem modItem24 = item.ModItem;
		if (((modItem24 != null) ? ((ModType)modItem24).Name : null) == "CelestialCarrier")
		{
			ModItem modItem25 = player.armor[0].ModItem;
			if (((modItem25 != null) ? ((ModType)modItem25).Name : null) == "CelestialCrown")
			{
				ModItem modItem26 = player.armor[1].ModItem;
				if (((modItem26 != null) ? ((ModType)modItem26).Name : null) == "CelestialVestment")
				{
					ModItem modItem27 = player.armor[2].ModItem;
					if (((modItem27 != null) ? ((ModType)modItem27).Name : null) == "CelestialLeggings")
					{
						ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
						modPlayer2.healBonus += 4;
					}
				}
			}
		}
		ModItem modItem28 = item.ModItem;
		if (((modItem28 != null) ? ((ModType)modItem28).Name : null) == "ShootingStarTurboTuba")
		{
			ModItem modItem29 = player.armor[0].ModItem;
			if (((modItem29 != null) ? ((ModType)modItem29).Name : null) == "ShootingStarHat")
			{
				ModItem modItem30 = player.armor[1].ModItem;
				if (((modItem30 != null) ? ((ModType)modItem30).Name : null) == "ShootingStarShirt")
				{
					ModItem modItem31 = player.armor[2].ModItem;
					if (((modItem31 != null) ? ((ModType)modItem31).Name : null) == "ShootingStarBoots")
					{
						ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
						modPlayer3.inspirationRegenBonus += 0.15f;
					}
				}
			}
		}
		ModItem modItem32 = item.ModItem;
		if (((modItem32 != null) ? ((ModType)modItem32).Name : null) == "WhiteDwarfThrusters")
		{
			ModItem modItem33 = player.armor[0].ModItem;
			if (((modItem33 != null) ? ((ModType)modItem33).Name : null) == "WhiteDwarfMask")
			{
				ModItem modItem34 = player.armor[1].ModItem;
				if (((modItem34 != null) ? ((ModType)modItem34).Name : null) == "WhiteDwarfGuard")
				{
					ModItem modItem35 = player.armor[2].ModItem;
					if (((modItem35 != null) ? ((ModType)modItem35).Name : null) == "WhiteDwarfGreaves")
					{
						ThoriumPlayer modPlayer4 = player.GetModPlayer<ThoriumPlayer>();
						modPlayer4.throwerExhaustionMax += 600;
					}
				}
			}
		}
		ModItem modItem36 = item.ModItem;
		if (((modItem36 != null) ? ((ModType)modItem36).Name : null) == "TerrariumWings")
		{
			ModItem modItem37 = player.armor[0].ModItem;
			if (((modItem37 != null) ? ((ModType)modItem37).Name : null) == "TerrariumHelmet")
			{
				ModItem modItem38 = player.armor[1].ModItem;
				if (((modItem38 != null) ? ((ModType)modItem38).Name : null) == "TerrariumBreastPlate")
				{
					ModItem modItem39 = player.armor[2].ModItem;
					if (((modItem39 != null) ? ((ModType)modItem39).Name : null) == "TerrariumGreaves" && player.miscCounter % 2 == 0 && player.wingTime > 0f)
					{
						player.wingTime += 1f;
					}
				}
			}
		}
		ModItem modItem40 = item.ModItem;
		if (((modItem40 != null) ? ((ModType)modItem40).Name : null) == "DridersGrace" && player.armor[0].type == 2370 && player.armor[1].type == 2371 && player.armor[2].type == 2372)
		{
			player.maxMinions++;
		}
		ModItem modItem41 = item.ModItem;
		if (((modItem41 != null) ? ((ModType)modItem41).Name : null) == "ChampionWing")
		{
			ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
			damage2 += 0.1f;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		WingStats stats = Sets.Stats[item.wingSlot];
		int time = stats.FlyTime;
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "DridersGrace")
		{
			time /= 8;
		}
		float run = stats.AccRunSpeedOverride;
		float rAcc = stats.AccRunAccelerationMult * 0.08f;
		bool hover = stats.HasDownHoverStats;
		float hSpeed = stats.DownHoverSpeedOverride;
		float hAcc = stats.DownHoverAccelerationMult * 0.08f;
		float BonusAscentWhileFalling = 0.5f;
		float BonusAscentWhileRising = 0.1f;
		float RisingSpeedThreshold = 0.5f;
		float MaxAscentSpeed = 1.5f;
		float BaseAscent = 0.1f;
		ModItem modItem2 = item.ModItem;
		if (modItem2 != null)
		{
			modItem2.VerticalWingSpeeds(Main.LocalPlayer, ref BonusAscentWhileFalling, ref BonusAscentWhileRising, ref RisingSpeedThreshold, ref MaxAscentSpeed, ref BaseAscent);
		}
		((GlobalItem)this).VerticalWingSpeeds(item, Main.LocalPlayer, ref BonusAscentWhileFalling, ref BonusAscentWhileRising, ref RisingSpeedThreshold, ref MaxAscentSpeed, ref BaseAscent);
		float baseJumpSpeed = (CalamityServerConfig.Instance.FasterJumpSpeed ? 5.71f : 5.01f) + 1f;
		StringBuilder sb = new StringBuilder(512);
		sb.Append('\n');
		if (Utils.PressingShift(Main.keyState))
		{
			sb.Append(CalamityUtils.GetText("Common.WingStatsFull").Format(new object[12]
			{
				CalamityUtils.FramesToSeconds(time),
				BaseWings.HorizontalSpeedText(run),
				CalamityUtils.ToMph(run),
				BaseWings.VerticalSpeedText(MaxAscentSpeed),
				CalamityUtils.ToMph(MaxAscentSpeed * baseJumpSpeed),
				BaseWings.HorizontalAccelerationText(stats.AccRunAccelerationMult),
				CalamityUtils.ToMphps(rAcc),
				BaseWings.VerticalAccelerationText(BaseAscent),
				CalamityUtils.ToMphps(BaseAscent),
				CalamityUtils.ToMphps(BaseAscent + BonusAscentWhileRising),
				CalamityUtils.ToMph(RisingSpeedThreshold * baseJumpSpeed),
				CalamityUtils.ToMphps(BaseAscent + BonusAscentWhileFalling)
			}));
			if (hover)
			{
				sb.Append('\n');
				sb.Append(CalamityUtils.GetText("Common.WingStatsHover").Format(new object[2]
				{
					CalamityUtils.ToMph(hSpeed),
					CalamityUtils.ToMphps(hAcc)
				}));
			}
		}
		else
		{
			sb.Append(CalamityUtils.GetText("Common.WingStats").Format(new object[5]
			{
				CalamityUtils.FramesToSeconds(time),
				BaseWings.HorizontalSpeedText(run),
				BaseWings.VerticalSpeedText(MaxAscentSpeed),
				BaseWings.HorizontalAccelerationText(stats.AccRunAccelerationMult),
				BaseWings.VerticalAccelerationText(BaseAscent)
			}));
			sb.Append('\n');
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder);
			appendInterpolatedStringHandler.AppendLiteral("[c/B8B8B8:");
			appendInterpolatedStringHandler.AppendFormatted(CalamityUtils.GetTextValue("UI.HoldShiftTooltipExtensionIndicator"));
			appendInterpolatedStringHandler.AppendLiteral("]");
			stringBuilder.Append(ref appendInterpolatedStringHandler);
		}
		TooltipLine wingTooltip = tooltips.FirstOrDefault(delegate(TooltipLine x)
		{
			string name = x.Name;
			ModItem modItem4 = item.ModItem;
			return name == ((((modItem4 != null) ? ((ModType)modItem4).Name : null) == "SubspaceWings") ? "Tooltip1" : "Tooltip0") && x.Mod == "Terraria";
		});
		if (wingTooltip != null)
		{
			wingTooltip.Text += sb.ToString();
		}
		ModItem modItem3 = item.ModItem;
		string newTooltip = Language.GetTextValue("Mods.CalamityBardHealer.ItemDescriptions." + ((modItem3 != null) ? ((ModType)modItem3).Name : null));
		if (!string.IsNullOrWhiteSpace(newTooltip) && !newTooltip.Contains("Mods.CalamityBardHealer.ItemDescriptions."))
		{
			wingTooltip.Text = wingTooltip.Text + "\n" + newTooltip;
		}
	}
}
