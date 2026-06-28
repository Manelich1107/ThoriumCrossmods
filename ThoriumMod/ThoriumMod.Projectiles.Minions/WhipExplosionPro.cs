using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class WhipExplosionPro : ModProjectile
{
	private int counter;

	public override string Texture => "ThoriumMod/Empty";

	public ref float Count => ref ((ModProjectile)this).Projectile.ai[0];

	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[1];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.stopsDealingDamageAfterPenetrateHits = true;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = ((ModProjectile)this).Projectile.timeLeft;
	}

	public override void OnSpawn(IEntitySource source)
	{
		((ModProjectile)this).Projectile.penetrate = (((ModProjectile)this).Projectile.maxPenetrate = Math.Max(1, (int)Count));
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ref AddableFloat scalingArmorPenetration = ref modifiers.ScalingArmorPenetration;
		scalingArmorPenetration += 1f;
		((HitModifiers)(ref modifiers)).HitDirectionOverride = Utils.ToDirectionInt(((Entity)target).Center.X >= ((Entity)((ModProjectile)this).Projectile).Center.X);
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		int value = (int)(5f * (Count - 1f));
		((Rectangle)(ref hitbox)).Inflate(value, value);
	}

	public override void AI()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		if ((int)Timer % 3 == 0 && (float)counter < Count)
		{
			counter++;
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			((ModProjectile)this).ModifyDamageHitbox(ref hitbox);
			Vector2 pos = Utils.NextVector2FromRectangle(Main.rand, hitbox);
			SpawnFX(thoriumPlayer, pos);
		}
		Timer += 1f;
	}

	private void SpawnFX(ThoriumPlayer thoriumPlayer, Vector2 position)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (thoriumPlayer.accNecroticSkull)
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)10, new ParticleOrchestraSettings
			{
				PositionInWorld = position
			}, (int?)((ModProjectile)this).Projectile.owner);
		}
		else if (thoriumPlayer.accNecromancersHeart)
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)15, new ParticleOrchestraSettings
			{
				PositionInWorld = position
			}, (int?)((ModProjectile)this).Projectile.owner);
		}
	}
}
