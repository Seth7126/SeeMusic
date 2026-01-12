using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200004E RID: 78
	public class FileWritingHandler : Object
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001DBA0 File Offset: 0x0001BDA0
		public unsafe FileWritingHandler.CompletionStatus Status
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_get_Status_Public_get_CompletionStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001DBF0 File Offset: 0x0001BDF0
		public unsafe string Path
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_get_Path_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001DC3C File Offset: 0x0001BE3C
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001DC94 File Offset: 0x0001BE94
		public unsafe Action<FileWritingHandler> CompletedFileWritingAction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_get_CompletedFileWritingAction_Internal_get_Action_1_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<FileWritingHandler>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_set_CompletedFileWritingAction_Internal_set_Void_Action_1_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001DCF0 File Offset: 0x0001BEF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053876, XrefRangeEnd = 1053879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileWritingHandler(OutputTarget outputTarget, string path, int handle, bool deleteFile, string finalFilePath, bool updateMediaGallery)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref outputTarget;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deleteFile;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(finalFilePath);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateMediaGallery;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr__ctor_Internal_Void_OutputTarget_String_Int32_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001DDB8 File Offset: 0x0001BFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053879, XrefRangeEnd = 1053880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFilePostProcess(MP4FileProcessing.Options postOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(postOptions));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_SetFilePostProcess_Internal_Void_Options_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001DE18 File Offset: 0x0001C018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053922, RefRangeEnd = 1053923, XrefRangeStart = 1053880, XrefRangeEnd = 1053922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartPostProcess()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_StartPostProcess_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001DE68 File Offset: 0x0001C068
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1053930, RefRangeEnd = 1053933, XrefRangeStart = 1053923, XrefRangeEnd = 1053930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsFileReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_IsFileReady_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001DEB8 File Offset: 0x0001C0B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1053972, RefRangeEnd = 1053975, XrefRangeStart = 1053933, XrefRangeEnd = 1053972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001DEFC File Offset: 0x0001C0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053975, XrefRangeEnd = 1053983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Cleanup(List<FileWritingHandler> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileWritingHandler.NativeMethodInfoPtr_Cleanup_Public_Static_Boolean_List_1_FileWritingHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001DF54 File Offset: 0x0001C154
		// Note: this type is marked as 'beforefieldinit'.
		static FileWritingHandler()
		{
			Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "FileWritingHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr);
			FileWritingHandler.NativeFieldInfoPtr__path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_path");
			FileWritingHandler.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_handle");
			FileWritingHandler.NativeFieldInfoPtr__deleteFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_deleteFile");
			FileWritingHandler.NativeFieldInfoPtr__outputTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_outputTarget");
			FileWritingHandler.NativeFieldInfoPtr__postOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_postOptions");
			FileWritingHandler.NativeFieldInfoPtr__postProcessEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_postProcessEvent");
			FileWritingHandler.NativeFieldInfoPtr__completionStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_completionStatus");
			FileWritingHandler.NativeFieldInfoPtr__finalFilePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_finalFilePath");
			FileWritingHandler.NativeFieldInfoPtr__updateMediaGallery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "_updateMediaGallery");
			FileWritingHandler.NativeFieldInfoPtr_field_Private_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, "<CompletedFileWritingAction>k__BackingField");
			FileWritingHandler.NativeMethodInfoPtr_get_Status_Public_get_CompletionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663982);
			FileWritingHandler.NativeMethodInfoPtr_get_Path_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663983);
			FileWritingHandler.NativeMethodInfoPtr_get_CompletedFileWritingAction_Internal_get_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663984);
			FileWritingHandler.NativeMethodInfoPtr_set_CompletedFileWritingAction_Internal_set_Void_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663985);
			FileWritingHandler.NativeMethodInfoPtr__ctor_Internal_Void_OutputTarget_String_Int32_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663986);
			FileWritingHandler.NativeMethodInfoPtr_SetFilePostProcess_Internal_Void_Options_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663987);
			FileWritingHandler.NativeMethodInfoPtr_StartPostProcess_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663988);
			FileWritingHandler.NativeMethodInfoPtr_IsFileReady_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663989);
			FileWritingHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663990);
			FileWritingHandler.NativeMethodInfoPtr_Cleanup_Public_Static_Boolean_List_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileWritingHandler>.NativeClassPtr, 100663991);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0000714F File Offset: 0x0000534F
		public FileWritingHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001E114 File Offset: 0x0001C314
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0001E13D File Offset: 0x0001C33D
		public unsafe string _path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001E164 File Offset: 0x0001C364
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0001E18C File Offset: 0x0001C38C
		public unsafe int _handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__handle)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0001E1D8 File Offset: 0x0001C3D8
		public unsafe bool _deleteFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__deleteFile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__deleteFile)) = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0001E224 File Offset: 0x0001C424
		public unsafe OutputTarget _outputTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__outputTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__outputTarget)) = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001E248 File Offset: 0x0001C448
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001E27A File Offset: 0x0001C47A
		public MP4FileProcessing.Options _postOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__postOptions);
				return new MP4FileProcessing.Options(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__postOptions), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001E2B0 File Offset: 0x0001C4B0
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		public unsafe ManualResetEvent _postProcessEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__postProcessEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__postProcessEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001E30C File Offset: 0x0001C50C
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001E334 File Offset: 0x0001C534
		public unsafe FileWritingHandler.CompletionStatus _completionStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__completionStatus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__completionStatus)) = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001E358 File Offset: 0x0001C558
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001E381 File Offset: 0x0001C581
		public unsafe string _finalFilePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__finalFilePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__finalFilePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001E3A8 File Offset: 0x0001C5A8
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
		public unsafe bool _updateMediaGallery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__updateMediaGallery);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr__updateMediaGallery)) = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001E3F4 File Offset: 0x0001C5F4
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0001E428 File Offset: 0x0001C628
		public unsafe Action<FileWritingHandler> field_Private_Action_1_FileWritingHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr_field_Private_Action_1_FileWritingHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<FileWritingHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileWritingHandler.NativeFieldInfoPtr_field_Private_Action_1_FileWritingHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeFieldInfoPtr__path;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeFieldInfoPtr__deleteFile;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeFieldInfoPtr__outputTarget;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeFieldInfoPtr__postOptions;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeFieldInfoPtr__postProcessEvent;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeFieldInfoPtr__completionStatus;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeFieldInfoPtr__finalFilePath;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeFieldInfoPtr__updateMediaGallery;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_FileWritingHandler_0;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_get_Status_Public_get_CompletionStatus_0;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr_get_Path_Public_get_String_0;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedFileWritingAction_Internal_get_Action_1_FileWritingHandler_0;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_set_CompletedFileWritingAction_Internal_set_Void_Action_1_FileWritingHandler_0;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_OutputTarget_String_Int32_Boolean_String_Boolean_0;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr_SetFilePostProcess_Internal_Void_Options_0;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_StartPostProcess_Private_Boolean_0;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeMethodInfoPtr_IsFileReady_Public_Boolean_0;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Static_Boolean_List_1_FileWritingHandler_0;

		// Token: 0x0200004F RID: 79
		public enum CompletionStatus
		{
			// Token: 0x040004EE RID: 1262
			BusyFileWriting,
			// Token: 0x040004EF RID: 1263
			BusyPostProcessing,
			// Token: 0x040004F0 RID: 1264
			CompletedDeleted,
			// Token: 0x040004F1 RID: 1265
			Completed
		}
	}
}
