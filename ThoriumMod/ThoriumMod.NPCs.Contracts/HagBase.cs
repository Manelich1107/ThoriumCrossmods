using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs.Contracts;

public abstract class HagBase : ModNPC
{
	public bool displayAttackingFrame;

	public const int TeleportTimerMax = 650;

	public const int TeleportTimerInitial = 500;

	public const int AttackTimerMax = 180;

	public const int AttackTimerVisualThreshold = 150;

	public int TeleportTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = value;
		}
	}

	public int AttackTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	public int DestinationX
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

	public int DestinationY
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[3];
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = value;
		}
	}

	public virtual int TeleportAndDeathDust => -1;

	public virtual int AttackDust => -1;

	public virtual int HeadGore => -1;

	public virtual int DeathDustAlpha => 0;

	public virtual SoundStyle? AttackSound => null;

	public virtual Vector3 LightColor
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			Color transparent = Color.Transparent;
			return ((Color)(ref transparent)).ToVector3();
		}
	}

	public virtual void Shoot(IEntitySource source, Player player)
	{
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 3;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 230;
		((ModNPC)this).NPC.damage = 25;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.scale = 1f;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.rarity = 1;
		((ModNPC)this).NPC.npcSlots = 4f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0.35f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 50, 0);
	}

	public override void FindFrame(int frameHeight)
	{
		int frame = 0;
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			frame = 2;
		}
		else if (displayAttackingFrame)
		{
			frame = 1;
		}
		((ModNPC)this).NPC.frame.Y = frame * frameHeight;
	}

	public override void OnSpawn(IEntitySource source)
	{
		TeleportTimer = 500;
	}

	public override void AI()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead || !((Entity)Main.player[((ModNPC)this).NPC.target]).active)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, LightColor);
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.93f;
		if (((Entity)((ModNPC)this).NPC).velocity.X > -0.1f && ((Entity)((ModNPC)this).NPC).velocity.X < 0.1f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
		}
		if ((float)DestinationX != 0f && (float)DestinationY != 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (TeleportAndDeathDust > -1)
			{
				for (int i = 0; i < 50; i++)
				{
					int num76 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, TeleportAndDeathDust, 0f, 0f, 100, default(Color), 1.8f);
					Dust obj = Main.dust[num76];
					obj.velocity *= 3f;
					Main.dust[num76].noGravity = true;
				}
			}
			((Entity)((ModNPC)this).NPC).position.X = (float)DestinationX * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
			((Entity)((ModNPC)this).NPC).position.Y = (float)DestinationY * 16f - (float)((Entity)((ModNPC)this).NPC).height;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			DestinationX = 0;
			DestinationY = 0;
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (TeleportAndDeathDust > -1)
			{
				for (int j = 0; j < 50; j++)
				{
					int num85 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, TeleportAndDeathDust, 0f, 0f, 100, default(Color), 1.8f);
					Dust obj2 = Main.dust[num85];
					obj2.velocity *= 3f;
					Main.dust[num85].noGravity = true;
				}
			}
		}
		TeleportTimer++;
		if (TeleportTimer >= 650 && Main.netMode != 1)
		{
			TeleportTimer = 0;
			Point point = Utils.ToTileCoordinates(((Entity)Main.player[((ModNPC)this).NPC.target]).Center);
			Vector2 chosenTile = Vector2.Zero;
			if (((ModNPC)this).NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, point.X, point.Y, 20, 5, 1, false, false))
			{
				DestinationX = (int)chosenTile.X;
				DestinationY = (int)chosenTile.Y;
			}
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (!player.dead && ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 1000000f)
		{
			AttackTimer++;
			if (AttackTimer >= 150)
			{
				displayAttackingFrame = true;
			}
			if (AttackTimer == 150 && AttackDust > -1)
			{
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, AttackDust, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.4f);
				}
			}
			if (AttackTimer >= 180)
			{
				if (AttackSound.HasValue)
				{
					SoundStyle value = AttackSound.Value;
					SoundEngine.PlaySound(ref value, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				}
				if (Main.netMode != 1)
				{
					IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
					Shoot(source, player);
				}
				displayAttackingFrame = false;
				AttackTimer = 0;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else
		{
			displayAttackingFrame = false;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -3f, 0, default(Color), 1.5f);
			}
			if (TeleportAndDeathDust > -1)
			{
				for (int i = 0; i < 8; i++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, TeleportAndDeathDust, 2.5f * (float)hit.HitDirection, -2.5f, DeathDustAlpha, default(Color), 1f);
				}
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			if (HeadGore > -1)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, HeadGore, 1f);
			}
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("HagArmGore").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 100, default(Color), 0.75f);
			}
		}
	}
}
