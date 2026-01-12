using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000036 RID: 54
	public sealed class DataRowBuilder : Object
	{
		// Token: 0x0600047D RID: 1149 RVA: 0x0001D034 File Offset: 0x0001B234
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 424026, RefRangeEnd = 424048, XrefRangeStart = 424026, XrefRangeEnd = 424048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowBuilder(DataTable table, int record)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRowBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowBuilder.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001D0AC File Offset: 0x0001B2AC
		// Note: this type is marked as 'beforefieldinit'.
		static DataRowBuilder()
		{
			Il2CppClassPointerStore<DataRowBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRowBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRowBuilder>.NativeClassPtr);
			DataRowBuilder.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowBuilder>.NativeClassPtr, "_table");
			DataRowBuilder.NativeFieldInfoPtr__record = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowBuilder>.NativeClassPtr, "_record");
			DataRowBuilder.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowBuilder>.NativeClassPtr, 100664086);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataRowBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0001D118 File Offset: 0x0001B318
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0001D14C File Offset: 0x0001B34C
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowBuilder.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowBuilder.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001D174 File Offset: 0x0001B374
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0001D19C File Offset: 0x0001B39C
		public unsafe int _record
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowBuilder.NativeFieldInfoPtr__record);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowBuilder.NativeFieldInfoPtr__record)) = value;
			}
		}

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeFieldInfoPtr__record;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Int32_0;
	}
}
