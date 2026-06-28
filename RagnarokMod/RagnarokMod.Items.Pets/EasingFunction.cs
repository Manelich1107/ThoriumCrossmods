using System;

namespace RagnarokMod.Items.Pets;

internal static class EasingFunction
{
	internal static readonly Easer QuadraticBump = delegate(float t)
	{
		t = Clamp(t);
		return t * (4f - t * 4f);
	};

	internal static readonly Easer QuadraticBumpP05 = delegate(float t)
	{
		t = Clamp(t);
		return MathF.Pow(t * (4f - t * 4f), 0.5f);
	};

	internal static float Clamp(float t)
	{
		return Math.Clamp(t, 0f, 1f);
	}
}
