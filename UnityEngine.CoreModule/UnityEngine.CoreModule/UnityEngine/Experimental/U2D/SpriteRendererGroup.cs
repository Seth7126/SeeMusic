using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Experimental.U2D
{
	// Token: 0x0200098D RID: 2445
	public class SpriteRendererGroup : Object
	{
		// Token: 0x060033FB RID: 13307 RVA: 0x000A9480 File Offset: 0x000A7680
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteRendererGroup()
		{
			Il2CppClassPointerStore<SpriteRendererGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.U2D", "SpriteRendererGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteRendererGroup>.NativeClassPtr);
			SpriteRendererGroup.AddRenderersDelegateField = IL2CPP.ResolveICall<SpriteRendererGroup.AddRenderersDelegate>("UnityEngine.Experimental.U2D.SpriteRendererGroup::AddRenderers");
			SpriteRendererGroup.ClearDelegateField = IL2CPP.ResolveICall<SpriteRendererGroup.ClearDelegate>("UnityEngine.Experimental.U2D.SpriteRendererGroup::Clear");
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SpriteRendererGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void AddRenderers(Unity.Collections.NativeArray<SpriteIntermediateRendererInfo> renderers)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000A94CE File Offset: 0x000A76CE
		public unsafe static void AddRenderers(void* renderers, int count)
		{
			SpriteRendererGroup.AddRenderersDelegateField(IL2CPP.Il2CppObjectBaseToPtr(renderers), count);
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000A94E7 File Offset: 0x000A76E7
		public static void Clear()
		{
			SpriteRendererGroup.ClearDelegateField();
		}

		// Token: 0x04002121 RID: 8481
		private static readonly SpriteRendererGroup.AddRenderersDelegate AddRenderersDelegateField;

		// Token: 0x04002122 RID: 8482
		private static readonly SpriteRendererGroup.ClearDelegate ClearDelegateField;

		// Token: 0x0200098E RID: 2446
		// (Invoke) Token: 0x06003401 RID: 13313
		private delegate void AddRenderersDelegate(IntPtr renderers, int count);

		// Token: 0x0200098F RID: 2447
		// (Invoke) Token: 0x06003403 RID: 13315
		private delegate void ClearDelegate();
	}
}
