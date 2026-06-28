using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MagnetoGrip : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 72, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().magnetoGrip = true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		base.ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string color = Utils.Hex3(new Color(250, 210, 45) * alpha);
		if (index3 != -1)
		{
			if (modPlayer.accGripDuplicates == 1)
			{
				list.Insert(index3 + 3, new TooltipLine(((ModType)this).Mod, "DisplayAmount", "Duplicated Items: [c/" + color + ":" + modPlayer.accGripDuplicates + " item]"));
			}
			else
			{
				list.Insert(index3 + 3, new TooltipLine(((ModType)this).Mod, "DisplayAmount", "Duplicated Items: [c/" + color + ":" + modPlayer.accGripDuplicates + " items]"));
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BoneGrip>(), 1);
		obj.AddIngredient(530, 25);
		obj.AddTile(114);
		obj.Register();
	}
}
