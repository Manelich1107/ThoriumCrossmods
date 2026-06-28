using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public class SmokeGore : ModGore
{
	public override void SetStaticDefaults()
	{
		ChildSafety.SafeGore[((ModGore)this).Type] = true;
	}

	public override void OnSpawn(Gore gore, IEntitySource source)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		gore.alpha = 100;
		if (TextureAssets.Gore[gore.type].IsLoaded)
		{
			gore.position -= Utils.Size(TextureAssets.Gore[gore.type].Value) * 0.5f;
		}
	}

	public override bool Update(Gore gore)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		gore.scale += 0.01f;
		gore.rotation += 0.15f;
		gore.velocity /= 1.05f;
		gore.position += gore.velocity;
		gore.frameCounter++;
		if (gore.frameCounter > 10)
		{
			gore.alpha += 5;
			if (gore.alpha >= 255)
			{
				gore.active = false;
			}
		}
		return false;
	}
}
