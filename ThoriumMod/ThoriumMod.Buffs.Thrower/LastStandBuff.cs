using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Thrower;

public class LastStandBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += (float)TechniqueLastStand.DamageAndSpeedIncrease / 100f;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.GetAttackSpeed(DamageClass.Throwing) += (float)TechniqueLastStand.DamageAndSpeedIncrease / 100f;
		thoriumPlayer.throwerExhaustionRegenBonus += 0.5f;
		player.statLife = 1;
		player.SetImmune(2, 0, noBlink: true);
		if (Main.myPlayer == ((Entity)player).whoAmI && player.buffTime[buffIndex] % 20 == 0)
		{
			Projectile.NewProjectile(player.GetSource_Buff(buffIndex), ((Entity)player).Center.X, ((Entity)player).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), ModContent.ProjectileType<LastStandPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (player.buffTime[buffIndex] <= 10)
		{
			thoriumPlayer.techLastStand3 = true;
		}
		else
		{
			thoriumPlayer.techLastStand2 = true;
		}
	}
}
