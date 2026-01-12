using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Data
{
	// Token: 0x02000053 RID: 83
	public class DataViewSettingCollection : Object
	{
		// Token: 0x17000207 RID: 519
		public unsafe virtual DataViewSetting this[DataTable table]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692862, XrefRangeEnd = 692864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataViewSettingCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_DataViewSetting_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataViewSetting>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692864, XrefRangeEnd = 692871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataViewSettingCollection.NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_DataTable_DataViewSetting_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0002F488 File Offset: 0x0002D688
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692872, RefRangeEnd = 692874, XrefRangeStart = 692871, XrefRangeEnd = 692872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSettingCollection.NativeMethodInfoPtr_Remove_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0002F4E4 File Offset: 0x0002D6E4
		// Note: this type is marked as 'beforefieldinit'.
		static DataViewSettingCollection()
		{
			Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataViewSettingCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr);
			DataViewSettingCollection.NativeFieldInfoPtr__dataViewManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr, "_dataViewManager");
			DataViewSettingCollection.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr, "_list");
			DataViewSettingCollection.NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_DataViewSetting_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr, 100664551);
			DataViewSettingCollection.NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_DataTable_DataViewSetting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr, 100664552);
			DataViewSettingCollection.NativeMethodInfoPtr_Remove_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSettingCollection>.NativeClassPtr, 100664553);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataViewSettingCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0002F578 File Offset: 0x0002D778
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0002F5AC File Offset: 0x0002D7AC
		public unsafe DataViewManager _dataViewManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSettingCollection.NativeFieldInfoPtr__dataViewManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataViewManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSettingCollection.NativeFieldInfoPtr__dataViewManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0002F5D4 File Offset: 0x0002D7D4
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x0002F608 File Offset: 0x0002D808
		public unsafe Hashtable _list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSettingCollection.NativeFieldInfoPtr__list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSettingCollection.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeFieldInfoPtr__dataViewManager;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeFieldInfoPtr__list;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_New_get_DataViewSetting_DataTable_0;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_New_set_Void_DataTable_DataViewSetting_0;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_Void_DataTable_0;
	}
}
