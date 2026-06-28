using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class FrozenBalloonPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public const int maxDamageState = 3;

	public int damageState;

	public const int damageTimerMax = 120;

	public int damageTimer;

	public const int damageImmunityMax = 15;

	public int damageImmunity;

	public override void SetStaticDefaults()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, Main.projFrames[((ModProjectile)this).Projectile.type], 12, false).WithOffset(-2f, -14f);
		int? num = 10;
		SettingsForCharacterPreview obj2 = obj.WhenSelected((int?)null, (int?)null, num, (bool?)null).WithSpriteDirection(-1);
		object obj3 = _003C_003EO._003C0_003E__Float;
		if (obj3 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj3 = (object)val;
		}
		characterPreviewAnimations[type] = obj2.WithCode((CustomAnimationCode)obj3);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (damageState > 0)
		{
			float currentDamageFade = (float)damageTimer / 120f;
			float previousDamageFade = 1f - currentDamageFade;
			string path = ((ModProjectile)this).Texture + "_Effect";
			if (currentDamageFade > 0f)
			{
				ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, ((ModProjectile)this).Projectile.GetAlpha(lightColor) * currentDamageFade, ModContent.Request<Texture2D>(path + damageState, (AssetRequestMode)2).Value);
			}
			int previousDamageState = damageState - 1;
			if (previousDamageState > 0 && previousDamageFade > 0f)
			{
				ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, ((ModProjectile)this).Projectile.GetAlpha(lightColor) * previousDamageFade, ModContent.Request<Texture2D>(path + previousDamageState, (AssetRequestMode)2).Value);
			}
		}
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petFrozenBalloon = false;
		}
		if (modPlayer.petFrozenBalloon)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		float maxLineLengthSQ = 160000f;
		float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center);
		float veloFactor = 1f;
		if (distSQ > maxLineLengthSQ / 2f)
		{
			veloFactor += distSQ / maxLineLengthSQ;
		}
		ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, veloFactor, 1f, random: true, 0);
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * -0.05f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.96f;
		if (distSQ > 1000000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		CheckDamage();
		HandleDamageState();
	}

	private void CheckDamage()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (damageImmunity > 0)
		{
			damageImmunity--;
		}
		else
		{
			if (damageState >= 3)
			{
				return;
			}
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.damage > 0 && proj.Colliding(((Entity)proj).Hitbox, ((Entity)((ModProjectile)this).Projectile).Hitbox))
				{
					if (damageImmunity > 0)
					{
						break;
					}
					damageImmunity = 15;
					damageTimer = 120;
					damageState++;
					SoundEngine.PlaySound(ref SoundID.Item50, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					for (int j = 0; j < 10; j++)
					{
						Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 111, 0f, 0f, 100, default(Color), 0.75f);
						obj.velocity *= 0.2f;
						obj.velocity += Utils.SafeNormalize(((Entity)proj).velocity, Vector2.Zero);
					}
				}
			}
		}
	}

	private void HandleDamageState()
	{
		if (damageTimer > 0)
		{
			if (damageState > 0 && damageTimer == 1)
			{
				damageTimer = 120;
				damageState--;
			}
			damageTimer--;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter >= 12)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModProjectile)this).Projectile.isAPreviewDummy)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			Vector2 offsetHand = Main.OffsetsPlayerOffhand[player.bodyFrame.Y / 56];
			if (((Entity)player).direction != 1)
			{
				offsetHand.X = (float)((Entity)player).width - offsetHand.X;
			}
			if (player.gravDir != 1f)
			{
				offsetHand.Y -= ((Entity)player).height;
			}
			float num = (float)(int)((Entity)player).Center.X + offsetHand.X - (float)(((Entity)player).width / 2);
			float drawY = (float)(int)((Entity)player).Center.Y + offsetHand.Y * player.gravDir;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector(22f + (float)(((Entity)player).direction * 4), 28f + player.gravDir * 2f);
			Vector2 to = new Vector2(num, drawY) + drawOrigin - ((Entity)player).Size;
			to.X -= ((Entity)player).direction * 10;
			Vector2 from = ((Entity)((ModProjectile)this).Projectile).Bottom + new Vector2(0f, -8f + ((ModProjectile)this).Projectile.gfxOffY);
			from.X += 1.05f * ((Entity)((ModProjectile)this).Projectile).velocity.X;
			int whoAmI = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			Vector2 val = from;
			ProjectileExtras.DrawString(whoAmI, to, val, 0, actuallyYoyo: false);
		}
		return true;
	}
}
