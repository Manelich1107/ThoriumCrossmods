using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public abstract class ThrowingAxeItemBase : ThoriumItem
{
	public string DefaultTooltip => "Flies farther based on your mouse cursor's distance from the player";

	public virtual float MinDistance => 180f;

	public virtual float MaxDistance => 320f;

	public virtual float MinSpeedIncrease => 0.8f;

	public virtual float MaxSpeedIncrease => 1.25f;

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
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.knockBack = 3f;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		float distSQ = ((Entity)player).DistanceSQ(Main.MouseWorld);
		float minDistSQ = MinDistance;
		minDistSQ *= minDistSQ;
		float maxDistSQ = MaxDistance;
		maxDistSQ *= maxDistSQ;
		if (distSQ < minDistSQ)
		{
			float increase = MinSpeedIncrease;
			velocity *= increase;
		}
		else if (distSQ >= maxDistSQ)
		{
			float increase2 = MaxSpeedIncrease;
			velocity *= increase2;
		}
	}

	public virtual bool SafeShoot(Player player, ref Vector2 position, ref float speedX, ref float speedY, ref int type, ref int damage, ref float knockback)
	{
		return true;
	}
}
