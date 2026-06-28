using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class HorrificCharger : ModNPC
{
	public int counter;

	public float pulse;

	public bool pulseBack;

	public override void SetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[252];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<TheInnocent>()));
	}

	public override void SetDefaults()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 125;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 5;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((Entity)((ModNPC)this).NPC).width = 40;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1.1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 3, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<HorrificChargerBanner>();
		((ModNPC)this).AnimationType = 252;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheCorruption });
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		if (((ModNPC)this).NPC.ai[2] >= 240f)
		{
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/HorrificCharger_Effect", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, drawColor * (0.6f - pulse), ((ModNPC)this).NPC.rotation, new Vector2(25f, 20f), 1.1f + pulse, effects, 0f);
		}
		return true;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((Entity)player).position.Y - 150f > ((Entity)((ModNPC)this).NPC).position.Y)
		{
			((ModNPC)this).NPC.directionY = 1;
		}
		else
		{
			((ModNPC)this).NPC.directionY = -1;
		}
		if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -2f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.4f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.4f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.08f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -2f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 4f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.08f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 2f;
			}
		}
		if (((ModNPC)this).NPC.directionY == -1 && (double)((Entity)((ModNPC)this).NPC).velocity.Y > -1.5)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.08f;
			if ((double)((Entity)((ModNPC)this).NPC).velocity.Y < -1.5)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -1.5f;
			}
		}
		else if (((ModNPC)this).NPC.directionY == 1 && (double)((Entity)((ModNPC)this).NPC).velocity.Y < 1.5)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.08f;
			if ((double)((Entity)((ModNPC)this).NPC).velocity.Y > 1.5)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 1.5f;
			}
		}
		((ModNPC)this).NPC.rotation = 0.025f * ((Entity)((ModNPC)this).NPC).velocity.X;
		if (pulseBack)
		{
			pulse -= 0.02f;
			if (pulse <= 0f)
			{
				pulseBack = false;
			}
		}
		else
		{
			pulse += 0.02f;
			if (pulse >= 0.4f)
			{
				pulseBack = true;
			}
		}
		if (((ModNPC)this).NPC.confused)
		{
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((ModNPC)this).NPC.ai[2] >= 300f)
		{
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 9f;
			((ModNPC)this).NPC.netUpdate = true;
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] >= 240f)
		{
			((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).Center.X);
			((ModNPC)this).NPC.knockBackResist = 0f;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
		}
		else
		{
			((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)((ModNPC)this).NPC).velocity.X > 0f);
			((ModNPC)this).NPC.knockBackResist = 0.5f;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.BelowSurface(spawnInfo) || !Main.hardMode || !spawnInfo.Player.ZoneCorrupt || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		return 0.15f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("HorrificChargerGore1").Type, 1.1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(68, 3, 1, 1));
	}
}
