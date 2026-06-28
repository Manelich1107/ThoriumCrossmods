using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class WhisperingDaggerBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.darkAura = true;
		thoriumPlayer.buffWhisperingDagger = true;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.5f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.1f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 6f;
		if (player.buffTime[buffIndex] <= 300 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 173, 0f, 0f, 0, new Color(255, 98, 236), 1f);
			obj.noGravity = true;
			obj.velocity *= 0.75f;
			int num = Main.rand.Next(-50, 51);
			obj.position.X += num;
			int num2 = Main.rand.Next(-50, 51);
			obj.position.Y += num2;
			obj.velocity.X = (float)(-num) * 0.065f;
			obj.velocity.Y = (float)(-num2) * 0.065f;
		}
		if (player.buffTime[buffIndex] == 8)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath58, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			player.statLife = (int)((float)player.statLife * 0.1f);
			for (int i = 0; i < 15; i++)
			{
				Dust obj2 = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ModContent.DustType<VoidHeartDust>(), (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
				obj2.scale = 1.2f + (float)Main.rand.Next(10) * 0.2f;
				obj2.fadeIn = 1f;
			}
			for (int j = 0; j < 30; j++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 27, (float)Main.rand.Next(-15, 15), (float)Main.rand.Next(-15, 15), 0, new Color(255, 98, 236), 1.5f).noGravity = true;
			}
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 27, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, new Color(190, 0, 165), 2.25f).noGravity = true;
			}
		}
	}
}
