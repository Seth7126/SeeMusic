using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000274 RID: 628
	public sealed class ImageEffectAllowedInSceneView : Attribute
	{
		// Token: 0x06000C57 RID: 3159 RVA: 0x0002502C File Offset: 0x0002322C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImageEffectAllowedInSceneView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImageEffectAllowedInSceneView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageEffectAllowedInSceneView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00025077 File Offset: 0x00023277
		// Note: this type is marked as 'beforefieldinit'.
		static ImageEffectAllowedInSceneView()
		{
			Il2CppClassPointerStore<ImageEffectAllowedInSceneView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ImageEffectAllowedInSceneView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageEffectAllowedInSceneView>.NativeClassPtr);
			ImageEffectAllowedInSceneView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageEffectAllowedInSceneView>.NativeClassPtr, 100664072);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x000020D4 File Offset: 0x000002D4
		public ImageEffectAllowedInSceneView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
