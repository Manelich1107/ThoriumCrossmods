using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class AirStrikeShield : ThoriumItem
{
	private int shieldSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			shieldSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Shield", (EquipType)10, (ModItem)null, ((ModType)this).Name + "_Shield", (EquipTexture)null);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
	}

	public override void HoldItem(Player player)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		player.shield = shieldSlot;
		player.GetThoriumPlayer().itemAirStrikeShield = true;
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			int type = ModContent.ProjectileType<AirStrikeShieldPro>();
			if (player.ownedProjectileCounts[type] < 1)
			{
				Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleAirStrikeShield, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 6);
		donatorRecipe.AddIngredient(ModContent.ItemType<LifePoweredEnergyCell>(), 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
