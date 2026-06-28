using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class BubbleBulwarkWandBuff : ModBuff
{
	private Asset<Texture2D> playerTexture;

	public Asset<Texture2D> PlayerTexture => playerTexture ?? (playerTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.pvpBuff[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().buffBubbleBulwarkWand = true;
		player.GetThoriumPlayer().mitigatePercentage += 0.5f;
	}
}
