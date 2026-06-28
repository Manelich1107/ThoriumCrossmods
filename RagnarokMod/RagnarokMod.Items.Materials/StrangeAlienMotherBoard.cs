using CalamityMod.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Materials;

public class StrangeAlienMotherBoard : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityOrangeBuyPrice;
		((ModItem)this).Item.rare = 3;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		scale = 0.5f;
		Texture2D texture = TextureAssets.Item[((ModItem)this).Item.type].Value;
		float scaledHeight = (float)texture.Height * scale;
		Vector2 position = ((Entity)((ModItem)this).Item).TopLeft - Main.screenPosition;
		position.Y += (float)((Entity)((ModItem)this).Item).height - scaledHeight;
		spriteBatch.Draw(texture, position, (Rectangle?)null, lightColor, rotation, Vector2.Zero, scale, (SpriteEffects)0, 0f);
		return false;
	}
}
