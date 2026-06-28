using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class AmmutsebaSash : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AmmutsebaSashPro>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 0;
		((ModItem)this).Item.useAnimation = 0;
		((ModItem)this).Item.useTime = 0;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleAmmutsebaSash, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<VoidHeart>(), 1);
		donatorRecipe.AddIngredient(225, 12);
		donatorRecipe.AddIngredient(521, 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/AmmutsebaSash_Glow", (AssetRequestMode)2).Value, Color.White * 0.65f, rotation, scale);
	}
}
