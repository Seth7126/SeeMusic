using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public sealed class MotionBlurQualityParameter : VolumeParameter<MotionBlurQuality>
	{
		// Token: 0x0600100C RID: 4108 RVA: 0x000497FC File Offset: 0x000479FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734188, XrefRangeEnd = 734191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MotionBlurQualityParameter(MotionBlurQuality value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MotionBlurQualityParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionBlurQualityParameter.NativeMethodInfoPtr__ctor_Public_Void_MotionBlurQuality_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0004986C File Offset: 0x00047A6C
		// Note: this type is marked as 'beforefieldinit'.
		static MotionBlurQualityParameter()
		{
			Il2CppClassPointerStore<MotionBlurQualityParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "MotionBlurQualityParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MotionBlurQualityParameter>.NativeClassPtr);
			MotionBlurQualityParameter.NativeMethodInfoPtr__ctor_Public_Void_MotionBlurQuality_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionBlurQualityParameter>.NativeClassPtr, 100664858);
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x000498A5 File Offset: 0x00047AA5
		public MotionBlurQualityParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MotionBlurQuality_Boolean_0;
	}
}
