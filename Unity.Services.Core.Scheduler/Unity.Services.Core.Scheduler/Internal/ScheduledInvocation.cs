using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000006 RID: 6
	public class ScheduledInvocation : Object
	{
		// Token: 0x06000042 RID: 66 RVA: 0x0000340C File Offset: 0x0000160C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScheduledInvocation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledInvocation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003458 File Offset: 0x00001658
		// Note: this type is marked as 'beforefieldinit'.
		static ScheduledInvocation()
		{
			Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "ScheduledInvocation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr);
			ScheduledInvocation.NativeFieldInfoPtr_Action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr, "Action");
			ScheduledInvocation.NativeFieldInfoPtr_InvocationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr, "InvocationTime");
			ScheduledInvocation.NativeFieldInfoPtr_ActionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr, "ActionId");
			ScheduledInvocation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledInvocation>.NativeClassPtr, 100663323);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002408 File Offset: 0x00000608
		public ScheduledInvocation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000034D8 File Offset: 0x000016D8
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000350C File Offset: 0x0000170C
		public unsafe Action Action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledInvocation.NativeFieldInfoPtr_Action);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledInvocation.NativeFieldInfoPtr_Action), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003534 File Offset: 0x00001734
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000355C File Offset: 0x0000175C
		public unsafe DateTime InvocationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledInvocation.NativeFieldInfoPtr_InvocationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledInvocation.NativeFieldInfoPtr_InvocationTime)) = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003580 File Offset: 0x00001780
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000035A8 File Offset: 0x000017A8
		public unsafe long ActionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledInvocation.NativeFieldInfoPtr_ActionId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledInvocation.NativeFieldInfoPtr_ActionId)) = value;
			}
		}

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_Action;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_InvocationTime;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_ActionId;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
