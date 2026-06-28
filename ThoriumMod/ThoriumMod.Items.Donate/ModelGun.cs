using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class ModelGun : PetItemBase
{
	public override void SetDefaults()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<ModelGunPro>(), ModContent.BuffType<ModelGunBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.UseSound = SoundID.Item41;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).direction == 1)
		{
			player.itemLocation.X = ((Entity)player).Center.X - 23f;
			player.itemLocation.Y = ((Entity)player).Center.Y - 16f;
		}
		else
		{
			player.itemLocation.X = ((Entity)player).Center.X - 8f;
			player.itemLocation.Y = ((Entity)player).Center.Y - 16f;
		}
		player.itemRotation = 0.35f * (float)((Entity)player).direction;
	}
}
