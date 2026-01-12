using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Runtime.ExceptionServices;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000321 RID: 801
	public class TaskExceptionHolder : Object
	{
		// Token: 0x06002628 RID: 9768 RVA: 0x000DA098 File Offset: 0x000D8298
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskExceptionHolder(Task task)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr__ctor_Internal_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000DA0FC File Offset: 0x000D82FC
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldFailFastOnUnobservedException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_ShouldFailFastOnUnobservedException_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000DA140 File Offset: 0x000D8340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301886, XrefRangeEnd = 1301911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TaskExceptionHolder.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x000DA190 File Offset: 0x000D8390
		public unsafe bool ContainsFaultList
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301911, XrefRangeEnd = 1301912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_get_ContainsFaultList_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000DA1E0 File Offset: 0x000D83E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301912, XrefRangeEnd = 1301926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Object exceptionObject, bool representsCancellation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref representsCancellation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_Add_Internal_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000DA24C File Offset: 0x000D844C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301926, XrefRangeEnd = 1301939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCancellationException(Object exceptionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_SetCancellationException_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x000DA2A8 File Offset: 0x000D84A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1301993, RefRangeEnd = 1301995, XrefRangeStart = 1301939, XrefRangeEnd = 1301993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFaultException(Object exceptionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_AddFaultException_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000DA304 File Offset: 0x000D8504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301995, XrefRangeEnd = 1302001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkAsUnhandled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_MarkAsUnhandled_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000DA348 File Offset: 0x000D8548
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302007, RefRangeEnd = 1302008, XrefRangeStart = 1302001, XrefRangeEnd = 1302007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkAsHandled(bool calledFromFinalizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calledFromFinalizer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_MarkAsHandled_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000DA39C File Offset: 0x000D859C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1302026, RefRangeEnd = 1302028, XrefRangeStart = 1302008, XrefRangeEnd = 1302026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calledFromFinalizer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(includeThisException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_CreateExceptionObject_Internal_AggregateException_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateException>(intPtr3) : null;
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000DA41C File Offset: 0x000D861C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302028, XrefRangeEnd = 1302041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_GetExceptionDispatchInfos_Internal_ReadOnlyCollection_1_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ExceptionDispatchInfo>>(intPtr3) : null;
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x000DA474 File Offset: 0x000D8674
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskExceptionHolder.NativeMethodInfoPtr_GetCancellationExceptionDispatchInfo_Internal_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x000DA4CC File Offset: 0x000D86CC
		// Note: this type is marked as 'beforefieldinit'.
		static TaskExceptionHolder()
		{
			Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskExceptionHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr);
			TaskExceptionHolder.NativeFieldInfoPtr_s_failFastOnUnobservedException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, "s_failFastOnUnobservedException");
			TaskExceptionHolder.NativeFieldInfoPtr_m_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, "m_task");
			TaskExceptionHolder.NativeFieldInfoPtr_m_faultExceptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, "m_faultExceptions");
			TaskExceptionHolder.NativeFieldInfoPtr_m_cancellationException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, "m_cancellationException");
			TaskExceptionHolder.NativeFieldInfoPtr_m_isHandled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, "m_isHandled");
			TaskExceptionHolder.NativeMethodInfoPtr__ctor_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668815);
			TaskExceptionHolder.NativeMethodInfoPtr_ShouldFailFastOnUnobservedException_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668816);
			TaskExceptionHolder.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668817);
			TaskExceptionHolder.NativeMethodInfoPtr_get_ContainsFaultList_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668818);
			TaskExceptionHolder.NativeMethodInfoPtr_Add_Internal_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668819);
			TaskExceptionHolder.NativeMethodInfoPtr_SetCancellationException_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668820);
			TaskExceptionHolder.NativeMethodInfoPtr_AddFaultException_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668821);
			TaskExceptionHolder.NativeMethodInfoPtr_MarkAsUnhandled_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668822);
			TaskExceptionHolder.NativeMethodInfoPtr_MarkAsHandled_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668823);
			TaskExceptionHolder.NativeMethodInfoPtr_CreateExceptionObject_Internal_AggregateException_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668824);
			TaskExceptionHolder.NativeMethodInfoPtr_GetExceptionDispatchInfos_Internal_ReadOnlyCollection_1_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668825);
			TaskExceptionHolder.NativeMethodInfoPtr_GetCancellationExceptionDispatchInfo_Internal_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskExceptionHolder>.NativeClassPtr, 100668826);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskExceptionHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x000DA650 File Offset: 0x000D8850
		// (set) Token: 0x06002637 RID: 9783 RVA: 0x000DA66E File Offset: 0x000D886E
		public unsafe static bool s_failFastOnUnobservedException
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TaskExceptionHolder.NativeFieldInfoPtr_s_failFastOnUnobservedException, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TaskExceptionHolder.NativeFieldInfoPtr_s_failFastOnUnobservedException, (void*)(&value));
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002638 RID: 9784 RVA: 0x000DA680 File Offset: 0x000D8880
		// (set) Token: 0x06002639 RID: 9785 RVA: 0x000DA6B4 File Offset: 0x000D88B4
		public unsafe Task m_task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600263A RID: 9786 RVA: 0x000DA6DC File Offset: 0x000D88DC
		// (set) Token: 0x0600263B RID: 9787 RVA: 0x000DA710 File Offset: 0x000D8910
		public unsafe LowLevelListWithIList<ExceptionDispatchInfo> m_faultExceptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_faultExceptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LowLevelListWithIList<ExceptionDispatchInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_faultExceptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x0600263C RID: 9788 RVA: 0x000DA738 File Offset: 0x000D8938
		// (set) Token: 0x0600263D RID: 9789 RVA: 0x000DA76C File Offset: 0x000D896C
		public unsafe ExceptionDispatchInfo m_cancellationException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_cancellationException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_cancellationException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000DA794 File Offset: 0x000D8994
		// (set) Token: 0x0600263F RID: 9791 RVA: 0x000DA7BC File Offset: 0x000D89BC
		public unsafe bool m_isHandled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_isHandled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskExceptionHolder.NativeFieldInfoPtr_m_isHandled)) = value;
			}
		}

		// Token: 0x040022CA RID: 8906
		private static readonly IntPtr NativeFieldInfoPtr_s_failFastOnUnobservedException;

		// Token: 0x040022CB RID: 8907
		private static readonly IntPtr NativeFieldInfoPtr_m_task;

		// Token: 0x040022CC RID: 8908
		private static readonly IntPtr NativeFieldInfoPtr_m_faultExceptions;

		// Token: 0x040022CD RID: 8909
		private static readonly IntPtr NativeFieldInfoPtr_m_cancellationException;

		// Token: 0x040022CE RID: 8910
		private static readonly IntPtr NativeFieldInfoPtr_m_isHandled;

		// Token: 0x040022CF RID: 8911
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Task_0;

		// Token: 0x040022D0 RID: 8912
		private static readonly IntPtr NativeMethodInfoPtr_ShouldFailFastOnUnobservedException_Private_Static_Boolean_0;

		// Token: 0x040022D1 RID: 8913
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040022D2 RID: 8914
		private static readonly IntPtr NativeMethodInfoPtr_get_ContainsFaultList_Internal_get_Boolean_0;

		// Token: 0x040022D3 RID: 8915
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_Object_Boolean_0;

		// Token: 0x040022D4 RID: 8916
		private static readonly IntPtr NativeMethodInfoPtr_SetCancellationException_Private_Void_Object_0;

		// Token: 0x040022D5 RID: 8917
		private static readonly IntPtr NativeMethodInfoPtr_AddFaultException_Private_Void_Object_0;

		// Token: 0x040022D6 RID: 8918
		private static readonly IntPtr NativeMethodInfoPtr_MarkAsUnhandled_Private_Void_0;

		// Token: 0x040022D7 RID: 8919
		private static readonly IntPtr NativeMethodInfoPtr_MarkAsHandled_Internal_Void_Boolean_0;

		// Token: 0x040022D8 RID: 8920
		private static readonly IntPtr NativeMethodInfoPtr_CreateExceptionObject_Internal_AggregateException_Boolean_Exception_0;

		// Token: 0x040022D9 RID: 8921
		private static readonly IntPtr NativeMethodInfoPtr_GetExceptionDispatchInfos_Internal_ReadOnlyCollection_1_ExceptionDispatchInfo_0;

		// Token: 0x040022DA RID: 8922
		private static readonly IntPtr NativeMethodInfoPtr_GetCancellationExceptionDispatchInfo_Internal_ExceptionDispatchInfo_0;
	}
}
