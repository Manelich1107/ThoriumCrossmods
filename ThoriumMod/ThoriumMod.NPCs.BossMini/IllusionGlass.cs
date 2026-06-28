using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossMini;

public class IllusionGlass : ModNPC
{
	public int timer;

	public float rotation;

	private bool despawnedFromTimer;

	public override void SetStaticDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 5;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.NeedsExpertScaling[((ModNPC)this).NPC.type] = true;
		Sets.ProjectileNPC[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.damage = 50;
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 26;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).DrawOffsetY = ((ModNPC)this).DrawOffsetY - 6f;
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * 0.75f;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		for (int k = 0; k < ((ModNPC)this).NPC.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModNPC)this).NPC.oldPos[k] - screenPos + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY + ((ModNPC)this).DrawOffsetY);
			Color color = drawColor * ((float)(((ModNPC)this).NPC.oldPos.Length - k) / (float)((ModNPC)this).NPC.oldPos.Length);
			spriteBatch.Draw(texture, drawPos, (Rectangle?)null, color * 0.2f, rotation, drawOrigin, ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(22, 300, true, false);
		}
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		NPC nPC = ((ModNPC)this).NPC;
		nPC.rotation += ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.075f : (-0.075f));
		Vector2 targetPos = default(Vector2);
		((Vector2)(ref targetPos))._002Ector(((ModNPC)this).NPC.ai[0], ((ModNPC)this).NPC.ai[1]);
		if (((ModNPC)this).NPC.localAI[0] == 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item28, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			((ModNPC)this).NPC.localAI[0] = 1f;
		}
		timer++;
		if (timer % 5 == 0)
		{
			rotation = ((ModNPC)this).NPC.rotation;
		}
		if (timer < 2)
		{
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(targetPos) * 8f;
		}
		if (timer >= 180)
		{
			if (Main.netMode != 1)
			{
				((ModNPC)this).NPC.Despawn();
			}
			if (!despawnedFromTimer)
			{
				despawnedFromTimer = true;
				((ModNPC)this).NPC.HitEffect(0, 10.0, (bool?)null);
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			if (!despawnedFromTimer)
			{
				SoundEngine.PlaySound(ref SoundID.Item27, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			for (int u = 0; u < 10; u++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 255, default(Color), 1f);
				Main.dust[dust3].noGravity = true;
			}
		}
	}
}
