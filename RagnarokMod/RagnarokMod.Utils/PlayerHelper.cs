using System;
using System.Reflection;
using CalamityMod;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Utils;

public static class PlayerHelper
{
	private static RagnarokModPlayer localRagnarokModPlayer;

	public static void SetLocalRagnarokModPlayer(RagnarokModPlayer ragnarokmodPlayer)
	{
		if (Main.myPlayer == ((Entity)((ModPlayer)ragnarokmodPlayer).Player).whoAmI && !((ModPlayer)ragnarokmodPlayer).Player.isDisplayDollOrInanimate)
		{
			localRagnarokModPlayer = ragnarokmodPlayer;
		}
	}

	public static void Unload()
	{
		localRagnarokModPlayer = null;
	}

	public static RagnarokModPlayer GetRagnarokModPlayer(this Player player)
	{
		if (!Main.gameMenu && ((Entity)player).whoAmI == Main.myPlayer && !player.isDisplayDollOrInanimate && localRagnarokModPlayer != null)
		{
			return localRagnarokModPlayer;
		}
		return player.GetModPlayer<RagnarokModPlayer>();
	}

	public static DamageClass HighestClass(this Player player)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		DamageClass result = DamageClass.Generic;
		StatModifier totalDamage = player.GetTotalDamage<MeleeDamageClass>();
		float additive = ((StatModifier)(ref totalDamage)).Additive;
		if (additive > num)
		{
			num = additive;
			result = DamageClass.Melee;
		}
		totalDamage = player.GetTotalDamage<RangedDamageClass>();
		float additive2 = ((StatModifier)(ref totalDamage)).Additive;
		if (additive2 > num)
		{
			num = additive2;
			result = DamageClass.Ranged;
		}
		totalDamage = player.GetTotalDamage<MagicDamageClass>();
		float additive3 = ((StatModifier)(ref totalDamage)).Additive;
		if (additive3 > num)
		{
			num = additive3;
			result = DamageClass.Magic;
		}
		totalDamage = player.GetTotalDamage<SummonDamageClass>();
		float num2 = ((StatModifier)(ref totalDamage)).Additive * 0.75f;
		if (num2 > num)
		{
			num = num2;
			result = DamageClass.Summon;
		}
		totalDamage = player.GetTotalDamage<RogueDamageClass>();
		if (((StatModifier)(ref totalDamage)).Additive - CalamityUtils.Calamity(player).stealthDamage > num)
		{
			result = (DamageClass)(object)ModContent.GetInstance<RogueDamageClass>();
		}
		totalDamage = player.GetTotalDamage<BardDamage>();
		if (((StatModifier)(ref totalDamage)).Additive > num)
		{
			result = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		}
		totalDamage = player.GetTotalDamage<HealerDamage>();
		if (((StatModifier)(ref totalDamage)).Additive > num)
		{
			result = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		}
		return result;
	}

	public static void ClearAllEmpowerments(Player player)
	{
		try
		{
			ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
			if (thoriumPlayer == null)
			{
				return;
			}
			object data = typeof(ThoriumPlayer).GetField("Empowerments", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(thoriumPlayer);
			if (data != null)
			{
				MethodInfo clearMI = typeof(EmpowermentLoader).GetMethod("UpdateDeadEmpowerments", BindingFlags.Static | BindingFlags.NonPublic);
				if (clearMI != null)
				{
					clearMI.Invoke(null, new object[1] { data });
				}
				data.GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.Public)?.Invoke(data, null);
			}
		}
		catch (Exception ex)
		{
			if (Main.netMode != 2)
			{
				Main.NewText("[RagnarokMod:PlayerHelper] Failed to clear empowerments: " + ex.Message, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}
	}
}
