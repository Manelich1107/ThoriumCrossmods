using System;
using Microsoft.Xna.Framework;
using SpiritMod.Projectiles.Clubs;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace SpiritBardHealer.Projectiles;

public class LodestoneMegaMace : ClubProj
{
	public LodestoneMegaMace()
		: base(new Vector2(84f, 84f))
	{
	}//IL_000b: Unknown result type (might be due to invalid IL or missing references)


	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Type
			});
		}
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void Smash(Vector2 position)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			for (int i = 0; i < 6; i++)
			{
				Vector2 randomVel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 2f, 5f) - Vector2.UnitY * Utils.NextFloat(Main.rand, 1.5f, 3.2f);
				randomVel.Y = MathHelper.Min(-5f, randomVel.Y) * 2.5f;
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI("ClubSmash"), ((Entity)((ModProjectile)this).Projectile).Center - Vector2.UnitY * 6f, randomVel, ModContent.ProjectileType<LodestoneChunk>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)i, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		SoundEngine.PlaySound(ref SoundID.NPCHit14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier finalDamage = ref modifiers.FinalDamage;
		finalDamage *= 1f + MathHelper.Min(1f, ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).velocity.Y / 10f);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Sundered>(), 180, false);
	}
}
