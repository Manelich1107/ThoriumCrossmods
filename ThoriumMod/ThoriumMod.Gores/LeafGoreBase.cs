using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public abstract class LeafGoreBase : ModGore
{
	public override void SetStaticDefaults()
	{
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		gore.velocity = new Vector2(Utils.NextFloat(Main.rand) - 0.5f, Utils.NextFloat(Main.rand) * ((float)Math.PI * 2f));
		gore.numFrames = 8;
		gore.frame = (byte)Main.rand.Next(8);
		gore.frameCounter = (byte)Main.rand.Next(8);
		((ModGore)this).UpdateType = 910;
	}
}
