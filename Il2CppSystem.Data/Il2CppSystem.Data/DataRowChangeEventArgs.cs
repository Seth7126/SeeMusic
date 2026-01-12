using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000038 RID: 56
	public class DataRowChangeEventArgs : EventArgs
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x0001D1C0 File Offset: 0x0001B3C0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 685216, RefRangeEnd = 685224, XrefRangeStart = 685211, XrefRangeEnd = 685216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventArgs(DataRow row, DataRowAction action)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRowChangeEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001D238 File Offset: 0x0001B438
		// Note: this type is marked as 'beforefieldinit'.
		static DataRowChangeEventArgs()
		{
			Il2CppClassPointerStore<DataRowChangeEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRowChangeEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRowChangeEventArgs>.NativeClassPtr);
			DataRowChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowChangeEventArgs>.NativeClassPtr, "<Row>k__BackingField");
			DataRowChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRowAction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowChangeEventArgs>.NativeClassPtr, "<Action>k__BackingField");
			DataRowChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowChangeEventArgs>.NativeClassPtr, 100664087);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public DataRowChangeEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0001D2A4 File Offset: 0x0001B4A4
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0001D2D8 File Offset: 0x0001B4D8
		public unsafe DataRow field_Private_DataRow_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRow_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0001D300 File Offset: 0x0001B500
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x0001D328 File Offset: 0x0001B528
		public unsafe DataRowAction field_Private_DataRowAction_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRowAction_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowChangeEventArgs.NativeFieldInfoPtr_field_Private_DataRowAction_0)) = value;
			}
		}

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DataRow_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DataRowAction_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataRow_DataRowAction_0;
	}
}
