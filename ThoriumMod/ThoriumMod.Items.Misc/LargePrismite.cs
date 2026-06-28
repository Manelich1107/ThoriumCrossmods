using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

public class LargePrismite : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.rare = 1;
	}

	public override void UpdateInventory(Player player)
	{
		((BitsByte)(ref player.GetThoriumPlayer().largeGems))[2] = true;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Item[((ModItem)this).Item.type].Value;
		Vector2 origin = Utils.Size(texture) / 2f;
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector((float)(((Entity)((ModItem)this).Item).width / 2 - texture.Width / 2), (float)(((Entity)((ModItem)this).Item).height - texture.Height) + 2f);
		Vector2 position = ((Entity)((ModItem)this).Item).position - Main.screenPosition + origin + offset;
		spriteBatch.Draw(texture, position, (Rectangle?)null, new Color(250, 250, 250, Main.mouseTextColor / 2), rotation, origin, (float)(int)Main.mouseTextColor / 1000f + 0.8f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(178, 1);
		obj.AddIngredient(999, 1);
		obj.AddIngredient(180, 1);
		obj.AddIngredient(179, 1);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 1);
		obj.AddIngredient(177, 1);
		obj.AddIngredient(181, 1);
		obj.AddIngredient(ModContent.ItemType<Opal>(), 1);
		obj.AddIngredient(182, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
