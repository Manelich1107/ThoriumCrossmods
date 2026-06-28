using Microsoft.Xna.Framework;
using RedemptionBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer;

public class ProjectileBalancing : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "ThoriumMod")
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			if (modProjectile2 == null || !((ModType)modProjectile2).Name.Contains("RealitySlasher"))
			{
				ModProjectile modProjectile3 = projectile.ModProjectile;
				return ((modProjectile3 != null) ? ((ModType)modProjectile3).Name : null) == "LightStrike";
			}
			return true;
		}
		return false;
	}

	public override bool PreAI(Projectile projectile)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Name : null) == "LightStrike")
		{
			if (Main.myPlayer == projectile.owner)
			{
				int p = Projectile.NewProjectile(Entity.InheritSource((Entity)(object)projectile), ((Entity)projectile).Center, Vector2.UnitY, ModContent.ProjectileType<LightStrike>(), projectile.damage, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			((Entity)projectile).velocity = Vector2.Zero;
			projectile.Kill();
			return false;
		}
		return true;
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref HitModifiers modifiers)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		float ThorRework = (ModLoader.HasMod("ThoriumRework") ? 0.4f : 0f);
		ModNPC modNPC = target.ModNPC;
		if (!(((modNPC != null) ? ((ModType)modNPC).Mod.Name : null) == "Redemption") || !target.boss)
		{
			return;
		}
		ModProjectile modProjectile = projectile.ModProjectile;
		if (modProjectile == null || !((ModType)modProjectile).Name.Contains("RealitySlasher"))
		{
			return;
		}
		ModNPC modNPC2 = target.ModNPC;
		if (modNPC2 != null && ((ModType)modNPC2).Name.StartsWith("OO"))
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 0.6f - ThorRework;
			return;
		}
		ModNPC modNPC3 = target.ModNPC;
		if (modNPC3 != null && ((ModType)modNPC3).Name.StartsWith("PZ"))
		{
			ref StatModifier finalDamage2 = ref modifiers.FinalDamage;
			finalDamage2 *= 0.55f - ThorRework;
			return;
		}
		ModNPC modNPC4 = target.ModNPC;
		if (modNPC4 != null && ((ModType)modNPC4).Name.StartsWith("MACEProject"))
		{
			ref StatModifier finalDamage3 = ref modifiers.FinalDamage;
			finalDamage3 *= 0.65f - ThorRework;
			return;
		}
		ModNPC modNPC5 = target.ModNPC;
		if (modNPC5 != null && ((ModType)modNPC5).Name.StartsWith("Ukko"))
		{
			ref StatModifier finalDamage4 = ref modifiers.FinalDamage;
			finalDamage4 *= 0.6f - ThorRework;
			return;
		}
		ModNPC modNPC6 = target.ModNPC;
		if (modNPC6 != null && ((ModType)modNPC6).Name.StartsWith("Akka"))
		{
			ref StatModifier finalDamage5 = ref modifiers.FinalDamage;
			finalDamage5 *= 0.6f - ThorRework;
			return;
		}
		ModNPC modNPC7 = target.ModNPC;
		if (modNPC7 != null && ((ModType)modNPC7).Name.StartsWith("Nebuleus"))
		{
			ref StatModifier finalDamage6 = ref modifiers.FinalDamage;
			finalDamage6 *= 0.8f - ThorRework;
		}
	}
}
