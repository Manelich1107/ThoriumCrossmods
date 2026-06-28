using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class SerpentsBubbleWandBuff : ModBuff
{
	public static readonly int DamageReduction = 10;

	private Asset<Texture2D> playerTexture;

	public override LocalizedText Description => ((ModBuff)this).Description.WithFormatArgs(new object[1] { DamageReduction });

	public Asset<Texture2D> PlayerTexture => playerTexture ?? (playerTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.buffSerpentsBubbleWand = true;
		thoriumPlayer.lifeRecovery++;
		thoriumPlayer.mitigatePercentage += (float)DamageReduction / 100f;
		thoriumPlayer.thoriumEndurance += (float)DamageReduction / 100f;
	}
}
