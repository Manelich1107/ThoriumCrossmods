using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;

namespace ThoriumMod.Utilities;

public static class SoundHelper
{
	public const int Precision = 16;

	/// <summary>
	/// Can be called on a single client, or on the server, to propagate the sound to everyone else
	/// </summary>
	public static SlotId PlaySound(SoundStyle type, Vector2 position, bool broadcast = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SlotId result = SoundEngine.PlaySound(ref type, (Vector2?)position, (SoundUpdateCallback)null);
		if (broadcast)
		{
			_ = Main.netMode;
		}
		return result;
	}
}
