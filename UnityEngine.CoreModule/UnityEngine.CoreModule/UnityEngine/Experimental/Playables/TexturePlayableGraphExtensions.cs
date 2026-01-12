using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x02000CC3 RID: 3267
	public static class TexturePlayableGraphExtensions
	{
		// Token: 0x06003D87 RID: 15751 RVA: 0x000B6058 File Offset: 0x000B4258
		public static bool InternalCreateTextureOutput(ref UnityEngine.Playables.PlayableGraph graph, string name, out UnityEngine.Playables.PlayableOutputHandle handle)
		{
			return TexturePlayableGraphExtensions.InternalCreateTextureOutputDelegateField(ref graph, IL2CPP.ManagedStringToIl2Cpp(name), out handle);
		}

		// Token: 0x040027C7 RID: 10183
		private static readonly TexturePlayableGraphExtensions.InternalCreateTextureOutputDelegate InternalCreateTextureOutputDelegateField = IL2CPP.ResolveICall<TexturePlayableGraphExtensions.InternalCreateTextureOutputDelegate>("UnityEngine.Experimental.Playables.TexturePlayableGraphExtensions::InternalCreateTextureOutput");

		// Token: 0x02000CC4 RID: 3268
		// (Invoke) Token: 0x06003D8A RID: 15754
		private delegate bool InternalCreateTextureOutputDelegate(IntPtr graph, IntPtr name, [Out] IntPtr handle);
	}
}
