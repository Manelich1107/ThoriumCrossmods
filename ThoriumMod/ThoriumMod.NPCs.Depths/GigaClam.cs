using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs.Depths;

public class GigaClam : ModNPC
{
	public bool shift;

	private const int WhitePearlChanceOutOf100 = 25;

	private const int BlackPearlChanceOutOf100 = 10;

	private const int PinkPearlChanceOutOf100 = 5;

	private const int PearlChoiceAISlot = 1;

	public ref float Timer => ref ((ModNPC)this).NPC.ai[0];

	public int PearlChoice
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[1] - 1;
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value + 1;
		}
	}

	public bool HasDecidedPearl => PearlChoice > -1;

	public bool HasPearl => PearlChoice > 0;

	public int Counter
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 3;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 62;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 125;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit41;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 1, 35);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GigaClamBanner>();
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.frame.Y = Counter * frameHeight;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (HasPearl)
		{
			string texturePath = ((ModNPC)this).Texture + "_Effect";
			texturePath = ((PearlChoice == 4414) ? (texturePath + "3") : ((PearlChoice != 4413) ? (texturePath + "1") : (texturePath + "2")));
			Texture2D texture = ModContent.Request<Texture2D>(texturePath, (AssetRequestMode)2).Value;
			Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
			Vector2 drawOrigin = Utils.Size(((ModNPC)this).NPC.frame) / 2f + new Vector2(0f, 4f);
			spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.8f, ((ModNPC)this).NPC.rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		if (Timer >= 180f)
		{
			Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
			Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
			Vector2 drawOrigin = Utils.Size(((ModNPC)this).NPC.frame) / 2f + new Vector2(0f, 4f);
			spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, drawColor * 0.5f, 0f - ((ModNPC)this).NPC.rotation, drawOrigin, 1.1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 1 && !HasDecidedPearl)
		{
			PearlChoice = 0;
			int pearlChance = Main.rand.Next(100) + 1;
			if (pearlChance < 5)
			{
				PearlChoice = 4414;
			}
			else if (pearlChance < 10)
			{
				PearlChoice = 4413;
			}
			else if (pearlChance < 25)
			{
				PearlChoice = 4412;
			}
			((ModNPC)this).NPC.netUpdate = true;
		}
		Timer += 1f;
		if (Timer >= 22f && Counter > 1)
		{
			Counter = 1;
		}
		if (Timer >= 30f)
		{
			Counter = 0;
		}
		if (Timer >= 180f)
		{
			if (shift)
			{
				NPC nPC = ((ModNPC)this).NPC;
				nPC.rotation += 0.1f;
				if (((ModNPC)this).NPC.rotation > 0.2f)
				{
					shift = false;
				}
			}
			else
			{
				NPC nPC2 = ((ModNPC)this).NPC;
				nPC2.rotation -= 0.1f;
				if (((ModNPC)this).NPC.rotation < -0.2f)
				{
					shift = true;
				}
			}
		}
		if (Timer >= 232f)
		{
			Counter = 1;
			((ModNPC)this).NPC.rotation = 0f;
		}
		if (Timer >= 240f)
		{
			Counter = 2;
			if (Main.netMode != 1)
			{
				IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, -2f, ModContent.ProjectileType<HostilePearl>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0.7f, -2f, ModContent.ProjectileType<HostilePearl>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -0.7f, -2f, ModContent.ProjectileType<HostilePearl>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			for (int k = 0; k < 15; k++)
			{
				Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X - 12f, ((Entity)((ModNPC)this).NPC).Center.Y - 12f), 20, 20, 16, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1.65f);
				obj.noGravity = true;
				obj.noLight = true;
			}
			SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			Timer = 0f;
			((ModNPC)this).NPC.netUpdate = true;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.6f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ClamGore2").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ClamGore1").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)hit.HitDirection, -1f, 0, default(Color), 0.8f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.SequentialRules(1, (IItemDropRule[])(object)new IItemDropRule[3]
		{
			AddPearlLoot(npcLoot, 4414, 5),
			AddPearlLoot(npcLoot, 4413, 10),
			AddPearlLoot(npcLoot, 4412, 25)
		}));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<NanoClamCane>(), 20, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BubbleTea>(), 30, 1, 1));
	}

	private static IItemDropRule AddPearlLoot(NPCLoot npcLoot, int itemID, int numerator)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		LeadingConditionRule pearlDropRule = new LeadingConditionRule((IItemDropRuleCondition)new IsUsingSpecificAIValues(1, (float)(itemID + 1)));
		Chains.OnSuccess((IItemDropRule)(object)pearlDropRule, ItemDropRule.Common(itemID, 1, 1, 1), true);
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)pearlDropRule);
		return ItemDropRule.ByCondition((IItemDropRuleCondition)new NeverTrue(), itemID, 100, 1, 1, numerator);
	}
}
