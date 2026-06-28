using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

[LegacyName(new string[] { "DeathMirror" })]
public class DeathGazersGlass : ModItem
{
	public override void SetDefaults()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.mana = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 50, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item6;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
	}

	public override void UpdateInventory(Player player)
	{
		player.GetThoriumPlayer().deathGazersGlass = true;
	}

	public override bool? UseItem(Player player)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			DoTeleport(player);
		}
		return true;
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
			Vector2 newPos = thoriumPlayer.deathLocation;
			if (newPos != Vector2.Zero)
			{
				thoriumPlayer.deathLocation = Vector2.Zero;
				player.DoSpecialTeleport(newPos, ThoriumTeleportType.DeathGazersGlass, broadcast: true);
			}
		}
	}
}
