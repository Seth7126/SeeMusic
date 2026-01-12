using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Data
{
	// Token: 0x02000050 RID: 80
	public class DataViewManager : MarshalByValueComponent
	{
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0002EC74 File Offset: 0x0002CE74
		public unsafe DataViewSettingCollection DataViewSettings
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewManager.NativeMethodInfoPtr_get_DataViewSettings_Public_get_DataViewSettingCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataViewSettingCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0002ECCC File Offset: 0x0002CECC
		// Note: this type is marked as 'beforefieldinit'.
		static DataViewManager()
		{
			Il2CppClassPointerStore<DataViewManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataViewManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataViewManager>.NativeClassPtr);
			DataViewManager.NativeFieldInfoPtr__dataViewSettingsCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewManager>.NativeClassPtr, "_dataViewSettingsCollection");
			DataViewManager.NativeFieldInfoPtr__nViews = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewManager>.NativeClassPtr, "_nViews");
			DataViewManager.NativeFieldInfoPtr_s_notSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewManager>.NativeClassPtr, "s_notSupported");
			DataViewManager.NativeMethodInfoPtr_get_DataViewSettings_Public_get_DataViewSettingCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewManager>.NativeClassPtr, 100664542);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00009EE4 File Offset: 0x000080E4
		public DataViewManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0002ED4C File Offset: 0x0002CF4C
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0002ED80 File Offset: 0x0002CF80
		public unsafe DataViewSettingCollection _dataViewSettingsCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewManager.NativeFieldInfoPtr__dataViewSettingsCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataViewSettingCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewManager.NativeFieldInfoPtr__dataViewSettingsCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0002EDA8 File Offset: 0x0002CFA8
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0002EDD0 File Offset: 0x0002CFD0
		public unsafe int _nViews
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewManager.NativeFieldInfoPtr__nViews);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewManager.NativeFieldInfoPtr__nViews)) = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0002EDF4 File Offset: 0x0002CFF4
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0002EE1F File Offset: 0x0002D01F
		public unsafe static NotSupportedException s_notSupported
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataViewManager.NativeFieldInfoPtr_s_notSupported, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotSupportedException>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataViewManager.NativeFieldInfoPtr_s_notSupported, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeFieldInfoPtr__dataViewSettingsCollection;

		// Token: 0x04000630 RID: 1584
		private static readonly IntPtr NativeFieldInfoPtr__nViews;

		// Token: 0x04000631 RID: 1585
		private static readonly IntPtr NativeFieldInfoPtr_s_notSupported;

		// Token: 0x04000632 RID: 1586
		private static readonly IntPtr NativeMethodInfoPtr_get_DataViewSettings_Public_get_DataViewSettingCollection_0;
	}
}
