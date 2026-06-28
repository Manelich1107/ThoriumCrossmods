using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class KineticPotion : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 20;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(60, 60, 60),
			new Color(160, 160, 160),
			new Color(205, 205, 205)
		};
	}

	public override void SetDefaults()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.rare = DonatorRarity.Get(1);
		((ModItem)this).Item.UseSound = SoundID.Item3;
		((ModItem)this).Item.buffType = ModContent.BuffType<KineticPotionBuff>();
		((ModItem)this).Item.buffTime = MiscHelper.ToTicks(4);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleKineticPotion, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(126, 1);
		donatorRecipe.AddIngredient(4413, 1);
		donatorRecipe.AddIngredient(501, 1);
		donatorRecipe.AddTile(13);
		donatorRecipe.Register();
	}
}
