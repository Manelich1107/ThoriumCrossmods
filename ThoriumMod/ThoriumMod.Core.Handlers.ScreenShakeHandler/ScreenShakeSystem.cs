using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.ScreenShakeHandler;

/// <summary>
/// System for doing (potentially overlapping) screenshakes
/// </summary>
public class ScreenShakeSystem : ModSystem
{
	/// <summary>
	/// Individual screen shakes
	/// <para>Only populated with active (running) screen shakes</para>
	/// </summary>
	private static List<ScreenShake> ScreenShakes { get; set; }

	public override void OnModLoad()
	{
		ScreenShakes = new List<ScreenShake>();
	}

	public override void Unload()
	{
		ScreenShakes = null;
	}

	/// <summary>
	/// Adds a screen shake to apply
	/// </summary>
	public static void AddScreenShake(ScreenShake shake)
	{
		if (Main.netMode != 2)
		{
			ScreenShakes.Add(shake);
		}
	}

	/// <summary>
	/// Combines all active screen shakes into a single vector, assuming local player center
	/// </summary>
	private static Vector2 GetScreenShake()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 total = Vector2.Zero;
		for (int i = ScreenShakes.Count - 1; i >= 0; i--)
		{
			ScreenShake shake = ScreenShakes[i];
			if (shake.UpdatedOnce)
			{
				float intensity = shake.GetIntensity(((Entity)Main.LocalPlayer).Center);
				float intensityRand = Utils.NextFloat(Main.rand, intensity / 2f, intensity);
				total += Utils.RotatedByRandom(new Vector2(intensityRand, 0f), 6.2831854820251465);
			}
		}
		return total;
	}

	/// <summary>
	/// Updates screen shake status
	/// </summary>
	private static void UpdateScreenShake()
	{
		if (Main.netMode == 2)
		{
			return;
		}
		for (int i = ScreenShakes.Count - 1; i >= 0; i--)
		{
			if (ScreenShakes[i].Update())
			{
				ScreenShakes.RemoveAt(i);
			}
		}
	}

	public override void PreUpdatePlayers()
	{
		UpdateScreenShake();
	}

	public override void ModifyScreenPosition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Main.screenPosition += GetScreenShake();
	}
}
