using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

public class GatewayGlass : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.mana = 25;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DummyDamage>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override void UpdateInventory(Player player)
	{
		player.GetThoriumPlayer().gatewayGlass = true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			thoriumPlayer.gateLocation = ((Entity)player).Center;
		}
		else if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			DoTeleport(player);
		}
		return false;
	}

	public static void DoTeleport(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			Vector2 newPos = thoriumPlayer.gateLocation;
			if (newPos != Vector2.Zero)
			{
				thoriumPlayer.gateLocation = Vector2.Zero;
				player.DoSpecialTeleport(newPos, ThoriumTeleportType.GatewayGlass, broadcast: true);
			}
		}
	}
}
