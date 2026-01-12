using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Crosstales.FB.Wrapper
{
	// Token: 0x02000062 RID: 98
	public class BaseFileBrowser : Object
	{
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001CEEC File Offset: 0x0001B0EC
		public unsafe virtual bool canOpenFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_canOpenFile_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001CF48 File Offset: 0x0001B148
		public unsafe virtual bool canOpenFolder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_canOpenFolder_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001CFA4 File Offset: 0x0001B1A4
		public unsafe virtual bool canSaveFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_canSaveFile_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001D000 File Offset: 0x0001B200
		public unsafe virtual bool canOpenMultipleFiles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001D05C File Offset: 0x0001B25C
		public unsafe virtual bool canOpenMultipleFolders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001D0B8 File Offset: 0x0001B2B8
		public unsafe virtual bool isPlatformSupported
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_isPlatformSupported_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001D114 File Offset: 0x0001B314
		public unsafe virtual bool isWorkingInEditor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_isWorkingInEditor_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001D170 File Offset: 0x0001B370
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001D1C8 File Offset: 0x0001B3C8
		public unsafe virtual string CurrentOpenSingleFile
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001D22C File Offset: 0x0001B42C
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001D290 File Offset: 0x0001B490
		public unsafe virtual Il2CppStringArray CurrentOpenFiles
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFiles_Public_Virtual_New_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFiles_Public_Virtual_New_set_Void_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001D2F4 File Offset: 0x0001B4F4
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001D34C File Offset: 0x0001B54C
		public unsafe virtual string CurrentOpenSingleFolder
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001D3B0 File Offset: 0x0001B5B0
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001D414 File Offset: 0x0001B614
		public unsafe virtual Il2CppStringArray CurrentOpenFolders
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFolders_Public_Virtual_New_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFolders_Public_Virtual_New_set_Void_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001D478 File Offset: 0x0001B678
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x0001D4D0 File Offset: 0x0001B6D0
		public unsafe virtual string CurrentSaveFile
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFile_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFile_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001D534 File Offset: 0x0001B734
		public unsafe virtual Il2CppStructArray<byte> CurrentOpenSingleFileData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035135, XrefRangeEnd = 1035137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001D598 File Offset: 0x0001B798
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0001D5FC File Offset: 0x0001B7FC
		public unsafe virtual Il2CppStructArray<byte> CurrentSaveFileData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFileData_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001D660 File Offset: 0x0001B860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035137, XrefRangeEnd = 1035140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string OpenSingleFile(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_Virtual_Final_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001D720 File Offset: 0x0001B920
		[CallerCount(0)]
		public unsafe virtual Il2CppStringArray OpenFiles(string title, string directory, string defaultName, bool multiselect, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001D808 File Offset: 0x0001BA08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035140, XrefRangeEnd = 1035141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string OpenSingleFolder(string title, string directory)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_Virtual_Final_New_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001D884 File Offset: 0x0001BA84
		[CallerCount(0)]
		public unsafe virtual Il2CppStringArray OpenFolders(string title, string directory, bool multiselect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001D928 File Offset: 0x0001BB28
		[CallerCount(0)]
		public unsafe virtual string SaveFile(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_SaveFile_Public_Abstract_Virtual_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001D9F4 File Offset: 0x0001BBF4
		[CallerCount(0)]
		public unsafe virtual void OpenFilesAsync(string title, string directory, string defaultName, bool multiselect, Il2CppReferenceArray<ExtensionFilter> extensions, Action<Il2CppStringArray> cb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Abstract_Virtual_New_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001DACC File Offset: 0x0001BCCC
		[CallerCount(0)]
		public unsafe virtual void OpenFoldersAsync(string title, string directory, bool multiselect, Action<Il2CppStringArray> cb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Abstract_Virtual_New_Void_String_String_Boolean_Action_1_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001DB74 File Offset: 0x0001BD74
		[CallerCount(0)]
		public unsafe virtual void SaveFileAsync(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions, Action<string> cb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Abstract_Virtual_New_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001DC38 File Offset: 0x0001BE38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1035146, RefRangeEnd = 1035149, XrefRangeStart = 1035141, XrefRangeEnd = 1035146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void resetOpenFiles(Il2CppStringArray paths = null)
		{
			if (paths == null)
			{
				paths = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowser.NativeMethodInfoPtr_resetOpenFiles_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001DCA8 File Offset: 0x0001BEA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1035154, RefRangeEnd = 1035157, XrefRangeStart = 1035149, XrefRangeEnd = 1035154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void resetOpenFolders(Il2CppStringArray paths = null)
		{
			if (paths == null)
			{
				paths = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowser.NativeMethodInfoPtr_resetOpenFolders_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001DD18 File Offset: 0x0001BF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035157, XrefRangeEnd = 1035159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void resetSaveFile(Il2CppStringArray paths = null)
		{
			if (paths == null)
			{
				paths = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowser.NativeMethodInfoPtr_resetSaveFile_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001DD88 File Offset: 0x0001BF88
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseFileBrowser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFileBrowser.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001DDD3 File Offset: 0x0001BFD3
		public virtual string OpenSingleFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.OpenSingleFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001DDF0 File Offset: 0x0001BFF0
		public virtual Il2CppStringArray OpenFiles(string title, string directory, string defaultName, bool multiselect, params ExtensionFilter[] extensions)
		{
			return this.OpenFiles(title, directory, defaultName, multiselect, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001DE11 File Offset: 0x0001C011
		public virtual string SaveFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.SaveFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001DE2E File Offset: 0x0001C02E
		public void resetOpenFiles(params string[] paths)
		{
			this.resetOpenFiles(new Il2CppStringArray(paths));
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001DE3F File Offset: 0x0001C03F
		public void resetOpenFolders(params string[] paths)
		{
			this.resetOpenFolders(new Il2CppStringArray(paths));
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001DE50 File Offset: 0x0001C050
		public void resetSaveFile(params string[] paths)
		{
			this.resetSaveFile(new Il2CppStringArray(paths));
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001DE64 File Offset: 0x0001C064
		// Note: this type is marked as 'beforefieldinit'.
		static BaseFileBrowser()
		{
			Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Wrapper", "BaseFileBrowser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr);
			BaseFileBrowser.NativeFieldInfoPtr_openSingleFileData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "openSingleFileData");
			BaseFileBrowser.NativeFieldInfoPtr_lastOpenFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "lastOpenFile");
			BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "<CurrentOpenSingleFile>k__BackingField");
			BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "<CurrentOpenFiles>k__BackingField");
			BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "<CurrentOpenSingleFolder>k__BackingField");
			BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "<CurrentOpenFolders>k__BackingField");
			BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "<CurrentSaveFile>k__BackingField");
			BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, "<CurrentSaveFileData>k__BackingField");
			BaseFileBrowser.NativeMethodInfoPtr_get_canOpenFile_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663952);
			BaseFileBrowser.NativeMethodInfoPtr_get_canOpenFolder_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663953);
			BaseFileBrowser.NativeMethodInfoPtr_get_canSaveFile_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663954);
			BaseFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663955);
			BaseFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663956);
			BaseFileBrowser.NativeMethodInfoPtr_get_isPlatformSupported_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663957);
			BaseFileBrowser.NativeMethodInfoPtr_get_isWorkingInEditor_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663958);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663959);
			BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663960);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFiles_Public_Virtual_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663961);
			BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFiles_Public_Virtual_New_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663962);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663963);
			BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663964);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFolders_Public_Virtual_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663965);
			BaseFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFolders_Public_Virtual_New_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663966);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFile_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663967);
			BaseFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFile_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663968);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663969);
			BaseFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663970);
			BaseFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFileData_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663971);
			BaseFileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_Virtual_Final_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663972);
			BaseFileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663973);
			BaseFileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_Virtual_Final_New_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663974);
			BaseFileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663975);
			BaseFileBrowser.NativeMethodInfoPtr_SaveFile_Public_Abstract_Virtual_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663976);
			BaseFileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Abstract_Virtual_New_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663977);
			BaseFileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Abstract_Virtual_New_Void_String_String_Boolean_Action_1_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663978);
			BaseFileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Abstract_Virtual_New_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663979);
			BaseFileBrowser.NativeMethodInfoPtr_resetOpenFiles_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663980);
			BaseFileBrowser.NativeMethodInfoPtr_resetOpenFolders_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663981);
			BaseFileBrowser.NativeMethodInfoPtr_resetSaveFile_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663982);
			BaseFileBrowser.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFileBrowser>.NativeClassPtr, 100663983);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000027A0 File Offset: 0x000009A0
		public BaseFileBrowser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0001E1B4 File Offset: 0x0001C3B4
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0001E1E8 File Offset: 0x0001C3E8
		public unsafe Il2CppStructArray<byte> openSingleFileData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_openSingleFileData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_openSingleFileData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0001E210 File Offset: 0x0001C410
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0001E239 File Offset: 0x0001C439
		public unsafe string lastOpenFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_lastOpenFile);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_lastOpenFile), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001E260 File Offset: 0x0001C460
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0001E289 File Offset: 0x0001C489
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001E2B0 File Offset: 0x0001C4B0
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001E30C File Offset: 0x0001C50C
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0001E335 File Offset: 0x0001C535
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001E35C File Offset: 0x0001C55C
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0001E390 File Offset: 0x0001C590
		public unsafe Il2CppStringArray field_Private_Il2CppStringArray_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001E3B8 File Offset: 0x0001C5B8
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0001E3E1 File Offset: 0x0001C5E1
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0001E408 File Offset: 0x0001C608
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0001E43C File Offset: 0x0001C63C
		public unsafe Il2CppStructArray<byte> field_Private_Il2CppStructArray_1_Byte_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeFieldInfoPtr_openSingleFileData;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeFieldInfoPtr_lastOpenFile;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_1;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFile_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFolder_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_get_canSaveFile_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlatformSupported_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorkingInEditor_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_Virtual_New_get_String_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_Virtual_New_set_Void_String_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenFiles_Public_Virtual_New_get_Il2CppStringArray_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenFiles_Public_Virtual_New_set_Void_Il2CppStringArray_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_Virtual_New_get_String_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_Virtual_New_set_Void_String_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenFolders_Public_Virtual_New_get_Il2CppStringArray_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenFolders_Public_Virtual_New_set_Void_Il2CppStringArray_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFile_Public_Virtual_New_get_String_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSaveFile_Public_Virtual_New_set_Void_String_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSaveFileData_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFile_Public_Virtual_Final_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_OpenFiles_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFolder_Public_Virtual_Final_New_String_String_String_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_OpenFolders_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_Boolean_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_SaveFile_Public_Abstract_Virtual_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Abstract_Virtual_New_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Abstract_Virtual_New_Void_String_String_Boolean_Action_1_Il2CppStringArray_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Abstract_Virtual_New_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_resetOpenFiles_Protected_Void_Il2CppStringArray_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_resetOpenFolders_Protected_Void_Il2CppStringArray_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_resetSaveFile_Protected_Void_Il2CppStringArray_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
