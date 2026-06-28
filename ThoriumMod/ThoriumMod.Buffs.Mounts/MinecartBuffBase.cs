using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs.Mounts;

public abstract class MinecartBuffBase : ModBuff
{
	public abstract int MountType { get; }

	public override LocalizedText Description => Language.GetText("BuffDescription.MinecartLeft");

	public sealed override void SetStaticDefaults()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.BasicMountData[((ModBuff)this).Type] = new BuffMountData
		{
			mountID = MountType
		};
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}
}
