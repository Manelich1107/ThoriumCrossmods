using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossMini;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossViscount;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class YABHBSupport : ModSupportModule
{
	public YABHBSupport()
		: base("FKBossHealthBar")
	{
	}

	public override bool IsLoadingEnabled(Mod mod)
	{
		return false;
	}

	public override void PostSetupContent()
	{
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			base.OtherMod.Call(new object[2]
			{
				"RegisterHealthBarMini",
				ModContent.NPCType<PatchWerk>()
			});
			base.OtherMod.Call(new object[2]
			{
				"RegisterHealthBarMini",
				ModContent.NPCType<CorpseBloom>()
			});
			base.OtherMod.Call(new object[2]
			{
				"RegisterHealthBarMini",
				ModContent.NPCType<Illusionist>()
			});
			base.OtherMod.Call(new object[1] { "hbStart" });
			base.OtherMod.Call(new object[5]
			{
				"hbSetTexture",
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GTBLeftBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GTBMidBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GTBRightBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GTBMidFill")
			});
			base.OtherMod.Call(new object[3] { "hbSetMidBarOffset", -32, 4 });
			base.OtherMod.Call(new object[3] { "hbSetBossHeadCentre", 46, 24 });
			base.OtherMod.Call(new object[2] { "hbSetFillDecoOffsetSmall", 10 });
			base.OtherMod.Call(new object[2]
			{
				"hbFinishSingle",
				ModContent.NPCType<TheGrandThunderBird>()
			});
			base.OtherMod.Call(new object[1] { "hbStart" });
			base.OtherMod.Call(new object[5]
			{
				"hbSetTexture",
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/QJLeftBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/QJMidBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/QJRightBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/QJMidFill")
			});
			base.OtherMod.Call(new object[3] { "hbSetMidBarOffset", -32, 8 });
			base.OtherMod.Call(new object[3] { "hbSetBossHeadCentre", 36, 28 });
			base.OtherMod.Call(new object[2] { "hbSetFillDecoOffsetSmall", 10 });
			base.OtherMod.Call(new object[2]
			{
				"hbFinishSingle",
				ModContent.NPCType<QueenJellyfish>()
			});
			base.OtherMod.Call(new object[1] { "hbStart" });
			base.OtherMod.Call(new object[5]
			{
				"hbSetTexture",
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/ViscountLeftBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/ViscountMidBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/ViscountRightBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/ViscountMidFill")
			});
			base.OtherMod.Call(new object[3] { "hbSetMidBarOffset", -24, 12 });
			base.OtherMod.Call(new object[3] { "hbSetBossHeadCentre", 20, 34 });
			base.OtherMod.Call(new object[2] { "hbSetFillDecoOffsetSmall", 10 });
			base.OtherMod.Call(new object[4]
			{
				"hbSetColours",
				(object)new Color(231, 48, 43),
				(object)new Color(231, 48, 43),
				(object)new Color(231, 48, 43)
			});
			base.OtherMod.Call(new object[2]
			{
				"hbFinishSingle",
				ModContent.NPCType<Viscount>()
			});
			base.OtherMod.Call(new object[1] { "hbStart" });
			base.OtherMod.Call(new object[5]
			{
				"hbSetTexture",
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GESLeftBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GESMidBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GESRightBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/GESMidFill")
			});
			base.OtherMod.Call(new object[3] { "hbSetMidBarOffset", -30, 6 });
			base.OtherMod.Call(new object[3] { "hbSetBossHeadCentre", 46, 30 });
			base.OtherMod.Call(new object[2] { "hbSetFillDecoOffsetSmall", 10 });
			base.OtherMod.Call(new object[2] { "hbLoopMidBar", true });
			base.OtherMod.Call(new object[2]
			{
				"hbFinishSingle",
				ModContent.NPCType<GraniteEnergyStorm>()
			});
			base.OtherMod.Call(new object[1] { "hbStart" });
			base.OtherMod.Call(new object[5]
			{
				"hbSetTexture",
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/BCLeftBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/BCMidBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/BCRightBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/BCMidFill")
			});
			base.OtherMod.Call(new object[3] { "hbSetMidBarOffset", -30, 0 });
			base.OtherMod.Call(new object[3] { "hbSetBossHeadCentre", 34, 22 });
			base.OtherMod.Call(new object[2] { "hbSetFillDecoOffsetSmall", 10 });
			base.OtherMod.Call(new object[2]
			{
				"hbFinishSingle",
				ModContent.NPCType<BuriedChampion>()
			});
			base.OtherMod.Call(new object[1] { "hbStart" });
			base.OtherMod.Call(new object[5]
			{
				"hbSetTexture",
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/SSLeftBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/SSMidBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/SSRightBar"),
				GetModTexture(((ModType)this).Mod, "ModSupport/ModSupportModules/YABHBBossHealthbars/SSMidFill")
			});
			base.OtherMod.Call(new object[3] { "hbSetMidBarOffset", -32, 6 });
			base.OtherMod.Call(new object[3] { "hbSetBossHeadCentre", 50, 26 });
			base.OtherMod.Call(new object[2] { "hbSetFillDecoOffsetSmall", 10 });
			base.OtherMod.Call(new object[2]
			{
				"hbFinishSingle",
				ModContent.NPCType<StarScouter>()
			});
		}
	}

	private static Texture2D GetModTexture(Mod mod, string path)
	{
		return mod.Assets.Request<Texture2D>(path, (AssetRequestMode)1).Value;
	}
}
