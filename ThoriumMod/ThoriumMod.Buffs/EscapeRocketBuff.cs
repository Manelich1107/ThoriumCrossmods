using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Buffs;

public class EscapeRocketBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		((Entity)player).velocity.Y -= 0.5f;
		((Entity)player).velocity.X = 0f;
		SoundEngine.PlaySound(ref SoundID.Item13, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y + 20f), ((Entity)player).width, ((Entity)player).height, 6, ((Entity)player).velocity.X * 0.2f, ((Entity)player).velocity.Y * 0.2f, 100, default(Color), 2f);
		Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y + 20f), ((Entity)player).width, ((Entity)player).height, 55, ((Entity)player).velocity.X * 0.2f, ((Entity)player).velocity.Y * 0.2f, 100, default(Color), 0.8f);
	}
}
