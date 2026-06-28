using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GelatinousMask : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GelatinousMail", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GelatinousGreaves", (EquipType)2);
		}
		return false;
	}

	public override void UpdateVanitySet(Player player)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		int frame = player.legFrame.Y / 56;
		if (Array.IndexOf(new int[2] { 9, 16 }, frame) != -1)
		{
			for (int k = 0; k < 4; k++)
			{
				SoundStyle liquidsHoneyWater = SoundID.LiquidsHoneyWater;
				SoundStyle val = ((SoundStyle)(ref liquidsHoneyWater)).WithVolumeScale(0.2f);
				((SoundStyle)(ref val)).PitchVariance = 0.1f;
				SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Bottom, (SoundUpdateCallback)null);
				Dust.NewDust(((Entity)player).Bottom, ((Entity)player).width, 0, 1, 0f, -0.75f, 150, new Color(169, 255, 59), 0.8f);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Jelly>(), 10);
		obj.AddIngredient(154, 30);
		obj.AddTile(16);
		obj.Register();
	}
}
