using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Items;

public class CandleCove : ModItem
{
	private int accessoryTimer;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 68;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.buyPrice(0, 25, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
		accessoryTimer = 540;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (player.ownedProjectileCounts[ModContent.ProjectileType<CandleCoveStorm>()] > 0)
		{
			if (accessoryTimer > -900)
			{
				accessoryTimer = -900;
			}
		}
		else if (++accessoryTimer > 600)
		{
			accessoryTimer = 0;
			int p = ModContent.ProjectileType<CandleCoveHole>();
			if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[p] <= 0)
			{
				p = Projectile.NewProjectile(player.GetSource_Accessory(((ModItem)this).Item, (string)null), ((Entity)player).Center + Utils.NextVector2Circular(Main.rand, 320f, 320f), Vector2.Zero, p, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}
}
