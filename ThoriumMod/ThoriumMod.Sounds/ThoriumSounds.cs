using Terraria.Audio;

namespace ThoriumMod.Sounds;

/// <summary>
/// Contains all custom sounds as "prefabs"
/// </summary>
public static class ThoriumSounds
{
	public const string PathPfx = "ThoriumMod/Sounds/";

	public const string Custom = "Custom/";

	public const string Item = "Item/";

	public const string NPCHit = "NPCHit/";

	public const string NPCKilled = "NPCKilled/";

	public static SoundStyle ScytheofUndoing1_Sound;

	public static SoundStyle ScytheofUndoing2_Sound;

	public static SoundStyle ScytheofUndoing3_Sound;

	public static SoundStyle ScytheofUndoing4_Sound;

	public static SoundStyle BloodAltar_Sound;

	public static SoundStyle Castanet;

	public static readonly SoundStyle Clap_Sound;

	public static readonly SoundStyle Cymbals;

	public static readonly SoundStyle GasterBlast;

	public static readonly SoundStyle GasterCharge;

	public static readonly SoundStyle Grand_Screech;

	public static readonly SoundStyle GuiltyPleasure_Sound;

	public static readonly SoundStyle GrandCloudSpawn;

	public static readonly SoundStyle GrandZapNoise;

	public static readonly SoundStyle InspirationFull;

	public static readonly SoundStyle MetalClank;

	public static readonly SoundStyle ParalyzeSound;

	public static readonly SoundStyle PassbySurge;

	public static readonly SoundStyle PhaseIntro;

	public static readonly SoundStyle PillGet;

	public static readonly SoundStyle SlagDetonation;

	public static readonly SoundStyle Snare_Drum;

	public static readonly SoundStyle SpeedUp_Sound;

	public static readonly SoundStyle ThunderFullPower;

	public static readonly SoundStyle ThunderTalon;

	public static readonly SoundStyle VoidBlast;

	public static readonly SoundStyle VoidExplosion;

	public static readonly SoundStyle Accordion;

	public static readonly SoundStyle Autoharp_Sound;

	public static readonly SoundStyle Bagpipe_Sound;

	public static readonly SoundStyle Banjo_Sound;

	public static readonly SoundStyle Bard_Horn;

	public static readonly SoundStyle Baritone_Sound;

	public static readonly SoundStyle BarrageSound;

	public static readonly SoundStyle BasicSpell;

	public static readonly SoundStyle BassDrum_Sound;

	public static readonly SoundStyle Bassoon_Sound;

	public static readonly SoundStyle BikeHorn_Sound;

	public static readonly SoundStyle BlackMidi;

	public static readonly SoundStyle Bongo;

	public static readonly SoundStyle BoomBox_Sound;

	public static readonly SoundStyle BugleHorn_Sound;

	public static readonly SoundStyle Cello_Sound;

	public static readonly SoundStyle Clarinet_Sound;

	public static readonly SoundStyle Command;

	public static readonly SoundStyle Conch_Sound;

	public static readonly SoundStyle Cowbell_Sound;

	public static readonly SoundStyle Didgeridoo;

	public static readonly SoundStyle DrumSuccess;

	public static readonly SoundStyle DubstepWub;

	public static readonly SoundStyle Fishbone_Sound;

	public static readonly SoundStyle Flute_Sound;

	public static readonly SoundStyle Freeze;

	public static readonly SoundStyle Theremin;

	public static readonly SoundStyle FrenchHorn_Sound;

	public static readonly SoundStyle Gong_Sound;

	public static readonly SoundStyle Goose_Sound;

	public static readonly SoundStyle Guzheng;

	public static readonly SoundStyle Harmonica_Sound;

	public static readonly SoundStyle HolophonerNoise;

	public static readonly SoundStyle Horn;

	public static readonly SoundStyle HurdyGurdy_Sound;

	public static readonly SoundStyle Kazoo_Sound;

	public static readonly SoundStyle Klaxon_Sound;

	public static readonly SoundStyle LazerPulse;

	public static readonly SoundStyle Lute_Sound;

	public static readonly SoundStyle Maraca_Sound;

	public static readonly SoundStyle Melodica_Sound;

	public static readonly SoundStyle MissileSound;

	public static readonly SoundStyle MoogleNoise;

	public static readonly SoundStyle Nocturne_Sound;

