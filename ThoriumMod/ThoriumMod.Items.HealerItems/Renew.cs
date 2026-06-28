using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class Renew : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 30;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.useTime = 46;
		((ModItem)this).Item.useAnimation = 46;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = ThoriumSounds.Pulse;
	}

	public override bool? UseItem(Player player)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			player.AddBuff(ModContent.BuffType<Mortality>(), 600, true, false);
			player.HealLife(20 + player.GetThoriumPlayer().healBonus);
		}
		for (int i = 0; i < 20; i++)
		{
			int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 87, 0f, 0f, 100, default(Color), 1.25f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.9f;
			int num7 = Main.rand.Next(-60, 61);
			int num8 = Main.rand.Next(-60, 61);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.065f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.065f;
		}
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "HealerAmount", "Instantly recovers " + (20 + player.GetThoriumPlayer().healBonus) + " life"));
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(149, 1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddIngredient(188, 5);
		obj.AddTile(101);
		obj.Register();
	}
}
