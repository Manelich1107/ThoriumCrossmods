using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ThoriumMod.Gores;

public class ScaryEffect : ModGore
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		gore.rotation = 0f;
		gore.velocity /= 1.02f;
		gore.position += gore.velocity;
		gore.frameCounter++;
		if (gore.frameCounter > 20)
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
