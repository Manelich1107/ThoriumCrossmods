using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class Staggered : ModBuff
{
	private Asset<Texture2D> playerTexture;

	public Asset<Texture2D> PlayerTexture => playerTexture ?? (playerTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		ThoriumCacheHandler.PlayerStatusBuff.Add(((ModBuff)this).Type);
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.jump = 0;
		player.rocketTime = 0;
		player.rocketBoots = 0;
		player.wingTime = 0f;
		player.jumpSpeedBoost -= 0.3f;
		player.GetThoriumPlayer().debuffStaggered = true;
	}
}
