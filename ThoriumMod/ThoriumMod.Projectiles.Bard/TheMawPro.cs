using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class TheMawPro : BardProjectile
{
	public enum AIModes : byte
	{
		Normal,
		StickingToTarget,
		Returning,
		ForceReturn
	}

	public override BardInstrumentType InstrumentType => BardInstrumentType.Other;

	public virtual bool IsChild => false;

	public AIModes AIMode
	{
		get
		{
			return (AIModes)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (int)value;
		}
	}

	public int TargetWhoAmI
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value + 1;
		}
	}

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public int ChildIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	public int InspirationTimer { get; set; }

	public int UseTimer { get; set; }

	public int LatchNumber { get; set; }

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 40);
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(-hitbox.Width / 5, -hitbox.Width / 5);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 16;
		height = 16;
		return true;
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (!IsChild)
		{
			return;
		}
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				ParentIndex = parent.identity;
			}
		}
	}

	public override void AI()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha -= 50;
		if (((ModProjectile)this).Projectile.alpha < 0)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		player.itemAnimation = 5;
		player.itemTime = 5;
		player.ChangeDir((((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X) ? 1 : (-1));
		((ModProjectile)this).Projectile.timeLeft = 2;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 4)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		Entity parent;
		if (IsChild)
		{
			if (ParentIndex < 0 || ParentIndex >= Main.maxProjectiles)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			Projectile parentProj = Main.projectile[ParentIndex];
			if (!((Entity)parentProj).active || parentProj.owner != ((ModProjectile)this).Projectile.owner || !(parentProj.ModProjectile is TheMawPro { AIMode: AIModes.StickingToTarget }))
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			parent = (Entity)(object)parentProj;
		}
		else
		{
			parent = (Entity)(object)player;
		}
		TheMawPro childProj = null;
		if (ChildIndex != -1)
		{
			if (ChildIndex >= 1000)
			{
				ChildIndex = -1;
			}
			else
			{
				Projectile child = Main.projectile[ChildIndex];
				if (!((Entity)child).active || child.owner != ((ModProjectile)this).Projectile.owner || !(child.ModProjectile is TheMawPro mawPro2) || mawPro2.ParentIndex != ((Entity)((ModProjectile)this).Projectile).whoAmI)
				{
					ChildIndex = -1;
				}
				else
				{
					childProj = mawPro2;
				}
			}
		}
		Vector2 toTarget = parent.Center - ((Entity)((ModProjectile)this).Projectile).Center;
		float distToTarget = ((Vector2)(ref toTarget)).Length();
		if (((Entity)player).whoAmI == Main.myPlayer && (!player.channel || player.noItems || player.CCed))
		{
			if (IsChild)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			AIMode = AIModes.ForceReturn;
			int targetWhoAmI = (ChildIndex = -1);
			TargetWhoAmI = targetWhoAmI;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (AIMode == AIModes.StickingToTarget && distToTarget > (IsChild ? 1000f : 1500f))
		{
			AIMode = AIModes.Returning;
			int targetWhoAmI = (ChildIndex = -1);
			TargetWhoAmI = targetWhoAmI;
		}
		if (AIMode == AIModes.StickingToTarget)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(-toTarget) + (float)Math.PI / 2f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.ignoreWater = true;
			if (TargetWhoAmI < 0 || TargetWhoAmI >= 200)
			{
				AIMode = AIModes.Returning;
				int targetWhoAmI = (ChildIndex = -1);
				TargetWhoAmI = targetWhoAmI;
				return;
			}
			if (!IsChild)
			{
				InspirationTimer++;
				int consumeTimer = 30;
				if (ChildIndex != -1)
				{
					TheMawPro mawPro3 = childProj;
					consumeTimer--;
					while (mawPro3.ChildIndex >= 0 && mawPro3.ChildIndex < 1000 && Main.projectile[mawPro3.ChildIndex].ModProjectile is TheMawPro childMawPro)
					{
						consumeTimer--;
						mawPro3 = childMawPro;
					}
				}
				if (InspirationTimer >= consumeTimer)
				{
					InspirationTimer = 0;
					if (!BardItem.ConsumeInspiration(player, 1))
					{
						AIMode = AIModes.ForceReturn;
						int targetWhoAmI = (ChildIndex = -1);
						TargetWhoAmI = targetWhoAmI;
						return;
					}
				}
				UseTimer++;
				if (UseTimer % 60 == 0)
				{
					if (UseTimer >= 900)
					{
						AIMode = AIModes.ForceReturn;
						int targetWhoAmI = (ChildIndex = -1);
						TargetWhoAmI = targetWhoAmI;
						return;
					}
					if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
					{
						(player.HeldItem.ModItem as TheMaw)?.NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
					}
				}
			}
			NPC target = Main.npc[TargetWhoAmI];
			if (((Entity)target).active && target.life > 0)
			{
				float minDist = 16f;
				toTarget = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				distToTarget = ((Vector2)(ref toTarget)).Length();
				if (distToTarget < minDist)
				{
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center;
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
				}
				else
				{
					distToTarget = minDist / distToTarget;
					toTarget *= distToTarget;
					((Entity)((ModProjectile)this).Projectile).velocity = toTarget;
				}
			}
			else if (ChildIndex != -1)
			{
				if (IsChild)
				{
					((TheMawPro)(object)Main.projectile[ParentIndex].ModProjectile).ChildIndex = ChildIndex;
					childProj.ParentIndex = ParentIndex;
					childProj.DecreaseLatch();
					((ModProjectile)this).Projectile.Kill();
					return;
				}
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)childProj).Projectile).Center;
				((Entity)((ModProjectile)this).Projectile).velocity = ((Entity)((ModProjectile)childProj).Projectile).velocity;
				TargetWhoAmI = childProj.TargetWhoAmI;
				if (childProj.ChildIndex != -1 && Main.projectile[childProj.ChildIndex].ModProjectile is TheMawPro childMaw)
				{
					childMaw.ParentIndex = ((Entity)((ModProjectile)this).Projectile).whoAmI;
					childMaw.DecreaseLatch();
					ChildIndex = ((Entity)((ModProjectile)childMaw).Projectile).whoAmI;
				}
				else
				{
					ChildIndex = -1;
				}
				((ModProjectile)childProj).Projectile.Kill();
			}
			else
			{
				AIMode = AIModes.Returning;
				int targetWhoAmI = (ChildIndex = -1);
				TargetWhoAmI = targetWhoAmI;
			}
		}
		else if (AIMode == AIModes.Normal)
		{
			if (distToTarget > (IsChild ? 300f : 600f))
			{
				AIMode = AIModes.Returning;
				int targetWhoAmI = (ChildIndex = -1);
				TargetWhoAmI = targetWhoAmI;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		}
		else
		{
			if (distToTarget < 60f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.ignoreWater = true;
			distToTarget = 20f / distToTarget;
			toTarget *= distToTarget;
			((Entity)((ModProjectile)this).Projectile).velocity = toTarget;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(-((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		}
		((ModProjectile)this).Projectile.hide = true;
	}

	private void DecreaseLatch()
	{
		if (LatchNumber > 0)
		{
			LatchNumber--;
			if (ChildIndex != -1)
			{
				(Main.projectile[ChildIndex].ModProjectile as TheMawPro)?.DecreaseLatch();
			}
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
		{
			((Rectangle)(ref targetHitbox)).Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (IsChild && ParentIndex >= 0 && ParentIndex < Main.maxProjectiles)
		{
			Vector2 toParent = ((Entity)Main.projectile[ParentIndex]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			int numDusts = 5;
			for (int k = 0; k < numDusts; k++)
			{
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + toParent / (float)numDusts * (float)k, 2, (Vector2?)(Utils.RotatedByRandom(Vector2.UnitX, 6.2831854820251465) * 2f), 0, default(Color), 1f);
			}
		}
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		bool isLatching = false;
		if (AIMode != AIModes.StickingToTarget && AIMode != AIModes.ForceReturn)
		{
			isLatching = true;
			List<int> takenTargets = new List<int>();
			if (IsChild)
			{
				TheMawPro mawPro = this;
				LatchNumber = 0;
				while (mawPro.IsChild && mawPro.ParentIndex >= 0 && mawPro.ParentIndex < 1000)
				{
					Projectile parent = Main.projectile[mawPro.ParentIndex];
					if (!((Entity)parent).active || parent.owner != ((ModProjectile)this).Projectile.owner || !(parent.ModProjectile is TheMawPro { AIMode: AIModes.StickingToTarget, TargetWhoAmI: >=0, TargetWhoAmI: <200 } parentMawPro))
					{
						((ModProjectile)this).Projectile.Kill();
						return;
					}
					NPC parentTarget = Main.npc[parentMawPro.TargetWhoAmI];
					if (!((Entity)parentTarget).active || parentTarget.life <= 0)
					{
						((ModProjectile)this).Projectile.Kill();
						return;
					}
					takenTargets.Add(parentMawPro.TargetWhoAmI);
					mawPro = parentMawPro;
					LatchNumber++;
				}
			}
			if (!takenTargets.Contains(((Entity)target).whoAmI))
			{
				AIMode = AIModes.StickingToTarget;
				TargetWhoAmI = ((Entity)target).whoAmI;
				((ModProjectile)this).Projectile.netUpdate = true;
				if (LatchNumber + 1 < Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().bardBounceBonus + 4)
				{
					NPC otherTarget = ((ModProjectile)this).Projectile.FindNearestNPC(IsChild ? 300f : 600f, absoluteDistance: false, ignoreDontTakeDamage: false, (NPC npc) => ((Entity)npc).whoAmI != ((Entity)target).whoAmI && !takenTargets.Contains(((Entity)npc).whoAmI));
					if (otherTarget != null)
					{
						IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
						float speed = Main.player[((ModProjectile)this).Projectile.owner].HeldItem.shootSpeed * 0.7f;
						Vector2 velocity = ((Entity)otherTarget).Center - ((Entity)((ModProjectile)this).Projectile).Center;
						float mag = ((Vector2)(ref velocity)).Length();
						if (mag > speed)
						{
							mag = speed / mag;
							velocity *= mag;
						}
						ChildIndex = Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, velocity, ModContent.ProjectileType<TheMawPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
						if (ChildIndex == Main.maxProjectiles)
						{
							ChildIndex = -1;
						}
					}
				}
			}
		}
		float mult = 1f;
		if (!isLatching)
		{
			mult = 0.8f;
			ref StatModifier knockback = ref modifiers.Knockback;
			knockback *= 0f;
		}
		if (TargetWhoAmI != ((Entity)target).whoAmI)
		{
			mult *= 0.25f;
		}
		if (IsChild)
		{
			mult *= (float)Math.Pow(0.9, LatchNumber);
		}
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage *= mult;
		target.AddBuff(20, 90, false);
		((Entity)((ModProjectile)this).Projectile).direction = ((((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X < ((Entity)((ModProjectile)this).Projectile).Center.X) ? 1 : (-1));
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Grass, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		AIMode = AIModes.Returning;
		Vector2 dustPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitX, (double)Utils.ToRotation(oldVelocity), default(Vector2)) * (float)((Entity)((ModProjectile)this).Projectile).width / 2f - new Vector2(6f, 6f);
		for (int i = 0; i < 5; i++)
		{
			Dust.NewDustDirect(dustPos, 10, 10, Utils.NextBool(Main.rand) ? 2 : 3, 0f, 0f, 25, default(Color), 0.8f);
		}
		return false;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		if (IsChild)
		{
			writer.Write((short)ParentIndex);
		}
		writer.Write((short)ChildIndex);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		if (IsChild)
		{
			ParentIndex = Projectile.GetByUUID(((ModProjectile)this).Projectile.owner, (int)reader.ReadInt16());
		}
		ChildIndex = Projectile.GetByUUID(((ModProjectile)this).Projectile.owner, (int)reader.ReadInt16());
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindProjectiles.Add(index);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModProjectile)this).Projectile.hide)
		{
			return true;
		}
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Chain", (AssetRequestMode)2).Value;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 originCenter = (IsChild ? ((Entity)Main.projectile[ParentIndex]).Center : (Main.player[((ModProjectile)this).Projectile.owner].MountedCenter + new Vector2(0f, Main.player[((ModProjectile)this).Projectile.owner].gfxOffY)));
		Vector2 toOrigin = originCenter - position;
		if (Utils.HasNaNs(position) || Utils.HasNaNs(toOrigin))
		{
			return true;
		}
		Vector2 origin = Utils.Size(texture) / 2f;
		int stepLength = texture.Height;
		float rotation = Utils.ToRotation(toOrigin) - (float)Math.PI / 2f;
		Rectangle frame = texture.Bounds;
		bool drawChain = true;
		while (drawChain)
		{
			float lengthLeft = ((Vector2)(ref toOrigin)).Length();
			if (lengthLeft < (float)(stepLength + 1))
			{
				drawChain = false;
				frame.Height = (int)lengthLeft;
			}
			Vector2 stepVector = toOrigin;
			stepVector /= lengthLeft;
			position += stepVector * (float)stepLength;
			toOrigin = originCenter - position;
			Color color2 = Lighting.GetColor((int)position.X / 16, (int)(position.Y / 16f));
			color2 = ((ModProjectile)this).Projectile.GetAlpha(color2);
			Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)frame, color2, rotation, origin, 1f, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		((ModProjectile)this).Projectile.hide = !((ModProjectile)this).Projectile.hide;
	}
}
