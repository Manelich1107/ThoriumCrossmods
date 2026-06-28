using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

public abstract class ThoriumItem : ModItem
{
	public AccessoryType accessoryType;

	public bool isCheat;

	public bool isThrowerNon;

	public bool isThrower;

	public bool isThrowerNeedle;

	public bool isThrowerTomahawk;

	public bool isThrowerCaltrop;

	public bool isHealer;

	public bool isDarkHealer;

	public bool isTransformation;

	public bool shadowDamage;

	public bool healDisplay;

	public int radiantLifeCost;

	public HealType healType;

	public int healAmount;

	public int healBonusMax = -1;

	public string accDamage = "_";

	protected override bool CloneNewInstances => true;

	public override bool CanUseItem(Player player)
	{
		if (((ModItem)this).Item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) && radiantLifeCost > 0)
		{
			return player.statLife > radiantLifeCost / player.GetThoriumPlayer().radiantLifeCost;
		}
		if (isTransformation)
		{
			return player.ItemAnimationEndingOrEnded;
		}
		return ((ModItem)this).CanUseItem(player);
	}

	public override bool? UseItem(Player player)
	{
		return ((ModItem)this).UseItem(player);
	}

	public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (isThrowerNon)
		{
			if (thoriumPlayer.throwerExhaustionPenalty)
			{
				damage *= thoriumPlayer.throwerExhaustionDamage;
			}
			else if (thoriumPlayer.canteenCadet)
			{
				damage *= 1f + (1f - thoriumPlayer.throwerExhaustion / (float)thoriumPlayer.throwerExhaustionMax) * 0.15f;
			}
		}
		if (shadowDamage)
		{
			damage.Flat += thoriumPlayer.flatShadowDamage;
		}
	}

	public virtual void ModifyAccDamageTooltip(ref string value, string colorString)
	{
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected O, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		//IL_04e8: Expected O, but got Unknown
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Expected O, but got Unknown
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Expected O, but got Unknown
		bool showAccessoryDamage = ThoriumConfigClient.Instance.ShowAccessoryDamage;
		string damage = accDamage;
		if (damage != "_" && showAccessoryDamage)
		{
			float alpha = (float)(int)Main.mouseTextColor / 255f;
			string colorString = Utils.Hex3(new Color(210, 210, 235) * alpha);
			ModifyAccDamageTooltip(ref damage, colorString);
			int index = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("Tooltip0"));
			if (index != -1)
			{
				tooltips.Insert(index, new TooltipLine(((ModType)this).Mod, "AccessoryDamage", damage));
			}
		}
		if (((ModItem)this).Item.accessory && accessoryType != AccessoryType.Normal)
		{
			int index2 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
			if (index2 != -1)
			{
				tooltips.Insert(index2 + 1, new TooltipLine(((ModType)this).Mod, "AccessoryWarning", $"-{ThoriumLocalization.GetEnumText(accessoryType)}-")
				{
					OverrideColor = new Color(102, 255, 255)
				});
			}
		}
		if (isCheat)
		{
			int index3 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
			if (index3 != -1)
			{
				tooltips.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "RealityTag", "-Reality Breaker-")
				{
					OverrideColor = Color.Lerp(Color.White, Main.DiscoColor, 0.65f)
				});
			}
		}
		bool showClassTags = ThoriumConfigClient.Instance.ShowClassTags;
		if (isTransformation)
		{
			if (showClassTags)
			{
				int index4 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
				if (index4 != -1)
				{
					tooltips.Insert(index4 + 1, new TooltipLine(((ModType)this).Mod, "TransformationTag", "-Transformation-")
					{
						OverrideColor = new Color(200, 175, 120)
					});
				}
			}
		}
		else if (isThrower)
		{
			if (showClassTags)
			{
				int index5 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
				if (index5 != -1)
				{
					tooltips.Insert(index5 + 1, new TooltipLine(((ModType)this).Mod, "ThrowerTag", "-Thrower Class-")
					{
						OverrideColor = new Color(255, 165, 60)
					});
				}
			}
		}
		else
		{
			if (!isHealer && !isDarkHealer)
			{
				return;
			}
			Player player = Main.LocalPlayer;
			ThoriumPlayer healer = player.GetThoriumPlayer();
			int index6;
			if (((ModItem)this).Item.damage <= 0 && ((ModItem)this).Item.useStyle != 0 && ((ModItem)this).Item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) && ((ModItem)this).Item.DamageType.ShowStatTooltipLine(player, "Speed"))
			{
				index6 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
				if (index6 != -1)
				{
					int useAnimation = ((ModItem)this).Item.useAnimation;
					string text = ((useAnimation <= 30) ? ((useAnimation <= 20) ? ((useAnimation > 8) ? Lang.tip[7].Value : Lang.tip[6].Value) : ((useAnimation > 25) ? Lang.tip[9].Value : Lang.tip[8].Value)) : ((useAnimation <= 45) ? ((useAnimation > 35) ? Lang.tip[11].Value : Lang.tip[10].Value) : ((useAnimation > 55) ? Lang.tip[13].Value : Lang.tip[12].Value)));
					string speedText = text;
					tooltips.Insert(index6 + 1, new TooltipLine(((ModType)this).Mod, "Speed", speedText));
				}
			}
			if (showClassTags)
			{
				index6 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
				if (index6 != -1)
				{
					tooltips.Insert(index6 + 1, new TooltipLine(((ModType)this).Mod, "HealerTag", "-Healer Class-")
					{
						OverrideColor = ((isHealer && (!((ModItem)this).Item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) || !healer.darkAura)) ? new Color(255, 255, 91) : new Color(178, 102, 255))
					});
				}
			}
			if (this is ScytheItem { scytheSoulCharge: >0, scytheSoulCharge: var scytheSoulCharge })
			{
				index6 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("Knockback"));
				if (index6 != -1)
				{
					tooltips.Insert(index6 + 1, new TooltipLine(((ModType)this).Mod, "ScytheSoulCharge", "Grants " + scytheSoulCharge + " soul essence on direct hit"));
				}
			}
			if (radiantLifeCost > 0)
			{
				TooltipLine tooltip = tooltips.Find((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("UseMana"));
				if (tooltip != null)
				{
					tooltip.Text = tooltip.Text + " & " + radiantLifeCost / healer.radiantLifeCost + " life";
				}
			}
			if (!healDisplay || healType == HealType.None)
			{
				return;
			}
			index6 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("Tooltip0"));
			if (index6 == -1)
			{
				return;
			}
			int extraHeals = healer.healBonus;
			if (healBonusMax >= 0 && extraHeals > healBonusMax)
			{
				extraHeals = healBonusMax;
			}
			int heals = healAmount + extraHeals;
			string text2 = ((object)ThoriumLocalization.GetEnumText(healType)).ToString();
			if (heals > 0)
			{
				text2 = ((healType != HealType.LifeSteal) ? (text2 + " by " + heals) : (text2 + " " + heals + " life"));
				if (healBonusMax > 0)
				{
					if (extraHeals == healBonusMax)
					{
						text2 += " (Max)";
					}
					else if (extraHeals < healBonusMax)
					{
						text2 = text2 + " (" + (healAmount + healBonusMax) + " Max)";
					}
				}
			}
			else
			{
				if (healType == HealType.LifeSteal)
				{
					text2 += " life";
				}
				if (healBonusMax != 0)
				{
					text2 += " equal to your bonus healing";
					if (healBonusMax > 0)
					{
						text2 = text2 + " (" + healBonusMax + " Max)";
					}
				}
			}
			tooltips.Insert(index6, new TooltipLine(((ModType)this).Mod, "HealerAmount", text2));
		}
	}

	public override bool MagicPrefix()
	{
		if (((ModItem)this).Item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance))
		{
			return true;
		}
		return ((ModItem)this).MagicPrefix();
	}

	public static Recipe GetDonatorRecipe(Func<bool> toggle, ModItem modItem, int amount = 1)
	{
		return GetDonatorRecipe(toggle, modItem.Type, amount);
	}

	public static Recipe GetDonatorRecipe(Func<bool> toggle, int itemType, int amount = 1)
	{
		Recipe obj = Recipe.Create(itemType, amount);
		obj.AddCondition(ThoriumConditions.DonatorItemToggled(toggle));
		return obj;
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		if (incomingItem.ModItem is ThoriumItem { accessoryType: not AccessoryType.Normal } incomingThoriumItem && equippedItem.ModItem is ThoriumItem { accessoryType: not AccessoryType.Normal } equippedThoriumItem)
		{
			return incomingThoriumItem.accessoryType != equippedThoriumItem.accessoryType;
		}
		if ((incomingItem.type == ModContent.ItemType<IncandescentAlacrity>() && equippedItem.wingSlot != -1) || (incomingItem.wingSlot != -1 && equippedItem.type == ModContent.ItemType<IncandescentAlacrity>()))
		{
			return false;
		}
		return ((ModItem)this).CanAccessoryBeEquippedWith(equippedItem, incomingItem, player);
	}

	public void NetHitNPCEffect(Player player, NPC target, BitsByte netInfo, BitsByte netInfo2)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer))
		{
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)64);
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			((BinaryWriter)(object)packet).Write((byte)((Entity)target).whoAmI);
			((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(netInfo));
			((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(netInfo2));
			packet.Send(-1, ((Entity)player).whoAmI);
			if (Main.netMode == 2)
			{
				return;
			}
		}
		HitNPCEffect(player, target, netInfo, netInfo2);
	}

	public virtual void HitNPCEffect(Player player, NPC target, BitsByte netInfo, BitsByte netInfo2)
	{
	}
}
