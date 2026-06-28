using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.ZRemoved;

public class StonePurple : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.crit = 5;
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.UseSound = SoundID.Item13;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StonePurplePro>();
		isCheat = true;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		damage = 1;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		base.ModifyTooltips(list);
		int index = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Damage"))
			{
				index = m;
				break;
			}
		}
		list.RemoveAt(index);
		list.Insert(index, new TooltipLine(((ModType)this).Mod, "Damage", "1% of targets health as true damage"));
	}
}
