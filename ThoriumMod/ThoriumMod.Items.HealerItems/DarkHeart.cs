using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DarkHeart : ThoriumItem
{
	public static readonly int AccDamage = 40;

	public static readonly int HealRequirement = 40;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { HealRequirement });

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer.totalHealingDarkHeart > HealRequirement)
			{
				Projectile.NewProjectile(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Center.X, ((Entity)player).Center.Y - 50f, 0f, 0f, ModContent.ProjectileType<DarkHeartPro>(), AccDamage, 5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				thoriumPlayer.totalHealingDarkHeart -= HealRequirement;
			}
		}
	}
}
