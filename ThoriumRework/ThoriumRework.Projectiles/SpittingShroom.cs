using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class SpittingShroom : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.MinionTargettingFeature[((ModProjectile)this).Type] = true;
		Main.projFrames[((ModProjectile)this).Type] = 12;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).DrawOriginOffsetY = 2;
		((ModProjectile)this).DrawOffsetX = -15;
	}

	public override void AI()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		float maxRange = 840f;
		int target = -1;
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC npc = enumerator.Current;
			if (!npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
			{
				continue;
			}
			float d = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
			if (!(d >= maxRange))
			{
				float toTarget = Math.Abs(Utils.ToRotation(((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center));
				if (!(d > 80f) || !(toTarget > 0.47123894f) || !(toTarget < (float)Math.PI * 17f / 20f))
				{
					maxRange = d;
					target = ((Entity)npc).whoAmI;
				}
			}
		}
		((ModProjectile)this).Projectile.frame = 0;
		if (target == -1 && ((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			if (((ModProjectile)this).Projectile.ai[0] >= 18f && ((ModProjectile)this).Projectile.ai[0] <= 24f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[0] >= 42f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame += 2;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		if (maxRange < 80f && ((ModProjectile)this).Projectile.frame == 0 && ((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			if (((ModProjectile)this).Projectile.ai[2] < 24f && (((ModProjectile)this).Projectile.ai[2] += 1f) == 24f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<SpittingShroomSporeBurst>(), ((ModProjectile)this).Projectile.damage * 3, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			if (((ModProjectile)this).Projectile.ai[2] > 4f)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.frame += 7;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 8f)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 12f)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				projectile5.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 16f)
			{
				Projectile projectile6 = ((ModProjectile)this).Projectile;
				projectile6.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 18f)
			{
				Projectile projectile7 = ((ModProjectile)this).Projectile;
				projectile7.frame++;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			((ModProjectile)this).Projectile.ai[2] -= 1f;
			if (((ModProjectile)this).Projectile.ai[2] > 4f)
			{
				Projectile projectile8 = ((ModProjectile)this).Projectile;
				projectile8.frame += 7;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 8f)
			{
				Projectile projectile9 = ((ModProjectile)this).Projectile;
				projectile9.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 12f)
			{
				Projectile projectile10 = ((ModProjectile)this).Projectile;
				projectile10.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 16f)
			{
				Projectile projectile11 = ((ModProjectile)this).Projectile;
				projectile11.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 18f)
			{
				Projectile projectile12 = ((ModProjectile)this).Projectile;
				projectile12.frame++;
			}
		}
		else if ((target > -1 && ((ModProjectile)this).Projectile.frame == 0) || ((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			Vector2 targetPos = ((target > -1) ? ((Entity)Main.npc[target]).Center : (((Entity)((ModProjectile)this).Projectile).Center + new Vector2((float)(((Entity)((ModProjectile)this).Projectile).direction * 7), 4f)));
			if ((((ModProjectile)this).Projectile.ai[1] += 1f) > 36f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 6f)
			{
				Projectile projectile13 = ((ModProjectile)this).Projectile;
				projectile13.frame += 3;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 12f)
			{
				Projectile projectile14 = ((ModProjectile)this).Projectile;
				projectile14.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 18f)
			{
				Projectile projectile15 = ((ModProjectile)this).Projectile;
				projectile15.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 32f)
			{
				Projectile projectile16 = ((ModProjectile)this).Projectile;
				projectile16.frame++;
			}
			if (((ModProjectile)this).Projectile.ai[1] == 6f)
			{
				((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(targetPos.X - ((Entity)((ModProjectile)this).Projectile).Center.X);
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			if (((ModProjectile)this).Projectile.ai[1] == 18f)
			{
				SoundEngine.PlaySound(ref SoundID.Item63, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			if (((ModProjectile)this).Projectile.ai[1] == 20f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + new Vector2((float)((Entity)((ModProjectile)this).Projectile).direction * 6f, 4f), Vector2.Normalize(targetPos - new Vector2((float)((Entity)((ModProjectile)this).Projectile).direction * 6f, 4f) - ((Entity)((ModProjectile)this).Projectile).Center) * 16f, ModContent.ProjectileType<SpittingShroomSpore>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else if ((((ModProjectile)this).Projectile.ai[0] += 1f) > 48f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		if (((ModProjectile)this).Projectile.ai[2] > 20f)
		{
			((ModProjectile)this).DrawOriginOffsetY = Main.rand.Next(3) + 2;
			Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Bottom + new Vector2((float)(6 * ((ModProjectile)this).Projectile.spriteDirection - 4), (float)(-8 + ((ModProjectile)this).DrawOriginOffsetY)), 0, 0, 103, 0f, 0f, 50, default(Color), ((ModProjectile)this).Projectile.scale)].velocity = -new Vector2((float)((ModProjectile)this).Projectile.spriteDirection, 1f);
		}
		else if (((ModProjectile)this).DrawOriginOffsetY > 2)
		{
			int drawOriginOffsetY = ((ModProjectile)this).DrawOriginOffsetY;
			((ModProjectile)this).DrawOriginOffsetY = drawOriginOffsetY - 1;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.3f;
		Projectile projectile17 = ((ModProjectile)this).Projectile;
		((Entity)projectile17).velocity = ((Entity)projectile17).velocity * 0.97f;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 15; i++)
		{
			Main.dust[Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 41, 0f, 0f, 150, default(Color), 2f)].noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}
}
