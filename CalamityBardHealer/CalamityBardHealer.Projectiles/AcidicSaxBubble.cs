using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class AcidicSaxBubble : BardProjectile
{
	public float counter;

	public float counter2;

	public int killCounter;

	public override string Texture => "CalamityMod/Projectiles/Magic/AcidicSaxBubble";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 7;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(ModLoader.GetMod("CalamityMod").Find<ModProjectile>("AcidicSaxBubble").Type);
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame > Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			if (counter >= 120f)
			{
				counter = 0f;
				Vector2 mistRandDirection = Vector2.Normalize(Utils.NextVector2Circular(Main.rand, 100f, 100f)) * (float)Main.rand.Next(50, 401) * 0.01f;
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
				int num = ModContent.ProjectileType<AcidicSaxMist>();
				StatModifier totalDamage = Main.player[((ModProjectile)this).Projectile.owner].GetTotalDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
				Projectile.NewProjectile(source_FromThis, center, mistRandDirection, num, (int)((StatModifier)(ref totalDamage)).ApplyTo(32f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				counter += 1f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 6f)
			{
				if (((ModProjectile)this).Projectile.alpha > 0)
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					projectile3.alpha -= 20;
				}
				if (((ModProjectile)this).Projectile.alpha < 80)
				{
					((ModProjectile)this).Projectile.alpha = 80;
				}
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 45f)
			{
				((ModProjectile)this).Projectile.ai[1] = 45f;
				if (counter2 < 1f)
				{
					counter2 += 0.002f;
					Projectile projectile4 = ((ModProjectile)this).Projectile;
					projectile4.scale += 0.002f;
					((Entity)((ModProjectile)this).Projectile).width = (int)(30f * ((ModProjectile)this).Projectile.scale);
					((Entity)((ModProjectile)this).Projectile).height = (int)(30f * ((ModProjectile)this).Projectile.scale);
				}
				else
				{
					((Entity)((ModProjectile)this).Projectile).width = 60;
					((Entity)((ModProjectile)this).Projectile).height = 60;
				}
				if (((Entity)((ModProjectile)this).Projectile).wet)
				{
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.98f;
					}
					if (((Entity)((ModProjectile)this).Projectile).velocity.Y > -1f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - 0.2f;
					}
				}
				else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > -2f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - 0.05f;
				}
			}
			killCounter++;
			if (killCounter >= 200)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			return;
		}
		int timeLeft = 15;
		bool killProj = false;
		bool spawnDust = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		if (((ModProjectile)this).Projectile.localAI[0] % 30f == 0f)
		{
			spawnDust = true;
		}
		int npcIndex = (int)((ModProjectile)this).Projectile.ai[1];
		NPC npc = Main.npc[npcIndex];
		if (((ModProjectile)this).Projectile.localAI[0] >= (float)(60 * timeLeft))
		{
			killProj = true;
		}
		else if (!CalamityUtils.WithinBounds(npcIndex, Main.maxNPCs))
		{
			killProj = true;
		}
		else if (((Entity)npc).active && !npc.dontTakeDamage)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
			((ModProjectile)this).Projectile.gfxOffY = npc.gfxOffY;
			if (spawnDust)
			{
				npc.HitEffect(0, 1.0, (bool?)null);
			}
		}
		else
		{
			killProj = true;
		}
		if (killProj)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Rectangle myRect = ((Entity)((ModProjectile)this).Projectile).Hitbox;
		int maxStick = 3;
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		for (int npcIndex = 0; npcIndex < Main.maxNPCs; npcIndex++)
		{
			NPC npc = Main.npc[npcIndex];
			if (!((Entity)npc).active || npc.dontTakeDamage || ((!((ModProjectile)this).Projectile.friendly || (npc.friendly && (npc.type != 22 || ((ModProjectile)this).Projectile.owner >= 255 || !player.killGuide) && (npc.type != 54 || ((ModProjectile)this).Projectile.owner >= 255 || !player.killClothier))) && (!((ModProjectile)this).Projectile.hostile || !npc.friendly || npc.dontTakeDamageFromHostiles)) || (((ModProjectile)this).Projectile.owner >= 0 && npc.immune[((ModProjectile)this).Projectile.owner] != 0 && ((ModProjectile)this).Projectile.maxPenetrate != 1) || (!npc.noTileCollide && ((ModProjectile)this).Projectile.ownerHitCheck))
			{
				continue;
			}
			bool stickingToNPC;
			if (npc.type == 414)
			{
				Rectangle rect = ((Entity)npc).Hitbox;
				int crawltipedeHitboxMod = 8;
				rect.X -= crawltipedeHitboxMod;
				rect.Y -= crawltipedeHitboxMod;
				rect.Width += crawltipedeHitboxMod * 2;
				rect.Height += crawltipedeHitboxMod * 2;
				stickingToNPC = ((ModProjectile)this).Projectile.Colliding(myRect, rect);
			}
			else
			{
				stickingToNPC = ((ModProjectile)this).Projectile.Colliding(myRect, ((Entity)npc).Hitbox);
			}
			if (!stickingToNPC)
			{
				continue;
			}
			if (npc.reflectsProjectiles && ((ModProjectile)this).Projectile.CanBeReflected())
			{
				npc.ReflectProjectile(((ModProjectile)this).Projectile);
				break;
			}
			((ModProjectile)this).Projectile.ai[0] = 1f;
			((ModProjectile)this).Projectile.ai[1] = npcIndex;
			((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			((ModProjectile)this).Projectile.netUpdate = true;
			Point[] array2 = (Point[])(object)new Point[maxStick];
			int projCount = 0;
			for (int projIndex = 0; projIndex < Main.maxProjectiles; projIndex++)
			{
				Projectile proj = Main.projectile[projIndex];
				if (projIndex != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)proj).active && proj.owner == Main.myPlayer && proj.type == ((ModProjectile)this).Projectile.type && proj.ai[0] == 1f && proj.ai[1] == (float)npcIndex)
				{
					array2[projCount++] = new Point(projIndex, proj.timeLeft);
					if (projCount >= array2.Length)
					{
						break;
					}
				}
			}
			if (projCount < array2.Length)
			{
				continue;
			}
			int stuckProjAmt = 0;
			for (int i = 1; i < array2.Length; i++)
			{
				if (array2[i].Y < array2[stuckProjAmt].Y)
				{
					stuckProjAmt = i;
				}
				Main.projectile[array2[stuckProjAmt].X].Kill();
			}
		}
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			return false;
		}
		return ((ModProjectile)this).CanDamage();
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
		{
			((Rectangle)(ref targetHitbox)).Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
		}
		return null;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.spriteBatch.Draw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("Irradiated").Type, 180, false);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 64);
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		SoundEngine.PlaySound(ref SoundID.Item54, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 25; i++)
		{
			int toxicDust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 75, 0f, 0f, 0, default(Color), 1f);
			Main.dust[toxicDust].position = (Main.dust[toxicDust].position + ((Entity)((ModProjectile)this).Projectile).position) / 2f;
			Main.dust[toxicDust].velocity = new Vector2((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
			((Vector2)(ref Main.dust[toxicDust].velocity)).Normalize();
			Dust obj = Main.dust[toxicDust];
			obj.velocity *= (float)Main.rand.Next(1, 30) * 0.1f;
			Main.dust[toxicDust].alpha = ((ModProjectile)this).Projectile.alpha;
		}
		((ModProjectile)this).Projectile.maxPenetrate = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.Damage();
	}
}
