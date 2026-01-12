using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200010E RID: 270
	[Serializable]
	public sealed class MotionBlurModeParameter : VolumeParameter<MotionBlurMode>
	{
		// Token: 0x06001009 RID: 4105 RVA: 0x00049748 File Offset: 0x00047948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734185, XrefRangeEnd = 734188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MotionBlurModeParameter(MotionBlurMode value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MotionBlurModeParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionBlurModeParameter.NativeMethodInfoPtr__ctor_Public_Void_MotionBlurMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x000497B8 File Offset: 0x000479B8
		// Note: this type is marked as 'beforefieldinit'.
		static MotionBlurModeParameter()
		{
			Il2CppClassPointerStore<MotionBlurModeParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "MotionBlurModeParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MotionBlurModeParameter>.NativeClassPtr);
			MotionBlurModeParameter.NativeMethodInfoPtr__ctor_Public_Void_MotionBlurMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionBlurModeParameter>.NativeClassPtr, 100664857);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x000497F1 File Offset: 0x000479F1
		public MotionBlurModeParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MotionBlurMode_Boolean_0;
	}
}
