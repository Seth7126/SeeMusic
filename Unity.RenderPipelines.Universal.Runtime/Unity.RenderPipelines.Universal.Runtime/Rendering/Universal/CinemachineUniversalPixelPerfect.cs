using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200000D RID: 13
	public class CinemachineUniversalPixelPerfect : MonoBehaviour
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00004888 File Offset: 0x00002A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720294, XrefRangeEnd = 720300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CinemachineUniversalPixelPerfect.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000048CC File Offset: 0x00002ACC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CinemachineUniversalPixelPerfect()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CinemachineUniversalPixelPerfect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CinemachineUniversalPixelPerfect.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004918 File Offset: 0x00002B18
		// Note: this type is marked as 'beforefieldinit'.
		static CinemachineUniversalPixelPerfect()
		{
			Il2CppClassPointerStore<CinemachineUniversalPixelPerfect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "CinemachineUniversalPixelPerfect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CinemachineUniversalPixelPerfect>.NativeClassPtr);
			CinemachineUniversalPixelPerfect.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CinemachineUniversalPixelPerfect>.NativeClassPtr, 100663353);
			CinemachineUniversalPixelPerfect.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CinemachineUniversalPixelPerfect>.NativeClassPtr, 100663354);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002FC4 File Offset: 0x000011C4
		public CinemachineUniversalPixelPerfect(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
