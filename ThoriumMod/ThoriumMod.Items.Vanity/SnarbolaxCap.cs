using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SnarbolaxCap : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "SnarbolaxCoat", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "SnarbolaxGreaves", (EquipType)2);
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawShadow = true;
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/SnarbolaxCap_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
