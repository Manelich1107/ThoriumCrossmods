using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Misc;

public class TimeWarp : ModItem
{
	public override void SetDefaults()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.mana = 100;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.UseSound = SoundID.Item117;
	}

	public override bool? UseItem(Player player)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		int numDusts = 50;
		for (int i = 0; i < numDusts; i++)
		{
			Vector2 offset = -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2));
			Dust.NewDustPerfect(((Entity)player).Center + offset * 10f, (!Main.dayTime) ? 6 : 172, (Vector2?)(offset * ((!Main.dayTime) ? 7.5f : 6f)), 0, default(Color), (!Main.dayTime) ? 1.75f : 1.5f).noGravity = true;
		}
		Main.time = Main.time / (Main.dayTime ? 54000.0 : 32400.0) * (Main.dayTime ? 32400.0 : 54000.0);
		Main.dayTime = !Main.dayTime;
		if (Main.dayTime && ++Main.moonPhase >= 8)
		{
			Main.moonPhase = 0;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(3064, 1);
		obj.AddIngredient(520, 8);
		obj.AddIngredient(521, 8);
		obj.AddIngredient(547, 4);
		obj.AddIngredient(549, 4);
		obj.AddIngredient(548, 4);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
