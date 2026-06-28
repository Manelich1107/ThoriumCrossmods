using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class ConcertTickets : BardItem
{
	public static readonly int MaxInspiration = 2;

	public static readonly int InspirationRegeneration = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxInspiration, InspirationRegeneration });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardResourceMax2 += MaxInspiration;
		for (int i = 0; i < Main.myPlayer; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && i != ((Entity)player).whoAmI && (!target.hostile || (target.team == player.team && target.team != 0)) && ((Entity)target).DistanceSQ(((Entity)player).Center) < 202500f)
			{
				thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
			}
		}
	}
}
