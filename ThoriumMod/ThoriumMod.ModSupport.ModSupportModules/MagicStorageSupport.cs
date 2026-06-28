using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.NPCs.BossBoreanStrider;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.NPCs.BossFallenBeholder;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.NPCs.BossLich;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.NPCs.BossThePrimordials;
using ThoriumMod.NPCs.BossViscount;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class MagicStorageSupport : ModSupportModule
{
	public MagicStorageSupport()
		: base("MagicStorage")
	{
	}

	public override void PostSetupContent()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		RegisterShadowDiamondDrop(ModContent.NPCType<TheGrandThunderBird>());
		RegisterShadowDiamondDrop(ModContent.NPCType<QueenJellyfish>());
		RegisterShadowDiamondDrop(ModContent.NPCType<Viscount>());
		RegisterShadowDiamondDrop(ModContent.NPCType<GraniteEnergyStorm>());
		RegisterShadowDiamondDrop(ModContent.NPCType<BuriedChampion>());
		RegisterShadowDiamondDrop(ModContent.NPCType<StarScouter>());
		RegisterShadowDiamondDropDummy(ModContent.NPCType<BoreanStrider>());
		RegisterShadowDiamondDrop(ModContent.NPCType<BoreanStriderPopped>());
		RegisterShadowDiamondDropNormal(ModContent.NPCType<FallenBeholder>());
		RegisterShadowDiamondDrop(ModContent.NPCType<FallenBeholder2>());
		RegisterShadowDiamondDropNormal(ModContent.NPCType<Lich>());
		RegisterShadowDiamondDrop(ModContent.NPCType<LichHeadless>());
		RegisterShadowDiamondDropDummy(ModContent.NPCType<ForgottenOne>());
		RegisterShadowDiamondDropNormal(ModContent.NPCType<ForgottenOneCracked>());
		RegisterShadowDiamondDrop(ModContent.NPCType<ForgottenOneReleased>());
		IItemDropRule primordialsDropRule = GetShadowDiamondDropRule();
		IItemDropRule lastPrimordialRule = (IItemDropRule)new LeadingConditionRule((IItemDropRuleCondition)(object)new LastPrimordialDefeatedCondition());
		IItemDropRule notExpertRule = (IItemDropRule)new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		Chains.OnSuccess(lastPrimordialRule, notExpertRule, false);
		Chains.OnSuccess(notExpertRule, primordialsDropRule, false);
		SetShadowDiamondDropRule(ModContent.NPCType<Aquaius>(), lastPrimordialRule);
		SetShadowDiamondDropRule(ModContent.NPCType<Omnicide>(), lastPrimordialRule);
		SetShadowDiamondDropRule(ModContent.NPCType<SlagFury>(), lastPrimordialRule);
		RegisterShadowDiamondDrop(ModContent.NPCType<DreamEater>());
	}

	private IItemDropRule GetShadowDiamondDropRule(int normal = 1, int expert = -1)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		return (IItemDropRule)base.OtherMod.Call(new object[3] { "Get Shadow Diamond Drop Rule", normal, expert });
	}

	private void SetShadowDiamondDropRule(int npcType, IItemDropRule rule)
	{
		base.OtherMod.Call(new object[3] { "Set Shadow Diamond Drop Rule", npcType, rule });
	}

	private void RegisterShadowDiamondDrop(int npcType, int normal = 1, int expert = -1)
	{
		SetShadowDiamondDropRule(npcType, GetShadowDiamondDropRule(normal, expert));
	}

	private void RegisterShadowDiamondDropNormal(int npcType, int amount = 1)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		IItemDropRule diamondDropRule = GetShadowDiamondDropRule(amount);
		IItemDropRule notExpertRule = (IItemDropRule)new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		Chains.OnSuccess(notExpertRule, diamondDropRule, false);
		SetShadowDiamondDropRule(npcType, notExpertRule);
	}

	private void RegisterShadowDiamondDropDummy(int npcType, int amount = 1)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		IItemDropRule diamondDropRule = GetShadowDiamondDropRule(amount);
		IItemDropRule dummyRule = (IItemDropRule)new LeadingConditionRule((IItemDropRuleCondition)new NeverTrue());
		Chains.OnSuccess(dummyRule, diamondDropRule, false);
		SetShadowDiamondDropRule(npcType, dummyRule);
	}
}
