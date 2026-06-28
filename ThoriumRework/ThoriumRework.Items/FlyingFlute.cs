using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class FlyingFlute : BardItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetBardDefaults()
	{
		((ThoriumItem)this).accDamage = "120 basic damage";
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.consumable = false;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.FlyingFlute>();
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<ThoriumPlayer>().flyingFlute = true;
		if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[((ModItem)this).Item.shoot] == 0)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Top, ((Entity)player).velocity, ((ModItem)this).Item.shoot, 120, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		empPool.Add(EmpowermentLoader.EmpowermentType<FlightTime>(), (byte)2);
		empPool.Add(EmpowermentLoader.EmpowermentType<ResourceRegen>(), (byte)1);
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		return !(incomingItem.ModItem is GildedFlyingFlute);
	}
}
