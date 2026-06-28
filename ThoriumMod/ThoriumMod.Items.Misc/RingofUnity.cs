using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class RingofUnity : ModItem
{
	public static readonly byte Damage = 1;

	public static readonly byte DamagePerPlayer = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Damage, DamagePerPlayer });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer().brother = true;
		byte brothers = 0;
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && target != player && target.GetThoriumPlayer().brother && ((Entity)target).DistanceSQ(((Entity)player).Center) < 160000f)
			{
				brothers++;
			}
		}
		player.GetDamage(DamageClass.Generic).Flat += Damage + brothers * DamagePerPlayer;
	}
}
