using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public abstract class IceBreakerGore : ModGore
{
	public float toRotate;

	public virtual int toFade => 6;

	public override void SetStaticDefaults()
	{
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		gore.alpha = 51;
		toRotate = Utils.NextFloat(Main.rand, 0.05f, 0.2f);
		if (gore.velocity.X < 0f)
		{
			toRotate *= -1f;
		}
	}

	public override bool Update(Gore gore)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		gore.rotation += toRotate;
		gore.velocity /= 1.025f;
		gore.velocity.Y += 0.2f;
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
		return false;
	}
}
