using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class LifeQuartzShieldBuff : ModBuff
{
	private Asset<Texture2D> playerTexture;

	public Asset<Texture2D> PlayerTexture => playerTexture ?? (playerTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accLifeQuartzShieldVisual = true;
		thoriumPlayer.thoriumEndurance += (float)LifeQuartzShield.DamageReduction / 100f;
		if (player.buffTime[buffIndex] == 4)
		{
			player.AddBuff(ModContent.BuffType<LifeQuartzShieldDebuff>(), LifeQuartzShield.Cooldown * 60 / 2, true, false);
		}
	}
}
