using Terraria.ModLoader;

namespace ThoriumMod.Scenes;

public class MiniBossScene : BossSceneBase<MiniBossScene>
{
	public override int Music => MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Stronger_Foe");
}
