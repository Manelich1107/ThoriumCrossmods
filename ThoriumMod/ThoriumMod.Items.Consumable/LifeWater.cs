using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Consumable;

public class LifeWater : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 30;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(135, 20, 60),
			new Color(255, 35, 110),
			new Color(255, 130, 175)
		};
		ThoriumCacheHandler.ItemHealingPotionEffects[((ModItem)this).Item.type] = delegate(Player player)
		{
			player.AddBuff(ModContent.BuffType<LifeWaterBuff>(), 1800, true, false);
		};
	}

	public override void SetDefaults()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.healLife = 125;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.potion = true;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item3;
	}
}
