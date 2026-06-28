using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[LegacyName(new string[] { "BeeBoots" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BeeBooties : ThoriumItem
{
	public static readonly int BeeDamage = 20;

	public static readonly int StrongBeeDamage = 35;

	public override void SetDefaults()
	{
		accDamage = $"{BeeDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void ModifyAccDamageTooltip(ref string value, string colorString)
	{
		value = $"{(Main.LocalPlayer.strongBees ? StrongBeeDamage : BeeDamage)} basic damage";
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.accRunSpeed = 6f;
		player.GetThoriumPlayer().accBeeBooties.Set(((ModItem)this).Item);
	}
}
