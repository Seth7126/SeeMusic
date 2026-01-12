using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x02000CC5 RID: 3269
	public static class TexturePlayableBinding
	{
		// Token: 0x06003D8B RID: 15755 RVA: 0x000B6088 File Offset: 0x000B4288
		public static UnityEngine.Playables.PlayableBinding Create(string name, Object key)
		{
			return UnityEngine.Playables.PlayableBinding.CreateInternal(name, key, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<RenderTexture>()), new UnityEngine.Playables.PlayableBinding.CreateOutputMethod(TexturePlayableBinding.CreateTextureOutput));
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x000B60B8 File Offset: 0x000B42B8
		public static UnityEngine.Playables.PlayableOutput CreateTextureOutput(UnityEngine.Playables.PlayableGraph graph, string name)
		{
			return TexturePlayableOutput.Create(graph, name, null);
		}
	}
}
