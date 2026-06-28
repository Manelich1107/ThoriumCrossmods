using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AncientAegis : ThoriumItem
{
	public static readonly int DamageReduction = ProtectiveEnergy.DamageReduction;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DamageReduction });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 1 && Main.myPlayer != ((Entity)player).whoAmI)
		{
			Player localPlayer = Main.LocalPlayer;
			if (((Entity)localPlayer).DistanceSQ(((Entity)player).Center) < 62500f)
			{
				localPlayer.AddBuff(ModContent.BuffType<ProtectiveEnergy>(), 30, true, false);
			}
		}
	}
}
