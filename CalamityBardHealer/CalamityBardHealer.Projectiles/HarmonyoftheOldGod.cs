using System;
using System.Collections.Generic;
using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class HarmonyoftheOldGod : ModProjectile
{
	private static List<int> noteVariant = new List<int>();

	private static List<Vector2> notePosClient = new List<Vector2>();

	private static Vector2 textureSize = new Vector2(0f, 0f);

	public override string GlowTexture => "CalamityBardHealer/Items/HarmonyoftheOldGod";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityHunt");
	}

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || !(player.HeldItem.ModItem is global::CalamityBardHealer.Items.HarmonyoftheOldGod))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (player.itemTime > 0)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 1f;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		player.compositeBackArm.enabled = true;
		float sine = (float)Math.Sin((float)player.itemAnimation / (float)player.itemAnimationMax * ((float)Math.PI * 2f));
		player.compositeFrontArm.rotation = (-(float)Math.PI / 4f - sine * ((float)Math.PI / 4f) * 0.5f) * (float)((Entity)player).direction + player.itemRotation * 0.15f;
		((ModProjectile)this).Projectile.rotation = (float)Math.Sin((float)player.itemAnimation / (float)player.itemAnimationMax * (float)Math.PI) * ((float)Math.PI / 4f) * 0.2f * (float)((Entity)player).direction + player.itemRotation * 0.25f;
		player.compositeBackArm.rotation = player.itemRotation * 0.2f - (float)Math.PI / 2f * (float)((Entity)player).direction;
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)((sine < -0.5f) ? 2 : ((sine < 0f) ? 3 : 0));
		player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
		if (((Entity)player).whoAmI != Main.myPlayer || notePosClient == null || notePosClient.Count == 0)
		{
			return;
		}
		List<Vector2> notePosClientClone = notePosClient;
		for (int h = 0; h < notePosClientClone.Count; h++)
		{
			if (Utils.NextBool(Main.rand, 50) || notePosClientClone[h].X - 1f <= 0f)
			{
				Vector2 staffOffset = notePosClientClone[h];
				sine = (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) + (float)Math.PI / 20f * staffOffset.X);
				float colorHsl = sine + MathHelper.ToRadians(staffOffset.X + (float)Main.screenWidth / textureSize.Y * 2f + staffOffset.Y);
				staffOffset.Y *= textureSize.X / 4f;
				staffOffset.Y += sine * 6f;
				staffOffset.X *= textureSize.Y / 4f;
				staffOffset.X += Main.screenWidth / 2;
				staffOffset += Main.screenPosition;
				int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), staffOffset, Utils.NextVector2Circular(Main.rand, 9f, 1f) - Vector2.UnitY, ModContent.ProjectileType<GodNote>(), player.GetWeaponDamage(player.HeldItem, false), player.GetWeaponKnockback(player.HeldItem), ((Entity)player).whoAmI, colorHsl / (float)Math.PI, (float)noteVariant[h], 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				for (int g = 0; g < 10; g++)
				{
					ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)17, new ParticleOrchestraSettings
					{
						PositionInWorld = staffOffset,
						MovementVector = Utils.NextVector2Circular(Main.rand, (float)g, (float)g),
						UniqueInfoPiece = (byte)(Main.rgbToHsl(Main.hslToRgb(colorHsl / (float)Math.PI % 1f, 1f, 0.5f, byte.MaxValue)).X * 255f)
					}, (int?)null);
				}
				notePosClient.RemoveAt(h);
				noteVariant.RemoveAt(h);
			}
			else
			{
				notePosClient[h] -= Vector2.UnitX;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		SpriteEffects spriteEffects = (SpriteEffects)(((Entity)player).direction < 0);
		if (player.gravDir < 0f)
		{
			spriteEffects = (SpriteEffects)(spriteEffects | 2);
		}
		Main.EntitySpriteDraw(texture, player.GetBackHandPosition(player.compositeBackArm.stretch, player.compositeBackArm.rotation) - Main.screenPosition, (Rectangle?)null, lightColor, player.itemRotation * 0.1f, new Vector2(((float)((Entity)player).direction < 0f) ? ((float)texture.Width - 12f) : 12f, (player.gravDir < 0f) ? ((float)texture.Height - 66f) : 66f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(((float)((Entity)player).direction < 0f) ? ((float)texture.Width - 10f) : 10f, (player.gravDir < 0f) ? ((float)texture.Height - 11f) : 11f), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
		textureSize = Utils.Size(texture);
		Vector2 staffPos = default(Vector2);
		((Vector2)(ref staffPos))._002Ector((float)Main.screenWidth / 2f, 16f);
		int width = Main.screenWidth / (int)textureSize.Y * 2;
		Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/G_ClefLarge", (AssetRequestMode)2);
		string[] notes = new string[4] { "WholeNote", "HalfNote", "QuarterNote", "EighthNote" };
		if (player.HeldItem.ModItem is global::CalamityBardHealer.Items.HarmonyoftheOldGod { shootClient: not false } modItem)
		{
			modItem.shootClient = false;
			notePosClient.Add(new Vector2((float)width, (float)Main.rand.Next(5)));
			noteVariant.Add(Main.rand.Next(notes.Length));
		}
		Vector2 staffOffset = default(Vector2);
		for (int i = -width; i <= width; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				float sine = Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) + (float)Math.PI / 20f * (float)i;
				Color val = Main.hslToRgb((sine + MathHelper.ToRadians((float)(i + width + j))) / (float)Math.PI % 1f, 1f, 0.5f, byte.MaxValue);
				((Color)(ref val)).A = 0;
				lightColor = val;
				((Vector2)(ref staffOffset))._002Ector((float)i * textureSize.Y / 4f, (float)Math.Sin(sine) * 6f + (float)j * textureSize.X / 4f);
				Main.EntitySpriteDraw(texture, staffPos + staffOffset, (Rectangle?)null, lightColor, (float)Math.PI / 2f + (float)Math.Cos(sine) * 0.06f, textureSize * 0.5f, new Vector2(0.3f, 1.8f), (SpriteEffects)0, 0f);
				if (i == -width + 2 && j == 2)
				{
					for (int k = 0; k < 7; k++)
					{
						Main.EntitySpriteDraw(glowTexture, staffPos + staffOffset + Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f / 3f * (float)(k - 1) + ((k > 3) ? ((float)Math.PI / 3f) : 0f) + sine), default(Vector2)) * MathHelper.Max((float)k, 1f), (Rectangle?)null, lightColor * ((k > 3) ? 0.15f : 0.45f), 0f, Utils.Size(glowTexture) * 0.5f, 1f, (SpriteEffects)0, 0f);
					}
				}
				List<Vector2> list = notePosClient;
				if (list == null || list.Count <= 0)
				{
					continue;
				}
				foreach (Vector2 v in notePosClient)
				{
					if (i == (int)v.X && j == (int)v.Y)
					{
						Texture2D noteTexture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/" + notes[noteVariant[notePosClient.IndexOf(v)]], (AssetRequestMode)2);
						for (int l = 0; l < 7; l++)
						{
							Main.EntitySpriteDraw(noteTexture, staffPos + staffOffset + Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f / 3f * (float)(l - 1) + ((l > 3) ? ((float)Math.PI / 3f) : 0f) + sine), default(Vector2)) * MathHelper.Max((float)l, 1f), (Rectangle?)null, lightColor * ((l > 3) ? 0.15f : 0.45f), 0f, Utils.Size(noteTexture) * 0.5f, 1f, (SpriteEffects)0, 0f);
						}
					}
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
