using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossBuriedChampion;

namespace ThoriumRework.Projectiles;

public class ChampionShield : ModProjectile
{
	public override string Texture => "ThoriumRework/NPCs/BuriedChampion_Shield";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().champ;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 420;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parent = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		bool b = default(bool);
		int num;
		if (parent != null)
		{
			Entity entity = parent.Entity;
			NPC npc = (NPC)(object)((entity is NPC) ? entity : null);
			Mod Calamity = default(Mod);
			if (npc != null && npc.ModNPC is BuriedChampion && ModLoader.TryGetMod("CalamityMod", ref Calamity))
			{
				object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
				if (obj is bool)
				{
					b = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
				goto IL_006a;
			}
		}
		num = 0;
		goto IL_006a;
		IL_006a:
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.extraUpdates++;
		}
	}

	public override bool PreAI()
	{
		if (((ModProjectile)this).Projectile.ai[0] >= 0f && ((ModProjectile)this).Projectile.scale != Main.npc[(int)((ModProjectile)this).Projectile.ai[0]].scale)
		{
			((ModProjectile)this).Projectile.scale = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]].scale;
			((Entity)((ModProjectile)this).Projectile).width = (int)(((ModProjectile)this).Projectile.scale * (float)((Entity)((ModProjectile)this).Projectile).width);
			((Entity)((ModProjectile)this).Projectile).height = (int)(((ModProjectile)this).Projectile.scale * (float)((Entity)((ModProjectile)this).Projectile).height);
		}
		return true;
	}

	public override void AI()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == -1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
			if (!Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.tileCollide = true;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 10f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
			}
			return;
		}
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
		Vector2 shieldHand = ((Entity)npc).Center - Utils.ToRotationVector2(npc.rotation) * 12f * (float)((Entity)npc).direction * npc.scale;
		if (npc.ai[0] == 5f)
		{
			npc.ai[0] = -1f;
		}
		else if (((Entity)((ModProjectile)this).Projectile).Distance(shieldHand) > 800f || ((ModProjectile)this).Projectile.timeLeft <= 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(shieldHand - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			if (((Entity)((ModProjectile)this).Projectile).Distance(shieldHand) > ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length())
			{
				((ModProjectile)this).Projectile.timeLeft = 2;
			}
			else
			{
				npc.ai[3] = -30f;
				npc.netUpdate = true;
				SoundEngine.PlaySound(ref SoundID.Grab, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.Kill();
			}
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		else if (!Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
		{
			((ModProjectile)this).Projectile.tileCollide = true;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)13, new ParticleOrchestraSettings
		{
			PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2CircularEdge(Main.rand, 3f, 3f),
			MovementVector = Vector2.Zero
		}, (int?)Main.myPlayer);
		Mod FargoSouls = default(Mod);
		ModBuff debuff = default(ModBuff);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }) && FargoSouls.TryFind<ModBuff>("StunnedBuff", ref debuff))
		{
			target.AddBuff(debuff.Type, 180, true, false);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)13, new ParticleOrchestraSettings
		{
			PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2CircularEdge(Main.rand, 3f, 3f),
			MovementVector = Vector2.Zero
		}, (int?)Main.myPlayer);
		SoundEngine.PlaySound(ref SoundID.NPCHit4, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int k = ((((ModProjectile)this).Projectile.ai[0] != -1f) ? (((ModProjectile)this).Projectile.oldPos.Length - 1) : 0); k >= 0; k--)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, Color.Lerp(lightColor, Color.Transparent, (float)Math.Sqrt((float)k / (float)((ModProjectile)this).Projectile.oldPos.Length)) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), ((ModProjectile)this).Projectile.oldRot[k] + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		return false;
	}
}
