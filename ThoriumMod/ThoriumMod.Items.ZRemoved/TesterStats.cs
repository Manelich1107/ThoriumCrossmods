using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ZRemoved;

public class TesterStats : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.UseSound = SoundID.Item9;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
	}

	public override bool? UseItem(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.consumedCrystalWaveCount = 0;
		thoriumPlayer.bardResourceMax = 0;
		thoriumPlayer.consumedInspirationGem = false;
		thoriumPlayer.consumedAstralWave = false;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Main.NewText("reset own Crystal / Astral Wave, Max Inspiration, and Inspiration Gem boosts!", byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		return true;
	}
}
