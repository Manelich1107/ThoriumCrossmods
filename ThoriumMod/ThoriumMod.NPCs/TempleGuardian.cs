using System.Collections.Generic;
using System.IO;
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
using ThoriumMod.Items.Misc;

namespace ThoriumMod.NPCs;

public class TempleGuardian : ModNPC
{
	public byte blast;

	public int offSetX;

	public int offSetY = 4;

	public int counter;

	public float stallValue;

	public float desiredRotation;

	public Vector2 origVelocity = Vector2.Zero;

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(blast);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		blast = reader.ReadByte();
	}

	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<SunPriestess>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][70] = true;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 38;
		((Entity)((ModNPC)this).NPC).height = 38;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 400;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath37;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 6, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SunPriestessBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).NPC.aiStyle = -1;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawPos = default(Vector2);
		((Vector2)(ref drawPos))._002Ector((float)(15 + offSetX), (float)(13 + offSetY));
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/TempleGuardian_Effect", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, drawColor, 0f, drawPos, 1f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/TempleGuardian_Effect2", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, new Color(255, 255, 255, 50) * 0.8f, 0f, drawPos, 1f, (SpriteEffects)0, 0f);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheTemple });
	}

	public override void AI()
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((ModNPC)this).NPC.ai[0] == 0f)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.directionY = 1;
			((ModNPC)this).NPC.ai[0] = 1f;
		}
		float num281 = 1.5f - stallValue;
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			if (((ModNPC)this).NPC.collideY)
			{
				((ModNPC)this).NPC.ai[0] = 2f;
			}
			if (!((ModNPC)this).NPC.collideY && ((ModNPC)this).NPC.ai[0] == 2f)
			{
				((Entity)((ModNPC)this).NPC).direction = -((Entity)((ModNPC)this).NPC).direction;
				((ModNPC)this).NPC.ai[1] = 1f;
				((ModNPC)this).NPC.ai[0] = 1f;
			}
			if (((ModNPC)this).NPC.collideX)
			{
				((ModNPC)this).NPC.directionY = -((ModNPC)this).NPC.directionY;
				((ModNPC)this).NPC.ai[1] = 1f;
			}
		}
		else
		{
			if (((ModNPC)this).NPC.collideX)
			{
				((ModNPC)this).NPC.ai[0] = 2f;
			}
			if (!((ModNPC)this).NPC.collideX && ((ModNPC)this).NPC.ai[0] == 2f)
			{
				((ModNPC)this).NPC.directionY = -((ModNPC)this).NPC.directionY;
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[0] = 1f;
			}
			if (((ModNPC)this).NPC.collideY)
			{
				((Entity)((ModNPC)this).NPC).direction = -((Entity)((ModNPC)this).NPC).direction;
				((ModNPC)this).NPC.ai[1] = 0f;
			}
		}
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 122500f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			if (origVelocity == Vector2.Zero)
			{
				origVelocity = ((Entity)((ModNPC)this).NPC).velocity;
			}
			if (stallValue < 1.5f)
			{
				stallValue += 0.05f;
			}
		}
		else
		{
			stallValue = 0f;
			if (origVelocity != Vector2.Zero)
			{
				((Entity)((ModNPC)this).NPC).velocity = origVelocity;
				origVelocity = Vector2.Zero;
			}
		}
		if (stallValue < 1.5f)
		{
			int direction = ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 1 : (-1));
			NPC nPC = ((ModNPC)this).NPC;
			nPC.rotation += 0.02f * (float)direction;
			((ModNPC)this).NPC.noGravity = false;
			((Entity)((ModNPC)this).NPC).velocity.X = num281 * (float)((Entity)((ModNPC)this).NPC).direction;
			((Entity)((ModNPC)this).NPC).velocity.Y = num281 * (float)((ModNPC)this).NPC.directionY;
		}
		else
		{
			((ModNPC)this).NPC.noGravity = true;
			((Entity)((ModNPC)this).NPC).velocity = Vector2.Zero;
		}
		float num282 = (float)(270 - Main.mouseTextColor) / 400f;
		Lighting.AddLight((int)(((Entity)((ModNPC)this).NPC).position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2)) / 16, (int)(((Entity)((ModNPC)this).NPC).position.Y + (float)(((Entity)((ModNPC)this).NPC).height / 2)) / 16, 0.5f, 0.25f + num282, 0.25f);
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 55, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 0.75f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TempleGuardianGore1").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity * 0.85f, ((ModType)this).Mod.Find<ModGore>("TempleGuardianGore2").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 55, (float)hit.HitDirection, -1f, 125, default(Color), 0.5f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DownedPlantera downedPlantera = new DownedPlantera();
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, ModContent.ItemType<SolarPebble>(), 2, 1, 2, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 2766, 7, 1, 3, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 1293, 50, 1, 1, 1));
	}
}
