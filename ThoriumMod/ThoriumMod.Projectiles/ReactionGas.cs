using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ReactionGas : ThoriumProjectile
{
	public bool decide;

	public int choice;

	/// <summary>
	/// If set to a number above 0, triggers a reaction
	/// </summary>
	public int Reaction
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.alpha = 125;
		((ModProjectile)this).Projectile.scale = 1.8f;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 450;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 30;
	}

	public override void AI()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!decide)
		{
			if (player.GetThoriumPlayer().setPlague)
			{
				((ModProjectile)this).Projectile.timeLeft = 900;
			}
			choice = Utils.ToDirectionInt(Utils.NextBool(Main.rand));
			decide = true;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)choice * 0.08f;
		((ModProjectile)this).Projectile.spriteDirection = choice;
		if (Reaction > 0 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && !target.friendly && !target.CountsAsACritter && !target.poisoned && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 2500f)
			{
				target.AddBuff(20, 60, true);
			}
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity / 1.06f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		int reaction = Reaction;
		if (reaction <= 0)
		{
			return;
		}
		SoundStyle? soundStyle = null;
		switch (reaction)
		{
		case 1:
			soundStyle = SoundID.Item88;
			break;
		case 2:
			soundStyle = SoundID.Item45;
			break;
		case 3:
			soundStyle = SoundID.Item30;
			break;
		case 4:
			soundStyle = SoundID.Item73;
			break;
		case 5:
			soundStyle = SoundID.Item88;
			break;
		}
		if (soundStyle.HasValue)
		{
			SoundStyle style = soundStyle.Value;
			SoundStyle val = style;
			((SoundStyle)(ref val)).MaxInstances = 2;
			((SoundStyle)(ref val)).Volume = 0.8f;
			style = val;
			SoundEngine.PlaySound(ref style, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int type = 0;
			float damageMult = 0f;
			float knockback = 0f;
			switch (reaction)
			{
			case 1:
				type = ModContent.ProjectileType<ReactionFire>();
				damageMult = 0.55f;
				knockback = 6f;
				break;
			case 2:
				type = ModContent.ProjectileType<ReactionCorrosive>();
				damageMult = 0.75f;
				knockback = 0f;
				break;
			case 3:
				type = ModContent.ProjectileType<ReactionNitrogen>();
				damageMult = 0.45f;
				knockback = 3f;
				break;
			case 4:
				type = ModContent.ProjectileType<ReactionAphrodisiac>();
				damageMult = 0.45f;
				knockback = 2f;
				break;
			case 5:
				type = ModContent.ProjectileType<ReactionPlasma>();
				damageMult = 1f;
				knockback = 6f;
				break;
			}
			if (type > 0)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, type, (int)((float)((ModProjectile)this).Projectile.damage * damageMult), knockback, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}
}
