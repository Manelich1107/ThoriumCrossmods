using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[LegacyName(new string[] { "ManaChargedRocketeers" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ArtificersRocketeers : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 65, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().statEnchantersEnergy <= 1)
		{
			return;
		}
		player.rocketBoots = 1;
		if (player.rocketFrame)
		{
			player.moveSpeed += 0.15f;
			if (Utils.NextBool(Main.rand, 2))
			{
				player.GetThoriumPlayer().statEnchantersEnergy--;
				player.GetThoriumPlayer().statEnchantersEnergyTimer = -60;
			}
			for (int k = 0; k < 3; k++)
			{
				int color = Main.rand.Next(3);
				int dust = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y + 20f), ((Entity)player).width, ((Entity)player).height, color switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, ((Entity)player).velocity.X * 0.2f, ((Entity)player).velocity.Y * 0.2f, 75, default(Color), 1.65f);
				Main.dust[dust].noGravity = true;
			}
			player.rocketTime = 1;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(128, 1);
		obj.AddIngredient(109, 1);
		obj.AddTile(16);
		obj.Register();
	}
}