	public static readonly SoundStyle Organ_Sound;

	public static readonly SoundStyle Otamatone_Sound;

	public static readonly SoundStyle Panflute_Sound;

	public static readonly SoundStyle Piano_Sound;

	public static readonly SoundStyle Pulse;

	public static readonly SoundStyle Rackett_Sound;

	public static readonly SoundStyle Saxophone_Sound;

	public static readonly SoundStyle Shock;

	public static readonly SoundStyle SlideWhistle_Sound;

	public static readonly SoundStyle Sonar_Sound;

	public static readonly SoundStyle SousNoise;

	public static readonly SoundStyle SteelDrum_Sound;

	public static readonly SoundStyle String_Sound;

	public static readonly SoundStyle SunflareString_Sound;

	public static readonly SoundStyle SuperGuitarNoise;

	public static readonly SoundStyle TambourineSound;

	public static readonly SoundStyle Trombone_Sound;

	public static readonly SoundStyle Trumpet_Sound;

	public static readonly SoundStyle Tuba_Sound;

	public static readonly SoundStyle Vuvuzela_Sound;

	public static readonly SoundStyle WoodenClaves_Sound;

	public static readonly SoundStyle Whistle_Sound;

	public static readonly SoundStyle WindChimes_Sound;

	public static readonly SoundStyle WineGlass_Sound;

	public static readonly SoundStyle Xylophone_Sound;

	public static readonly SoundStyle Zunpet_Sound;

	public static readonly SoundStyle BeholderHit;

	public static readonly SoundStyle DreamEaterHit;

	public static readonly SoundStyle PatchWerkHit;

	public static readonly SoundStyle BeholderKill;

	public static readonly SoundStyle DreamEaterDeath;

	public static readonly SoundStyle ImpaledDeath;

	public static readonly SoundStyle PatchWerkDeath;

