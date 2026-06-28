using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class InspirationGem : BardItem
{
	public override void SetStaticDefaults()
	{
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = false;
	}

	public override void SetBardDefaults()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.UseSound = SoundID.Item92;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
	}

	public override bool? BardUseItem(Player player)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!thoriumPlayer.consumedInspirationGem)
		{
			for (int k = 0; k < 15; k++)
			{
				int dustIndex = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y), ((Entity)player).width, ((Entity)player).height, ModContent.DustType<HealDust2>(), ((Entity)player).velocity.X * 0.5f, -0.75f, 175, default(Color), 1.5f);
				Dust dust = Main.dust[dustIndex];
				dust.noGravity = true;
				dust.velocity *= 0.75f;
				dust.velocity.X *= 0.75f;
				dust.velocity.Y = -1f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust.scale *= 0.5f;
				}
			}
			thoriumPlayer.consumedInspirationGem = true;
			return true;
		}
		return null;
	}
}
