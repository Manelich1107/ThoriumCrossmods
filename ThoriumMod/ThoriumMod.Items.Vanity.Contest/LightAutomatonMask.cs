using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LightAutomatonMask : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Guck";

	public override void SafeSetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.rare = 4;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<LightAutomatonNuvaArmor>())
		{
			return legs.type == ModContent.ItemType<LightAutomatonLeggings>();
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(19, 15);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddIngredient(520, 3);
		obj.AddTile(18);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(706, 15);
		obj2.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj2.AddIngredient(520, 3);
		obj2.AddTile(18);
		obj2.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/LightAutomatonMask_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
