using Terraria.ModLoader;

namespace ThoriumMod.EmoteBubbles;

public class ScytheofUndoingEmote : ModEmoteBubble
{
	public override void SetStaticDefaults()
	{
		((ModEmoteBubble)this).AddToCategory(2);
	}
}
