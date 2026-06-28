using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public abstract class BasicChildSafeGore : ModGore
{
	public sealed override void SetStaticDefaults()
	{
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}
}
