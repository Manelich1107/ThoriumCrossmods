using Redemption;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer;

public class Violin : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ThoriumMod")
		{
			ModItem modItem2 = item.ModItem;
			return ((modItem2 != null) ? ((ModType)modItem2).Name : null) == "Violin";
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		item.UseSound = CustomSounds.Violin;
		item.noUseGraphic = true;
		item.useStyle = 12;
		item.holdStyle = 5;
	}

	public override void HoldItem(Item item, Player player)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int p = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.Violin>();
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[p] <= 0)
		{
			p = Projectile.NewProjectile(player.GetSource_ItemUse(item, (string)null), ((Entity)player).Center, ((Entity)player).velocity * 0f, p, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
