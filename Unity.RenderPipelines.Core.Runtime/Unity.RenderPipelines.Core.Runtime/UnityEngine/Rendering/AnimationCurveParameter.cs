using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000195 RID: 405
	[Serializable]
	public class AnimationCurveParameter : VolumeParameter<AnimationCurve>
	{
		// Token: 0x060012E7 RID: 4839 RVA: 0x0005CAF4 File Offset: 0x0005ACF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939156, XrefRangeEnd = 939159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationCurveParameter(AnimationCurve value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationCurveParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationCurveParameter.NativeMethodInfoPtr__ctor_Public_Void_AnimationCurve_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0005CB69 File Offset: 0x0005AD69
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationCurveParameter()
		{
			Il2CppClassPointerStore<AnimationCurveParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "AnimationCurveParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationCurveParameter>.NativeClassPtr);
			AnimationCurveParameter.NativeMethodInfoPtr__ctor_Public_Void_AnimationCurve_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationCurveParameter>.NativeClassPtr, 100665345);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0005CBA2 File Offset: 0x0005ADA2
		public AnimationCurveParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AnimationCurve_Boolean_0;
	}
}
