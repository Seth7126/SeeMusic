using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200004D RID: 77
	public static class TimeUtility : Object
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x00016094 File Offset: 0x00014294
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1136690, RefRangeEnd = 1136693, XrefRangeStart = 1136674, XrefRangeEnd = 1136690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetAnimationClipLength(AnimationClip clip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeUtility.NativeMethodInfoPtr_GetAnimationClipLength_Public_Static_Double_AnimationClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000160EC File Offset: 0x000142EC
		// Note: this type is marked as 'beforefieldinit'.
		static TimeUtility()
		{
			Il2CppClassPointerStore<TimeUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimeUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeUtility>.NativeClassPtr);
			TimeUtility.NativeFieldInfoPtr_kTimeEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeUtility>.NativeClassPtr, "kTimeEpsilon");
			TimeUtility.NativeFieldInfoPtr_kFrameRateEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeUtility>.NativeClassPtr, "kFrameRateEpsilon");
			TimeUtility.NativeFieldInfoPtr_k_MaxTimelineDurationInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeUtility>.NativeClassPtr, "k_MaxTimelineDurationInSeconds");
			TimeUtility.NativeFieldInfoPtr_kFrameRateRounding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeUtility>.NativeClassPtr, "kFrameRateRounding");
			TimeUtility.NativeMethodInfoPtr_GetAnimationClipLength_Public_Static_Double_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeUtility>.NativeClassPtr, 100663846);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000225C File Offset: 0x0000045C
		public TimeUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00016180 File Offset: 0x00014380
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0001619E File Offset: 0x0001439E
		public unsafe static double kTimeEpsilon
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeUtility.NativeFieldInfoPtr_kTimeEpsilon, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeUtility.NativeFieldInfoPtr_kTimeEpsilon, (void*)(&value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x000161B0 File Offset: 0x000143B0
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x000161CE File Offset: 0x000143CE
		public unsafe static double kFrameRateEpsilon
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeUtility.NativeFieldInfoPtr_kFrameRateEpsilon, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeUtility.NativeFieldInfoPtr_kFrameRateEpsilon, (void*)(&value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x000161E0 File Offset: 0x000143E0
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x000161FE File Offset: 0x000143FE
		public unsafe static double k_MaxTimelineDurationInSeconds
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeUtility.NativeFieldInfoPtr_k_MaxTimelineDurationInSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeUtility.NativeFieldInfoPtr_k_MaxTimelineDurationInSeconds, (void*)(&value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00016210 File Offset: 0x00014410
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0001622E File Offset: 0x0001442E
		public unsafe static double kFrameRateRounding
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimeUtility.NativeFieldInfoPtr_kFrameRateRounding, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeUtility.NativeFieldInfoPtr_kFrameRateRounding, (void*)(&value));
			}
		}

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_kTimeEpsilon;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr_kFrameRateEpsilon;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxTimelineDurationInSeconds;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeFieldInfoPtr_kFrameRateRounding;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_GetAnimationClipLength_Public_Static_Double_AnimationClip_0;
	}
}
