using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000047 RID: 71
	public sealed class DataTableClearEventArgs : EventArgs
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x0002A494 File Offset: 0x00028694
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 691616, RefRangeEnd = 691617, XrefRangeStart = 691611, XrefRangeEnd = 691616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTableClearEventArgs(DataTable dataTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTableClearEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTableClearEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0002A4F8 File Offset: 0x000286F8
		// Note: this type is marked as 'beforefieldinit'.
		static DataTableClearEventArgs()
		{
			Il2CppClassPointerStore<DataTableClearEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataTableClearEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataTableClearEventArgs>.NativeClassPtr);
			DataTableClearEventArgs.NativeFieldInfoPtr_field_Private_DataTable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTableClearEventArgs>.NativeClassPtr, "<Table>k__BackingField");
			DataTableClearEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTableClearEventArgs>.NativeClassPtr, 100664426);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public DataTableClearEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0002A550 File Offset: 0x00028750
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x0002A584 File Offset: 0x00028784
		public unsafe DataTable field_Private_DataTable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTableClearEventArgs.NativeFieldInfoPtr_field_Private_DataTable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTableClearEventArgs.NativeFieldInfoPtr_field_Private_DataTable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000594 RID: 1428
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DataTable_0;

		// Token: 0x04000595 RID: 1429
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_0;
	}
}