	static ThoriumSounds()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = default(SoundStyle);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ScytheofUndoing1_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		ScytheofUndoing1_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ScytheofUndoing2_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		ScytheofUndoing2_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ScytheofUndoing3_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		ScytheofUndoing3_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ScytheofUndoing4_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		ScytheofUndoing4_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/BloodAltar_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		BloodAltar_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/Castanet", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		Castanet = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/Clap_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.3f;
		Clap_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/Cymbals", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.65f;
		Cymbals = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/GasterBlast", (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		GasterBlast = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/GasterCharge", (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		GasterCharge = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/Grand_Screech", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.55f;
		((SoundStyle)(ref val)).PitchRange = (-0.05f, 0f);
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		Grand_Screech = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/GuiltyPleasure_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).MaxInstances = 4;
		GuiltyPleasure_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/GrandCloudSpawn", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).PitchRange = (-0.05f, 0f);
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		GrandCloudSpawn = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/GrandZapNoise", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).PitchRange = (-0.05f, 0f);
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		GrandZapNoise = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/InspirationFull", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		InspirationFull = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/MetalClank", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		MetalClank = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ParalyzeSound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.9f;
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		ParalyzeSound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/PassbySurge", (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		PassbySurge = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/PhaseIntro", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		PhaseIntro = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/PillGet", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).PitchRange = (-0.1f, 0.05f);
		PillGet = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/SlagDetonation", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		SlagDetonation = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/Snare_Drum", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		Snare_Drum = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/SpeedUp_Sound", (SoundType)0);
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0.45f);
		((SoundStyle)(ref val)).Volume = 0.9f;
		SpeedUp_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ThunderFullPower", (SoundType)0);
		((SoundStyle)(ref val)).PitchRange = (-0.05f, 0f);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		ThunderFullPower = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/ThunderTalon", (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).Volume = 0.2f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		ThunderTalon = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/VoidBlast", (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		VoidBlast = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Custom/VoidExplosion", (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		VoidExplosion = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Accordion", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.45f;
		Accordion = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Autoharp_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).Pitch = -0.25f;
		Autoharp_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Bagpipe_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.15f;
		Bagpipe_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Banjo_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		Banjo_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Bard_Horn", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.45f;
		Bard_Horn = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Baritone_Sound", (SoundType)0);
		((SoundStyle)(ref val)).MaxInstances = 0;
		Baritone_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/BarrageSound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		BarrageSound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/BasicSpell", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).Pitch = -1f;
		BasicSpell = val;
		BassDrum_Sound = new SoundStyle("ThoriumMod/Sounds/Item/BassDrum_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Bassoon_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.65f;
		Bassoon_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/BikeHorn_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.25f;
		BikeHorn_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/BlackMidi", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		BlackMidi = val;
		Bongo = new SoundStyle("ThoriumMod/Sounds/Item/Bongo", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/BoomBox_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		BoomBox_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/BugleHorn_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		BugleHorn_Sound = val;
		Cello_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Cello_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Clarinet_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		Clarinet_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Command", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).Pitch = -1f;
		Command = val;
		Conch_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Conch_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Cowbell_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		Cowbell_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Didgeridoo", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		Didgeridoo = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/DrumSuccess", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		DrumSuccess = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/DubstepWub", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		DubstepWub = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Fishbone_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.85f;
		Fishbone_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Flute_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.9f;
		Flute_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Freeze", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.65f;
		Freeze = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Theremin", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).Pitch = 0.15f;
		Theremin = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/FrenchHorn_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		FrenchHorn_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Gong_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).Pitch = -0.25f;
		Gong_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Goose_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		Goose_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Guzheng", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.85f;
		Guzheng = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Harmonica_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.2f;
		Harmonica_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/HolophonerNoise", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.85f;
		HolophonerNoise = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Horn", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		((SoundStyle)(ref val)).Pitch = -1f;
		Horn = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/HurdyGurdy_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		HurdyGurdy_Sound = val;
		Kazoo_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Kazoo_Sound", (SoundType)0);
		Klaxon_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Klaxon_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/LazerPulse", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.1f;
		((SoundStyle)(ref val)).Pitch = -1f;
		LazerPulse = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Lute_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.9f;
		Lute_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Maraca_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.9f;
		Maraca_Sound = val;
		Melodica_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Melodica_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/MissileSound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).Pitch = -1f;
		MissileSound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/MoogleNoise", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		MoogleNoise = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Nocturne_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.65f;
		Nocturne_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Organ_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		Organ_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Otamatone_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		Otamatone_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Panflute_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.35f;
		Panflute_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Piano_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		Piano_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Pulse", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).Pitch = -1f;
		Pulse = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Rackett_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		Rackett_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Saxophone_Sound", 3, (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		Saxophone_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Shock", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).Pitch = -1f;
		Shock = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/SlideWhistle_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		SlideWhistle_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Sonar_Sound", (SoundType)0);
		((SoundStyle)(ref val)).MaxInstances = 0;
		Sonar_Sound = val;
		SousNoise = new SoundStyle("ThoriumMod/Sounds/Item/SousNoise", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/SteelDrum_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		SteelDrum_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/String_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		String_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/SunflareString_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).MaxInstances = 5;
		SunflareString_Sound = val;
		SuperGuitarNoise = new SoundStyle("ThoriumMod/Sounds/Item/SuperGuitarNoise", (SoundType)0);
		TambourineSound = new SoundStyle("ThoriumMod/Sounds/Item/TambourineSound", (SoundType)0);
		Trombone_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Trombone_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Trumpet_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		Trumpet_Sound = val;
		Tuba_Sound = new SoundStyle("ThoriumMod/Sounds/Item/Tuba_Sound", (SoundType)0);
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Vuvuzela_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		Vuvuzela_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/WoodenClaves_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.25f;
		WoodenClaves_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Whistle_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		Whistle_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/WindChimes_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		WindChimes_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/WineGlass_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		WineGlass_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Xylophone_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		Xylophone_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/Item/Zunpet_Sound", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.45f;
		Zunpet_Sound = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCHit/BeholderHit", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.7f;
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0f);
		BeholderHit = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCHit/DreamEaterHit", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0f);
		DreamEaterHit = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCHit/PatchWerkHit", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0.05f);
		PatchWerkHit = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCKilled/BeholderKill", (SoundType)0);
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0.2f);
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		BeholderKill = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCKilled/DreamEaterDeath", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).PitchRange = (-0.3f, 0.05f);
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		DreamEaterDeath = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCKilled/ImpaledDeath", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.8f;
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0.05f);
		ImpaledDeath = val;
		((SoundStyle)(ref val))._002Ector("ThoriumMod/Sounds/NPCKilled/PatchWerkDeath", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.9f;
		((SoundStyle)(ref val)).PitchRange = (-0.5f, 0.05f);
		PatchWerkDeath = val;
	}
}
