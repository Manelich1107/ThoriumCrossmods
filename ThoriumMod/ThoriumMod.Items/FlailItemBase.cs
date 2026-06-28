using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items;

public abstract class FlailItemBase : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ToolTipDamageMultiplier[((ModItem)this).Item.type] = 2f;
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.DamageType = DamageClass.MeleeNoSpeed;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.shootSpeed = 4.2069f;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}
}
