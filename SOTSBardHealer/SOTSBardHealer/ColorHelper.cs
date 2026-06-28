using Microsoft.Xna.Framework;
using Terraria;

namespace SOTSBardHealer;

public class ColorHelper
{
	public static Color PastelRainbow = Color.White;

	public static Color Pastel(float radians, bool pinkify = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Color color = Color.White;
		if (pinkify)
		{
			((Color)(ref color))._002Ector(253, 198, 234);
		}
		return PastelGradient(radians, color);
	}

	public static Color PastelGradient(float radians, Color overrideColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		Vector2 circlePalette = Utils.RotatedBy(new Vector2(1f, 0f), (double)radians, default(Vector2));
		double width = 65f * circlePalette.Y;
		int red = (int)(190.0 + width);
		circlePalette = Utils.RotatedBy(new Vector2(1f, 0f), (double)(radians + MathHelper.ToRadians(120f)), default(Vector2));
		width = 65f * circlePalette.Y;
		int grn = (int)(190.0 + width);
		circlePalette = Utils.RotatedBy(new Vector2(1f, 0f), (double)(radians + MathHelper.ToRadians(240f)), default(Vector2));
		width = 65f * circlePalette.Y;
		int blu = (int)(190.0 + width);
		if (overrideColor == Color.White)
		{
			return new Color(red, grn, blu);
		}
		return Utils.MultiplyRGB(new Color(red, grn, blu), overrideColor);
	}
}
