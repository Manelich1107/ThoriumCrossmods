using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MeleeItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WrithingSheath : SwordSheathBase
{
	public override SheathData SheathData => SheathDataLoader.Get<WrithingSheathData>();

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(new object[1] { CooldownToString() });

	public override void SafeSetDefaults()
	{
		accDamage = "200% basic damage";
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 4, 0, 0);
		((ModItem)this).Item.rare = 5;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LeatherSheath>(), 1);
		obj.AddIngredient(ModContent.ItemType<VoidHeart>(), 1);
		obj.AddTile(134);
		obj.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/WrithingSheath_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
