using Microsoft.Xna.Framework;
using Terraria;

namespace ThoriumMod.Utilities;

public static class CombatTextHelper
{
	public const int Precision = 16;

	public static Color DamagedFriendlyReduced
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Color color = CombatText.DamagedFriendly * 0.82f;
			((Color)(ref color)).A = byte.MaxValue;
			return color;
		}
	}

	/// <summary>
	/// <seealso cref="M:Terraria.CombatText.NewText(Microsoft.Xna.Framework.Rectangle,Microsoft.Xna.Framework.Color,System.Int32,System.Boolean,System.Boolean)" /> but works if called on the server and sent to players (not a request)
	/// </summary>
	public static int NewText(Rectangle location, Color color, int number, bool dramatic = false, bool dot = false, int toWho = -1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return NewText(location, color, number.ToString(), dramatic, dot, toWho);
	}

	/// <summary>
	/// <seealso cref="M:Terraria.CombatText.NewText(Microsoft.Xna.Framework.Rectangle,Microsoft.Xna.Framework.Color,System.String,System.Boolean,System.Boolean)" /> but works if called on the server and sent to players (not a request)
	/// </summary>
	public static int NewText(Rectangle location, Color color, string text, bool dramatic = false, bool dot = false, int toWho = -1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int result = CombatText.NewText(location, color, text, dramatic, dot);
		if (Main.netMode == 2)
		{
			ThoriumNetHandler.CombatTextSend(location.X, location.Y, color, text, dramatic, dot, toWho);
		}
		return result;
	}
}
