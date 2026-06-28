using System;
using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Projectiles;

public class DesertedDrugDeal : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Items/DesertedDrugDeal";

	public override string GlowTexture => "CalamityBardHealer/Projectiles/DesertedDrugDeal";

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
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
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 76;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
	}

	public override void AI()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || !(player.HeldItem.ModItem is global::CalamityBardHealer.Items.DesertedDrugDeal))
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
		int type = default(int);
		float speed = default(float);
		int Damage = default(int);
		float KnockBack = default(float);
		int usedAmmoItemId = default(int);
		if (!player.PickAmmo(player.HeldItem, ref type, ref speed, ref Damage, ref KnockBack, ref usedAmmoItemId, ((ModProjectile)this).Projectile.ai[1] != 9f) || ((ModProjectile)this).Projectile.ai[1] != 9f)
		{
			return;
		}
		float actualDamage = (float)player.GetWeaponDamage(player.HeldItem, false) + (float)player.GetWeaponDamage(player.HeldItem, false) * ((ModProjectile)this).Projectile.ai[0] / 40f;
		bool maxCharge = ((ModProjectile)this).Projectile.ai[0] >= 40f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			if (!maxCharge)
			{
				int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 16f, ((Entity)((ModProjectile)this).Projectile).velocity * 16f, ModContent.ProjectileType<SharkBloodInjection>(), (int)actualDamage, player.HeldItem.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				for (int i = -1; i <= 1; i++)
				{
					int p2 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 16f, Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Math.PI / 12f * (float)i), default(Vector2)) * 16f, ModContent.ProjectileType<SharkBloodInjection>(), (int)actualDamage, player.HeldItem.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		for (int j = 0; j < 9; j++)
		{
			ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)17, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
				MovementVector = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 16f + Utils.NextVector2Circular(Main.rand, 10f, 10f),
				UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Cyan).X * 255f)
			}, (int?)null);
		}
		SoundEngine.PlaySound(ref SoundID.Item68, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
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
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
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
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(new Vector2(8f * (float)((ModProjectile)this).Projectile.spriteDirection, 28f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)new Rectangle(2, 10, 2, 28), Color.White, ((ModProjectile)this).Projectile.rotation + pullTime * MathHelper.ToRadians(19.65389f) * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)(((ModProjectile)this).Projectile.spriteDirection + 1), 0f), ((ModProjectile)this).Projectile.scale * new Vector2(1f, 1f + Math.Abs(pullTime) * 0.08948f), spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(new Vector2(8f * (float)((ModProjectile)this).Projectile.spriteDirection, -28f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) - Main.screenPosition, (Rectangle?)new Rectangle(2, 38, 2, 28), Color.White, ((ModProjectile)this).Projectile.rotation - pullTime * MathHelper.ToRadians(19.65389f) * (float)((ModProjectile)this).Projectile.spriteDirection, new Vector2((float)(((ModProjectile)this).Projectile.spriteDirection + 1), 28f), ((ModProjectile)this).Projectile.scale * new Vector2(1f, 1f + Math.Abs(pullTime) * 0.08948f), spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 24, 10), lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f - ((player.gravDir == 1f) ? Vector2.Zero : (Vector2.UnitY * 66f)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(4, 0, 20, 76), lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f - ((((ModProjectile)this).Projectile.spriteDirection == 1) ? (Vector2.UnitX * 4f) : Vector2.Zero), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 66, 24, 10), lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f - ((player.gravDir == 1f) ? (Vector2.UnitY * 66f) : Vector2.Zero), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(250, 250, 250, 0), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		if (((ModProjectile)this).Projectile.ai[1] >= 10f)
		{
			Color glowColor = default(Color);
			Rectangle frame = default(Rectangle);
			Rectangle glowFrame = default(Rectangle);
			for (int i = 0; i < 2; i++)
			{
				Vector2 arrowPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * MathHelper.Lerp(10f, -2f, pullTime) * (float)((ModProjectile)this).Projectile.spriteDirection;
				((Color)(ref glowColor))._002Ector(250, 250, 250, 0);
				texture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/SharkBloodInjection", (AssetRequestMode)2);
				Texture2D glowTexture = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/SharkBloodInjection_Glow", (AssetRequestMode)2);
				((Rectangle)(ref frame))._002Ector(0, 0, texture.Width, texture.Height / 6);
				((Rectangle)(ref glowFrame))._002Ector(0, 0, glowTexture.Width, glowTexture.Height / 6);
				Vector2 origin = new Vector2((float)frame.Width, (float)frame.Height) / 2f;
				Vector2 glowOrigin = new Vector2((float)glowFrame.Width, (float)glowFrame.Height) / 2f;
				if (((ModProjectile)this).Projectile.ai[0] >= 30f)
				{
					float tilt = (float)Math.PI / 4f * (((ModProjectile)this).Projectile.ai[0] - 30f) / 60f;
					Vector2 arrowOffset = -Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 12f * (float)((ModProjectile)this).Projectile.spriteDirection + Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.rotation + tilt), default(Vector2)) * 12f * (float)((ModProjectile)this).Projectile.spriteDirection;
					Main.EntitySpriteDraw(texture, arrowPos + arrowOffset - Main.screenPosition, (Rectangle?)frame, lightColor * ((((ModProjectile)this).Projectile.ai[0] - 30f) / 20f), ((ModProjectile)this).Projectile.rotation + tilt, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
					Main.EntitySpriteDraw(glowTexture, arrowPos + arrowOffset - Main.screenPosition, (Rectangle?)glowFrame, glowColor * ((((ModProjectile)this).Projectile.ai[0] - 30f) / 20f), ((ModProjectile)this).Projectile.rotation + tilt, glowOrigin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
					arrowOffset = -Utils.RotatedBy(Vector2.UnitX, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 12f * (float)((ModProjectile)this).Projectile.spriteDirection + Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.rotation - tilt), default(Vector2)) * 12f * (float)((ModProjectile)this).Projectile.spriteDirection;
					Main.EntitySpriteDraw(texture, arrowPos + arrowOffset - Main.screenPosition, (Rectangle?)frame, lightColor * ((((ModProjectile)this).Projectile.ai[0] - 30f) / 20f), ((ModProjectile)this).Projectile.rotation - tilt, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
					Main.EntitySpriteDraw(glowTexture, arrowPos + arrowOffset - Main.screenPosition, (Rectangle?)glowFrame, glowColor * ((((ModProjectile)this).Projectile.ai[0] - 30f) / 20f), ((ModProjectile)this).Projectile.rotation - tilt, glowOrigin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
				}
				Main.EntitySpriteDraw(texture, arrowPos - Main.screenPosition, (Rectangle?)frame, lightColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
				Main.EntitySpriteDraw(glowTexture, arrowPos - Main.screenPosition, (Rectangle?)glowFrame, glowColor, ((ModProjectile)this).Projectile.rotation, glowOrigin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_174", (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[1] < 10f && ((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			for (int j = 0; j < 2; j++)
			{
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * MathHelper.Lerp(24f, 10f, ((ModProjectile)this).Projectile.ai[1] / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection - Main.screenPosition, (Rectangle?)null, Color.Aquamarine * (((ModProjectile)this).Projectile.ai[1] / 10f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.5f, 0f, ((ModProjectile)this).Projectile.ai[1] / 10f) * new Vector2(0.75f, 1.5f), spriteEffects, 0f);
				if (((ModProjectile)this).Projectile.ai[0] >= 20f)
				{
					Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * MathHelper.Lerp(36f, 12f, ((ModProjectile)this).Projectile.ai[1] / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection - Main.screenPosition, (Rectangle?)null, Color.Cyan * (((ModProjectile)this).Projectile.ai[1] / 10f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.3f, 0f, ((ModProjectile)this).Projectile.ai[1] / 10f) * new Vector2(0.75f, 1.5f), spriteEffects, 0f);
				}
				if (((ModProjectile)this).Projectile.ai[0] >= 40f)
				{
					Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * MathHelper.Lerp(48f, 14f, ((ModProjectile)this).Projectile.ai[1] / 10f) * (float)((ModProjectile)this).Projectile.spriteDirection - Main.screenPosition, (Rectangle?)null, Color.Aquamarine * (((ModProjectile)this).Projectile.ai[1] / 10f), ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.2f, 0f, ((ModProjectile)this).Projectile.ai[1] / 10f) * new Vector2(0.75f, 1.5f), spriteEffects, 0f);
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
