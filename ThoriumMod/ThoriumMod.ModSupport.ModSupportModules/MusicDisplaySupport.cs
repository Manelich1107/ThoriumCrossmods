using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class MusicDisplaySupport : ModSupportModule
{
	public MusicDisplaySupport()
		: base("MusicDisplay")
	{
	}

	public override void PostSetupContent()
	{
		AddMusicDisplay("Sounds/Music/A_Hero_No_More", "AHeroNoMore");
		AddMusicDisplay("Sounds/Music/A_Sight_To_Behold", "ASightToBehold");
		AddMusicDisplay("Sounds/Music/Aqua_Depths", "Aqua");
		AddMusicDisplay("Sounds/Music/Bat_Ballad", "BatBallad");
		AddMusicDisplay("Sounds/Music/Beneath_the_Depths", "BeneathTheDepths");
		AddMusicDisplay("Sounds/Music/Eye_of_the_Storm", "EyeOfTheStorm");
		AddMusicDisplay("Sounds/Music/Grand_Thunder_Bird", "GrandThunderBird");
		AddMusicDisplay("Sounds/Music/Harvest_Night", "HarvestNight");
		AddMusicDisplay("Sounds/Music/In_Over_Your_Head", "InOverYourHead");
		AddMusicDisplay("Sounds/Music/Interplanetary_Harbinger", "InterplanetaryHarbinger");
		AddMusicDisplay("Sounds/Music/Lost_in_the_Blizzard", "LostInTheBlizzard");
		AddMusicDisplay("Sounds/Music/Realitys_End", "RealitysEnd");
		AddMusicDisplay("Sounds/Music/Stronger_Foe", "StrongerFoe");
		AddMusicDisplay("Sounds/Music/Worlds_End", "WorldsEnd");
	}

	/// <summary>
	/// Registers a music track to display its title and author when played.
	/// </summary>
	/// <param name="musicPath">The filepath for the music track file.</param>
	/// <param name="musicName">The localization name used for the track's title and author.</param>
	private void AddMusicDisplay(string musicPath, string musicName)
	{
		LocalizedText modName = Language.GetText("Mods.ThoriumMod.MusicDisplaySupport.ModName");
		LocalizedText title = Language.GetText("Mods.ThoriumMod.MusicDisplaySupport." + musicName + ".Title");
		LocalizedText author = Language.GetText("Mods.ThoriumMod.MusicDisplaySupport." + musicName + ".Author");
		base.OtherMod.Call(new object[5]
		{
			"AddMusic",
			(short)MusicLoader.GetMusicSlot(((ModType)this).Mod, musicPath),
			title,
			author,
			modName
		});
	}
}
