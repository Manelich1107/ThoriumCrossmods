using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Projectiles;

public class Oneirophobia : ModProjectile
{
	private float scaleMultiplier;

	private float startPoint;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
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
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.extraUpdates = 9;
		((ModProjectile)this).Projectile.ArmorPenetration = 150;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1048: Unknown result type (might be due to invalid IL or missing references)
		//IL_1079: Unknown result type (might be due to invalid IL or missing references)
		//IL_1400: Unknown result type (might be due to invalid IL or missing references)
		//IL_1405: Unknown result type (might be due to invalid IL or missing references)
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1411: Unknown result type (might be due to invalid IL or missing references)
		//IL_1416: Unknown result type (might be due to invalid IL or missing references)
		//IL_1422: Unknown result type (might be due to invalid IL or missing references)
		//IL_1427: Unknown result type (might be due to invalid IL or missing references)
		//IL_142b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_1228: Unknown result type (might be due to invalid IL or missing references)
		//IL_124b: Unknown result type (might be due to invalid IL or missing references)
		//IL_125b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1149: Unknown result type (might be due to invalid IL or missing references)
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_158c: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1515: Unknown result type (might be due to invalid IL or missing references)
		//IL_1520: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_149d: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1883: Unknown result type (might be due to invalid IL or missing references)
		//IL_144b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1306: Unknown result type (might be due to invalid IL or missing references)
		//IL_130b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1315: Unknown result type (might be due to invalid IL or missing references)
		//IL_133b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1341: Unknown result type (might be due to invalid IL or missing references)
		//IL_1346: Unknown result type (might be due to invalid IL or missing references)
		//IL_134b: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1719: Unknown result type (might be due to invalid IL or missing references)
		//IL_1723: Expected O, but got Unknown
		//IL_1758: Unknown result type (might be due to invalid IL or missing references)
		//IL_1763: Unknown result type (might be due to invalid IL or missing references)
		//IL_1774: Unknown result type (might be due to invalid IL or missing references)
		//IL_177f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1610: Unknown result type (might be due to invalid IL or missing references)
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_1632: Unknown result type (might be due to invalid IL or missing references)
		//IL_1653: Unknown result type (might be due to invalid IL or missing references)
		//IL_1659: Unknown result type (might be due to invalid IL or missing references)
		//IL_165b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1666: Unknown result type (might be due to invalid IL or missing references)
		//IL_166b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1676: Unknown result type (might be due to invalid IL or missing references)
		//IL_167b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1685: Unknown result type (might be due to invalid IL or missing references)
		//IL_1469: Unknown result type (might be due to invalid IL or missing references)
		//IL_146e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1484: Unknown result type (might be due to invalid IL or missing references)
		//IL_1489: Unknown result type (might be due to invalid IL or missing references)
		//IL_199a: Unknown result type (might be due to invalid IL or missing references)
		//IL_19aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_182a: Unknown result type (might be due to invalid IL or missing references)
		if (startPoint == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] *= ((ModProjectile)this).Projectile.MaxUpdates;
			startPoint = ((ModProjectile)this).Projectile.ai[1];
		}
		float swingTime = 0f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		scaleMultiplier = ((ModProjectile)this).Projectile.scale * player.GetAdjustedItemScale(player.HeldItem);
		if (((ModProjectile)this).Projectile.ai[1] <= 0f || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
			player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.compositeFrontArm.enabled = true;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			}
			swingTime = MathHelper.Clamp(((ModProjectile)this).Projectile.ai[1] / startPoint, 0f, 1f);
		}
		float num = ((ModProjectile)this).Projectile.ai[0];
		if (num != 0f)
		{
			Vector2 val2;
			if (num != 1f)
			{
				SoundStyle val3 = default(SoundStyle);
				if (num != 2f)
				{
					if (num != 3f)
					{
						if (num != 4f)
						{
							if (num != 5f)
							{
								float swing = 0f;
								float armSwing = 0f;
							}
							else
							{
								if (((Entity)player).whoAmI == Main.myPlayer)
								{
									Vector2 whereToShoot = Main.MouseWorld;
									float maxAngle = (float)Math.PI;
									float mouseDir = Utils.ToRotation(whereToShoot - player.MountedCenter);
									Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
									while (enumerator.MoveNext())
									{
										NPC npc = enumerator.Current;
										if (npc.CanBeChasedBy((object)this, false) && Math.Abs(Utils.ToRotation(((Entity)player).DirectionTo(((Entity)npc).Center)) - mouseDir) < maxAngle)
										{
											maxAngle = Math.Abs(Utils.ToRotation(((Entity)player).DirectionTo(((Entity)npc).Center)) - mouseDir);
											whereToShoot = ((Entity)npc).Center;
										}
									}
									((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(whereToShoot - player.MountedCenter);
									NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
								}
								float swing;
								float armSwing;
								if (((ModProjectile)this).Projectile.ai[1] > startPoint * 0.6f)
								{
									if (((ModProjectile)this).Projectile.localAI[0] == 0f)
									{
										SoundEngine.PlaySound(ref SoundID.Item149, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
										((ModProjectile)this).Projectile.localAI[0] += 1f;
									}
									swingTime = (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.6f) * 2.5f;
									swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
									swing = MathHelper.ToRadians(120f) * (float)((Entity)player).direction * swingTime + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
									armSwing = (float)Math.PI / 2f * (float)((Entity)player).direction * swingTime + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
								}
								else if (((ModProjectile)this).Projectile.ai[1] < startPoint * 0.2f)
								{
									if (((ModProjectile)this).Projectile.localAI[0] == 1f)
									{
										if (((Entity)player).whoAmI == Main.myPlayer)
										{
											IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
											Vector2 mountedCenter = player.MountedCenter;
											Vector2 val = new Vector2(92f, 31f * (float)((Entity)player).direction);
											double num2 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 4f * (float)((Entity)player).direction * 0.5f;
											val2 = default(Vector2);
											int z = Projectile.NewProjectile(source_FromThis, mountedCenter + Utils.RotatedBy(val, num2, val2) * scaleMultiplier, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 16f, ModContent.ProjectileType<OneirophobiaLaser>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
										}
										Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), 16f, 12f, 40, 3200f, "Lucid Ray"));
										((SoundStyle)(ref val3))._002Ector("Terraria/Sounds/Item_67", (SoundType)0);
										((SoundStyle)(ref val3)).SoundLimitBehavior = (SoundLimitBehavior)1;
										((SoundStyle)(ref val3)).Pitch = -0.9f;
										((SoundStyle)(ref val3)).Volume = 3f;
										SoundEngine.PlaySound(ref val3, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
										SoundEngine.PlaySound(ref SoundID.Item40, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
										((ModProjectile)this).Projectile.localAI[0] -= 1f;
									}
									swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint * 5f;
									for (int e = 0; e < 3; e++)
									{
										swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
									}
									swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)(-((Entity)player).direction), 0f, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
									armSwing = MathHelper.Lerp((float)Math.PI / 4f * (float)(-((Entity)player).direction), 0f, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
								}
								else
								{
									swing = (armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity));
								}
								((ModProjectile)this).Projectile.rotation = swing;
								player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
								player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
								((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
								if (((ModProjectile)this).Projectile.ai[1] > startPoint * 0.9f)
								{
									Projectile projectile = ((ModProjectile)this).Projectile;
									projectile.rotation -= (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * MathHelper.Lerp(0.5f, 0f, (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.9f) * 10f);
								}
								else if (((ModProjectile)this).Projectile.ai[1] < startPoint * 0.1f)
								{
									Projectile projectile2 = ((ModProjectile)this).Projectile;
									projectile2.rotation -= (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection * ((ModProjectile)this).Projectile.ai[1] / startPoint * 5f;
								}
								else
								{
									Projectile projectile3 = ((ModProjectile)this).Projectile;
									projectile3.rotation -= (float)Math.PI / 8f * (float)((ModProjectile)this).Projectile.spriteDirection;
								}
								((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
								((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
							}
						}
						else
						{
							if (((Entity)player).whoAmI == Main.myPlayer)
							{
								((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
							}
							float swing;
							float armSwing;
							if (((ModProjectile)this).Projectile.ai[1] > startPoint * 0.75f)
							{
								swingTime = (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.75f) * 4f;
								swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
								swing = MathHelper.Lerp(MathHelper.ToRadians(115f), MathHelper.ToRadians(135f), swingTime) * (float)(-((Entity)player).direction) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
								armSwing = (float)Math.PI / 2f * MathHelper.Lerp(0.7f, 1f, swingTime) * (float)(-((Entity)player).direction) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
							}
							else if (((ModProjectile)this).Projectile.ai[1] > startPoint * 0.5f)
							{
								swingTime = (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.5f) * 4f;
								swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
								swing = MathHelper.ToRadians(115f) * swingTime * (float)(-((Entity)player).direction) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
								armSwing = 1.0995574f * swingTime * (float)(-((Entity)player).direction) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
							}
							else if (((ModProjectile)this).Projectile.ai[1] > startPoint * 0.25f)
							{
								swing = (armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity));
							}
							else
							{
								swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint * 4f;
								for (int i = 0; i < 3; i++)
								{
									swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
								}
								swing = MathHelper.Lerp(MathHelper.ToRadians(120f) * (float)((Entity)player).direction, 0f, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
								armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, 0f, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
							}
							((ModProjectile)this).Projectile.rotation = swing;
							player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
							player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
							((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
							((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
							((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
							if (!(((ModProjectile)this).Projectile.ai[1] > startPoint * 0.4f) && ((ModProjectile)this).Projectile.localAI[0] == 0f)
							{
								if (((Entity)player).whoAmI == Main.myPlayer)
								{
									IEntitySource source_FromThis2 = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
									Vector2 val4 = player.MountedCenter + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 85f * scaleMultiplier;
									Vector2 val5 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 12f;
									int num3 = ModContent.ProjectileType<OneirophobiaNuke>();
									int damage = ((ModProjectile)this).Projectile.damage;
									float knockBack = ((ModProjectile)this).Projectile.knockBack;
									int whoAmI = ((Entity)player).whoAmI;
									val2 = Main.MouseWorld - player.MountedCenter;
									int z2 = Projectile.NewProjectile(source_FromThis2, val4, val5, num3, damage, knockBack, whoAmI, (float)(int)(((Vector2)(ref val2)).Length() / 12f), 0f, 0f);
									NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
								}
								((SoundStyle)(ref val3))._002Ector("Terraria/Sounds/Item_4", (SoundType)0);
								((SoundStyle)(ref val3)).SoundLimitBehavior = (SoundLimitBehavior)1;
								((SoundStyle)(ref val3)).Pitch = -0.9f;
								((SoundStyle)(ref val3)).Volume = 3f;
								SoundEngine.PlaySound(ref val3, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
								((ModProjectile)this).Projectile.localAI[0] += 1f;
							}
						}
					}
					else
					{
						if (((ModProjectile)this).Projectile.localAI[0] == 0f && swingTime < 0.7f)
						{
							SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
							((ModProjectile)this).Projectile.localAI[0] += 1f;
						}
						else if (((ModProjectile)this).Projectile.localAI[0] == 1f && swingTime < 0.45f)
						{
							SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
							((ModProjectile)this).Projectile.localAI[0] += 1f;
						}
						swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
						if (swingTime >= 0.5f && ((ModProjectile)this).Projectile.localAI[1] < (float)(int)MathHelper.Lerp(8f, 0f, (swingTime - 0.5f) * 2f))
						{
							if (((Entity)player).whoAmI == Main.myPlayer)
							{
								IEntitySource source_FromThis3 = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
								Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
								Vector2 val6 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
								double num4 = (float)Math.PI / 4f * ((ModProjectile)this).Projectile.localAI[1] * (float)((ModProjectile)this).Projectile.spriteDirection;
								val2 = default(Vector2);
								Vector2 val7 = center + Utils.RotatedBy(val6, num4, val2) * 84f * scaleMultiplier;
								Vector2 val8 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
								double num5 = (float)Math.PI / 4f * ((ModProjectile)this).Projectile.localAI[1] * (float)((ModProjectile)this).Projectile.spriteDirection;
								val2 = default(Vector2);
								int z3 = Projectile.NewProjectile(source_FromThis3, val7, Utils.RotatedBy(val8, num5, val2) * 8f, ModContent.ProjectileType<OneirophobiaBolt>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, scaleMultiplier, 0f, 0f);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, z3, 0f, 0f, 0f, 0, 0, 0);
							}
							((ModProjectile)this).Projectile.localAI[1] += 1f;
						}
						for (int j = 0; j < 2; j++)
						{
							swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
						}
						float swing = MathHelper.Lerp(MathHelper.ToRadians(495f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(135f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
						float armSwing = MathHelper.Lerp(7.853982f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
						((ModProjectile)this).Projectile.rotation = swing;
						player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
						player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
						((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
						((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
						((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
					}
				}
				else
				{
					if (((ModProjectile)this).Projectile.localAI[0] == 0f && swingTime < 0.35f)
					{
						SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
						((ModProjectile)this).Projectile.localAI[0] += 1f;
					}
					else if (((ModProjectile)this).Projectile.localAI[0] == 1f && swingTime < 0.15f)
					{
						SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
						((ModProjectile)this).Projectile.localAI[0] += 1f;
					}
					swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
					for (int k = 0; k < 4; k++)
					{
						swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
					}
					float swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)((Entity)player).direction, MathHelper.ToRadians(150f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI * 5f / 8f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					((ModProjectile)this).Projectile.rotation = swing;
					player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
					player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
					((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
					if (((ModProjectile)this).Projectile.ai[1] < startPoint * 0.5f)
					{
						Projectile projectile4 = ((ModProjectile)this).Projectile;
						projectile4.rotation += MathHelper.SmoothStep((float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI * 2f), 0f, ((ModProjectile)this).Projectile.ai[1] / startPoint * 2f);
					}
					((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
					((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
					if (!(((ModProjectile)this).Projectile.ai[1] > startPoint * 0.5f) && ((ModProjectile)this).Projectile.localAI[0] == 0f)
					{
						if (((Entity)player).whoAmI == Main.myPlayer)
						{
							int z4 = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 84f * scaleMultiplier, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 16f, ModContent.ProjectileType<OneirophobiaBlade>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, scaleMultiplier, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, z4, 0f, 0f, 0f, 0, 0, 0);
						}
						((SoundStyle)(ref val3))._002Ector("Terraria/Sounds/Shatter", (SoundType)0);
						((SoundStyle)(ref val3)).SoundLimitBehavior = (SoundLimitBehavior)1;
						((SoundStyle)(ref val3)).Pitch = -0.9f;
						((SoundStyle)(ref val3)).Volume = 3f;
						SoundEngine.PlaySound(ref val3, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
						((ModProjectile)this).Projectile.localAI[0] += 1f;
					}
				}
			}
			else
			{
				float swing;
				float armSwing;
				if (swingTime > 0.75f)
				{
					if (((Entity)player).whoAmI == Main.myPlayer)
					{
						((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
					swingTime = (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.75f) * 4f;
					swing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.ToRadians(MathHelper.SmoothStep(150f, 135f, swingTime) * (float)((Entity)player).direction);
					armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.Lerp((float)Math.PI * 5f / 8f, (float)Math.PI / 2f, swingTime) * (float)((Entity)player).direction;
				}
				else
				{
					if (swingTime < 0.4f && ((ModProjectile)this).Projectile.localAI[0] == 0f)
					{
						if (((Entity)player).whoAmI == Main.myPlayer)
						{
							for (int l = -1; l <= 1; l++)
							{
								IEntitySource source_FromThis4 = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
								Vector2 center2 = ((Entity)((ModProjectile)this).Projectile).Center;
								Vector2 val9 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
								double num6 = (float)Math.PI / 4f * (float)l;
								val2 = default(Vector2);
								Vector2 val10 = center2 + Utils.RotatedBy(val9, num6, val2) * 84f * scaleMultiplier;
								Vector2 val11 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
								double num7 = (float)Math.PI / 4f * (float)l * 0.4f;
								val2 = default(Vector2);
								int z5 = Projectile.NewProjectile(source_FromThis4, val10, Utils.RotatedBy(val11, num7, val2) * 4f, ModContent.ProjectileType<OneirophobiaSlice>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, scaleMultiplier * 0.5f, 0f, 0f);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, z5, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
						((ModProjectile)this).Projectile.localAI[0] += 1f;
					}
					swingTime = ((ModProjectile)this).Projectile.ai[1] / (startPoint * 0.75f);
					for (int m = 0; m < 5; m++)
					{
						swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
					}
					swing = MathHelper.Lerp(MathHelper.ToRadians(150f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(150f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					armSwing = MathHelper.Lerp((float)Math.PI / 4f * (float)(-((Entity)player).direction), (float)Math.PI / 4f * (float)((Entity)player).direction, swingTime) * 2.5f + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				}
				((ModProjectile)this).Projectile.rotation = swing;
				player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
				((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
				((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
				((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
			}
		}
		else
		{
			float swing;
			float armSwing;
			if (swingTime > 0.75f)
			{
				if (((Entity)player).whoAmI == Main.myPlayer)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				swingTime = (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.75f) * 4f;
				swing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.ToRadians(MathHelper.SmoothStep(135f, 100f, swingTime) * (float)((Entity)player).direction);
				armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.Lerp((float)Math.PI / 2f, (float)Math.PI / 4f, swingTime) * (float)((Entity)player).direction;
			}
			else
			{
				if (swingTime < 0.4f && ((ModProjectile)this).Projectile.localAI[0] == 0f)
				{
					if (((Entity)player).whoAmI == Main.myPlayer)
					{
						int z6 = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 84f * scaleMultiplier, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 4f, ModContent.ProjectileType<OneirophobiaSlice>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, scaleMultiplier, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z6, 0f, 0f, 0f, 0, 0, 0);
					}
					SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					((ModProjectile)this).Projectile.localAI[0] += 1f;
				}
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (startPoint * 0.75f);
				for (int n = 0; n < 4; n++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				}
				swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)((Entity)player).direction, MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			((ModProjectile)this).Projectile.rotation = swing;
			player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
			((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(startPoint);
		writer.Write(scaleMultiplier);
		writer.Write(((Entity)((ModProjectile)this).Projectile).direction);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		startPoint = reader.ReadSingle();
		scaleMultiplier = reader.ReadSingle();
		((Entity)((ModProjectile)this).Projectile).direction = reader.ReadInt32();
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		Vector2 startPoint = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 endPoint = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 rotationPoint = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * scaleMultiplier;
		if (((ModProjectile)this).Projectile.ai[0] > 3f)
		{
			return false;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			startPoint -= rotationPoint * 66f;
			endPoint += rotationPoint * 102f;
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[0] == 2f && ((ModProjectile)this).Projectile.ai[1] < this.startPoint * 0.5f)
			{
				return false;
			}
			startPoint += rotationPoint * 36f;
			endPoint += rotationPoint * 118f;
		}
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), startPoint, endPoint, 30f * scaleMultiplier, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Clamp(4f * (((ModProjectile)this).Projectile.ai[1] / startPoint - 0.75f), 0f, 1f);
		fade = MathHelper.SmoothStep(1f, 0f, fade);
		float colorLerp = MathHelper.Clamp(((ModProjectile)this).Projectile.ai[1] / (startPoint * 0.75f), 0f, 1f) * fade;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector(22f, (float)(18 + 3 * ((ModProjectile)this).Projectile.spriteDirection));
		string TextureString = ((ModProjectile)this).Texture;
		int frames = 0;
		if (((ModProjectile)this).Projectile.ai[0] == 2f && ((ModProjectile)this).Projectile.ai[1] < startPoint * 0.4f)
		{
			frames = (int)MathHelper.Lerp(2.8f, 0f, ((ModProjectile)this).Projectile.ai[1] / startPoint * 2.5f);
		}
		Rectangle? rect = null;
		if (((ModProjectile)this).Projectile.ai[0] == 5f)
		{
			TextureString += "_Gun";
			if (((ModProjectile)this).Projectile.spriteDirection < 0)
			{
				origin.Y = 35f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 4f)
		{
			frames = ((!(((ModProjectile)this).Projectile.ai[1] < startPoint * 0.2f)) ? 2 : ((int)MathHelper.Lerp(0f, 2.8f, ((ModProjectile)this).Projectile.ai[1] / startPoint * 5f)));
			rect = new Rectangle(0, frames * 36, 116, 36);
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			TextureString += "_Scythe";
			if (((ModProjectile)this).Projectile.spriteDirection < 0)
			{
				origin.Y = 51f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] < 2f || ((ModProjectile)this).Projectile.ai[1] >= startPoint * 0.5f)
		{
			TextureString += "_Sword";
		}
		else
		{
			rect = new Rectangle(0, frames * 36, 116, 36);
		}
		SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection <= 0) ? 2 : 0);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] < 2f && ((ModProjectile)this).Projectile.ai[1] < startPoint * 0.75f)
		{
			float swingTime = MathHelper.Lerp(1f, 0f, ((ModProjectile)this).Projectile.ai[1] / startPoint / 0.75f);
			for (int e = 0; e < 4 + (int)((ModProjectile)this).Projectile.ai[0]; e++)
			{
				swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
			}
			swingTime = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime * (float)Math.PI), default(Vector2)).Y * fade;
			lightColor = Color.Lerp(new Color(45, 29, 189, 0), new Color(188, 109, 219, 0), colorLerp) * swingTime;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 2.9f, spriteEffects, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SoulRenderSlash", (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			float swingTime2 = MathHelper.Lerp(1f, 0f, ((ModProjectile)this).Projectile.ai[1] / startPoint);
			for (int i = 0; i < 3; i++)
			{
				swingTime2 = MathHelper.SmoothStep(0f, 1f, swingTime2);
			}
			swingTime2 = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime2 * (float)Math.PI), default(Vector2)).Y * fade;
			lightColor = Color.Lerp(new Color(45, 29, 189, 0), new Color(188, 109, 219, 0), colorLerp) * swingTime2;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, scaleMultiplier * 2.4f, spriteEffects, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(TextureString, (AssetRequestMode)2);
		lightColor = Color.Lerp(new Color(45, 29, 189, 255), new Color(188, 109, 219, 255), colorLerp) * fade;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, rect, lightColor, ((ModProjectile)this).Projectile.rotation, origin, scaleMultiplier, spriteEffects, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(TextureString + "_Glow", (AssetRequestMode)2);
		lightColor = Color.Lerp(Color.White, new Color(224, 166, 234, 255), colorLerp) * fade;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, rect, lightColor, ((ModProjectile)this).Projectile.rotation, origin, scaleMultiplier, spriteEffects, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
