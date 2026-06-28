using System;
using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MushroomMarcherCap : ModItem
{
	private int prevTechPoints;

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 3;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.buyPrice(0, 1, 0, 0);
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.techPointsMax++;
		player.setBonus = Language.GetTextValue("Mods.SpookyBardHealer.Items.MushroomMarcherCap.SetBonus");
		int tp = prevTechPoints - player.GetModPlayer<ThoriumPlayer>().techPoints;
		if (tp == 0)
		{
			return;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && tp > 0)
		{
			for (int i = 0; i < tp * 2; i++)
			{
				int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Mushroom Marcher Set"), ((Entity)player).Center, new Vector2((float)(((Entity)player).direction * Main.rand.Next(8 - i, 17 + i)) * 0.1f, (0f - player.gravDir) * (float)Main.rand.Next(8 - i, 17 + i) * (30f + Math.Abs(Main.MouseWorld.X - ((Entity)player).Center.X) * 0.2f) * 0.01f), ModContent.ProjectileType<MushroomMarcherGrenade>(), 15, 4f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		prevTechPoints = player.GetModPlayer<ThoriumPlayer>().techPoints;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.05f;
	}

	public override void AddRecipes()
	{
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spooky.Find<ModItem>("SpookyGlowshroom").Type, 20).AddTile(18)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.ModItem is MushroomMarcherArmor)
		{
			return legs.ModItem is MushroomMarcherBoots;
		}
		return false;
	}
}
