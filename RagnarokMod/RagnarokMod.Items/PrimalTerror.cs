using System.IO;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RagnarokMod.Items;

public class PrimalTerror : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 11;
		((ModItem)this).Item.holdStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
	}

	public override bool? UseItem(Player player)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		string text = Language.GetTextValue("Mods.RagnarokMod.Items.PrimalTerror.HasAwoken");
		Color color = default(Color);
		((Color)(ref color))._002Ector(175, 75, 255);
		if (Main.netMode != 1)
		{
			if (Main.netMode == 0)
			{
				Main.NewText((object)text, (Color?)color);
			}
			else
			{
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color, -1);
			}
			if (Main.netMode == 0)
			{
				SoundStyle val = new SoundStyle("CalamityMod/Sounds/Custom/Scare", (SoundType)0);
				SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
			}
			else
			{
				ModPacket packet = ((Mod)ModContent.GetInstance<RagnarokMod>()).GetPacket(256);
				((BinaryWriter)(object)packet).Write((byte)2);
				((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
				packet.Send(-1, -1);
			}
		}
		return true;
	}
}
