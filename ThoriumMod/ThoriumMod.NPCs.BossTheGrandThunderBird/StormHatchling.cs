using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossTheGrandThunderBird;

[LegacyName(new string[] { "Hatchling" })]
public class StormHatchling : ModNPC
{
	private bool playedSound;

	public override void SetStaticDefaults()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[61];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<TheGrandThunderBird>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 20;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 2;
		((ModNPC)this).NPC.knockBackResist = 0.8f;
		((Entity)((ModNPC)this).NPC).width = 32;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.netAlways = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AnimationType = 61;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<TheGrandThunderBird>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Desert });
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		if (((ModNPC)this).NPC.ai[0] == 1f)
		{
			int offSet = ((((ModNPC)this).NPC.spriteDirection == 1) ? 6 : 12);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, Color.White, ((ModNPC)this).NPC.rotation, new Vector2((float)offSet, -16f), 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier);
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		if (!playedSound)
		{
			playedSound = true;
			SoundEngine.PlaySound(ref SoundID.NPCHit1, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.25f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 87, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.75f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 125, default(Color), 1f);
			}
		}
	}

	public override bool PreKill()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.ai[0] == 1f)
		{
			Item.NewItem(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 58, 1, false, 0, false, false);
		}
		return false;
	}
}
