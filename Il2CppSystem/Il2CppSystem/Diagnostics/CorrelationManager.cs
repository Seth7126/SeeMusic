using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000100 RID: 256
	public class CorrelationManager : Object
	{
		// Token: 0x06000D8B RID: 3467 RVA: 0x00045864 File Offset: 0x00043A64
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CorrelationManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x000458B0 File Offset: 0x00043AB0
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00045900 File Offset: 0x00043B00
		public unsafe Guid ActivityId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577570, XrefRangeEnd = 577575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_get_ActivityId_Public_get_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577575, XrefRangeEnd = 577581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_set_ActivityId_Public_set_Void_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00045954 File Offset: 0x00043B54
		public unsafe Stack LogicalOperationStack
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577581, XrefRangeEnd = 577582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_get_LogicalOperationStack_Public_get_Stack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr3) : null;
			}
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000459AC File Offset: 0x00043BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577582, XrefRangeEnd = 577591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartLogicalOperation(Object operationId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operationId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_StartLogicalOperation_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00045A08 File Offset: 0x00043C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577591, XrefRangeEnd = 577596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartLogicalOperation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_StartLogicalOperation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00045A4C File Offset: 0x00043C4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577596, XrefRangeEnd = 577598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopLogicalOperation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_StopLogicalOperation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00045A90 File Offset: 0x00043C90
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 577603, RefRangeEnd = 577609, XrefRangeStart = 577598, XrefRangeEnd = 577603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stack GetLogicalOperationStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorrelationManager.NativeMethodInfoPtr_GetLogicalOperationStack_Private_Stack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr3) : null;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00045AE8 File Offset: 0x00043CE8
		// Note: this type is marked as 'beforefieldinit'.
		static CorrelationManager()
		{
			Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "CorrelationManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr);
			CorrelationManager.NativeFieldInfoPtr_transactionSlotName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, "transactionSlotName");
			CorrelationManager.NativeFieldInfoPtr_activityIdSlotName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, "activityIdSlotName");
			CorrelationManager.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664920);
			CorrelationManager.NativeMethodInfoPtr_get_ActivityId_Public_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664921);
			CorrelationManager.NativeMethodInfoPtr_set_ActivityId_Public_set_Void_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664922);
			CorrelationManager.NativeMethodInfoPtr_get_LogicalOperationStack_Public_get_Stack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664923);
			CorrelationManager.NativeMethodInfoPtr_StartLogicalOperation_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664924);
			CorrelationManager.NativeMethodInfoPtr_StartLogicalOperation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664925);
			CorrelationManager.NativeMethodInfoPtr_StopLogicalOperation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664926);
			CorrelationManager.NativeMethodInfoPtr_GetLogicalOperationStack_Private_Stack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorrelationManager>.NativeClassPtr, 100664927);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0000257C File Offset: 0x0000077C
		public CorrelationManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00045BE0 File Offset: 0x00043DE0
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x00045C00 File Offset: 0x00043E00
		public unsafe static string transactionSlotName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CorrelationManager.NativeFieldInfoPtr_transactionSlotName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CorrelationManager.NativeFieldInfoPtr_transactionSlotName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00045C18 File Offset: 0x00043E18
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x00045C38 File Offset: 0x00043E38
		public unsafe static string activityIdSlotName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CorrelationManager.NativeFieldInfoPtr_activityIdSlotName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CorrelationManager.NativeFieldInfoPtr_activityIdSlotName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeFieldInfoPtr_transactionSlotName;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeFieldInfoPtr_activityIdSlotName;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_get_ActivityId_Public_get_Guid_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_set_ActivityId_Public_set_Void_Guid_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_get_LogicalOperationStack_Public_get_Stack_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_StartLogicalOperation_Public_Void_Object_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_StartLogicalOperation_Public_Void_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_StopLogicalOperation_Public_Void_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_GetLogicalOperationStack_Private_Stack_0;
	}
}
