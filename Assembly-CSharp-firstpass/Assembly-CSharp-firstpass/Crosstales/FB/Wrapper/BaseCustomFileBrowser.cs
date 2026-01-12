using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Crosstales.FB.Wrapper
{
	// Token: 0x02000061 RID: 97
	public class BaseCustomFileBrowser : MonoBehaviour
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001BB80 File Offset: 0x00019D80
		public unsafe virtual bool canOpenFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenFile_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001BBDC File Offset: 0x00019DDC
		public unsafe virtual bool canOpenFolder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenFolder_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0001BC38 File Offset: 0x00019E38
		public unsafe virtual bool canSaveFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_canSaveFile_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001BC94 File Offset: 0x00019E94
		public unsafe virtual bool canOpenMultipleFiles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001BCF0 File Offset: 0x00019EF0
		public unsafe virtual bool canOpenMultipleFolders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0001BD4C File Offset: 0x00019F4C
		public unsafe virtual bool isPlatformSupported
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_isPlatformSupported_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001BDA8 File Offset: 0x00019FA8
		public unsafe virtual bool isWorkingInEditor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_isWorkingInEditor_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001BE04 File Offset: 0x0001A004
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0001BE5C File Offset: 0x0001A05C
		public unsafe virtual string CurrentOpenSingleFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001BEC0 File Offset: 0x0001A0C0
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0001BF24 File Offset: 0x0001A124
		public unsafe virtual Il2CppStringArray CurrentOpenFiles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFiles_Public_Abstract_Virtual_New_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFiles_Public_Abstract_Virtual_New_set_Void_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001BF88 File Offset: 0x0001A188
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		public unsafe virtual string CurrentOpenSingleFolder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001C044 File Offset: 0x0001A244
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001C0A8 File Offset: 0x0001A2A8
		public unsafe virtual Il2CppStringArray CurrentOpenFolders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFolders_Public_Abstract_Virtual_New_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFolders_Public_Abstract_Virtual_New_set_Void_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001C10C File Offset: 0x0001A30C
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001C164 File Offset: 0x0001A364
		public unsafe virtual string CurrentSaveFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFile_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFile_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001C1C8 File Offset: 0x0001A3C8
		public unsafe virtual Il2CppStructArray<byte> CurrentOpenSingleFileData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035103, XrefRangeEnd = 1035115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001C22C File Offset: 0x0001A42C
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0001C290 File Offset: 0x0001A490
		public unsafe virtual Il2CppStructArray<byte> CurrentSaveFileData
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFileData_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001C2F4 File Offset: 0x0001A4F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035115, XrefRangeEnd = 1035118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseCustomFileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_Virtual_Final_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001C3B4 File Offset: 0x0001A5B4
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001C49C File Offset: 0x0001A69C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035118, XrefRangeEnd = 1035119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseCustomFileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_Virtual_Final_New_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001C518 File Offset: 0x0001A718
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001C5BC File Offset: 0x0001A7BC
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_SaveFile_Public_Abstract_Virtual_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001C688 File Offset: 0x0001A888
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Abstract_Virtual_New_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001C760 File Offset: 0x0001A960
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Abstract_Virtual_New_Void_String_String_Boolean_Action_1_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001C808 File Offset: 0x0001AA08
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseCustomFileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Abstract_Virtual_New_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001C8CC File Offset: 0x0001AACC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1035124, RefRangeEnd = 1035126, XrefRangeStart = 1035119, XrefRangeEnd = 1035124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseCustomFileBrowser.NativeMethodInfoPtr_resetOpenFiles_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001C93C File Offset: 0x0001AB3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1035131, RefRangeEnd = 1035133, XrefRangeStart = 1035126, XrefRangeEnd = 1035131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseCustomFileBrowser.NativeMethodInfoPtr_resetOpenFolders_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001C9AC File Offset: 0x0001ABAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035133, XrefRangeEnd = 1035135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseCustomFileBrowser.NativeMethodInfoPtr_resetSaveFile_Protected_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001CA1C File Offset: 0x0001AC1C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseCustomFileBrowser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseCustomFileBrowser.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001CA67 File Offset: 0x0001AC67
		public virtual string OpenSingleFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.OpenSingleFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001CA84 File Offset: 0x0001AC84
		public virtual Il2CppStringArray OpenFiles(string title, string directory, string defaultName, bool multiselect, params ExtensionFilter[] extensions)
		{
			return this.OpenFiles(title, directory, defaultName, multiselect, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001CAA5 File Offset: 0x0001ACA5
		public virtual string SaveFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.SaveFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001CAC2 File Offset: 0x0001ACC2
		public void resetOpenFiles(params string[] paths)
		{
			this.resetOpenFiles(new Il2CppStringArray(paths));
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001CAD3 File Offset: 0x0001ACD3
		public void resetOpenFolders(params string[] paths)
		{
			this.resetOpenFolders(new Il2CppStringArray(paths));
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001CAE4 File Offset: 0x0001ACE4
		public void resetSaveFile(params string[] paths)
		{
			this.resetSaveFile(new Il2CppStringArray(paths));
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001CAF8 File Offset: 0x0001ACF8
		// Note: this type is marked as 'beforefieldinit'.
		static BaseCustomFileBrowser()
		{
			Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Wrapper", "BaseCustomFileBrowser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr);
			BaseCustomFileBrowser.NativeFieldInfoPtr_openSingleFileData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, "openSingleFileData");
			BaseCustomFileBrowser.NativeFieldInfoPtr_lastOpenFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, "lastOpenFile");
			BaseCustomFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, "<CurrentSaveFileData>k__BackingField");
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenFile_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663920);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenFolder_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663921);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_canSaveFile_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663922);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663923);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663924);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_isPlatformSupported_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663925);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_isWorkingInEditor_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663926);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663927);
			BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663928);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFiles_Public_Abstract_Virtual_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663929);
			BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFiles_Public_Abstract_Virtual_New_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663930);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663931);
			BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663932);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenFolders_Public_Abstract_Virtual_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663933);
			BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentOpenFolders_Public_Abstract_Virtual_New_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663934);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFile_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663935);
			BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFile_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663936);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663937);
			BaseCustomFileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663938);
			BaseCustomFileBrowser.NativeMethodInfoPtr_set_CurrentSaveFileData_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663939);
			BaseCustomFileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_Virtual_Final_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663940);
			BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663941);
			BaseCustomFileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_Virtual_Final_New_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663942);
			BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663943);
			BaseCustomFileBrowser.NativeMethodInfoPtr_SaveFile_Public_Abstract_Virtual_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663944);
			BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Abstract_Virtual_New_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663945);
			BaseCustomFileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Abstract_Virtual_New_Void_String_String_Boolean_Action_1_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663946);
			BaseCustomFileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Abstract_Virtual_New_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663947);
			BaseCustomFileBrowser.NativeMethodInfoPtr_resetOpenFiles_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663948);
			BaseCustomFileBrowser.NativeMethodInfoPtr_resetOpenFolders_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663949);
			BaseCustomFileBrowser.NativeMethodInfoPtr_resetSaveFile_Protected_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663950);
			BaseCustomFileBrowser.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseCustomFileBrowser>.NativeClassPtr, 100663951);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00002F80 File Offset: 0x00001180
		public BaseCustomFileBrowser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001CDE4 File Offset: 0x0001AFE4
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0001CE18 File Offset: 0x0001B018
		public unsafe Il2CppStructArray<byte> openSingleFileData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseCustomFileBrowser.NativeFieldInfoPtr_openSingleFileData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseCustomFileBrowser.NativeFieldInfoPtr_openSingleFileData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001CE40 File Offset: 0x0001B040
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001CE69 File Offset: 0x0001B069
		public unsafe string lastOpenFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseCustomFileBrowser.NativeFieldInfoPtr_lastOpenFile);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseCustomFileBrowser.NativeFieldInfoPtr_lastOpenFile), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001CE90 File Offset: 0x0001B090
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		public unsafe Il2CppStructArray<byte> field_Private_Il2CppStructArray_1_Byte_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseCustomFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseCustomFileBrowser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeFieldInfoPtr_openSingleFileData;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeFieldInfoPtr_lastOpenFile;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFile_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFolder_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_get_canSaveFile_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlatformSupported_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorkingInEditor_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenFiles_Public_Abstract_Virtual_New_get_Il2CppStringArray_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenFiles_Public_Abstract_Virtual_New_set_Void_Il2CppStringArray_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenFolders_Public_Abstract_Virtual_New_get_Il2CppStringArray_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenFolders_Public_Abstract_Virtual_New_set_Void_Il2CppStringArray_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFile_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSaveFile_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFileData_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSaveFileData_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFile_Public_Virtual_Final_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_OpenFiles_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFolder_Public_Virtual_Final_New_String_String_String_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_OpenFolders_Public_Abstract_Virtual_New_Il2CppStringArray_String_String_Boolean_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_SaveFile_Public_Abstract_Virtual_New_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Abstract_Virtual_New_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Abstract_Virtual_New_Void_String_String_Boolean_Action_1_Il2CppStringArray_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Abstract_Virtual_New_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_resetOpenFiles_Protected_Void_Il2CppStringArray_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_resetOpenFolders_Protected_Void_Il2CppStringArray_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_resetSaveFile_Protected_Void_Il2CppStringArray_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
