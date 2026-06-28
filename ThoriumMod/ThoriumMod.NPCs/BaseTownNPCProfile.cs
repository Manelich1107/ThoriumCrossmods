using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs;

public sealed class BaseTownNPCProfile : ITownNPCProfile
{
	public string PathToBaseTexture { get; init; }

	private Func<NPC, Asset<Texture2D>> GetAltTextureOverride { get; init; }

	/// <summary>
	/// Specifies the base texture path used for the NPC, uses it to fetch possible head and alt textures
	/// </summary>
	/// <param name="path">Base texture path</param>
	/// <param name="getAltTextureOverride">Override and return null if it has no altTextures (i.e. party)</param>
	public BaseTownNPCProfile(string path, Func<NPC, Asset<Texture2D>> getAltTextureOverride = null)
	{
		PathToBaseTexture = path;
		GetAltTextureOverride = getAltTextureOverride;
	}

	public int RollVariation()
	{
		return 0;
	}

	public string GetNameForVariant(NPC npc)
	{
		return npc.getNewNPCName();
	}

	public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
	{
		string path = PathToBaseTexture;
		if (npc.IsABestiaryIconDummy && !npc.ForcePartyHatOn)
		{
			return ModContent.Request<Texture2D>(path, (AssetRequestMode)2);
		}
		if (GetAltTextureOverride == null)
		{
			if (npc.altTexture == 1)
			{
				return ModContent.Request<Texture2D>(path + "_Party", (AssetRequestMode)2);
			}
		}
		else
		{
			Asset<Texture2D> ret = GetAltTextureOverride(npc);
			if (ret != null)
			{
				return ret;
			}
		}
		return ModContent.Request<Texture2D>(path, (AssetRequestMode)2);
	}

	public int GetHeadTextureIndex(NPC npc)
	{
		return ModContent.GetModHeadSlot(PathToBaseTexture + "_Head");
	}
}
