using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace RagnarokMod.Core;

[Autoload(/*Could not decode attribute arguments.*/)]
public sealed class RagnarokShaders : ModSystem
{
	private const string ShaderPath = "Effects/";

	internal const string Prefix = "RagnarokMod:";

	public static Asset<Effect> AphelionSmear { get; private set; }

	public static Asset<Effect> AphelionSun { get; private set; }

	public static Asset<Effect> AphelionNovaCore { get; private set; }

	public static Asset<Effect> AphelionNovaRing { get; private set; }

	private Asset<Effect> LoadShader(string name)
	{
		return ((ModType)this).Mod.Assets.Request<Effect>("Effects/" + name, (AssetRequestMode)1);
	}

	private static void RegisterMiscShader(Asset<Effect> shader, string passName, string registrationName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		GameShaders.Misc["RagnarokMod:" + registrationName] = new MiscShaderData(shader, passName);
	}

	public override void PostSetupContent()
	{
		if (Main.netMode != 2)
		{
			AphelionSmear = LoadShader("AphelionSmear");
			AphelionSun = LoadShader("AphelionSun");
			AphelionNovaCore = LoadShader("AphelionNovaCore");
			AphelionNovaRing = LoadShader("AphelionNovaRing");
		}
	}

	public override void Unload()
	{
		AphelionSmear = null;
		AphelionSun = null;
		AphelionNovaCore = null;
		AphelionNovaRing = null;
	}
}
