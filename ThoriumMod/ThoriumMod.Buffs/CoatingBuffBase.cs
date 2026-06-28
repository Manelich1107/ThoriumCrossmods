using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public abstract class CoatingBuffBase : ModBuff
{
	public sealed override void SetStaticDefaults()
	{
		Main.persistentBuff[((ModBuff)this).Type] = true;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = -10;
	}
}
