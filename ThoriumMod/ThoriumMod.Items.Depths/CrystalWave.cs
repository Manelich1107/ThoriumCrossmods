using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Depths;

public class CrystalWave : ModItem
{
	public const int maxConsumeCount = 5;

	public const int baseSpeedIncrease = 4;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { 4, 5 });

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AstralWave>();
		((ModItem)this).Item.ResearchUnlockCount = 10;
	}

	public override void SetDefaults()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.UseSound = SoundID.Item9;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.consumedCrystalWaveCount < 5)
		{
			for (int u = 0; u < 15; u++)
			{
				int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 132, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
			CombatText.NewText(player.getRect(), new Color(150, 255, 255), 4 + "%", false, false);
			thoriumPlayer.consumedCrystalWaveCount++;
			return true;
		}
		return null;
	}
}
