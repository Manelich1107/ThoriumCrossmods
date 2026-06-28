using Terraria.ModLoader;

namespace ThoriumMod.EmoteBubbles;

public class WhisperingSetEmote : ModEmoteBubble
{
	public override void SetStaticDefaults()
	{
		((ModEmoteBubble)this).AddToCategory(2);
	}
}
