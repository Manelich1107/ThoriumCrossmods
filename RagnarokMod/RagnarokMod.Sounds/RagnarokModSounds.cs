using Terraria.Audio;

namespace RagnarokMod.Sounds;

public static class RagnarokModSounds
{
	public const string PathPfx = "RagnarokMod/Sounds";

	public static readonly SoundStyle TSC;

	public static readonly SoundStyle TSL;

	public static readonly SoundStyle TSS;

	public static readonly SoundStyle HookLaunch;

	public static readonly SoundStyle HookRetract;

	public static readonly SoundStyle none;

	public static readonly SoundStyle Red;

	public static readonly SoundStyle Blue;

	public static readonly SoundStyle PurpleCharge;

	public static readonly SoundStyle PurpleExplode;

	public static readonly SoundStyle bonk;

	public static readonly SoundStyle calamitybell;

	public static readonly SoundStyle Steampipes;

	public static readonly SoundStyle RadioDemon;

	public static readonly SoundStyle scourgesfrets;

	public static readonly SoundStyle corroslimebass;

	public static readonly SoundStyle crimslimeoboe;

	public static readonly SoundStyle stringsofoblivion;

	public static readonly SoundStyle devourersine;

	public static readonly SoundStyle shredder;

	public static readonly SoundStyle stellarriff;

	public static readonly SoundStyle dragonforce;

	public static readonly SoundStyle toxicwaves;

	public static readonly SoundStyle castanetRhythm;

	public static readonly SoundStyle castanetClick;

	public static readonly SoundStyle fretsriff;

	public static readonly SoundStyle devourerriff;

	public static readonly SoundStyle HiveMindRiff;

	public static readonly SoundStyle shredderriff;

	public static readonly SoundStyle aureusriff;

	public static readonly SoundStyle rotjdriff;

	public static readonly SoundStyle slimeriff;

	public static readonly SoundStyle calcloneriff;

	public static readonly SoundStyle ToxicWisdomRiff;

	public static readonly SoundStyle InfestationRiff;

	public static readonly SoundStyle nfl;

	public static readonly SoundStyle lavachicken;

	public static readonly SoundStyle cortisol;

	public static readonly SoundStyle crabrave;

	public static readonly SoundStyle meow;

	public static readonly SoundStyle outro;

	public static readonly SoundStyle sans;

	public static readonly SoundStyle tycoon;

	public static readonly SoundStyle worldrevolving;

	public static readonly SoundStyle rickroll;

	public static readonly SoundStyle werehog;

	public static readonly SoundStyle slide;

	public static readonly SoundStyle pizza;

	public static readonly SoundStyle driftveil;

	public static readonly SoundStyle malo;

	public static readonly SoundStyle giorno;

	public static readonly SoundStyle slaughter;

	public static readonly SoundStyle coconut;

	public static readonly SoundStyle cheese;

	public static readonly SoundStyle piggies;

	public static readonly SoundStyle coda;

	public static readonly SoundStyle whisper;

	public static readonly SoundStyle homer;

	public static readonly SoundStyle surprise;

	public static readonly SoundStyle numberone;

	public static readonly SoundStyle gas;

	public static readonly SoundStyle rockefeller;

	public static readonly SoundStyle nineties;

	public static readonly SoundStyle scatman;

	public static readonly SoundStyle oiia;

	public static readonly SoundStyle alia;

	public static readonly SoundStyle badapple;

	public static readonly SoundStyle delirious;

	public static readonly SoundStyle kingdom;

	public static readonly SoundStyle hollowpurple;

	public static readonly SoundStyle shrine;

	public static readonly SoundStyle tf2;

	static RagnarokModSounds()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = default(SoundStyle);
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/TSC", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		TSC = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/TSL", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		TSL = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/TSS", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		TSS = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/HookLaunch", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		HookLaunch = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/HookRetract", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		HookRetract = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/empty", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		none = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Red", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		Red = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Blue", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		Blue = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/PurpleCharge", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		PurpleCharge = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/PurpleExplode", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		PurpleExplode = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/bonk", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		bonk = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/CalamityBell", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		calamitybell = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Steampipes", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		Steampipes = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/radiodemon", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		RadioDemon = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/scourgesfrets", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		scourgesfrets = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/corroslimebass", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		corroslimebass = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/crimslimeoboe", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		crimslimeoboe = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/stringsofoblivion", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		stringsofoblivion = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/devourersine", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)1;
		devourersine = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/shredder", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		shredder = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/stellarriff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		stellarriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/dragonforce", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.2f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		dragonforce = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/toxicwaves", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.5f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		toxicwaves = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/fungalcastanetsrhythm", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		castanetRhythm = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/fungalcastanetclick", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.75f;
		((SoundStyle)(ref val)).MaxInstances = 0;
		castanetClick = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/fretsriff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		fretsriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/devourerriff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		devourerriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/HiveMindRiff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		HiveMindRiff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/shredderriff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.4f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		shredderriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/aureusriff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		aureusriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/rotjdriff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		rotjdriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/SlimeRiff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		slimeriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/CalamitasCloneRiff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		calcloneriff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/ToxicWisdomRiff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.6f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		ToxicWisdomRiff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/InfestationRiff", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 0.9f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		InfestationRiff = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/nfl", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		nfl = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/lavachicken", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		lavachicken = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/cortisol", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		cortisol = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/crabrave", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		crabrave = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/meow", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		meow = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/outro", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		outro = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/sans", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		sans = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/tycoon", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		tycoon = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/worldrevolving", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		worldrevolving = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/rickroll", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		rickroll = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/werehog", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		werehog = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/slide", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		slide = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/pizza", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		pizza = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/driftveil", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		driftveil = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/malo", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		malo = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/giorno", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		giorno = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/slaughter", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		slaughter = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/coconut", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		coconut = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/cheese", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		cheese = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/piggies", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		piggies = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/coda", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		coda = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/whisper", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		whisper = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/homer", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		homer = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/surprise", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		surprise = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/numberone", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		numberone = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/gas", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		gas = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/rockefeller", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		rockefeller = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/nineties", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		nineties = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/scatman", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		scatman = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/oiia", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		oiia = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/alia", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		alia = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/badapple", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		badapple = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/delirious", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		delirious = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/kingdom", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		kingdom = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/hollowpurple", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		hollowpurple = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/shrine", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		shrine = val;
		((SoundStyle)(ref val))._002Ector("RagnarokMod/Sounds/Music/Riffs/Memes/tf2", (SoundType)0);
		((SoundStyle)(ref val)).Volume = 1f;
		((SoundStyle)(ref val)).MaxInstances = 1;
		((SoundStyle)(ref val)).SoundLimitBehavior = (SoundLimitBehavior)0;
		tf2 = val;
	}
}
