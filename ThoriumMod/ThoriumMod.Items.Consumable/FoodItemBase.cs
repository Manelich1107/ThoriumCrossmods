using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public abstract class FoodItemBase : ModItem
{
	protected enum FoodEatStyle
	{
		Food,
		Drink
	}

	protected FoodEatStyle EatStyle;

	protected override bool CloneNewInstances => true;

	public sealed override void SetStaticDefaults()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(int.MaxValue, 3, false));
		Sets.IsFood[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 5;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DefaultToFood(16, 16, 0, 0, false, 17);
		SafeSetDefaults();
		if (EatStyle == FoodEatStyle.Food)
		{
			((ModItem)this).Item.useStyle = 2;
			((ModItem)this).Item.UseSound = SoundID.Item2;
		}
		else if (EatStyle == FoodEatStyle.Drink)
		{
			((ModItem)this).Item.useStyle = 9;
			((ModItem)this).Item.UseSound = SoundID.Item3;
		}
	}

	public virtual void SafeSetDefaults()
	{
	}

	/// <summary>
	/// Sets the colors of the particles spawned during the use animation according to the set <see cref="F:ThoriumMod.Items.Consumable.FoodItemBase.EatStyle" />
	/// </summary>
	protected void SetParticleColors(Color[] colors)
	{
		if (colors.Length != 3)
		{
			throw new ArgumentOutOfRangeException("colors", "needs to be of length 3");
		}
		((EatStyle == FoodEatStyle.Food) ? Sets.FoodParticleColors : Sets.DrinkParticleColors)[((ModItem)this).Item.type] = colors;
	}
}
