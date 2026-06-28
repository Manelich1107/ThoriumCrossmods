using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class ManaBerry : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 25;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(75, 75, 255),
			new Color(180, 95, 255),
			new Color(255, 160, 255)
		};
	}

	public override void SetDefaults()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 3, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.healMana = 25;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.useStyle = 2;
		((ModItem)this).Item.UseSound = SoundID.Item2;
	}
}
