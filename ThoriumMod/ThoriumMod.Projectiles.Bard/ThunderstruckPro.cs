using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Items;
using ThoriumMod.Items.Donate;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ThunderstruckPro : BardProjectile
{
	public bool secondaryAttackFail;

	private const float MOVE_DISTANCE = 40f;

	private float pitch;

	private bool syncSound;

	public override string Texture => "ThoriumMod/Empty";

	public float Charge
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int MAX_CHARGE = (int)(60f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance));
		if (thoriumPlayer.itemThunderstruckTimer <= 0 && player.HasBuff(ModContent.BuffType<AmpedUp>()))
		{
			MAX_CHARGE = (secondaryAttackFail ? ((int)(60f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance))) : ((int)(120f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance))));
		}
		else
		{
			secondaryAttackFail = true;
		}
		if (Charge < (float)MAX_CHARGE)
		{
			if (player.TryGetMousePosition(out var mousePosition))
			{
				Vector2 diff = mousePosition - ((Entity)player).Center;
				diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
				((Entity)((ModProjectile)this).Projectile).velocity = diff;
				((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 40f;
			((ModProjectile)this).Projectile.timeLeft = 300;
			int dir = ((Entity)((ModProjectile)this).Projectile).direction;
			player.ChangeDir(dir);
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.itemTime = 2;
			player.itemAnimation = 2;
			player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)dir);
			if (!player.channel || player.noItems || player.CCed)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					((ModProjectile)this).Projectile.Kill();
				}
				return;
			}
			if (((ModProjectile)this).Projectile.soundDelay <= 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.soundDelay = 10;
			}
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity;
			offset *= 20f;
			Vector2 pos = ((Entity)player).Center + offset - new Vector2(10f, 10f);
			if (Charge < (float)MAX_CHARGE)
			{
				Charge++;
			}
			int chargeFact = (int)(Charge / 20f);
			Vector2 dustVelocity = Vector2.UnitX * 18f;
			dustVelocity = Utils.RotatedBy(dustVelocity, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
			Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + dustVelocity;
			for (int k = 0; k < chargeFact + 1; k++)
			{
				Vector2 spawn = spawnPos + Utils.ToRotationVector2((float)Main.rand.NextDouble() * 6.28f) * (12f - (float)(chargeFact * 2));
				Dust obj = Main.dust[Dust.NewDust(pos, 20, 20, 15, ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f, 255, default(Color), 1.5f)];
				obj.velocity = Vector2.Normalize(spawnPos - spawn) * 1.5f * (10f - (float)chargeFact * 2f) / 10f;
				obj.noGravity = true;
			}
			return;
		}
		Charge = 0f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			BardItem.ModifyPitch(player.RotatedRelativePoint(player.MountedCenter, false, true), Main.MouseWorld, ref pitch);
			syncSound = true;
			((ModProjectile)this).Projectile.netUpdate = true;
			PlayGuitar();
			(player.HeldItem.ModItem as Thunderstruck)?.NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 pos2 = ((Entity)((ModProjectile)this).Projectile).Center;
			if (!Collision.CanHit(((Entity)player).Center, 1, 1, pos2, 1, 1))
			{
				pos2 = ((Entity)player).Center;
			}
			Vector2 vector = Main.MouseWorld - pos2;
			float speed = 12f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = vector;
			int damage = ((ModProjectile)this).Projectile.damage;
			int type = ModContent.ProjectileType<ThunderstruckPro2>();
			if (player.HasBuff(ModContent.BuffType<AmpedUp>()) && !secondaryAttackFail)
			{
				SoundEngine.PlaySound(ref SoundID.Item93, (Vector2?)pos2, (SoundUpdateCallback)null);
				type = ModContent.ProjectileType<ThunderstruckPro4>();
				thoriumPlayer.itemThunderstruckTimer = 180;
			}
			else
			{
				type = ModContent.ProjectileType<ThunderstruckPro2>();
			}
			Projectile.NewProjectile(source_FromThis, pos2, vector, type, damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	private void PlayGuitar()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			BardItem.PlaySound(Main.player[((ModProjectile)this).Projectile.owner], ThoriumSounds.SunflareString_Sound, pitch);
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(syncSound);
		if (syncSound)
		{
			writer.Write(pitch);
			syncSound = false;
			pitch = 0f;
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		syncSound = reader.ReadBoolean();
		if (syncSound)
		{
			pitch = reader.ReadSingle();
			PlayGuitar();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
