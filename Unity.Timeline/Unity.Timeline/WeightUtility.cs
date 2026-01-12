using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x0200004E RID: 78
	public static class WeightUtility : Object
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x00016240 File Offset: 0x00014440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136693, XrefRangeEnd = 1136710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float NormalizeMixer(Playable mixer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mixer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeightUtility.NativeMethodInfoPtr_NormalizeMixer_Public_Static_Single_Playable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00016293 File Offset: 0x00014493
		// Note: this type is marked as 'beforefieldinit'.
		static WeightUtility()
		{
			Il2CppClassPointerStore<WeightUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "WeightUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeightUtility>.NativeClassPtr);
			WeightUtility.NativeMethodInfoPtr_NormalizeMixer_Public_Static_Single_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeightUtility>.NativeClassPtr, 100663848);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000225C File Offset: 0x0000045C
		public WeightUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_NormalizeMixer_Public_Static_Single_Playable_0;
	}
}
