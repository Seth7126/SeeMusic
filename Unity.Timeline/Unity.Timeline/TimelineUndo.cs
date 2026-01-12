using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200004C RID: 76
	public static class TimelineUndo : Object
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x00015FE0 File Offset: 0x000141E0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1136664, RefRangeEnd = 1136674, XrefRangeStart = 1136657, XrefRangeEnd = 1136664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushDestroyUndo(TimelineAsset timeline, Object thingToDirty, Object objectToDestroy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeline);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(thingToDirty);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectToDestroy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineUndo.NativeMethodInfoPtr_PushDestroyUndo_Public_Static_Void_TimelineAsset_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001605A File Offset: 0x0001425A
		// Note: this type is marked as 'beforefieldinit'.
		static TimelineUndo()
		{
			Il2CppClassPointerStore<TimelineUndo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimelineUndo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineUndo>.NativeClassPtr);
			TimelineUndo.NativeMethodInfoPtr_PushDestroyUndo_Public_Static_Void_TimelineAsset_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineUndo>.NativeClassPtr, 100663845);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000225C File Offset: 0x0000045C
		public TimelineUndo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_PushDestroyUndo_Public_Static_Void_TimelineAsset_Object_Object_0;
	}
}
