using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials;

[LegacyName(new string[] { "WarpCore" })]
public class TheOmegaCore : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 50, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.expert = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 1f;
		player.maxRunSpeed *= 3f;
		if (!hideVisual && Math.Abs(((Entity)player).velocity.X) > 0f)
		{
			for (int k = 0; k < 6; k++)
			{
				int dust1 = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y) - ((Entity)player).velocity * 0.5f, ((Entity)player).width, ((Entity)player).height, 173, 0f, 0f, 0, default(Color), 2f);
				int dust2 = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y) - ((Entity)player).velocity * 0.5f, ((Entity)player).width, ((Entity)player).height, 65, 0f, 0f, 0, default(Color), 1f);
				Main.dust[dust1].noGravity = true;
				Main.dust[dust2].noGravity = true;
				Main.dust[dust1].noLight = true;
				Main.dust[dust2].noLight = true;
			}
		}
	}
}
