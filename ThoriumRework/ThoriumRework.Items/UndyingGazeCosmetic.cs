using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "UndyingGaze" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class UndyingGazeCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/UndyingGaze";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.ItemIconPulse[((ModItem)this).Item.type] = true;
		Sets.ItemNoGravity[((ModItem)this).Item.type] = true;
		Sets.DrawInFaceUnderHairLayer[((ModItem)this).Item.faceSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 66;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 50, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.vanity = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		if (!hideVisual)
		{
			((ModItem)this).UpdateVanity(player);
		}
	}

	public override void UpdateVanity(Player player)
	{
		int og = player.cYorai;
		int og2 = player.yoraiz0rEye;
		player.cYorai = ((player.cFace == 0) ? GameShaders.Armor.GetShaderIdFromItemId((int)MathHelper.Lerp(1008f, 1013f, (float)Math.Sin((float)Math.PI * (float)(player.miscCounter % 20) * 0.05f))) : player.cFace);
		player.yoraiz0rEye = 2;
		player.Yoraiz0rEye();
		player.cYorai = og;
		player.yoraiz0rEye = og2;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
