using System;
using System.Reflection;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Utils;

public static class EmpowermentHelper
{
	private static MethodInfo applyEmpowermentMethod;

	private static FieldInfo empowermentsField;

	public static void Load()
	{
		empowermentsField = typeof(ThoriumPlayer).GetField("Empowerments", BindingFlags.Instance | BindingFlags.NonPublic);
		if (empowermentsField == null)
		{
			((Mod)ModContent.GetInstance<RagnarokMod>()).Logger.Warn((object)"EmpowermentHelper: failed to find Empowerments field");
		}
		applyEmpowermentMethod = typeof(EmpowermentLoader).GetMethod("ApplyEmpowerment", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[5]
		{
			typeof(ThoriumPlayer),
			typeof(ThoriumPlayer),
			typeof(byte),
			typeof(byte),
			typeof(short)
		}, null);
		if (applyEmpowermentMethod == null)
		{
			((Mod)ModContent.GetInstance<RagnarokMod>()).Logger.Warn((object)"EmpowermentHelper: failed to find ApplyEmpowerment method");
		}
	}

	public static void Unload()
	{
		empowermentsField = null;
		applyEmpowermentMethod = null;
	}

	public static void ApplyEmpowerment(ThoriumPlayer bard, ThoriumPlayer target, byte type, byte level, short duration)
	{
		applyEmpowermentMethod?.Invoke(null, new object[5] { bard, target, type, level, duration });
	}

	public static EmpowermentData GetEmpowermentData(ThoriumPlayer thoriumPlayer)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return (EmpowermentData)empowermentsField.GetValue(thoriumPlayer);
	}

	public static void ModifyActiveEmpowerment(ThoriumPlayer thoriumPlayer, byte type, byte? levelBoost = null, short? durationBoost = null)
	{
		EmpowermentData data = GetEmpowermentData(thoriumPlayer);
		if (data.Timers.TryGetValue(type, out var timer) && timer.level != 0)
		{
			if (levelBoost.HasValue)
			{
				Empowerment empowerment = EmpowermentLoader.GetEmpowerment(type);
				byte maxLevel = (byte)((empowerment != null) ? empowerment.MaxLevel : 10);
				timer.level = (byte)Math.Min(timer.level + levelBoost.Value, maxLevel);
			}
			if (durationBoost.HasValue)
			{
				EmpowermentTimer obj = timer;
				obj.timer += durationBoost.Value;
			}
		}
	}
}
