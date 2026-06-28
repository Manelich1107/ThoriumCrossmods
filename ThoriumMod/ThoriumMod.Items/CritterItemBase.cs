using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items;

public abstract class CritterItemBase : ModItem
{
	public abstract int NPCToSpawnOnUse { get; }

	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 5;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToCapturedCritter(NPCToSpawnOnUse);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 0);
		((ModItem)this).Item.rare = 0;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
