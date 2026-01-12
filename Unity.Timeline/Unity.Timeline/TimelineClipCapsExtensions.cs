using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000023 RID: 35
	public static class TimelineClipCapsExtensions : Object
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
		[CallerCount(0)]
		public unsafe static bool SupportsExtrapolation(this TimelineClip clip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClipCapsExtensions.NativeMethodInfoPtr_SupportsExtrapolation_Public_Static_Boolean_TimelineClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000FA38 File Offset: 0x0000DC38
		[CallerCount(0)]
		public unsafe static bool HasAny(this ClipCaps caps, ClipCaps flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref caps;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClipCapsExtensions.NativeMethodInfoPtr_HasAny_Public_Static_Boolean_ClipCaps_ClipCaps_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000FAA0 File Offset: 0x0000DCA0
		// Note: this type is marked as 'beforefieldinit'.
		static TimelineClipCapsExtensions()
		{
			Il2CppClassPointerStore<TimelineClipCapsExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimelineClipCapsExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineClipCapsExtensions>.NativeClassPtr);
			TimelineClipCapsExtensions.NativeMethodInfoPtr_SupportsExtrapolation_Public_Static_Boolean_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClipCapsExtensions>.NativeClassPtr, 100663679);
			TimelineClipCapsExtensions.NativeMethodInfoPtr_HasAny_Public_Static_Boolean_ClipCaps_ClipCaps_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClipCapsExtensions>.NativeClassPtr, 100663680);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000225C File Offset: 0x0000045C
		public TimelineClipCapsExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_SupportsExtrapolation_Public_Static_Boolean_TimelineClip_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_HasAny_Public_Static_Boolean_ClipCaps_ClipCaps_0;
	}
}
