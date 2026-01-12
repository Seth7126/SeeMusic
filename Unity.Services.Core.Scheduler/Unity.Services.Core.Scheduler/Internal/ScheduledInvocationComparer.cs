using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000007 RID: 7
	public class ScheduledInvocationComparer : Object
	{
		// Token: 0x0600004B RID: 75 RVA: 0x000035CC File Offset: 0x000017CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184700, XrefRangeEnd = 1184705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Compare(ScheduledInvocation x, ScheduledInvocation y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledInvocationComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_ScheduledInvocation_ScheduledInvocation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000364C File Offset: 0x0000184C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScheduledInvocationComparer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScheduledInvocationComparer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledInvocationComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003698 File Offset: 0x00001898
		// Note: this type is marked as 'beforefieldinit'.
		static ScheduledInvocationComparer()
		{
			Il2CppClassPointerStore<ScheduledInvocationComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "ScheduledInvocationComparer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScheduledInvocationComparer>.NativeClassPtr);
			ScheduledInvocationComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_ScheduledInvocation_ScheduledInvocation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledInvocationComparer>.NativeClassPtr, 100663324);
			ScheduledInvocationComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledInvocationComparer>.NativeClassPtr, 100663325);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002408 File Offset: 0x00000608
		public ScheduledInvocationComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_ScheduledInvocation_ScheduledInvocation_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
