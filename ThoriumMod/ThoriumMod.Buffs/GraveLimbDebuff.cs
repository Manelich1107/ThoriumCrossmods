using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class GraveLimbDebuff : ModBuff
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
		if (!player.dead)
		{
			player.GetThoriumPlayer().debuffGraveLimbVisual = true;
			player.blind = true;
		}
	}
}
