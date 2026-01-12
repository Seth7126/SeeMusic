using System;
using System.Runtime.InteropServices;
using Crosstales.Common.Util;
using Crosstales.FB.Wrapper;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Crosstales.FB
{
	// Token: 0x02000053 RID: 83
	public class FileBrowser : Singleton<FileBrowser>
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00014D48 File Offset: 0x00012F48
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00014DA0 File Offset: 0x00012FA0
		public unsafe BaseCustomFileBrowser CustomWrapper
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CustomWrapper_Public_get_BaseCustomFileBrowser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseCustomFileBrowser>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033582, RefRangeEnd = 1033583, XrefRangeStart = 1033572, XrefRangeEnd = 1033582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CustomWrapper_Public_set_Void_BaseCustomFileBrowser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00014DFC File Offset: 0x00012FFC
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00014E4C File Offset: 0x0001304C
		public unsafe bool CustomMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CustomMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033588, RefRangeEnd = 1033589, XrefRangeStart = 1033583, XrefRangeEnd = 1033588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CustomMode_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00014EA0 File Offset: 0x000130A0
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00014EF0 File Offset: 0x000130F0
		public unsafe bool LegacyFolderBrowser
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_LegacyFolderBrowser_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_LegacyFolderBrowser_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00014F44 File Offset: 0x00013144
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00014F94 File Offset: 0x00013194
		public unsafe bool AskOverwriteFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_AskOverwriteFile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_AskOverwriteFile_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00014FE8 File Offset: 0x000131E8
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00015038 File Offset: 0x00013238
		public unsafe bool AlwaysReadFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_AlwaysReadFile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_AlwaysReadFile_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0001508C File Offset: 0x0001328C
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x000150D8 File Offset: 0x000132D8
		public unsafe string TitleOpenFile
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_TitleOpenFile_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_TitleOpenFile_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00015134 File Offset: 0x00013334
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00015180 File Offset: 0x00013380
		public unsafe string TitleOpenFiles
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_TitleOpenFiles_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_TitleOpenFiles_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000151DC File Offset: 0x000133DC
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00015228 File Offset: 0x00013428
		public unsafe string TitleOpenFolder
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_TitleOpenFolder_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_TitleOpenFolder_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00015284 File Offset: 0x00013484
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x000152D0 File Offset: 0x000134D0
		public unsafe string TitleOpenFolders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_TitleOpenFolders_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_TitleOpenFolders_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0001532C File Offset: 0x0001352C
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00015378 File Offset: 0x00013578
		public unsafe string TitleSaveFile
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_TitleSaveFile_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_TitleSaveFile_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x000153D4 File Offset: 0x000135D4
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00015420 File Offset: 0x00013620
		public unsafe string TextAllFiles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_TextAllFiles_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_TextAllFiles_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0001547C File Offset: 0x0001367C
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x000154C8 File Offset: 0x000136C8
		public unsafe string NameSaveFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_NameSaveFile_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_NameSaveFile_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00015524 File Offset: 0x00013724
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00015570 File Offset: 0x00013770
		public unsafe string CurrentOpenSingleFile
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033592, RefRangeEnd = 1033593, XrefRangeStart = 1033589, XrefRangeEnd = 1033592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033593, XrefRangeEnd = 1033597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000155CC File Offset: 0x000137CC
		public unsafe string CurrentOpenSingleFileName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033597, XrefRangeEnd = 1033609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00015618 File Offset: 0x00013818
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00015670 File Offset: 0x00013870
		public unsafe Il2CppStringArray CurrentOpenFiles
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033609, XrefRangeEnd = 1033612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenFiles_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033612, XrefRangeEnd = 1033616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CurrentOpenFiles_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x000156CC File Offset: 0x000138CC
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00015718 File Offset: 0x00013918
		public unsafe string CurrentOpenSingleFolder
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033616, XrefRangeEnd = 1033619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033619, XrefRangeEnd = 1033623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00015774 File Offset: 0x00013974
		public unsafe string CurrentOpenSingleFolderName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033623, XrefRangeEnd = 1033635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolderName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x000157C0 File Offset: 0x000139C0
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00015818 File Offset: 0x00013A18
		public unsafe Il2CppStringArray CurrentOpenFolders
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033638, RefRangeEnd = 1033639, XrefRangeStart = 1033635, XrefRangeEnd = 1033638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenFolders_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033639, XrefRangeEnd = 1033643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CurrentOpenFolders_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00015874 File Offset: 0x00013A74
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x000158C0 File Offset: 0x00013AC0
		public unsafe string CurrentSaveFile
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033646, RefRangeEnd = 1033647, XrefRangeStart = 1033643, XrefRangeEnd = 1033646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentSaveFile_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033647, XrefRangeEnd = 1033651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CurrentSaveFile_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0001591C File Offset: 0x00013B1C
		public unsafe string CurrentSaveFileName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033651, XrefRangeEnd = 1033663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00015968 File Offset: 0x00013B68
		public unsafe Il2CppStructArray<byte> CurrentOpenSingleFileData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033663, XrefRangeEnd = 1033666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000159C0 File Offset: 0x00013BC0
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00015A18 File Offset: 0x00013C18
		public unsafe Il2CppStructArray<byte> CurrentSaveFileData
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033669, RefRangeEnd = 1033670, XrefRangeStart = 1033666, XrefRangeEnd = 1033669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileData_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033670, XrefRangeEnd = 1033675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_set_CurrentSaveFileData_Public_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00015A74 File Offset: 0x00013C74
		public unsafe bool canOpenFile
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1033678, RefRangeEnd = 1033682, XrefRangeStart = 1033675, XrefRangeEnd = 1033678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_canOpenFile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00015AC4 File Offset: 0x00013CC4
		public unsafe bool canOpenFolder
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1033685, RefRangeEnd = 1033686, XrefRangeStart = 1033682, XrefRangeEnd = 1033685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_canOpenFolder_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00015B14 File Offset: 0x00013D14
		public unsafe bool canSaveFile
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1033689, RefRangeEnd = 1033692, XrefRangeStart = 1033686, XrefRangeEnd = 1033689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_canSaveFile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00015B64 File Offset: 0x00013D64
		public unsafe bool canOpenMultipleFiles
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033692, XrefRangeEnd = 1033695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00015BB4 File Offset: 0x00013DB4
		public unsafe bool canOpenMultipleFolders
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033695, XrefRangeEnd = 1033698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00015C04 File Offset: 0x00013E04
		public unsafe bool isPlatformSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033698, XrefRangeEnd = 1033701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_isPlatformSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00015C54 File Offset: 0x00013E54
		public unsafe bool isWorkingInEditor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033701, XrefRangeEnd = 1033704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_get_isWorkingInEditor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00015CA4 File Offset: 0x00013EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033704, XrefRangeEnd = 1033708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnOpenFilesStart(FileBrowser.OpenFilesStart value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_add_OnOpenFilesStart_Public_add_Void_OpenFilesStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00015D00 File Offset: 0x00013F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033708, XrefRangeEnd = 1033712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnOpenFilesStart(FileBrowser.OpenFilesStart value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_remove_OnOpenFilesStart_Public_rem_Void_OpenFilesStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00015D5C File Offset: 0x00013F5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033716, RefRangeEnd = 1033718, XrefRangeStart = 1033712, XrefRangeEnd = 1033716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnOpenFilesComplete(FileBrowser.OpenFilesComplete value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_add_OnOpenFilesComplete_Public_add_Void_OpenFilesComplete_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00015DB8 File Offset: 0x00013FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033718, XrefRangeEnd = 1033722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnOpenFilesComplete(FileBrowser.OpenFilesComplete value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_remove_OnOpenFilesComplete_Public_rem_Void_OpenFilesComplete_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00015E14 File Offset: 0x00014014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033722, XrefRangeEnd = 1033726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnOpenFoldersStart(FileBrowser.OpenFoldersStart value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_add_OnOpenFoldersStart_Public_add_Void_OpenFoldersStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00015E70 File Offset: 0x00014070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033726, XrefRangeEnd = 1033730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnOpenFoldersStart(FileBrowser.OpenFoldersStart value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_remove_OnOpenFoldersStart_Public_rem_Void_OpenFoldersStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00015ECC File Offset: 0x000140CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033734, RefRangeEnd = 1033736, XrefRangeStart = 1033730, XrefRangeEnd = 1033734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnOpenFoldersComplete(FileBrowser.OpenFoldersComplete value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_add_OnOpenFoldersComplete_Public_add_Void_OpenFoldersComplete_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00015F28 File Offset: 0x00014128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033736, XrefRangeEnd = 1033740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnOpenFoldersComplete(FileBrowser.OpenFoldersComplete value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_remove_OnOpenFoldersComplete_Public_rem_Void_OpenFoldersComplete_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00015F84 File Offset: 0x00014184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033740, XrefRangeEnd = 1033744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnSaveFileStart(FileBrowser.SaveFileStart value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_add_OnSaveFileStart_Public_add_Void_SaveFileStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00015FE0 File Offset: 0x000141E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033744, XrefRangeEnd = 1033748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnSaveFileStart(FileBrowser.SaveFileStart value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_remove_OnSaveFileStart_Public_rem_Void_SaveFileStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001603C File Offset: 0x0001423C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033752, RefRangeEnd = 1033754, XrefRangeStart = 1033748, XrefRangeEnd = 1033752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnSaveFileComplete(FileBrowser.SaveFileComplete value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_add_OnSaveFileComplete_Public_add_Void_SaveFileComplete_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00016098 File Offset: 0x00014298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033754, XrefRangeEnd = 1033758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnSaveFileComplete(FileBrowser.SaveFileComplete value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_remove_OnSaveFileComplete_Public_rem_Void_SaveFileComplete_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000160F4 File Offset: 0x000142F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033758, XrefRangeEnd = 1033767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileBrowser.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00016144 File Offset: 0x00014344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033767, XrefRangeEnd = 1033864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00016188 File Offset: 0x00014388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033864, XrefRangeEnd = 1033873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string OpenSingleFile(string extension = "*")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000161EC File Offset: 0x000143EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033873, XrefRangeEnd = 1033875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string OpenSingleFile(string title, string directory, string defaultName, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_String_String_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000162AC File Offset: 0x000144AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033909, RefRangeEnd = 1033911, XrefRangeStart = 1033875, XrefRangeEnd = 1033909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string OpenSingleFile(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001636C File Offset: 0x0001456C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033911, XrefRangeEnd = 1033920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray OpenFiles(string extension = "*")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000163DC File Offset: 0x000145DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033920, XrefRangeEnd = 1033922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray OpenFiles(string title, string directory, string defaultName, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000164A8 File Offset: 0x000146A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033944, RefRangeEnd = 1033946, XrefRangeStart = 1033922, XrefRangeEnd = 1033944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray OpenFiles(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00016574 File Offset: 0x00014774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033946, XrefRangeEnd = 1033951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string OpenSingleFolder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000165C0 File Offset: 0x000147C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1033963, RefRangeEnd = 1033964, XrefRangeStart = 1033951, XrefRangeEnd = 1033963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string OpenSingleFolder(string title, string directory = "")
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001663C File Offset: 0x0001483C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033964, XrefRangeEnd = 1033969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray OpenFolders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00016694 File Offset: 0x00014894
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1033993, RefRangeEnd = 1033994, XrefRangeStart = 1033969, XrefRangeEnd = 1033993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray OpenFolders(string title, string directory = "")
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Il2CppStringArray_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001671C File Offset: 0x0001491C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033994, XrefRangeEnd = 1034003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SaveFile(string defaultName = "", string extension = "*")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(extension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFile_Public_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00016798 File Offset: 0x00014998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034003, XrefRangeEnd = 1034005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SaveFile(string title, string directory, string defaultName, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFile_Public_String_String_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00016858 File Offset: 0x00014A58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1034040, RefRangeEnd = 1034042, XrefRangeStart = 1034005, XrefRangeEnd = 1034040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SaveFile(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFile_Public_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00016918 File Offset: 0x00014B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034042, XrefRangeEnd = 1034051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenSingleFileAsync(string extension = "*")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00016974 File Offset: 0x00014B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034051, XrefRangeEnd = 1034053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenSingleFileAsync(string title, string directory, string defaultName, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00016A2C File Offset: 0x00014C2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1034088, RefRangeEnd = 1034091, XrefRangeStart = 1034053, XrefRangeEnd = 1034088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenSingleFileAsync(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00016AE4 File Offset: 0x00014CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034091, XrefRangeEnd = 1034095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFilesAsync(bool multiselect = true, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiselect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Boolean_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00016B68 File Offset: 0x00014D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034095, XrefRangeEnd = 1034097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFilesAsync(string title, string directory, string defaultName, bool multiselect = true, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_String_String_String_Boolean_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00016C34 File Offset: 0x00014E34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1034133, RefRangeEnd = 1034135, XrefRangeStart = 1034097, XrefRangeEnd = 1034133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFilesAsync(string title, string directory, string defaultName, bool multiselect = true, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00016D00 File Offset: 0x00014F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034135, XrefRangeEnd = 1034140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenSingleFolderAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFolderAsync_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00016D44 File Offset: 0x00014F44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1034169, RefRangeEnd = 1034170, XrefRangeStart = 1034140, XrefRangeEnd = 1034169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenSingleFolderAsync(string title, string directory = "")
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenSingleFolderAsync_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00016DB8 File Offset: 0x00014FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034170, XrefRangeEnd = 1034173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFoldersAsync(bool multiselect = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiselect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00016E0C File Offset: 0x0001500C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1034203, RefRangeEnd = 1034204, XrefRangeStart = 1034173, XrefRangeEnd = 1034203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFoldersAsync(string title, string directory = "", bool multiselect = true)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00016E90 File Offset: 0x00015090
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1034213, RefRangeEnd = 1034216, XrefRangeStart = 1034204, XrefRangeEnd = 1034213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFileAsync(string defaultName = "", string extension = "*")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(extension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00016F04 File Offset: 0x00015104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034216, XrefRangeEnd = 1034218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFileAsync(string title, string directory, string defaultName, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00016FBC File Offset: 0x000151BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1034254, RefRangeEnd = 1034256, XrefRangeStart = 1034218, XrefRangeEnd = 1034254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFileAsync(string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017074 File Offset: 0x00015274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034256, XrefRangeEnd = 1034260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetFiles(string path, bool isRecursive = false, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRecursive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_GetFiles_Public_Il2CppStringArray_String_Boolean_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00017124 File Offset: 0x00015324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034260, XrefRangeEnd = 1034286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetFiles(string path, bool isRecursive, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRecursive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_GetFiles_Public_Il2CppStringArray_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000171D4 File Offset: 0x000153D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034286, XrefRangeEnd = 1034290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetFolders(string path, bool isRecursive = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRecursive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_GetFolders_Public_Il2CppStringArray_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00017254 File Offset: 0x00015454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034290, XrefRangeEnd = 1034294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetDrives()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_GetDrives_Public_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000172AC File Offset: 0x000154AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034294, XrefRangeEnd = 1034298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyFile(string sourceFile, string destFile, bool move = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFile);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref move;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_CopyFile_Public_Static_Void_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00017324 File Offset: 0x00015524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034298, XrefRangeEnd = 1034302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyFolder(string sourcePath, string destPath, bool move = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourcePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref move;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_CopyFolder_Public_Static_Void_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001739C File Offset: 0x0001559C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034302, XrefRangeEnd = 1034306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ShowFile(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_ShowFile_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000173E8 File Offset: 0x000155E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034306, XrefRangeEnd = 1034310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ShowFolder(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_ShowFolder_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00017434 File Offset: 0x00015634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034310, XrefRangeEnd = 1034314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OpenFile(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFile_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00017480 File Offset: 0x00015680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034314, XrefRangeEnd = 1034319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFilesAsync(Action<Il2CppStringArray> cb, bool multiselect = true, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_Boolean_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001751C File Offset: 0x0001571C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034319, XrefRangeEnd = 1034321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFilesAsync(Action<Il2CppStringArray> cb, string title, string directory, string defaultName, bool multiselect = true, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_String_String_String_Boolean_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00017600 File Offset: 0x00015800
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1034365, RefRangeEnd = 1034367, XrefRangeStart = 1034321, XrefRangeEnd = 1034365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFilesAsync(Action<Il2CppStringArray> cb, string title, string directory, string defaultName, bool multiselect = true, Il2CppReferenceArray<ExtensionFilter> extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStructArray<ExtensionFilter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000176E4 File Offset: 0x000158E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034367, XrefRangeEnd = 1034370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFoldersAsync(Action<Il2CppStringArray> cb, bool multiselect = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Action_1_Il2CppStringArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00017750 File Offset: 0x00015950
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1034401, RefRangeEnd = 1034402, XrefRangeStart = 1034370, XrefRangeEnd = 1034401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenFoldersAsync(Action<Il2CppStringArray> cb, string title, string directory = "", bool multiselect = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiselect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Action_1_Il2CppStringArray_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000177EC File Offset: 0x000159EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034402, XrefRangeEnd = 1034411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFileAsync(Action<string> cb, string defaultName = "", string extension = "*")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(extension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00017878 File Offset: 0x00015A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034411, XrefRangeEnd = 1034413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFileAsync(Action<string> cb, string title, string directory, string defaultName, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00017948 File Offset: 0x00015B48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1034448, RefRangeEnd = 1034450, XrefRangeStart = 1034413, XrefRangeEnd = 1034448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFileAsync(Action<string> cb, string title, string directory, string defaultName, Il2CppReferenceArray<ExtensionFilter> extensions = null)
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
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(directory);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00017A18 File Offset: 0x00015C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034450, XrefRangeEnd = 1034458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string getNameFromPath(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_getNameFromPath_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00017A7C File Offset: 0x00015C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034458, XrefRangeEnd = 1034470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_resetOpenFiles_Private_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00017AEC File Offset: 0x00015CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034470, XrefRangeEnd = 1034482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_resetOpenFolders_Private_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00017B5C File Offset: 0x00015D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034482, XrefRangeEnd = 1034488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_resetSaveFile_Private_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00017BCC File Offset: 0x00015DCC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1034502, RefRangeEnd = 1034518, XrefRangeStart = 1034488, XrefRangeEnd = 1034502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<ExtensionFilter> getFilter(Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extensions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_getFilter_Private_Il2CppReferenceArray_1_ExtensionFilter_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExtensionFilter>>(intPtr3) : null;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00017C50 File Offset: 0x00015E50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1034541, RefRangeEnd = 1034544, XrefRangeStart = 1034518, XrefRangeEnd = 1034541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onOpenFilesStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_onOpenFilesStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00017C94 File Offset: 0x00015E94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1034579, RefRangeEnd = 1034580, XrefRangeStart = 1034544, XrefRangeEnd = 1034579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onOpenFilesComplete(bool selected, string singleFile, Il2CppStringArray files)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(singleFile);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(files);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_onOpenFilesComplete_Private_Void_Boolean_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00017D18 File Offset: 0x00015F18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1034603, RefRangeEnd = 1034606, XrefRangeStart = 1034580, XrefRangeEnd = 1034603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onOpenFoldersStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_onOpenFoldersStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00017D5C File Offset: 0x00015F5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034606, XrefRangeEnd = 1034631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onOpenFoldersComplete(bool selected, string singleFolder, Il2CppStringArray folders)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(singleFolder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(folders);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_onOpenFoldersComplete_Private_Void_Boolean_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00017DE0 File Offset: 0x00015FE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1034648, RefRangeEnd = 1034650, XrefRangeStart = 1034631, XrefRangeEnd = 1034648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onSaveFileStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_onSaveFileStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00017E24 File Offset: 0x00016024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1034699, RefRangeEnd = 1034700, XrefRangeStart = 1034650, XrefRangeEnd = 1034699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onSaveFileComplete(bool selected, string file)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(file);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr_onSaveFileComplete_Private_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00017E90 File Offset: 0x00016090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034700, XrefRangeEnd = 1034734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileBrowser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00017EDC File Offset: 0x000160DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034734, XrefRangeEnd = 1034749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _SaveFileAsync_b__148_0(string paths)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.NativeMethodInfoPtr__SaveFileAsync_b__148_0_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00017F35 File Offset: 0x00016135
		public string OpenSingleFile(string title, string directory, string defaultName, params string[] extensions)
		{
			return this.OpenSingleFile(title, directory, defaultName, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00017F52 File Offset: 0x00016152
		public string OpenSingleFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.OpenSingleFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00017F6F File Offset: 0x0001616F
		public Il2CppStringArray OpenFiles(string title, string directory, string defaultName, params string[] extensions)
		{
			return this.OpenFiles(title, directory, defaultName, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00017F8C File Offset: 0x0001618C
		public Il2CppStringArray OpenFiles(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.OpenFiles(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00017FA9 File Offset: 0x000161A9
		public string SaveFile(string title, string directory, string defaultName, params string[] extensions)
		{
			return this.SaveFile(title, directory, defaultName, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00017FC6 File Offset: 0x000161C6
		public string SaveFile(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			return this.SaveFile(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00017FE3 File Offset: 0x000161E3
		public void OpenSingleFileAsync(string title, string directory, string defaultName, params string[] extensions)
		{
			this.OpenSingleFileAsync(title, directory, defaultName, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00018000 File Offset: 0x00016200
		public void OpenSingleFileAsync(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			this.OpenSingleFileAsync(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001801D File Offset: 0x0001621D
		public void OpenFilesAsync([Optional] bool multiselect, params string[] extensions)
		{
			this.OpenFilesAsync(multiselect, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00018032 File Offset: 0x00016232
		public void OpenFilesAsync(string title, string directory, string defaultName, [Optional] bool multiselect, params string[] extensions)
		{
			this.OpenFilesAsync(title, directory, defaultName, multiselect, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00018053 File Offset: 0x00016253
		public void OpenFilesAsync(string title, string directory, string defaultName, [Optional] bool multiselect, params ExtensionFilter[] extensions)
		{
			this.OpenFilesAsync(title, directory, defaultName, multiselect, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00018074 File Offset: 0x00016274
		public void SaveFileAsync(string title, string directory, string defaultName, params string[] extensions)
		{
			this.SaveFileAsync(title, directory, defaultName, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00018091 File Offset: 0x00016291
		public void SaveFileAsync(string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			this.SaveFileAsync(title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000180AE File Offset: 0x000162AE
		public Il2CppStringArray GetFiles(string path, [Optional] bool isRecursive, params string[] extensions)
		{
			return this.GetFiles(path, isRecursive, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000180C7 File Offset: 0x000162C7
		public Il2CppStringArray GetFiles(string path, bool isRecursive, params ExtensionFilter[] extensions)
		{
			return this.GetFiles(path, isRecursive, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000180E0 File Offset: 0x000162E0
		public void OpenFilesAsync(Action<Il2CppStringArray> cb, [Optional] bool multiselect, params string[] extensions)
		{
			this.OpenFilesAsync(cb, multiselect, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000180F9 File Offset: 0x000162F9
		public void OpenFilesAsync(Action<Il2CppStringArray> cb, string title, string directory, string defaultName, [Optional] bool multiselect, params string[] extensions)
		{
			this.OpenFilesAsync(cb, title, directory, defaultName, multiselect, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001811E File Offset: 0x0001631E
		public void OpenFilesAsync(Action<Il2CppStringArray> cb, string title, string directory, string defaultName, [Optional] bool multiselect, params ExtensionFilter[] extensions)
		{
			this.OpenFilesAsync(cb, title, directory, defaultName, multiselect, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00018143 File Offset: 0x00016343
		public void SaveFileAsync(Action<string> cb, string title, string directory, string defaultName, params string[] extensions)
		{
			this.SaveFileAsync(cb, title, directory, defaultName, new Il2CppStringArray(extensions));
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00018164 File Offset: 0x00016364
		public void SaveFileAsync(Action<string> cb, string title, string directory, string defaultName, params ExtensionFilter[] extensions)
		{
			this.SaveFileAsync(cb, title, directory, defaultName, new Il2CppReferenceArray<ExtensionFilter>(extensions));
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00018185 File Offset: 0x00016385
		public void resetOpenFiles(params string[] paths)
		{
			this.resetOpenFiles(new Il2CppStringArray(paths));
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00018196 File Offset: 0x00016396
		public void resetOpenFolders(params string[] paths)
		{
			this.resetOpenFolders(new Il2CppStringArray(paths));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000181A7 File Offset: 0x000163A7
		public void resetSaveFile(params string[] paths)
		{
			this.resetSaveFile(new Il2CppStringArray(paths));
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000181B8 File Offset: 0x000163B8
		public Il2CppReferenceArray<ExtensionFilter> getFilter(params string[] extensions)
		{
			return this.getFilter(new Il2CppStringArray(extensions));
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000181CC File Offset: 0x000163CC
		// Note: this type is marked as 'beforefieldinit'.
		static FileBrowser()
		{
			Il2CppClassPointerStore<FileBrowser>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB", "FileBrowser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr);
			FileBrowser.NativeFieldInfoPtr_customWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "customWrapper");
			FileBrowser.NativeFieldInfoPtr_customMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "customMode");
			FileBrowser.NativeFieldInfoPtr_titleOpenFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "titleOpenFile");
			FileBrowser.NativeFieldInfoPtr_titleOpenFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "titleOpenFiles");
			FileBrowser.NativeFieldInfoPtr_titleOpenFolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "titleOpenFolder");
			FileBrowser.NativeFieldInfoPtr_titleOpenFolders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "titleOpenFolders");
			FileBrowser.NativeFieldInfoPtr_titleSaveFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "titleSaveFile");
			FileBrowser.NativeFieldInfoPtr_textAllFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "textAllFiles");
			FileBrowser.NativeFieldInfoPtr_nameSaveFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "nameSaveFile");
			FileBrowser.NativeFieldInfoPtr_legacyFolderBrowser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "legacyFolderBrowser");
			FileBrowser.NativeFieldInfoPtr_askOverwriteFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "askOverwriteFile");
			FileBrowser.NativeFieldInfoPtr_alwaysReadFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "alwaysReadFile");
			FileBrowser.NativeFieldInfoPtr_lastOpenSingleFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "lastOpenSingleFile");
			FileBrowser.NativeFieldInfoPtr_lastOpenFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "lastOpenFiles");
			FileBrowser.NativeFieldInfoPtr_lastOpenSingleFolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "lastOpenSingleFolder");
			FileBrowser.NativeFieldInfoPtr_lastOpenFolders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "lastOpenFolders");
			FileBrowser.NativeFieldInfoPtr_lastSaveFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "lastSaveFile");
			FileBrowser.NativeFieldInfoPtr_wrapperHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "wrapperHolder");
			FileBrowser.NativeFieldInfoPtr_OnOpenFilesCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnOpenFilesCompleted");
			FileBrowser.NativeFieldInfoPtr_OnOpenFoldersCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnOpenFoldersCompleted");
			FileBrowser.NativeFieldInfoPtr_OnSaveFileCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnSaveFileCompleted");
			FileBrowser.NativeFieldInfoPtr_OnOpenFilesStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnOpenFilesStart");
			FileBrowser.NativeFieldInfoPtr_OnOpenFilesComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnOpenFilesComplete");
			FileBrowser.NativeFieldInfoPtr_OnOpenFoldersStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnOpenFoldersStart");
			FileBrowser.NativeFieldInfoPtr_OnOpenFoldersComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnOpenFoldersComplete");
			FileBrowser.NativeFieldInfoPtr_OnSaveFileStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnSaveFileStart");
			FileBrowser.NativeFieldInfoPtr_OnSaveFileComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OnSaveFileComplete");
			FileBrowser.NativeMethodInfoPtr_get_CustomWrapper_Public_get_BaseCustomFileBrowser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663744);
			FileBrowser.NativeMethodInfoPtr_set_CustomWrapper_Public_set_Void_BaseCustomFileBrowser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663745);
			FileBrowser.NativeMethodInfoPtr_get_CustomMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663746);
			FileBrowser.NativeMethodInfoPtr_set_CustomMode_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663747);
			FileBrowser.NativeMethodInfoPtr_get_LegacyFolderBrowser_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663748);
			FileBrowser.NativeMethodInfoPtr_set_LegacyFolderBrowser_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663749);
			FileBrowser.NativeMethodInfoPtr_get_AskOverwriteFile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663750);
			FileBrowser.NativeMethodInfoPtr_set_AskOverwriteFile_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663751);
			FileBrowser.NativeMethodInfoPtr_get_AlwaysReadFile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663752);
			FileBrowser.NativeMethodInfoPtr_set_AlwaysReadFile_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663753);
			FileBrowser.NativeMethodInfoPtr_get_TitleOpenFile_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663754);
			FileBrowser.NativeMethodInfoPtr_set_TitleOpenFile_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663755);
			FileBrowser.NativeMethodInfoPtr_get_TitleOpenFiles_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663756);
			FileBrowser.NativeMethodInfoPtr_set_TitleOpenFiles_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663757);
			FileBrowser.NativeMethodInfoPtr_get_TitleOpenFolder_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663758);
			FileBrowser.NativeMethodInfoPtr_set_TitleOpenFolder_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663759);
			FileBrowser.NativeMethodInfoPtr_get_TitleOpenFolders_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663760);
			FileBrowser.NativeMethodInfoPtr_set_TitleOpenFolders_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663761);
			FileBrowser.NativeMethodInfoPtr_get_TitleSaveFile_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663762);
			FileBrowser.NativeMethodInfoPtr_set_TitleSaveFile_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663763);
			FileBrowser.NativeMethodInfoPtr_get_TextAllFiles_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663764);
			FileBrowser.NativeMethodInfoPtr_set_TextAllFiles_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663765);
			FileBrowser.NativeMethodInfoPtr_get_NameSaveFile_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663766);
			FileBrowser.NativeMethodInfoPtr_set_NameSaveFile_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663767);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663768);
			FileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663769);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663770);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenFiles_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663771);
			FileBrowser.NativeMethodInfoPtr_set_CurrentOpenFiles_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663772);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663773);
			FileBrowser.NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663774);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFolderName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663775);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenFolders_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663776);
			FileBrowser.NativeMethodInfoPtr_set_CurrentOpenFolders_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663777);
			FileBrowser.NativeMethodInfoPtr_get_CurrentSaveFile_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663778);
			FileBrowser.NativeMethodInfoPtr_set_CurrentSaveFile_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663779);
			FileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663780);
			FileBrowser.NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663781);
			FileBrowser.NativeMethodInfoPtr_get_CurrentSaveFileData_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663782);
			FileBrowser.NativeMethodInfoPtr_set_CurrentSaveFileData_Public_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663783);
			FileBrowser.NativeMethodInfoPtr_get_canOpenFile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663784);
			FileBrowser.NativeMethodInfoPtr_get_canOpenFolder_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663785);
			FileBrowser.NativeMethodInfoPtr_get_canSaveFile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663786);
			FileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663787);
			FileBrowser.NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663788);
			FileBrowser.NativeMethodInfoPtr_get_isPlatformSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663789);
			FileBrowser.NativeMethodInfoPtr_get_isWorkingInEditor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663790);
			FileBrowser.NativeMethodInfoPtr_add_OnOpenFilesStart_Public_add_Void_OpenFilesStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663791);
			FileBrowser.NativeMethodInfoPtr_remove_OnOpenFilesStart_Public_rem_Void_OpenFilesStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663792);
			FileBrowser.NativeMethodInfoPtr_add_OnOpenFilesComplete_Public_add_Void_OpenFilesComplete_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663793);
			FileBrowser.NativeMethodInfoPtr_remove_OnOpenFilesComplete_Public_rem_Void_OpenFilesComplete_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663794);
			FileBrowser.NativeMethodInfoPtr_add_OnOpenFoldersStart_Public_add_Void_OpenFoldersStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663795);
			FileBrowser.NativeMethodInfoPtr_remove_OnOpenFoldersStart_Public_rem_Void_OpenFoldersStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663796);
			FileBrowser.NativeMethodInfoPtr_add_OnOpenFoldersComplete_Public_add_Void_OpenFoldersComplete_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663797);
			FileBrowser.NativeMethodInfoPtr_remove_OnOpenFoldersComplete_Public_rem_Void_OpenFoldersComplete_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663798);
			FileBrowser.NativeMethodInfoPtr_add_OnSaveFileStart_Public_add_Void_SaveFileStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663799);
			FileBrowser.NativeMethodInfoPtr_remove_OnSaveFileStart_Public_rem_Void_SaveFileStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663800);
			FileBrowser.NativeMethodInfoPtr_add_OnSaveFileComplete_Public_add_Void_SaveFileComplete_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663801);
			FileBrowser.NativeMethodInfoPtr_remove_OnSaveFileComplete_Public_rem_Void_SaveFileComplete_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663802);
			FileBrowser.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663803);
			FileBrowser.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663804);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663805);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_String_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663806);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFile_Public_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663807);
			FileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663808);
			FileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663809);
			FileBrowser.NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663810);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663811);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFolder_Public_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663812);
			FileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663813);
			FileBrowser.NativeMethodInfoPtr_OpenFolders_Public_Il2CppStringArray_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663814);
			FileBrowser.NativeMethodInfoPtr_SaveFile_Public_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663815);
			FileBrowser.NativeMethodInfoPtr_SaveFile_Public_String_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663816);
			FileBrowser.NativeMethodInfoPtr_SaveFile_Public_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663817);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663818);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663819);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663820);
			FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663821);
			FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_String_String_String_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663822);
			FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663823);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFolderAsync_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663824);
			FileBrowser.NativeMethodInfoPtr_OpenSingleFolderAsync_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663825);
			FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663826);
			FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663827);
			FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663828);
			FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663829);
			FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663830);
			FileBrowser.NativeMethodInfoPtr_GetFiles_Public_Il2CppStringArray_String_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663831);
			FileBrowser.NativeMethodInfoPtr_GetFiles_Public_Il2CppStringArray_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663832);
			FileBrowser.NativeMethodInfoPtr_GetFolders_Public_Il2CppStringArray_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663833);
			FileBrowser.NativeMethodInfoPtr_GetDrives_Public_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663834);
			FileBrowser.NativeMethodInfoPtr_CopyFile_Public_Static_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663835);
			FileBrowser.NativeMethodInfoPtr_CopyFolder_Public_Static_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663836);
			FileBrowser.NativeMethodInfoPtr_ShowFile_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663837);
			FileBrowser.NativeMethodInfoPtr_ShowFolder_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663838);
			FileBrowser.NativeMethodInfoPtr_OpenFile_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663839);
			FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663840);
			FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_String_String_String_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663841);
			FileBrowser.NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663842);
			FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Action_1_Il2CppStringArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663843);
			FileBrowser.NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Action_1_Il2CppStringArray_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663844);
			FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663845);
			FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663846);
			FileBrowser.NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663847);
			FileBrowser.NativeMethodInfoPtr_getNameFromPath_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663848);
			FileBrowser.NativeMethodInfoPtr_resetOpenFiles_Private_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663849);
			FileBrowser.NativeMethodInfoPtr_resetOpenFolders_Private_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663850);
			FileBrowser.NativeMethodInfoPtr_resetSaveFile_Private_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663851);
			FileBrowser.NativeMethodInfoPtr_getFilter_Private_Il2CppReferenceArray_1_ExtensionFilter_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663852);
			FileBrowser.NativeMethodInfoPtr_onOpenFilesStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663853);
			FileBrowser.NativeMethodInfoPtr_onOpenFilesComplete_Private_Void_Boolean_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663854);
			FileBrowser.NativeMethodInfoPtr_onOpenFoldersStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663855);
			FileBrowser.NativeMethodInfoPtr_onOpenFoldersComplete_Private_Void_Boolean_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663856);
			FileBrowser.NativeMethodInfoPtr_onSaveFileStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663857);
			FileBrowser.NativeMethodInfoPtr_onSaveFileComplete_Private_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663858);
			FileBrowser.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663859);
			FileBrowser.NativeMethodInfoPtr__SaveFileAsync_b__148_0_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, 100663860);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00018D3C File Offset: 0x00016F3C
		public FileBrowser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00018D48 File Offset: 0x00016F48
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00018D7C File Offset: 0x00016F7C
		public unsafe BaseCustomFileBrowser customWrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_customWrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseCustomFileBrowser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_customWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00018DA4 File Offset: 0x00016FA4
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00018DCC File Offset: 0x00016FCC
		public unsafe bool customMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_customMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_customMode)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00018DF0 File Offset: 0x00016FF0
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00018E19 File Offset: 0x00017019
		public unsafe string titleOpenFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFile);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFile), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00018E40 File Offset: 0x00017040
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00018E69 File Offset: 0x00017069
		public unsafe string titleOpenFiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFiles);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFiles), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00018E90 File Offset: 0x00017090
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00018EB9 File Offset: 0x000170B9
		public unsafe string titleOpenFolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFolder);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFolder), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00018EE0 File Offset: 0x000170E0
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00018F09 File Offset: 0x00017109
		public unsafe string titleOpenFolders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFolders);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleOpenFolders), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00018F30 File Offset: 0x00017130
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00018F59 File Offset: 0x00017159
		public unsafe string titleSaveFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleSaveFile);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_titleSaveFile), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00018F80 File Offset: 0x00017180
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00018FA9 File Offset: 0x000171A9
		public unsafe string textAllFiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_textAllFiles);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_textAllFiles), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00018FD0 File Offset: 0x000171D0
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00018FF9 File Offset: 0x000171F9
		public unsafe string nameSaveFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_nameSaveFile);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_nameSaveFile), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00019020 File Offset: 0x00017220
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00019048 File Offset: 0x00017248
		public unsafe bool legacyFolderBrowser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_legacyFolderBrowser);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_legacyFolderBrowser)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0001906C File Offset: 0x0001726C
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00019094 File Offset: 0x00017294
		public unsafe bool askOverwriteFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_askOverwriteFile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_askOverwriteFile)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x000190B8 File Offset: 0x000172B8
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x000190E0 File Offset: 0x000172E0
		public unsafe bool alwaysReadFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_alwaysReadFile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_alwaysReadFile)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00019104 File Offset: 0x00017304
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00019124 File Offset: 0x00017324
		public unsafe static string lastOpenSingleFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowser.NativeFieldInfoPtr_lastOpenSingleFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowser.NativeFieldInfoPtr_lastOpenSingleFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0001913C File Offset: 0x0001733C
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00019167 File Offset: 0x00017367
		public unsafe static Il2CppStringArray lastOpenFiles
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowser.NativeFieldInfoPtr_lastOpenFiles, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowser.NativeFieldInfoPtr_lastOpenFiles, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001917C File Offset: 0x0001737C
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001919C File Offset: 0x0001739C
		public unsafe static string lastOpenSingleFolder
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowser.NativeFieldInfoPtr_lastOpenSingleFolder, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowser.NativeFieldInfoPtr_lastOpenSingleFolder, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x000191B4 File Offset: 0x000173B4
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x000191DF File Offset: 0x000173DF
		public unsafe static Il2CppStringArray lastOpenFolders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowser.NativeFieldInfoPtr_lastOpenFolders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowser.NativeFieldInfoPtr_lastOpenFolders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000191F4 File Offset: 0x000173F4
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00019214 File Offset: 0x00017414
		public unsafe static string lastSaveFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileBrowser.NativeFieldInfoPtr_lastSaveFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileBrowser.NativeFieldInfoPtr_lastSaveFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001922C File Offset: 0x0001742C
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00019260 File Offset: 0x00017460
		public unsafe WrapperHolder wrapperHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_wrapperHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WrapperHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_wrapperHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00019288 File Offset: 0x00017488
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x000192BC File Offset: 0x000174BC
		public unsafe OnOpenFilesCompleted OnOpenFilesCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFilesCompleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OnOpenFilesCompleted>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFilesCompleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x000192E4 File Offset: 0x000174E4
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00019318 File Offset: 0x00017518
		public unsafe OnOpenFoldersCompleted OnOpenFoldersCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFoldersCompleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OnOpenFoldersCompleted>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFoldersCompleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00019340 File Offset: 0x00017540
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00019374 File Offset: 0x00017574
		public unsafe OnSaveFileCompleted OnSaveFileCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnSaveFileCompleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OnSaveFileCompleted>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnSaveFileCompleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001939C File Offset: 0x0001759C
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x000193D0 File Offset: 0x000175D0
		public unsafe FileBrowser.OpenFilesStart OnOpenFilesStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFilesStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.OpenFilesStart>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFilesStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x000193F8 File Offset: 0x000175F8
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0001942C File Offset: 0x0001762C
		public unsafe FileBrowser.OpenFilesComplete OnOpenFilesComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFilesComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.OpenFilesComplete>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFilesComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00019454 File Offset: 0x00017654
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00019488 File Offset: 0x00017688
		public unsafe FileBrowser.OpenFoldersStart OnOpenFoldersStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFoldersStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.OpenFoldersStart>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFoldersStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x000194B0 File Offset: 0x000176B0
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x000194E4 File Offset: 0x000176E4
		public unsafe FileBrowser.OpenFoldersComplete OnOpenFoldersComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFoldersComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.OpenFoldersComplete>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnOpenFoldersComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001950C File Offset: 0x0001770C
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00019540 File Offset: 0x00017740
		public unsafe FileBrowser.SaveFileStart OnSaveFileStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnSaveFileStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.SaveFileStart>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnSaveFileStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00019568 File Offset: 0x00017768
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0001959C File Offset: 0x0001779C
		public unsafe FileBrowser.SaveFileComplete OnSaveFileComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnSaveFileComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.SaveFileComplete>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileBrowser.NativeFieldInfoPtr_OnSaveFileComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr_customWrapper;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr_customMode;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_titleOpenFile;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_titleOpenFiles;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_titleOpenFolder;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr_titleOpenFolders;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeFieldInfoPtr_titleSaveFile;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeFieldInfoPtr_textAllFiles;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr_nameSaveFile;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr_legacyFolderBrowser;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_askOverwriteFile;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeFieldInfoPtr_alwaysReadFile;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeFieldInfoPtr_lastOpenSingleFile;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeFieldInfoPtr_lastOpenFiles;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeFieldInfoPtr_lastOpenSingleFolder;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeFieldInfoPtr_lastOpenFolders;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeFieldInfoPtr_lastSaveFile;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeFieldInfoPtr_wrapperHolder;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenFilesCompleted;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenFoldersCompleted;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_OnSaveFileCompleted;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenFilesStart;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenFilesComplete;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenFoldersStart;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_OnOpenFoldersComplete;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_OnSaveFileStart;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr_OnSaveFileComplete;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_get_CustomWrapper_Public_get_BaseCustomFileBrowser_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_set_CustomWrapper_Public_set_Void_BaseCustomFileBrowser_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_get_CustomMode_Public_get_Boolean_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_set_CustomMode_Public_set_Void_Boolean_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_get_LegacyFolderBrowser_Public_get_Boolean_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_set_LegacyFolderBrowser_Public_set_Void_Boolean_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_get_AskOverwriteFile_Public_get_Boolean_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_set_AskOverwriteFile_Public_set_Void_Boolean_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_get_AlwaysReadFile_Public_get_Boolean_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_set_AlwaysReadFile_Public_set_Void_Boolean_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_get_TitleOpenFile_Public_get_String_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_set_TitleOpenFile_Public_set_Void_String_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_get_TitleOpenFiles_Public_get_String_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_set_TitleOpenFiles_Public_set_Void_String_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_get_TitleOpenFolder_Public_get_String_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_set_TitleOpenFolder_Public_set_Void_String_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_get_TitleOpenFolders_Public_get_String_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_set_TitleOpenFolders_Public_set_Void_String_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_get_TitleSaveFile_Public_get_String_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_set_TitleSaveFile_Public_set_Void_String_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_get_TextAllFiles_Public_get_String_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_set_TextAllFiles_Public_set_Void_String_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_get_NameSaveFile_Public_get_String_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_set_NameSaveFile_Public_set_Void_String_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFile_Public_get_String_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenSingleFile_Public_set_Void_String_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFileName_Public_get_String_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenFiles_Public_get_Il2CppStringArray_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenFiles_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFolder_Public_get_String_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenSingleFolder_Public_set_Void_String_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFolderName_Public_get_String_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenFolders_Public_get_Il2CppStringArray_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentOpenFolders_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFile_Public_get_String_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSaveFile_Public_set_Void_String_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFileName_Public_get_String_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentOpenSingleFileData_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSaveFileData_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSaveFileData_Public_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFile_Public_get_Boolean_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenFolder_Public_get_Boolean_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_get_canSaveFile_Public_get_Boolean_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFiles_Public_get_Boolean_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_get_canOpenMultipleFolders_Public_get_Boolean_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlatformSupported_Public_get_Boolean_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorkingInEditor_Public_get_Boolean_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_add_OnOpenFilesStart_Public_add_Void_OpenFilesStart_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnOpenFilesStart_Public_rem_Void_OpenFilesStart_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_add_OnOpenFilesComplete_Public_add_Void_OpenFilesComplete_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnOpenFilesComplete_Public_rem_Void_OpenFilesComplete_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_add_OnOpenFoldersStart_Public_add_Void_OpenFoldersStart_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnOpenFoldersStart_Public_rem_Void_OpenFoldersStart_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_add_OnOpenFoldersComplete_Public_add_Void_OpenFoldersComplete_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnOpenFoldersComplete_Public_rem_Void_OpenFoldersComplete_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSaveFileStart_Public_add_Void_SaveFileStart_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSaveFileStart_Public_rem_Void_SaveFileStart_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSaveFileComplete_Public_add_Void_SaveFileComplete_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSaveFileComplete_Public_rem_Void_SaveFileComplete_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFile_Public_String_String_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFile_Public_String_String_String_String_Il2CppStringArray_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFile_Public_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_String_String_Il2CppStringArray_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_OpenFiles_Public_Il2CppStringArray_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFolder_Public_String_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFolder_Public_String_String_String_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_OpenFolders_Public_Il2CppStringArray_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_OpenFolders_Public_Il2CppStringArray_String_String_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_SaveFile_Public_String_String_String_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_SaveFile_Public_String_String_String_String_Il2CppStringArray_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_SaveFile_Public_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_String_String_Il2CppStringArray_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFileAsync_Public_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Boolean_Il2CppStringArray_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Void_String_String_String_Boolean_Il2CppStringArray_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Void_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFolderAsync_Public_Void_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_OpenSingleFolderAsync_Public_Void_String_String_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Boolean_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_String_String_Boolean_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_String_Il2CppStringArray_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Void_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Il2CppStringArray_String_Boolean_Il2CppStringArray_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Il2CppStringArray_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_GetFolders_Public_Il2CppStringArray_String_Boolean_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_GetDrives_Public_Il2CppStringArray_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_CopyFile_Public_Static_Void_String_String_Boolean_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_CopyFolder_Public_Static_Void_String_String_Boolean_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_ShowFile_Public_Static_Void_String_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_ShowFolder_Public_Static_Void_String_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_OpenFile_Public_Static_Void_String_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_Boolean_Il2CppStringArray_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_String_String_String_Boolean_Il2CppStringArray_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_OpenFilesAsync_Public_Void_Action_1_Il2CppStringArray_String_String_String_Boolean_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Action_1_Il2CppStringArray_Boolean_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_OpenFoldersAsync_Public_Void_Action_1_Il2CppStringArray_String_String_Boolean_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_String_Il2CppStringArray_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_SaveFileAsync_Public_Void_Action_1_String_String_String_String_Il2CppReferenceArray_1_ExtensionFilter_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_getNameFromPath_Private_String_String_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_resetOpenFiles_Private_Void_Il2CppStringArray_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_resetOpenFolders_Private_Void_Il2CppStringArray_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_resetSaveFile_Private_Void_Il2CppStringArray_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_getFilter_Private_Il2CppReferenceArray_1_ExtensionFilter_Il2CppStringArray_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_onOpenFilesStart_Private_Void_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_onOpenFilesComplete_Private_Void_Boolean_String_Il2CppStringArray_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_onOpenFoldersStart_Private_Void_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_onOpenFoldersComplete_Private_Void_Boolean_String_Il2CppStringArray_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_onSaveFileStart_Private_Void_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_onSaveFileComplete_Private_Void_Boolean_String_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr__SaveFileAsync_b__148_0_Private_Void_String_0;

		// Token: 0x02000054 RID: 84
		public sealed class OpenFilesStart : MulticastDelegate
		{
			// Token: 0x06000520 RID: 1312 RVA: 0x000195C4 File Offset: 0x000177C4
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OpenFilesStart(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.OpenFilesStart>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000521 RID: 1313 RVA: 0x0001963C File Offset: 0x0001783C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000522 RID: 1314 RVA: 0x00019680 File Offset: 0x00017880
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesStart.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000523 RID: 1315 RVA: 0x00019708 File Offset: 0x00017908
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesStart.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000524 RID: 1316 RVA: 0x00019764 File Offset: 0x00017964
			// Note: this type is marked as 'beforefieldinit'.
			static OpenFilesStart()
			{
				Il2CppClassPointerStore<FileBrowser.OpenFilesStart>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OpenFilesStart");
				FileBrowser.OpenFilesStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesStart>.NativeClassPtr, 100663861);
				FileBrowser.OpenFilesStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesStart>.NativeClassPtr, 100663862);
				FileBrowser.OpenFilesStart.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesStart>.NativeClassPtr, 100663863);
				FileBrowser.OpenFilesStart.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesStart>.NativeClassPtr, 100663864);
			}

			// Token: 0x06000525 RID: 1317 RVA: 0x000197D5 File Offset: 0x000179D5
			public OpenFilesStart(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000526 RID: 1318 RVA: 0x000197DE File Offset: 0x000179DE
			public static implicit operator FileBrowser.OpenFilesStart(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<FileBrowser.OpenFilesStart>(A_0);
			}

			// Token: 0x06000527 RID: 1319 RVA: 0x000197E6 File Offset: 0x000179E6
			public static FileBrowser.OpenFilesStart operator +(FileBrowser.OpenFilesStart A_0, FileBrowser.OpenFilesStart A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<FileBrowser.OpenFilesStart>();
			}

			// Token: 0x06000528 RID: 1320 RVA: 0x000197F4 File Offset: 0x000179F4
			public static FileBrowser.OpenFilesStart operator -(FileBrowser.OpenFilesStart A_0, FileBrowser.OpenFilesStart A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<FileBrowser.OpenFilesStart>();
				}
				return delegate2;
			}

			// Token: 0x040003C0 RID: 960
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003C1 RID: 961
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x040003C2 RID: 962
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x040003C3 RID: 963
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000055 RID: 85
		public sealed class OpenFilesComplete : MulticastDelegate
		{
			// Token: 0x06000529 RID: 1321 RVA: 0x00019808 File Offset: 0x00017A08
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 839804, RefRangeEnd = 839808, XrefRangeStart = 839804, XrefRangeEnd = 839808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OpenFilesComplete(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.OpenFilesComplete>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesComplete.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600052A RID: 1322 RVA: 0x00019880 File Offset: 0x00017A80
			[CallerCount(0)]
			public unsafe void Invoke(bool selected, string singleFile, Il2CppStringArray files)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref selected;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(singleFile);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(files);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesComplete.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600052B RID: 1323 RVA: 0x00019904 File Offset: 0x00017B04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033560, XrefRangeEnd = 1033564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(bool selected, string singleFile, Il2CppStringArray files, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref selected;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(singleFile);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(files);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesComplete.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_Il2CppStringArray_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600052C RID: 1324 RVA: 0x000199CC File Offset: 0x00017BCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFilesComplete.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600052D RID: 1325 RVA: 0x00019A28 File Offset: 0x00017C28
			// Note: this type is marked as 'beforefieldinit'.
			static OpenFilesComplete()
			{
				Il2CppClassPointerStore<FileBrowser.OpenFilesComplete>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OpenFilesComplete");
				FileBrowser.OpenFilesComplete.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesComplete>.NativeClassPtr, 100663865);
				FileBrowser.OpenFilesComplete.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesComplete>.NativeClassPtr, 100663866);
				FileBrowser.OpenFilesComplete.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_Il2CppStringArray_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesComplete>.NativeClassPtr, 100663867);
				FileBrowser.OpenFilesComplete.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFilesComplete>.NativeClassPtr, 100663868);
			}

			// Token: 0x0600052E RID: 1326 RVA: 0x000197D5 File Offset: 0x000179D5
			public OpenFilesComplete(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600052F RID: 1327 RVA: 0x00019A99 File Offset: 0x00017C99
			public static implicit operator FileBrowser.OpenFilesComplete(Action<bool, string, Il2CppStringArray> A_0)
			{
				return DelegateSupport.ConvertDelegate<FileBrowser.OpenFilesComplete>(A_0);
			}

			// Token: 0x06000530 RID: 1328 RVA: 0x00019AA1 File Offset: 0x00017CA1
			public static FileBrowser.OpenFilesComplete operator +(FileBrowser.OpenFilesComplete A_0, FileBrowser.OpenFilesComplete A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<FileBrowser.OpenFilesComplete>();
			}

			// Token: 0x06000531 RID: 1329 RVA: 0x00019AAF File Offset: 0x00017CAF
			public static FileBrowser.OpenFilesComplete operator -(FileBrowser.OpenFilesComplete A_0, FileBrowser.OpenFilesComplete A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<FileBrowser.OpenFilesComplete>();
				}
				return delegate2;
			}

			// Token: 0x040003C4 RID: 964
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003C5 RID: 965
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_Il2CppStringArray_0;

			// Token: 0x040003C6 RID: 966
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_Il2CppStringArray_AsyncCallback_Object_0;

			// Token: 0x040003C7 RID: 967
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000056 RID: 86
		public sealed class OpenFoldersStart : MulticastDelegate
		{
			// Token: 0x06000532 RID: 1330 RVA: 0x00019AC0 File Offset: 0x00017CC0
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OpenFoldersStart(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.OpenFoldersStart>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000533 RID: 1331 RVA: 0x00019B38 File Offset: 0x00017D38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000534 RID: 1332 RVA: 0x00019B7C File Offset: 0x00017D7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersStart.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000535 RID: 1333 RVA: 0x00019C04 File Offset: 0x00017E04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersStart.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000536 RID: 1334 RVA: 0x00019C60 File Offset: 0x00017E60
			// Note: this type is marked as 'beforefieldinit'.
			static OpenFoldersStart()
			{
				Il2CppClassPointerStore<FileBrowser.OpenFoldersStart>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OpenFoldersStart");
				FileBrowser.OpenFoldersStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersStart>.NativeClassPtr, 100663869);
				FileBrowser.OpenFoldersStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersStart>.NativeClassPtr, 100663870);
				FileBrowser.OpenFoldersStart.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersStart>.NativeClassPtr, 100663871);
				FileBrowser.OpenFoldersStart.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersStart>.NativeClassPtr, 100663872);
			}

			// Token: 0x06000537 RID: 1335 RVA: 0x000197D5 File Offset: 0x000179D5
			public OpenFoldersStart(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000538 RID: 1336 RVA: 0x00019CD1 File Offset: 0x00017ED1
			public static implicit operator FileBrowser.OpenFoldersStart(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<FileBrowser.OpenFoldersStart>(A_0);
			}

			// Token: 0x06000539 RID: 1337 RVA: 0x00019CD9 File Offset: 0x00017ED9
			public static FileBrowser.OpenFoldersStart operator +(FileBrowser.OpenFoldersStart A_0, FileBrowser.OpenFoldersStart A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<FileBrowser.OpenFoldersStart>();
			}

			// Token: 0x0600053A RID: 1338 RVA: 0x00019CE7 File Offset: 0x00017EE7
			public static FileBrowser.OpenFoldersStart operator -(FileBrowser.OpenFoldersStart A_0, FileBrowser.OpenFoldersStart A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<FileBrowser.OpenFoldersStart>();
				}
				return delegate2;
			}

			// Token: 0x040003C8 RID: 968
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003C9 RID: 969
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x040003CA RID: 970
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x040003CB RID: 971
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000057 RID: 87
		public sealed class OpenFoldersComplete : MulticastDelegate
		{
			// Token: 0x0600053B RID: 1339 RVA: 0x00019CF8 File Offset: 0x00017EF8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 839804, RefRangeEnd = 839808, XrefRangeStart = 839804, XrefRangeEnd = 839808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OpenFoldersComplete(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.OpenFoldersComplete>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600053C RID: 1340 RVA: 0x00019D70 File Offset: 0x00017F70
			[CallerCount(0)]
			public unsafe void Invoke(bool selected, string singleFolder, Il2CppStringArray folders)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref selected;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(singleFolder);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(folders);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600053D RID: 1341 RVA: 0x00019DF4 File Offset: 0x00017FF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033564, XrefRangeEnd = 1033568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(bool selected, string singleFolder, Il2CppStringArray folders, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref selected;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(singleFolder);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(folders);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_Il2CppStringArray_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600053E RID: 1342 RVA: 0x00019EBC File Offset: 0x000180BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600053F RID: 1343 RVA: 0x00019F18 File Offset: 0x00018118
			// Note: this type is marked as 'beforefieldinit'.
			static OpenFoldersComplete()
			{
				Il2CppClassPointerStore<FileBrowser.OpenFoldersComplete>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "OpenFoldersComplete");
				FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersComplete>.NativeClassPtr, 100663873);
				FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersComplete>.NativeClassPtr, 100663874);
				FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_Il2CppStringArray_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersComplete>.NativeClassPtr, 100663875);
				FileBrowser.OpenFoldersComplete.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.OpenFoldersComplete>.NativeClassPtr, 100663876);
			}

			// Token: 0x06000540 RID: 1344 RVA: 0x000197D5 File Offset: 0x000179D5
			public OpenFoldersComplete(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000541 RID: 1345 RVA: 0x00019F89 File Offset: 0x00018189
			public static implicit operator FileBrowser.OpenFoldersComplete(Action<bool, string, Il2CppStringArray> A_0)
			{
				return DelegateSupport.ConvertDelegate<FileBrowser.OpenFoldersComplete>(A_0);
			}

			// Token: 0x06000542 RID: 1346 RVA: 0x00019F91 File Offset: 0x00018191
			public static FileBrowser.OpenFoldersComplete operator +(FileBrowser.OpenFoldersComplete A_0, FileBrowser.OpenFoldersComplete A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<FileBrowser.OpenFoldersComplete>();
			}

			// Token: 0x06000543 RID: 1347 RVA: 0x00019F9F File Offset: 0x0001819F
			public static FileBrowser.OpenFoldersComplete operator -(FileBrowser.OpenFoldersComplete A_0, FileBrowser.OpenFoldersComplete A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<FileBrowser.OpenFoldersComplete>();
				}
				return delegate2;
			}

			// Token: 0x040003CC RID: 972
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003CD RID: 973
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_Il2CppStringArray_0;

			// Token: 0x040003CE RID: 974
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_Il2CppStringArray_AsyncCallback_Object_0;

			// Token: 0x040003CF RID: 975
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000058 RID: 88
		public sealed class SaveFileStart : MulticastDelegate
		{
			// Token: 0x06000544 RID: 1348 RVA: 0x00019FB0 File Offset: 0x000181B0
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SaveFileStart(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.SaveFileStart>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000545 RID: 1349 RVA: 0x0001A028 File Offset: 0x00018228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000546 RID: 1350 RVA: 0x0001A06C File Offset: 0x0001826C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileStart.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000547 RID: 1351 RVA: 0x0001A0F4 File Offset: 0x000182F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileStart.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000548 RID: 1352 RVA: 0x0001A150 File Offset: 0x00018350
			// Note: this type is marked as 'beforefieldinit'.
			static SaveFileStart()
			{
				Il2CppClassPointerStore<FileBrowser.SaveFileStart>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "SaveFileStart");
				FileBrowser.SaveFileStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileStart>.NativeClassPtr, 100663877);
				FileBrowser.SaveFileStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileStart>.NativeClassPtr, 100663878);
				FileBrowser.SaveFileStart.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileStart>.NativeClassPtr, 100663879);
				FileBrowser.SaveFileStart.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileStart>.NativeClassPtr, 100663880);
			}

			// Token: 0x06000549 RID: 1353 RVA: 0x000197D5 File Offset: 0x000179D5
			public SaveFileStart(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600054A RID: 1354 RVA: 0x0001A1C1 File Offset: 0x000183C1
			public static implicit operator FileBrowser.SaveFileStart(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<FileBrowser.SaveFileStart>(A_0);
			}

			// Token: 0x0600054B RID: 1355 RVA: 0x0001A1C9 File Offset: 0x000183C9
			public static FileBrowser.SaveFileStart operator +(FileBrowser.SaveFileStart A_0, FileBrowser.SaveFileStart A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<FileBrowser.SaveFileStart>();
			}

			// Token: 0x0600054C RID: 1356 RVA: 0x0001A1D7 File Offset: 0x000183D7
			public static FileBrowser.SaveFileStart operator -(FileBrowser.SaveFileStart A_0, FileBrowser.SaveFileStart A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<FileBrowser.SaveFileStart>();
				}
				return delegate2;
			}

			// Token: 0x040003D0 RID: 976
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003D1 RID: 977
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x040003D2 RID: 978
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x040003D3 RID: 979
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000059 RID: 89
		public sealed class SaveFileComplete : MulticastDelegate
		{
			// Token: 0x0600054D RID: 1357 RVA: 0x0001A1E8 File Offset: 0x000183E8
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 839685, RefRangeEnd = 839705, XrefRangeStart = 839685, XrefRangeEnd = 839705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SaveFileComplete(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.SaveFileComplete>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileComplete.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600054E RID: 1358 RVA: 0x0001A260 File Offset: 0x00018460
			[CallerCount(0)]
			public unsafe void Invoke(bool selected, string file)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref selected;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileComplete.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x0001A2CC File Offset: 0x000184CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033568, XrefRangeEnd = 1033572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(bool selected, string file, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref selected;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(file);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileComplete.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000550 RID: 1360 RVA: 0x0001A37C File Offset: 0x0001857C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.SaveFileComplete.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x0001A3D8 File Offset: 0x000185D8
			// Note: this type is marked as 'beforefieldinit'.
			static SaveFileComplete()
			{
				Il2CppClassPointerStore<FileBrowser.SaveFileComplete>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "SaveFileComplete");
				FileBrowser.SaveFileComplete.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileComplete>.NativeClassPtr, 100663881);
				FileBrowser.SaveFileComplete.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileComplete>.NativeClassPtr, 100663882);
				FileBrowser.SaveFileComplete.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileComplete>.NativeClassPtr, 100663883);
				FileBrowser.SaveFileComplete.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.SaveFileComplete>.NativeClassPtr, 100663884);
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x000197D5 File Offset: 0x000179D5
			public SaveFileComplete(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000553 RID: 1363 RVA: 0x0001A449 File Offset: 0x00018649
			public static implicit operator FileBrowser.SaveFileComplete(Action<bool, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<FileBrowser.SaveFileComplete>(A_0);
			}

			// Token: 0x06000554 RID: 1364 RVA: 0x0001A451 File Offset: 0x00018651
			public static FileBrowser.SaveFileComplete operator +(FileBrowser.SaveFileComplete A_0, FileBrowser.SaveFileComplete A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<FileBrowser.SaveFileComplete>();
			}

			// Token: 0x06000555 RID: 1365 RVA: 0x0001A45F File Offset: 0x0001865F
			public static FileBrowser.SaveFileComplete operator -(FileBrowser.SaveFileComplete A_0, FileBrowser.SaveFileComplete A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<FileBrowser.SaveFileComplete>();
				}
				return delegate2;
			}

			// Token: 0x040003D4 RID: 980
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003D5 RID: 981
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_0;

			// Token: 0x040003D6 RID: 982
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_AsyncCallback_Object_0;

			// Token: 0x040003D7 RID: 983
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200005A RID: 90
		[ObfuscatedName("Crosstales.FB.FileBrowser/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique : Object
		{
			// Token: 0x06000556 RID: 1366 RVA: 0x0001A470 File Offset: 0x00018670
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x0001A4BC File Offset: 0x000186BC
			[CallerCount(0)]
			public unsafe IEnumerable<string> _GetFiles_b__150_0(ExtensionFilter extensionFilter)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(extensionFilter));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeMethodInfoPtr__GetFiles_b__150_0_Internal_IEnumerable_1_String_ExtensionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
				}
			}

			// Token: 0x06000558 RID: 1368 RVA: 0x0001A530 File Offset: 0x00018730
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique()
			{
				Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileBrowser>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr);
				FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr, "<>9");
				FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeFieldInfoPtr___9__150_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr, "<>9__150_0");
				FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr, 100663886);
				FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeMethodInfoPtr__GetFiles_b__150_0_Internal_IEnumerable_1_String_ExtensionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>.NativeClassPtr, 100663887);
			}

			// Token: 0x06000559 RID: 1369 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001A5AC File Offset: 0x000187AC
			// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001A5D7 File Offset: 0x000187D7
			public unsafe static FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001A5EC File Offset: 0x000187EC
			// (set) Token: 0x0600055D RID: 1373 RVA: 0x0001A617 File Offset: 0x00018817
			public unsafe static Func<ExtensionFilter, IEnumerable<string>> __9__150_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeFieldInfoPtr___9__150_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ExtensionFilter, IEnumerable<string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileBrowser.ObjectCompilerGeneratedNPrivateSealedObFu2ExIE1StUnique.NativeFieldInfoPtr___9__150_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003D8 RID: 984
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003D9 RID: 985
			private static readonly IntPtr NativeFieldInfoPtr___9__150_0;

			// Token: 0x040003DA RID: 986
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003DB RID: 987
			private static readonly IntPtr NativeMethodInfoPtr__GetFiles_b__150_0_Internal_IEnumerable_1_String_ExtensionFilter_0;
		}
	}
}
