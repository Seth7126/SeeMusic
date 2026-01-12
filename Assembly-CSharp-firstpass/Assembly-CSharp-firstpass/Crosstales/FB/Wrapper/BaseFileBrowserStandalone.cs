using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Crosstales.FB.Wrapper
{
	// Token: 0x02000063 RID: 99
	public class BaseFileBrowserStandalone : BaseFileBrowser
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001E464 File Offset: 0x0001C664
		public unsafe override bool canOpenFile
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canOpenFile_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0001E4C0 File Offset: 0x0001C6C0
		public unsafe override bool canOpenFolder
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canOpenFolder_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0001E51C File Offset: 0x0001C71C
		public unsafe override bool canSaveFile
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canSaveFile_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0001E578 File Offset: 0x0001C778
		public unsafe override bool canOpenMultipleFiles
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001E5D4 File Offset: 0x0001C7D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseFileBrowserStandalone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowserStandalone.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001E620 File Offset: 0x0001C820
		// Note: this type is marked as 'beforefieldinit'.
		static BaseFileBrowserStandalone()
		{
			Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Wrapper", "BaseFileBrowserStandalone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr);
			BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canOpenFile_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr, 100663984);
			BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canOpenFolder_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr, 100663985);
			BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canSaveFile_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr, 100663986);
			BaseFileBrowserStandalone.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr, 100663987);
			BaseFileBrowserStandalone.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowserStandalone>.NativeClassPtr, 100663988);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001E6B4 File Offset: 0x0001C8B4
		public BaseFileBrowserStandalone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFile_Public_Virtual_get_Boolean_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFolder_Public_Virtual_get_Boolean_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_get_canSaveFile_Public_Virtual_get_Boolean_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Virtual_get_Boolean_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
