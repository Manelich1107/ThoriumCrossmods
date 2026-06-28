using Microsoft.Xna.Framework;
using Terraria;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs.RiffTypes;

public class DragonRiff : Riff
{
	public override float Range => 1200f;

	public override int CooldownTicks => 18000;

	public override void SetStaticDefaults()
	{
		base.Empowerments.Add<FlatDamage>((byte)10);
		base.Empowerments.Add<Damage>((byte)6);
		base.Empowerments.Add<AttackSpeed>((byte)6);
		base.Empowerments.Add<CriticalStrikeChance>((byte)6);
		base.Empowerments.Add<FlightTime>((byte)6);
		base.Empowerments.Add<ResourceMaximum>((byte)6);
	}

	public override void SafeUpdate(Player bardPlayer, Player target)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (target == bardPlayer)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				Vector2 spawnPos = ((Entity)bardPlayer).Center + new Vector2(Utils.NextFloat(Main.rand, (float)(-Main.screenWidth / 2), (float)(Main.screenWidth / 2)), (float)(-Main.screenHeight / 2));
				Vector2 vel = default(Vector2);
				((Vector2)(ref vel))._002Ector(Utils.NextFloat(Main.rand, -0.8f, 0.8f), Utils.NextFloat(Main.rand, 1.5f, 4f));
				Dust ember = Dust.NewDustPerfect(spawnPos, 262, (Vector2?)vel, 80, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.2f));
				ember.noGravity = true;
				ember.fadeIn = 0.5f;
			}
			if (Utils.NextBool(Main.rand, 6))
			{
				Vector2 spawnPos2 = ((Entity)bardPlayer).Center + new Vector2(Utils.NextFloat(Main.rand, (float)(-Main.screenWidth / 2), (float)(Main.screenWidth / 2)), (float)(-Main.screenHeight / 2));
				Dust bigEmber = Dust.NewDustPerfect(spawnPos2, 262, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -0.5f, 0.5f), Utils.NextFloat(Main.rand, 1f, 2.5f)), 0, default(Color), Utils.NextFloat(Main.rand, 2f, 3f));
				bigEmber.noGravity = false;
			}
		}
	}
}
