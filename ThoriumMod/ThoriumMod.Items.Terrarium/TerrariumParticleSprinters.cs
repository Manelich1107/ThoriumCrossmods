using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Terrarium;

[LegacyName(new string[] { "TerrariumBoots" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TerrariumParticleSprinters : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 0.1f;
		player.accRunSpeed = 7.5f;
		player.runAcceleration += 0.05f;
		player.iceSkate = true;
		player.waterWalk = true;
		player.waterWalk2 = true;
		player.fireWalk = true;
		player.lavaImmune = true;
		player.rocketBoots = 4;
		if (!hideVisual && !player.sleeping.isSleeping && ((Entity)(object)player).IsOnStandableGround())
		{
			for (int k = 0; k < 1; k++)
			{
				int num37 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 90, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num37].noGravity = true;
				Dust obj = Main.dust[num37];
				obj.velocity *= 0f;
			}
			for (int i = 0; i < 1; i++)
			{
				int num38 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 174, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num38].noGravity = true;
				Dust obj2 = Main.dust[num38];
				obj2.velocity *= 0f;
			}
			for (int j = 0; j < 1; j++)
			{
				int num39 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 87, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num39].noGravity = true;
				Dust obj3 = Main.dust[num39];
				obj3.velocity *= 0f;
			}
			for (int l = 0; l < 1; l++)
			{
				int num40 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 89, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num40].noGravity = true;
				Dust obj4 = Main.dust[num40];
				obj4.velocity *= 0f;
			}
			for (int m = 0; m < 1; m++)
			{
				int num41 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 92, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num41].noGravity = true;
				Dust obj5 = Main.dust[num41];
				obj5.velocity *= 0f;
			}
			for (int n = 0; n < 1; n++)
			{
				int num42 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 88, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num42].noGravity = true;
				Dust obj6 = Main.dust[num42];
				obj6.velocity *= 0f;
			}
			for (int num43 = 0; num43 < 1; num43++)
			{
				int num44 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 86, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num44].noGravity = true;
				Dust obj7 = Main.dust[num44];
				obj7.velocity *= 0f;
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 12);
		obj.AddIngredient(5000, 1);
		obj.AddTile(412);
		obj.Register();
	}
}
