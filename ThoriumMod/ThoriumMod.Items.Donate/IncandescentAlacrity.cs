using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "IncandescentSpark" })]
public class IncandescentAlacrity : ThoriumItem
{
	public static readonly int SpiritGenerationSeconds = 3;

	public static readonly int SpiritMax = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { SpiritMax });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateVanity(Player player)
	{
		player.GetThoriumPlayer().accIncandescentAlacrityChargeVanity = 3;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accIncandescentAlacrity = true;
		player.noFallDmg = true;
		player.runAcceleration += 0.25f;
		player.jumpSpeedBoost = 2.5f;
		if (player.controlDown && !player.controlUp)
		{
			player.maxFallSpeed *= (((Entity)player).wet ? 2.25f : 2.5f);
			bool colliding = ((Entity)(object)player).IsOnStandableGround();
			if (thoriumPlayer.falling >= 0 && ((Entity)player).velocity.Y < player.maxFallSpeed && !colliding)
			{
				((Entity)player).velocity.Y += 0.2f;
			}
		}
	}
}
