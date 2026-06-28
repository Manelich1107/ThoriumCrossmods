using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumRework.Projectiles;

public class ChampionsTrifectaShot : ModProjectile
{
	public override string Texture => "ThoriumMod/Items/BossBuriedChampion/ChampionsTrifectaShot";

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
	}

	public override void AI()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || !(player.HeldItem.ModItem is ChampionsTrifectaShot))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[1] < 10f && ((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
			player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
			player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
		}
		else if (player.channel || (((ModProjectile)this).Projectile.ai[1] >= 10f && ((ModProjectile)this).Projectile.ai[0] < 10f))
		{
			if (((ModProjectile)this).Projectile.ai[1] < 10f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				((ModProjectile)this).Projectile.ai[1] = 10f;
			}
			else
			{
				((ModProjectile)this).Projectile.ai[0] += player.GetWeaponAttackSpeed(player.HeldItem);
			}
		}
		else if (!player.channel)
		{
			if (player.HeldItem.holdStyle != 8 && ((ModProjectile)this).Projectile.ai[0] == 0f && ((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				((ModProjectile)this).Projectile.ai[1] -= 1f;
			}
			else if (((ModProjectile)this).Projectile.ai[1] <= 0f)
			{
				((ModProjectile)this).Projectile.ai[0] -= player.GetWeaponAttackSpeed(player.HeldItem) * 6f;
			}
		}
		((ModProjectile)this).Projectile.ai[0] = MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0], 0f, 50f);
		float pullTime = (float)Math.Sqrt(MathHelper.Min(((ModProjectile)this).Projectile.ai[0] / 20f, 1f));
		Vector2 shootSpeed = ((Entity)((ModProjectile)this).Projectile).velocity * MathHelper.Lerp(1f, 4f, pullTime);
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)player).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		player.itemRotation = (((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)((ModProjectile)this).Projectile).direction));
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)((pullTime > 0.9f) ? 2 : ((pullTime > 0.4f) ? 3 : 0)), ((ModProjectile)this).Projectile.rotation * player.gravDir - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 2f));
		player.SetCompositeArmBack(true, (CompositeArmStretchAmount)0, ((ModProjectile)this).Projectile.rotation * 1.15f * player.gravDir - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 2f));
		((Entity)((ModProjectile)this).Projectile).position = new Vector2(((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - (float)(((ModProjectile)this).Projectile.spriteDirection * 2), player.MountedCenter.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) - new Vector2(2f, (float)(((player.bodyFrame.Y >= player.bodyFrame.Height * 7 && player.bodyFrame.Y <= player.bodyFrame.Height * 9) || (player.bodyFrame.Y >= player.bodyFrame.Height * 14 && player.bodyFrame.Y <= player.bodyFrame.Height * 16)) ? 4 : 2)) * player.Directions + Utils.RotatedBy(new Vector2((float)(((ModProjectile)this).Projectile.spriteDirection * 24), player.gravDir * 2f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2));
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		int boostType = -1;
		float speed = default(float);
		int Damage = default(int);
		float KnockBack = default(float);
		int usedAmmoItemId = default(int);
		if (player.PickAmmo(player.HeldItem, ref player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter, ref speed, ref Damage, ref KnockBack, ref usedAmmoItemId, ((ModProjectile)this).Projectile.ai[1] != 9f) && ((ModProjectile)this).Projectile.ai[1] == 9f)
		{
			float actualDamage = (float)Damage + (float)Damage * ((ModProjectile)this).Projectile.ai[0] / 40f * 1.5f;
			float num = ((ModProjectile)this).Projectile.localAI[2];
			if (num != 1f)
			{
				if (num != 2f)
				{
					if (num == 3f)
					{
						player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = ModContent.ProjectileType<ChampionsTrifectaShotPro3>();
						KnockBack /= 2f;
					}
				}
				else
				{
					player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = ModContent.ProjectileType<ChampionsTrifectaShotPro2>();
					shootSpeed *= 1.25f;
				}
			}
			else
			{
				player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = ModContent.ProjectileType<ChampionsTrifectaShotPro>();
				actualDamage *= 1.25f;
			}
			bool num2 = ((ModProjectile)this).Projectile.ai[0] >= 40f;
			if (num2 && (((ModProjectile)this).Projectile.localAI[0] += 1f) > 5f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 0f;
				((ModProjectile)this).Projectile.localAI[1] += 1f;
			}
			if (num2)
			{
				_ = ((ModProjectile)this).Projectile.localAI[0] > 3f;
			}
			else
				_ = 0;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				int p = Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(player.HeldItem, usedAmmoItemId, (string)null), ((Entity)((ModProjectile)this).Projectile).Center - shootSpeed * 4f + Vector2.Normalize(shootSpeed) * 16f, shootSpeed * 4f, player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter, (int)actualDamage, KnockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.localAI[2] = (player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = 0);
			SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 42.5f)
		{
			switch (player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter)
			{
			case 172:
				PlayerHelper.GetThoriumPlayer(player).itemChampionsTrifectaShotCounter = 0;
				break;
			case 225:
			case 282:
			case 474:
				PlayerHelper.GetThoriumPlayer(player).itemChampionsTrifectaShotCounter = 1;
				break;
			case 2:
			case 41:
				PlayerHelper.GetThoriumPlayer(player).itemChampionsTrifectaShotCounter = 2;
				break;
			}
			switch (boostType = PlayerHelper.GetThoriumPlayer(player).itemChampionsTrifectaShotCounter)
			{
			case 0:
				player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = ModContent.ProjectileType<ChampionsTrifectaShotPro>();
				break;
			case 1:
				player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = ModContent.ProjectileType<ChampionsTrifectaShotPro2>();
				break;
			case 2:
				player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = ModContent.ProjectileType<ChampionsTrifectaShotPro3>();
				break;
			}
			if (((ModProjectile)this).Projectile.localAI[2] == 0f)
			{
				ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
				if (++thoriumPlayer.itemChampionsTrifectaShotCounter > 2)
				{
					PlayerHelper.GetThoriumPlayer(player).itemChampionsTrifectaShotCounter = 0;
				}
			}
			((ModProjectile)this).Projectile.localAI[2] = (float)boostType + 1f;
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[2] = 0f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != 1);
		if (player.gravDir == -1f)
		{
			spriteEffects = (SpriteEffects)(spriteEffects | 2);
		}
		float pullTime = (float)Math.Sqrt(MathHelper.Min(((ModProjectile)this).Projectile.ai[0] / 20f, 1f));
		if (((ModProjectile)this).Projectile.ai[1] < 10f)
		{
			pullTime *= (((ModProjectile)this).Projectile.ai[1] - 5f) / 5f;
			pullTime *= Math.Abs(pullTime);
			if (((ModProjectile)this).Projectile.ai[1] < 5f)
			{
				pullTime *= 0.25f;
			}
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(new Vector2(12f * (float)((ModProjectile)this).Projectile.spriteDirection, 19f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)new Rectangle(2, 8, 2, 19), lightColor, ((ModProjectile)this).Projectile.rotation + pullTime * MathHelper.ToRadians(22.8337f) * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)(((ModProjectile)this).Projectile.spriteDirection + 1), 0f), ((ModProjectile)this).Projectile.scale * new Vector2(1f, 1f + Math.Abs(pullTime) * 0.08948f), spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(new Vector2(12f * (float)((ModProjectile)this).Projectile.spriteDirection, -19f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)new Rectangle(2, 27, 2, 19), lightColor, ((ModProjectile)this).Projectile.rotation - pullTime * MathHelper.ToRadians(22.8337f) * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)(((ModProjectile)this).Projectile.spriteDirection + 1), 19f), ((ModProjectile)this).Projectile.scale * new Vector2(1f, 1f + Math.Abs(pullTime) * 0.08948f), spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 32, 8), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(16f, (float)((player.gravDir != 1f) ? (-19) : 27)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(4, 8, 28, 38), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(14 - ((ModProjectile)this).Projectile.spriteDirection * 2), 19f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 46, 32, 8), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(16f, (float)((player.gravDir == 1f) ? (-19) : 27)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Color val;
		if (player.HeldItem.ModItem is ChampionsTrifectaShot && player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter > 0 && ((ModProjectile)this).Projectile.ai[1] >= 10f)
		{
			Projectile projectile = ContentSamples.ProjectilesByType[player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter];
			Main.instance.LoadProjectile(projectile.type);
			projectile.alpha = 0;
			texture = TextureAssets.Projectile[projectile.type].Value;
			int frames = 1;
			if (Main.projFrames[projectile.type] > 1)
			{
				frames = Main.projFrames[projectile.type];
			}
			Color arrowColor = projectile.GetAlpha(lightColor);
			val = projectile.GetAlpha(lightColor);
			if (((Color)(ref val)).Equals(Color.Transparent))
			{
				arrowColor = lightColor;
			}
			int glowAmount = (int)(Math.Sin((float)Math.PI * (((ModProjectile)this).Projectile.ai[0] - 35f) / 15f) * 5.0);
			float glowTime = (float)Math.Sqrt(Math.Sqrt(MathHelper.Min(1f, (float)glowAmount / 5f)));
			if (((ModProjectile)this).Projectile.ai[0] >= 35f)
			{
				Color val2 = arrowColor;
				val = Color.Gold;
				((Color)(ref val)).A = 0;
				arrowColor = Color.Lerp(val2, val, glowTime);
			}
			else
			{
				glowAmount = 1;
			}
			if (glowAmount < 1)
			{
				glowAmount = 1;
			}
			for (int i = 0; i < glowAmount; i++)
			{
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * MathHelper.Lerp(10f, 18f, pullTime) * (float)((ModProjectile)this).Projectile.spriteDirection * projectile.scale - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture.Width, texture.Height / frames), arrowColor, (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection + ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width * 0.5f, (float)(texture.Height / frames)), projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != 1), 0f);
			}
		}
		texture = ModContent.Request<Texture2D>("Terraria/Images/Extra_174", (AssetRequestMode)2).Value;
		if (((ModProjectile)this).Projectile.ai[1] < 10f && ((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			for (int j = 0; j < 2; j++)
			{
				Texture2D obj = texture;
				Vector2 val3 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * MathHelper.Lerp(24f, 10f, ((ModProjectile)this).Projectile.ai[1] / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection - Main.screenPosition;
				val = Color.Gold;
				((Color)(ref val)).A = 0;
				Main.EntitySpriteDraw(obj, val3, (Rectangle?)null, val * (((ModProjectile)this).Projectile.ai[1] / 10f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.5f, 0f, ((ModProjectile)this).Projectile.ai[1] / 10f) * new Vector2(0.75f, 1.5f), spriteEffects, 0f);
				if (((ModProjectile)this).Projectile.ai[0] >= 20f)
				{
					Texture2D obj2 = texture;
					Vector2 val4 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * MathHelper.Lerp(36f, 12f, ((ModProjectile)this).Projectile.ai[1] / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection - Main.screenPosition;
					val = Color.Gold;
					((Color)(ref val)).A = 0;
					Main.EntitySpriteDraw(obj2, val4, (Rectangle?)null, val * (((ModProjectile)this).Projectile.ai[1] / 10f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.3f, 0f, ((ModProjectile)this).Projectile.ai[1] / 10f) * new Vector2(0.75f, 1.5f), spriteEffects, 0f);
				}
				if (((ModProjectile)this).Projectile.ai[0] >= 40f && ((ModProjectile)this).Projectile.localAI[0] > 3f)
				{
					Texture2D obj3 = texture;
					Vector2 val5 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * MathHelper.Lerp(48f, 14f, ((ModProjectile)this).Projectile.ai[1] / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection - Main.screenPosition;
					val = Color.Gold;
					((Color)(ref val)).A = 0;
					Main.EntitySpriteDraw(obj3, val5, (Rectangle?)null, val * (((ModProjectile)this).Projectile.ai[1] / 10f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.2f, 0f, ((ModProjectile)this).Projectile.ai[1] / 10f) * new Vector2(0.75f, 1.5f), spriteEffects, 0f);
				}
			}
		}
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
