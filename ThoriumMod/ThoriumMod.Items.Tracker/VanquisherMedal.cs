using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Tracker;

public class VanquisherMedal : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 50;
		Sets.CoinLuckValue[((ModItem)this).Item.type] = ((ModItem)this).Item.value;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = -11;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		Main.itemFrameCounter[whoAmI]++;
		if (Main.itemFrameCounter[whoAmI] > 5)
		{
			Main.itemFrameCounter[whoAmI] = 0;
			Main.itemFrame[whoAmI]++;
			if (Main.itemFrame[whoAmI] > 9)
			{
				Main.itemFrame[whoAmI] = 0;
			}
		}
		Texture2D texture = ModContent.Request<Texture2D>(((ModItem)this).Texture + "_World", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(texture, 1, 10, 0, Main.itemFrame[whoAmI], 0, 0);
		frame.Height -= 2;
		Vector2 offSet = default(Vector2);
		((Vector2)(ref offSet))._002Ector((float)(((Entity)((ModItem)this).Item).width / 2 - frame.Width / 2), (float)(((Entity)((ModItem)this).Item).height - frame.Height));
		spriteBatch.Draw(texture, ((Entity)((ModItem)this).Item).position - Main.screenPosition + Utils.Size(frame) / 2f + offSet, (Rectangle?)frame, alphaColor, rotation, Utils.Size(frame) / 2f, scale, (SpriteEffects)0, 0f);
		return false;
	}
}
