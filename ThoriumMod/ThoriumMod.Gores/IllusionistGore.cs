using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public abstract class IllusionistGore : ModGore
{
	public float toRotate;

	public virtual int toFade => 1;

	public override void SetStaticDefaults()
	{
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		gore.numFrames = 10;
		gore.alpha = 20;
		toRotate = Utils.NextFloat(Main.rand, 0.025f, 0.01f);
		if (gore.velocity.X < 0f)
		{
			toRotate *= -1f;
		}
	}

	public override Color? GetAlpha(Gore gore, Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * (1f - 0.005f * (float)gore.alpha);
	}

	public override bool Update(Gore gore)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		gore.rotation += toRotate;
		gore.velocity /= 1.02f;
		gore.position += gore.velocity;
		gore.frameCounter++;
		if (gore.frameCounter > 20)
		{
			gore.alpha += toFade;
			if (gore.alpha >= 255)
			{
				gore.active = false;
			}
		}
		if (gore.frameCounter % 4 == 0)
		{
			byte frame = gore.frame;
			gore.frame = (byte)(frame + 1);
			if (gore.frame >= 10)
			{
				gore.frame = 0;
			}
		}
		return false;
	}
}
