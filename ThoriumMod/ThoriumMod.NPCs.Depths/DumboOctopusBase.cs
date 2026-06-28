using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;

namespace ThoriumMod.NPCs.Depths;

public abstract class DumboOctopusBase : ModNPC
{
	public int counter;

	public static HashSet<int> IsRegularVariant { get; private set; }

	public override void Load()
	{
		if (IsRegularVariant == null)
		{
			IsRegularVariant = new HashSet<int>();
		}
	}

	public override void Unload()
	{
		IsRegularVariant = null;
	}

	public sealed override void SetStaticDefaults()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Main.npcCatchable[((ModNPC)this).NPC.type] = true;
		Sets.CountsAsCritter[((ModNPC)this).NPC.type] = true;
		Sets.ShimmerTransformToNPC[((ModNPC)this).Type] = 677;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, -12f);
		value.PortraitPositionYOverride = -6f;
		value.Velocity = 1f;
		value.IsWet = true;
		nPCBestiaryDrawOffset[type] = value;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((Entity)((ModNPC)this).NPC).width = 20;
		((Entity)((ModNPC)this).NPC).height = 10;
		((ModNPC)this).NPC.aiStyle = 118;
		((ModNPC)this).NPC.npcSlots = 0.25f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AIType = 626;
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void FindFrame(int frameHeight)
	{
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 8.0)
			{
				counter++;
				if (counter >= 5)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else
		{
			counter = 0;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
		SafeFindFrame();
	}

	public virtual void SafeFindFrame()
	{
	}

	public sealed override void AI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2 && ((Entity)((ModNPC)this).NPC).wet && Utils.NextBool(Main.rand, 500))
		{
			SoundStyle val = SoundID.SplashWeak;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.2f);
			SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
		}
		((ModNPC)this).NPC.spriteDirection = ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 1 : (-1));
		SafeAI();
	}

	public virtual void SafeAI()
	{
	}
}
