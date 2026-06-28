using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class CoinBagCopper : ModNPC
{
	protected float addSpeed;

	protected int dustType;

	protected float spawnMult = 1f;

	public bool Scared
	{
		get
		{
			return ((ModNPC)this).NPC.ai[0] != 0f;
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = (value ? 1 : 0);
		}
	}

	public float JumpCounter
	{
		get
		{
			return ((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public bool HighJump
	{
		get
		{
			return ((ModNPC)this).NPC.ai[1] != 0f;
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = (value ? 1 : 0);
		}
	}

	public float Stack
	{
		get
		{
			return ((ModNPC)this).NPC.ai[3];
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Sets.NeedsExpertScaling[((ModNPC)this).NPC.type] = true;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<EarthenGolem>()));
		Sets.ImmuneToRegularBuffs[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		dustType = 25;
		((Entity)((ModNPC)this).NPC).width = 24;
		((Entity)((ModNPC)this).NPC).height = 24;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.lifeMax = 60;
		((ModNPC)this).NPC.rarity = 2;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath3;
		((ModNPC)this).Banner = ModContent.NPCType<CoinBagCopper>();
		((ModNPC)this).BannerItem = ModContent.ItemType<CoinBagBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 40);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = -1;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		if (Main.hardMode)
		{
			((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * 0.75f);
		}
	}

	public override void FindFrame(int frameHeight)
	{
		if (!Scared)
		{
			((ModNPC)this).NPC.frameCounter = 0.0;
			((ModNPC)this).NPC.frame.Y = 0;
		}
		else
		{
			int frameDuration = 4;
			((ModNPC)this).NPC.frameCounter = Utils.Clamp<double>(((ModNPC)this).NPC.frameCounter + (double)((!(((Entity)((ModNPC)this).NPC).velocity.Y >= 0f)) ? 1 : (-1)), (double)((((Entity)((ModNPC)this).NPC).velocity.Y != 0f) ? (frameDuration * 2) : 0), (double)(frameDuration * 3));
			((ModNPC)this).NPC.frame.Y = frameHeight * ((int)((ModNPC)this).NPC.frameCounter / frameDuration + 1);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo))
		{
			return 0f;
		}
		return SpawnCondition.Cavern.Chance * 0.015f * spawnMult;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (Scared)
		{
			return null;
		}
		return false;
	}

	public override bool? CanFallThroughPlatforms()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target >= 0 && ((ModNPC)this).NPC.target < 255 && ((Entity)Main.player[((ModNPC)this).NPC.target]).Bottom.Y < ((Entity)((ModNPC)this).NPC).Top.Y)
		{
			return true;
		}
		return null;
	}

	public override void AI()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.ShowNameOnHover = Scared;
		if (!Scared)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			if (Main.netMode == 1)
			{
				return;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X != 0f || ((Entity)((ModNPC)this).NPC).velocity.Y < 0f || (double)((Entity)((ModNPC)this).NPC).velocity.Y > 0.3)
			{
				Scared = true;
				((ModNPC)this).NPC.netUpdate = true;
				return;
			}
			Rectangle scareZone = default(Rectangle);
			((Rectangle)(ref scareZone))._002Ector((int)((Entity)((ModNPC)this).NPC).position.X - 100, (int)((Entity)((ModNPC)this).NPC).position.Y - 100, ((Entity)((ModNPC)this).NPC).width + 200, ((Entity)((ModNPC)this).NPC).height + 200);
			if (((Rectangle)(ref scareZone)).Intersects(((Entity)Main.player[((ModNPC)this).NPC.target]).Hitbox) || ((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
			{
				Scared = true;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
		{
			JumpCounter++;
			int jumpDelay = (HighJump ? 20 : 12);
			if (JumpCounter < (float)jumpDelay)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.75f;
				return;
			}
			JumpCounter = 0f;
			((ModNPC)this).NPC.TargetClosest(true);
			int direction = -((Entity)((ModNPC)this).NPC).direction;
			if (direction == 0)
			{
				direction = -1;
			}
			((ModNPC)this).NPC.spriteDirection = direction;
			if (HighJump)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = (float)direction * (2f + addSpeed);
				((Entity)((ModNPC)this).NPC).velocity.Y = -6f;
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.X = (float)direction * (4f + addSpeed);
				((Entity)((ModNPC)this).NPC).velocity.Y = -3f;
			}
			HighJump = !HighJump;
			SoundEngine.PlaySound(ref SoundID.Coins, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			((ModNPC)this).NPC.netUpdate = true;
		}
		else if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X < 1f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
		}
		else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X > -1f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.DoubleJump, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 214, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 5; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, dustType, 0f, -2f, 0, default(Color), 1.2f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 214, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
		Stack += ((HitInfo)(ref hit)).Damage;
		if (((ModNPC)this).NPC.life < 0)
		{
			Stack += ((ModNPC)this).NPC.life;
		}
		float threshold = (float)((ModNPC)this).NPC.lifeMax * 0.1f;
		if (!(Stack >= threshold))
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.CoinPickup, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		while (Stack >= threshold)
		{
			if (Main.netMode != 1)
			{
				DropCoins();
			}
			Stack -= threshold;
		}
	}

	protected virtual void DropCoins()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Item.NewItem(((Entity)((ModNPC)this).NPC).GetSource_FromThis((string)null), ((Entity)((ModNPC)this).NPC).Hitbox, 71, Main.rand.Next(20, 41), false, 0, false, false);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AncientDrachma>(), 25, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3102, 10, 1, 1));
	}
}
