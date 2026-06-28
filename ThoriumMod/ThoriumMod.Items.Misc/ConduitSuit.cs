using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ConduitSuit : ModItem
{
	public static readonly int Damage = 22;

	public static readonly int DamageReduction = 8;

	public static readonly int EnemyCountDamage = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, DamageReduction, EnemyCountDamage });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.martianDamage += (float)Damage / 100f;
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
		int nearbyEnemies = 0;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (target.CanBeChasedBy((object)null, false) && ((Entity)target).DistanceSQ(((Entity)player).Center) < 250000f)
			{
				nearbyEnemies++;
			}
		}
		player.GetDamage(DamageClass.Generic).Flat += nearbyEnemies * EnemyCountDamage;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2860, 50);
		obj.AddTile(134);
		obj.Register();
	}
}
