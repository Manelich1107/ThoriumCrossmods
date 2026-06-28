using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class ConflagrationPotionBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += 0.15f;
		player.GetThoriumPlayer().conflagrate = true;
		Lighting.AddLight(((Entity)player).position, 0.3f, 0.1f, 0.05f);
		Vector2 randOffset = default(Vector2);
		((Vector2)(ref randOffset))._002Ector((float)Main.rand.Next(-40, 41), (float)Main.rand.Next(-40, 41));
		Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 127, 0f, 0f, 100, default(Color), 1.75f);
		obj.noGravity = true;
		obj.noLight = true;
		obj.position += randOffset;
		obj.velocity = -randOffset * 0.055f;
		((Vector2)(ref randOffset))._002Ector((float)Main.rand.Next(-40, 41), (float)Main.rand.Next(-40, 41));
		Dust obj2 = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 6, 0f, 0f, 100, default(Color), 1.25f);
		obj2.noGravity = true;
		obj2.noLight = true;
		obj2.position += randOffset;
		obj2.velocity = -randOffset * 0.055f;
	}
}
