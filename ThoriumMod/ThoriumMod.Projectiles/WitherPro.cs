using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class WitherPro : ModProjectile
{
	public int timer;

	public bool EnemyDecide
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (value ? 1f : 0f);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 5;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (EnemyDecide && (float)((Entity)target).whoAmI != ((ModProjectile)this).Projectile.ai[0])
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
		if (!Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, 1, 1, ((Entity)player).position, 1, 1))
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 0.75f;
		}
		ref AddableFloat scalingArmorPenetration = ref modifiers.ScalingArmorPenetration;
		scalingArmorPenetration += 1f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (!EnemyDecide)
		{
			((ModProjectile)this).Projectile.ai[0] = ((Entity)target).whoAmI;
			EnemyDecide = true;
		}
		target.AddBuff(ModContent.BuffType<Wither>(), 300, false);
	}

	public override void AI()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!EnemyDecide)
		{
			return;
		}
		player.itemTime = 2;
		player.itemAnimation = 2;
		NPC target = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
		((Entity)player).direction = ((((Entity)player).position.X <= ((Entity)((ModProjectile)this).Projectile).position.X) ? 1 : (-1));
		if (!((Entity)target).active || target.life <= 0 || !player.channel || player.noItems || player.CCed)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)target).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)target).Center.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((ModProjectile)this).Projectile.timeLeft = 20;
		int cost = player.GetManaCost(player.HeldItem);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && player.statMana >= player.statManaMax2 - cost)
		{
			player.manaRegenDelay = (int)player.maxRegenDelay;
			player.statMana = player.statManaMax2 - cost;
		}
		timer++;
		if (timer <= 8)
		{
			return;
		}
		SoundStyle item = SoundID.Item154;
		((SoundStyle)(ref item)).PitchVariance = 0.15f;
		SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			if (!player.CheckMana(player.HeldItem, cost, true, false))
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			player.manaRegenDelay = (int)player.maxRegenDelay;
			for (int i = 0; i < 3; i++)
			{
				double r = 30.0 * Math.Sqrt(Utils.NextFloat(Main.rand, 0f, 1f));
				double theta = Utils.NextFloat(Main.rand, 0f, 1f) * ((float)Math.PI * 2f);
				double xOffset = (double)((Entity)((ModProjectile)this).Projectile).Center.X + r * Math.Cos(theta);
				double yOffset = (double)((Entity)((ModProjectile)this).Projectile).Center.Y + r * Math.Sin(theta);
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), (float)xOffset, (float)yOffset, 0f, 0f, ModContent.ProjectileType<WitherPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		timer = 0;
	}
}
