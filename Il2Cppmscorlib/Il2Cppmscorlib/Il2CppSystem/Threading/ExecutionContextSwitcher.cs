using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000285 RID: 645
	public sealed class ExecutionContextSwitcher : ValueType
	{
		// Token: 0x06001F57 RID: 8023 RVA: 0x000B83F0 File Offset: 0x000B65F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291392, XrefRangeEnd = 1291393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UndoNoThrow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContextSwitcher.NativeMethodInfoPtr_UndoNoThrow_Internal_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x000B8448 File Offset: 0x000B6648
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1291400, RefRangeEnd = 1291411, XrefRangeStart = 1291393, XrefRangeEnd = 1291400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Undo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContextSwitcher.NativeMethodInfoPtr_Undo_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x000B8490 File Offset: 0x000B6690
		// Note: this type is marked as 'beforefieldinit'.
		static ExecutionContextSwitcher()
		{
			Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ExecutionContextSwitcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr);
			ExecutionContextSwitcher.NativeFieldInfoPtr_outerEC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr, "outerEC");
			ExecutionContextSwitcher.NativeFieldInfoPtr_outerECBelongsToScope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr, "outerECBelongsToScope");
			ExecutionContextSwitcher.NativeFieldInfoPtr_hecsw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr, "hecsw");
			ExecutionContextSwitcher.NativeFieldInfoPtr_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr, "thread");
			ExecutionContextSwitcher.NativeMethodInfoPtr_UndoNoThrow_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr, 100668027);
			ExecutionContextSwitcher.NativeMethodInfoPtr_Undo_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr, 100668028);
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ExecutionContextSwitcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x000B8538 File Offset: 0x000B6738
		public ExecutionContextSwitcher()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecutionContextSwitcher>.NativeClassPtr))
		{
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x000B854C File Offset: 0x000B674C
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x000B857E File Offset: 0x000B677E
		public ExecutionContext.Reader outerEC
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_outerEC);
				return new ExecutionContext.Reader(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_outerEC), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x000B85B4 File Offset: 0x000B67B4
		// (set) Token: 0x06001F5F RID: 8031 RVA: 0x000B85DC File Offset: 0x000B67DC
		public unsafe bool outerECBelongsToScope
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_outerECBelongsToScope);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_outerECBelongsToScope)) = value;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x000B8600 File Offset: 0x000B6800
		// (set) Token: 0x06001F61 RID: 8033 RVA: 0x000B8634 File Offset: 0x000B6834
		public unsafe Object hecsw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_hecsw);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_hecsw), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x000B865C File Offset: 0x000B685C
		// (set) Token: 0x06001F63 RID: 8035 RVA: 0x000B8690 File Offset: 0x000B6890
		public unsafe Thread thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_thread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContextSwitcher.NativeFieldInfoPtr_thread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E11 RID: 7697
		private static readonly IntPtr NativeFieldInfoPtr_outerEC;

		// Token: 0x04001E12 RID: 7698
		private static readonly IntPtr NativeFieldInfoPtr_outerECBelongsToScope;

		// Token: 0x04001E13 RID: 7699
		private static readonly IntPtr NativeFieldInfoPtr_hecsw;

		// Token: 0x04001E14 RID: 7700
		private static readonly IntPtr NativeFieldInfoPtr_thread;

		// Token: 0x04001E15 RID: 7701
		private static readonly IntPtr NativeMethodInfoPtr_UndoNoThrow_Internal_Boolean_0;

		// Token: 0x04001E16 RID: 7702
		private static readonly IntPtr NativeMethodInfoPtr_Undo_Internal_Void_0;
	}
}
