using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ThoriumMod.Utilities;

public static class GfxUtils
{
	public static Texture2D FlipHorizontal(this Texture2D tex, GraphicsDevice device)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		Texture2D val = new Texture2D(device, tex.Width, tex.Height);
		Color[] data = (Color[])(object)new Color[tex.Width * tex.Height];
		tex.GetData<Color>(data);
		Array.Reverse(data, 0, data.Length);
		val.SetData<Color>(data);
		return val;
	}
}
