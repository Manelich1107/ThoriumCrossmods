using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Depths;

public class RainStone : ModItem
{
	public override void SetDefaults()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.mana = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useStyle = 5;
	}

	public override bool? UseItem(Player player)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (Main.netMode == 0)
			{
				ToggleRain();
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.ToggleRainSend();
			}
		}
		return true;
	}

	/// <summary>
	/// Toggles rain. If called serverside, syncs. Cannot be called clientside
	/// </summary>
	public static void ToggleRain()
	{
		if (Main.netMode != 1)
		{
			if (!Main.raining)
			{
				StartRain();
			}
			else
			{
				StopRain();
			}
		}
	}

	public static void StopRain()
	{
		Main.StopRain();
		Main.SyncRain();
	}

	public static void StartRain()
	{
		Main.StartRain();
		Main.rainTime = 18000.0;
		Main.SyncRain();
	}
}
