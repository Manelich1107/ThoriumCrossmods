using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public abstract class TomahawkItemBase : ThoriumItem
{
	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}
}
