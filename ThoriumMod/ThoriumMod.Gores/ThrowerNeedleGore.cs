using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public abstract class ThrowerNeedleGore : ModGore
{
	public float toRotate;

	public virtual int toFade => 1;

	public override void SetStaticDefaults()
	{
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		gore.numFrames = 1;
		toRotate = ((gore.velocity.X < 0f) ? 0.1f : (-0.1f));
	}

	public override Color? GetAlpha(Gore gore, Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.65f;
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
		if (gore.frameCounter > 8)
		{
			gore.scale -= 0.1f;
			gore.alpha += toFade;
			if (gore.alpha >= 255 || gore.scale <= 0.2f)
			{
				gore.active = false;
			}
		}
		else
		{
			gore.scale += 0.05f;
		}
		return false;
	}
}
