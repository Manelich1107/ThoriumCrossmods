using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.NPCBuff;

public class SeaShantySingerBuff : ModBuff
{
	private Asset<Texture2D> indicatorTexture;

	public Asset<Texture2D> IndicatorTexture => indicatorTexture ?? (indicatorTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.GetThoriumGlobalNPC().buffSeaShantySinger = true;
	}
}
