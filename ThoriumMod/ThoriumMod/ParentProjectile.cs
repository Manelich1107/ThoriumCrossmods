using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod;

public abstract class ParentProjectile : ModProjectile
{
	public virtual void SetAI(float[] ai, int aiType)
	{
	}

	public virtual Vector4 GetFrameV4()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return new Vector4(0f, 0f, 1f, 1f);
	}
}
