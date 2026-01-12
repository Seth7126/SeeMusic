using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Crosstales.FB.Wrapper
{
	// Token: 0x02000065 RID: 101
	public class FileBrowserWindows : BaseFileBrowserStandalone
	{
		// Token: 0x0600061D RID: 1565 RVA: 0x0001EFB4 File Offset: 0x0001D1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035245, XrefRangeEnd = 1035260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileBrowserWindows()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001F000 File Offset: 0x0001D200
		public unsafe override bool canOpenMultipleFolders
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001F05C File Offset: 0x0001D25C
		public unsafe override bool isPlatformSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035260, XrefRangeEnd = 1035263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_get_isPlatformSupported_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001F0B8 File Offset: 0x0001D2B8
		public unsafe override bool isWorkingInEditor
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_get_isWorkingInEditor_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001F114 File Offset: 0x0001D314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035263, XrefRangeEnd = 1035271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStringArray OpenFiles(string title, string directory, string defaultName, bool multiselect, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_OpenFiles_Public_Virtual_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001F1FC File Offset: 0x0001D3FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035271, XrefRangeEnd = 1035307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStringArray OpenFolders(string title, string directory, bool multiselect)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_OpenFolders_Public_Virtual_Il2CppStringArray_String_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001F2A0 File Offset: 0x0001D4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035307, XrefRangeEnd = 1035331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string SaveFile(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_SaveFile_Public_Virtual_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001F36C File Offset: 0x0001D56C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035331, XrefRangeEnd = 1035357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OpenFilesAsync(string title, string directory, string defaultName, bool multiselect, Il2CppReferenceArray<ExtensionFilter> extensions, Action<Il2CppStringArray> cb)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_OpenFilesAsync_Public_Virtual_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001F444 File Offset: 0x0001D644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035357, XrefRangeEnd = 1035412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OpenFoldersAsync(string title, string directory, bool multiselect, Action<Il2CppStringArray> cb)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_OpenFoldersAsync_Public_Virtual_Void_String_String_Boolean_Action_1_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001F4EC File Offset: 0x0001D6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035412, XrefRangeEnd = 1035439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SaveFileAsync(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions, Action<string> cb)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowserWindows.NativeMethodInfoPtr_SaveFileAsync_Public_Virtual_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001F5B0 File Offset: 0x0001D7B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1035521, RefRangeEnd = 1035522, XrefRangeStart = 1035439, XrefRangeEnd = 1035521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray openFiles(string title, string directory, string defaultName, bool multiselect, bool isAsync, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAsync;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_openFiles_Private_Static_Il2CppStringArray_String_String_String_Boolean_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001F694 File Offset: 0x0001D894
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1035596, RefRangeEnd = 1035598, XrefRangeStart = 1035522, XrefRangeEnd = 1035596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray openFolders(string title, string directory, bool multiselect, bool isAsync)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_openFolders_Private_Static_Il2CppStringArray_String_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001F730 File Offset: 0x0001D930
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1035670, RefRangeEnd = 1035672, XrefRangeStart = 1035598, XrefRangeEnd = 1035670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray openFoldersNew(string title, string directory, bool multiselect, bool isAsync)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_openFoldersNew_Private_Static_Il2CppStringArray_String_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001F7CC File Offset: 0x0001D9CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1035736, RefRangeEnd = 1035737, XrefRangeStart = 1035672, XrefRangeEnd = 1035736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string saveFile(string title, string directory, string defaultName, bool isAsync, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAsync;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_saveFile_Private_Static_String_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001F890 File Offset: 0x0001DA90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035737, XrefRangeEnd = 1035757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int onBrowseEvent(IntPtr hWnd, int msg, IntPtr lp, IntPtr lpData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hWnd;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msg;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lp;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_onBrowseEvent_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001F91C File Offset: 0x0001DB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035757, XrefRangeEnd = 1035758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string getDefaultExtension(Il2CppReferenceArray<ExtensionFilter> extensions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extensions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_getDefaultExtension_Private_Static_String_Il2CppReferenceArray_1_ExtensionFilter_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001F970 File Offset: 0x0001DB70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1035792, RefRangeEnd = 1035794, XrefRangeStart = 1035758, XrefRangeEnd = 1035792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string getFilterFromFileExtensionList(Il2CppReferenceArray<ExtensionFilter> extensions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extensions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.NativeMethodInfoPtr_getFilterFromFileExtensionList_Private_Static_String_Il2CppReferenceArray_1_ExtensionFilter_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F9C3 File Offset: 0x0001DBC3
		public override Il2CppStringArray OpenFiles(string title, string directory, string defaultName, bool multiselect, params ExtensionFilter[] extensions)
		{
			return this.OpenFiles(title, directory, defaultName, multiselect, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F9E4 File Offset: 0x0001DBE4
		public override string SaveFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.SaveFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001FA01 File Offset: 0x0001DC01
		public static Il2CppStringArray openFiles(string title, string directory, string defaultName, bool multiselect, bool isAsync, params ExtensionFilter[] extensions)
		{
			return FileBrowserWindows.openFiles(title, directory, defaultName, multiselect, isAsync, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001FA25 File Offset: 0x0001DC25
		public static string saveFile(string title, string directory, string defaultName, bool isAsync, params ExtensionFilter[] extensions)
		{
			return FileBrowserWindows.saveFile(title, directory, defaultName, isAsync, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001FA48 File Offset: 0x0001DC48
		// Note: this type is marked as 'beforefieldinit'.
		static FileBrowserWindows()
		{
			Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Wrapper", "FileBrowserWindows");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr);
			FileBrowserWindows.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "instance");
			FileBrowserWindows.NativeFieldInfoPtr__initialPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "_initialPath");
			FileBrowserWindows.NativeFieldInfoPtr_OFN_EXPLORER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "OFN_EXPLORER");
			FileBrowserWindows.NativeFieldInfoPtr_MAX_OPEN_FILE_LENGTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "MAX_OPEN_FILE_LENGTH");
			FileBrowserWindows.NativeFieldInfoPtr_MAX_SAVE_FILE_LENGTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "MAX_SAVE_FILE_LENGTH");
			FileBrowserWindows.NativeFieldInfoPtr_MAX_PATH_LENGTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "MAX_PATH_LENGTH");
			FileBrowserWindows.NativeFieldInfoPtr_WM_USER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "WM_USER");
			FileBrowserWindows.NativeFieldInfoPtr_BFFM_INITIALIZED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "BFFM_INITIALIZED");
			FileBrowserWindows.NativeFieldInfoPtr_BFFM_SELCHANGED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "BFFM_SELCHANGED");
			FileBrowserWindows.NativeFieldInfoPtr_BFFM_SETSELECTIONW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "BFFM_SETSELECTIONW");
			FileBrowserWindows.NativeFieldInfoPtr_BFFM_SETSTATUSTEXTW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "BFFM_SETSTATUSTEXTW");
			FileBrowserWindows.NativeFieldInfoPtr_BIF_NEWDIALOGSTYLE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "BIF_NEWDIALOGSTYLE");
			FileBrowserWindows.NativeFieldInfoPtr_BIF_SHAREABLE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "BIF_SHAREABLE");
			FileBrowserWindows.NativeFieldInfoPtr_currentWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "currentWindow");
			FileBrowserWindows.NativeFieldInfoPtr_nullChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "nullChar");
			FileBrowserWindows.NativeFieldInfoPtr_allFilesText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "allFilesText");
			FileBrowserWindows.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664003);
			FileBrowserWindows.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664004);
			FileBrowserWindows.NativeMethodInfoPtr_get_isPlatformSupported_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664005);
			FileBrowserWindows.NativeMethodInfoPtr_get_isWorkingInEditor_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664006);
			FileBrowserWindows.NativeMethodInfoPtr_OpenFiles_Public_Virtual_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664007);
			FileBrowserWindows.NativeMethodInfoPtr_OpenFolders_Public_Virtual_Il2CppStringArray_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664008);
			FileBrowserWindows.NativeMethodInfoPtr_SaveFile_Public_Virtual_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664009);
			FileBrowserWindows.NativeMethodInfoPtr_OpenFilesAsync_Public_Virtual_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664010);
			FileBrowserWindows.NativeMethodInfoPtr_OpenFoldersAsync_Public_Virtual_Void_String_String_Boolean_Action_1_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664011);
			FileBrowserWindows.NativeMethodInfoPtr_SaveFileAsync_Public_Virtual_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664012);
			FileBrowserWindows.NativeMethodInfoPtr_openFiles_Private_Static_Il2CppStringArray_String_String_String_Boolean_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664013);
			FileBrowserWindows.NativeMethodInfoPtr_openFolders_Private_Static_Il2CppStringArray_String_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664014);
			FileBrowserWindows.NativeMethodInfoPtr_openFoldersNew_Private_Static_Il2CppStringArray_String_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664015);
			FileBrowserWindows.NativeMethodInfoPtr_saveFile_Private_Static_String_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664016);
			FileBrowserWindows.NativeMethodInfoPtr_onBrowseEvent_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664017);
			FileBrowserWindows.NativeMethodInfoPtr_getDefaultExtension_Private_Static_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664018);
			FileBrowserWindows.NativeMethodInfoPtr_getFilterFromFileExtensionList_Private_Static_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, 100664019);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		public FileBrowserWindows(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001FD18 File Offset: 0x0001DF18
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0001FD43 File Offset: 0x0001DF43
		public unsafe static FileBrowserWindows instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowserWindows>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0001FD58 File Offset: 0x0001DF58
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x0001FD78 File Offset: 0x0001DF78
		public unsafe static string _initialPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr__initialPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr__initialPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001FD90 File Offset: 0x0001DF90
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0001FDAE File Offset: 0x0001DFAE
		public unsafe static int OFN_EXPLORER
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_OFN_EXPLORER, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_OFN_EXPLORER, (void*)(&value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001FDC0 File Offset: 0x0001DFC0
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x0001FDDE File Offset: 0x0001DFDE
		public unsafe static int MAX_OPEN_FILE_LENGTH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_MAX_OPEN_FILE_LENGTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_MAX_OPEN_FILE_LENGTH, (void*)(&value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0001FDF0 File Offset: 0x0001DFF0
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x0001FE0E File Offset: 0x0001E00E
		public unsafe static int MAX_SAVE_FILE_LENGTH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_MAX_SAVE_FILE_LENGTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_MAX_SAVE_FILE_LENGTH, (void*)(&value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0001FE20 File Offset: 0x0001E020
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x0001FE3E File Offset: 0x0001E03E
		public unsafe static int MAX_PATH_LENGTH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_MAX_PATH_LENGTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_MAX_PATH_LENGTH, (void*)(&value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001FE50 File Offset: 0x0001E050
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0001FE6E File Offset: 0x0001E06E
		public unsafe static int WM_USER
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_WM_USER, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_WM_USER, (void*)(&value));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0001FE80 File Offset: 0x0001E080
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0001FE9E File Offset: 0x0001E09E
		public unsafe static int BFFM_INITIALIZED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_INITIALIZED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_INITIALIZED, (void*)(&value));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0001FEB0 File Offset: 0x0001E0B0
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0001FECE File Offset: 0x0001E0CE
		public unsafe static int BFFM_SELCHANGED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_SELCHANGED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_SELCHANGED, (void*)(&value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0001FEE0 File Offset: 0x0001E0E0
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x0001FEFE File Offset: 0x0001E0FE
		public unsafe static int BFFM_SETSELECTIONW
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_SETSELECTIONW, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_SETSELECTIONW, (void*)(&value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0001FF10 File Offset: 0x0001E110
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x0001FF2E File Offset: 0x0001E12E
		public unsafe static int BFFM_SETSTATUSTEXTW
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_SETSTATUSTEXTW, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_BFFM_SETSTATUSTEXTW, (void*)(&value));
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0001FF40 File Offset: 0x0001E140
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0001FF5E File Offset: 0x0001E15E
		public unsafe static uint BIF_NEWDIALOGSTYLE
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_BIF_NEWDIALOGSTYLE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_BIF_NEWDIALOGSTYLE, (void*)(&value));
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0001FF70 File Offset: 0x0001E170
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x0001FF8E File Offset: 0x0001E18E
		public unsafe static uint BIF_SHAREABLE
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_BIF_SHAREABLE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_BIF_SHAREABLE, (void*)(&value));
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0001FFA0 File Offset: 0x0001E1A0
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x0001FFBE File Offset: 0x0001E1BE
		public unsafe static IntPtr currentWindow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_currentWindow, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_currentWindow, (void*)(&value));
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001FFD0 File Offset: 0x0001E1D0
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001FFFB File Offset: 0x0001E1FB
		public unsafe static Il2CppStructArray<char> nullChar
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowserWindows.NativeFieldInfoPtr_nullChar, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowserWindows.NativeFieldInfoPtr_nullChar, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00020010 File Offset: 0x0001E210
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00020039 File Offset: 0x0001E239
		public unsafe string allFilesText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.NativeFieldInfoPtr_allFilesText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.NativeFieldInfoPtr_allFilesText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeFieldInfoPtr__initialPath;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeFieldInfoPtr_OFN_EXPLORER;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeFieldInfoPtr_MAX_OPEN_FILE_LENGTH;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeFieldInfoPtr_MAX_SAVE_FILE_LENGTH;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeFieldInfoPtr_MAX_PATH_LENGTH;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeFieldInfoPtr_WM_USER;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeFieldInfoPtr_BFFM_INITIALIZED;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeFieldInfoPtr_BFFM_SELCHANGED;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeFieldInfoPtr_BFFM_SETSELECTIONW;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeFieldInfoPtr_BFFM_SETSTATUSTEXTW;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeFieldInfoPtr_BIF_NEWDIALOGSTYLE;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeFieldInfoPtr_BIF_SHAREABLE;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeFieldInfoPtr_currentWindow;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeFieldInfoPtr_nullChar;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeFieldInfoPtr_allFilesText;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_Virtual_get_Boolean_0;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlatformSupported_Public_Virtual_get_Boolean_0;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorkingInEditor_Public_Virtual_get_Boolean_0;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeMethodInfoPtr_OpenFiles_Public_Virtual_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr_OpenFolders_Public_Virtual_Il2CppStringArray_String_String_Boolean_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_SaveFile_Public_Virtual_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Virtual_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_Action_1_Il2CppStringArray_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Virtual_Void_String_String_Boolean_Action_1_Il2CppStringArray_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Virtual_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_Action_1_String_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_openFiles_Private_Static_Il2CppStringArray_String_String_String_Boolean_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_openFolders_Private_Static_Il2CppStringArray_String_String_Boolean_Boolean_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr_openFoldersNew_Private_Static_Il2CppStringArray_String_String_Boolean_Boolean_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_saveFile_Private_Static_String_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_onBrowseEvent_Private_Static_Int32_IntPtr_Int32_IntPtr_IntPtr_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_getDefaultExtension_Private_Static_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_getFilterFromFileExtensionList_Private_Static_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x02000066 RID: 102
		[ObfuscatedName("Crosstales.FB.Wrapper.FileBrowserWindows/<>c__DisplayClass26_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique : Object
		{
			// Token: 0x06000654 RID: 1620 RVA: 0x00020060 File Offset: 0x0001E260
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000655 RID: 1621 RVA: 0x000200AC File Offset: 0x0001E2AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035193, XrefRangeEnd = 1035194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OpenFilesAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeMethodInfoPtr__OpenFilesAsync_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000656 RID: 1622 RVA: 0x000200F0 File Offset: 0x0001E2F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique()
			{
				Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "<>c__DisplayClass26_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_cb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "cb");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_field_Public_FileBrowserWindows_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "<>4__this");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "title");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_directory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "directory");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_defaultName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "defaultName");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_multiselect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "multiselect");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, "extensions");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, 100664021);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeMethodInfoPtr__OpenFilesAsync_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique>.NativeClassPtr, 100664022);
			}

			// Token: 0x06000657 RID: 1623 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x06000658 RID: 1624 RVA: 0x000201D0 File Offset: 0x0001E3D0
			// (set) Token: 0x06000659 RID: 1625 RVA: 0x00020204 File Offset: 0x0001E404
			public unsafe Action<Il2CppStringArray> cb
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_cb);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Il2CppStringArray>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_cb), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F7 RID: 503
			// (get) Token: 0x0600065A RID: 1626 RVA: 0x0002022C File Offset: 0x0001E42C
			// (set) Token: 0x0600065B RID: 1627 RVA: 0x00020260 File Offset: 0x0001E460
			public unsafe FileBrowserWindows field_Public_FileBrowserWindows_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_field_Public_FileBrowserWindows_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowserWindows>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_field_Public_FileBrowserWindows_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x0600065C RID: 1628 RVA: 0x00020288 File Offset: 0x0001E488
			// (set) Token: 0x0600065D RID: 1629 RVA: 0x000202B1 File Offset: 0x0001E4B1
			public unsafe string title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_title);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x0600065E RID: 1630 RVA: 0x000202D8 File Offset: 0x0001E4D8
			// (set) Token: 0x0600065F RID: 1631 RVA: 0x00020301 File Offset: 0x0001E501
			public unsafe string directory
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_directory);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_directory), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001FA RID: 506
			// (get) Token: 0x06000660 RID: 1632 RVA: 0x00020328 File Offset: 0x0001E528
			// (set) Token: 0x06000661 RID: 1633 RVA: 0x00020351 File Offset: 0x0001E551
			public unsafe string defaultName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_defaultName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_defaultName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x06000662 RID: 1634 RVA: 0x00020378 File Offset: 0x0001E578
			// (set) Token: 0x06000663 RID: 1635 RVA: 0x000203A0 File Offset: 0x0001E5A0
			public unsafe bool multiselect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_multiselect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_multiselect)) = value;
				}
			}

			// Token: 0x170001FC RID: 508
			// (get) Token: 0x06000664 RID: 1636 RVA: 0x000203C4 File Offset: 0x0001E5C4
			// (set) Token: 0x06000665 RID: 1637 RVA: 0x000203F8 File Offset: 0x0001E5F8
			public unsafe Il2CppReferenceArray<ExtensionFilter> extensions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_extensions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExtensionFilter>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideBoUnique.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000483 RID: 1155
			private static readonly IntPtr NativeFieldInfoPtr_cb;

			// Token: 0x04000484 RID: 1156
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FileBrowserWindows_0;

			// Token: 0x04000485 RID: 1157
			private static readonly IntPtr NativeFieldInfoPtr_title;

			// Token: 0x04000486 RID: 1158
			private static readonly IntPtr NativeFieldInfoPtr_directory;

			// Token: 0x04000487 RID: 1159
			private static readonly IntPtr NativeFieldInfoPtr_defaultName;

			// Token: 0x04000488 RID: 1160
			private static readonly IntPtr NativeFieldInfoPtr_multiselect;

			// Token: 0x04000489 RID: 1161
			private static readonly IntPtr NativeFieldInfoPtr_extensions;

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeMethodInfoPtr__OpenFilesAsync_b__0_Internal_Void_0;
		}

		// Token: 0x02000067 RID: 103
		[ObfuscatedName("Crosstales.FB.Wrapper.FileBrowserWindows/<>c__DisplayClass27_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique : Object
		{
			// Token: 0x06000666 RID: 1638 RVA: 0x00020420 File Offset: 0x0001E620
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000667 RID: 1639 RVA: 0x0002046C File Offset: 0x0001E66C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035194, XrefRangeEnd = 1035199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OpenFoldersAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeMethodInfoPtr__OpenFoldersAsync_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000668 RID: 1640 RVA: 0x000204B0 File Offset: 0x0001E6B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035199, XrefRangeEnd = 1035204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OpenFoldersAsync_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeMethodInfoPtr__OpenFoldersAsync_b__1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000669 RID: 1641 RVA: 0x000204F4 File Offset: 0x0001E6F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique()
			{
				Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_cb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr, "cb");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr, "title");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_directory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr, "directory");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr, 100664023);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeMethodInfoPtr__OpenFoldersAsync_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr, 100664024);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeMethodInfoPtr__OpenFoldersAsync_b__1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique>.NativeClassPtr, 100664025);
			}

			// Token: 0x0600066A RID: 1642 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x0600066B RID: 1643 RVA: 0x00020598 File Offset: 0x0001E798
			// (set) Token: 0x0600066C RID: 1644 RVA: 0x000205CC File Offset: 0x0001E7CC
			public unsafe Action<Il2CppStringArray> cb
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_cb);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Il2CppStringArray>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_cb), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x0600066D RID: 1645 RVA: 0x000205F4 File Offset: 0x0001E7F4
			// (set) Token: 0x0600066E RID: 1646 RVA: 0x0002061D File Offset: 0x0001E81D
			public unsafe string title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_title);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x0600066F RID: 1647 RVA: 0x00020644 File Offset: 0x0001E844
			// (set) Token: 0x06000670 RID: 1648 RVA: 0x0002066D File Offset: 0x0001E86D
			public unsafe string directory
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_directory);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbtiStdiStUnique.NativeFieldInfoPtr_directory), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeFieldInfoPtr_cb;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeFieldInfoPtr_title;

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeFieldInfoPtr_directory;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr__OpenFoldersAsync_b__0_Internal_Void_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr__OpenFoldersAsync_b__1_Internal_Void_0;
		}

		// Token: 0x02000068 RID: 104
		[ObfuscatedName("Crosstales.FB.Wrapper.FileBrowserWindows/<>c__DisplayClass28_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique : Object
		{
			// Token: 0x06000671 RID: 1649 RVA: 0x00020694 File Offset: 0x0001E894
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000672 RID: 1650 RVA: 0x000206E0 File Offset: 0x0001E8E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035204, XrefRangeEnd = 1035245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SaveFileAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeMethodInfoPtr__SaveFileAsync_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000673 RID: 1651 RVA: 0x00020724 File Offset: 0x0001E924
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique()
			{
				Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowserWindows>.NativeClassPtr, "<>c__DisplayClass28_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_cb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, "cb");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_field_Public_FileBrowserWindows_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, "<>4__this");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, "title");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_directory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, "directory");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_defaultName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, "defaultName");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, "extensions");
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, 100664026);
				FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeMethodInfoPtr__SaveFileAsync_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique>.NativeClassPtr, 100664027);
			}

			// Token: 0x06000674 RID: 1652 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000200 RID: 512
			// (get) Token: 0x06000675 RID: 1653 RVA: 0x000207F0 File Offset: 0x0001E9F0
			// (set) Token: 0x06000676 RID: 1654 RVA: 0x00020824 File Offset: 0x0001EA24
			public unsafe Action<string> cb
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_cb);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_cb), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x06000677 RID: 1655 RVA: 0x0002084C File Offset: 0x0001EA4C
			// (set) Token: 0x06000678 RID: 1656 RVA: 0x00020880 File Offset: 0x0001EA80
			public unsafe FileBrowserWindows field_Public_FileBrowserWindows_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_field_Public_FileBrowserWindows_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowserWindows>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_field_Public_FileBrowserWindows_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x06000679 RID: 1657 RVA: 0x000208A8 File Offset: 0x0001EAA8
			// (set) Token: 0x0600067A RID: 1658 RVA: 0x000208D1 File Offset: 0x0001EAD1
			public unsafe string title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_title);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000203 RID: 515
			// (get) Token: 0x0600067B RID: 1659 RVA: 0x000208F8 File Offset: 0x0001EAF8
			// (set) Token: 0x0600067C RID: 1660 RVA: 0x00020921 File Offset: 0x0001EB21
			public unsafe string directory
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_directory);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_directory), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000204 RID: 516
			// (get) Token: 0x0600067D RID: 1661 RVA: 0x00020948 File Offset: 0x0001EB48
			// (set) Token: 0x0600067E RID: 1662 RVA: 0x00020971 File Offset: 0x0001EB71
			public unsafe string defaultName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_defaultName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_defaultName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000205 RID: 517
			// (get) Token: 0x0600067F RID: 1663 RVA: 0x00020998 File Offset: 0x0001EB98
			// (set) Token: 0x06000680 RID: 1664 RVA: 0x000209CC File Offset: 0x0001EBCC
			public unsafe Il2CppReferenceArray<ExtensionFilter> extensions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_extensions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExtensionFilter>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowserWindows.ObjectCompilerGeneratedNPrivateSealedAc1StcbFitiStdideExUnique.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeFieldInfoPtr_cb;

			// Token: 0x04000493 RID: 1171
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FileBrowserWindows_0;

			// Token: 0x04000494 RID: 1172
			private static readonly IntPtr NativeFieldInfoPtr_title;

			// Token: 0x04000495 RID: 1173
			private static readonly IntPtr NativeFieldInfoPtr_directory;

			// Token: 0x04000496 RID: 1174
			private static readonly IntPtr NativeFieldInfoPtr_defaultName;

			// Token: 0x04000497 RID: 1175
			private static readonly IntPtr NativeFieldInfoPtr_extensions;

			// Token: 0x04000498 RID: 1176
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000499 RID: 1177
			private static readonly IntPtr NativeMethodInfoPtr__SaveFileAsync_b__0_Internal_Void_0;
		}
	}
}
