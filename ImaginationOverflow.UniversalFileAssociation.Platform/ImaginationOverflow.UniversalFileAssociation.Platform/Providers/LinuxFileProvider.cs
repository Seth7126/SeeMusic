using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation.Providers
{
	// Token: 0x02000003 RID: 3
	public class LinuxFileProvider : Object
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000021B4 File Offset: 0x000003B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183009, XrefRangeEnd = 1183010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinuxFileProvider(bool steamBuild)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref steamBuild;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002214 File Offset: 0x00000414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183010, XrefRangeEnd = 1183087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002264 File Offset: 0x00000464
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183095, RefRangeEnd = 1183096, XrefRangeStart = 1183087, XrefRangeEnd = 1183095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPrevVersion(string saveFile)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(saveFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_GetPrevVersion_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022B8 File Offset: 0x000004B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183127, RefRangeEnd = 1183128, XrefRangeStart = 1183096, XrefRangeEnd = 1183127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterAllNewMimetypes(List<FileExtension> fileAssociations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileAssociations);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_RegisterAllNewMimetypes_Private_Void_List_1_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002314 File Offset: 0x00000514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183128, XrefRangeEnd = 1183154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMimeType(List<FileExtension> fileAssociation, string desktopFilename)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileAssociation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(desktopFilename);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_SetupMimeType_Private_Void_List_1_FileExtension_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002388 File Offset: 0x00000588
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1183166, RefRangeEnd = 1183170, XrefRangeStart = 1183154, XrefRangeEnd = 1183166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartProcessWithDebug(string filename, string args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_StartProcessWithDebug_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023FC File Offset: 0x000005FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183203, RefRangeEnd = 1183204, XrefRangeStart = 1183170, XrefRangeEnd = 1183203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void HandleDesktopFile(string desktopFile, string steamAppId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(desktopFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(steamAppId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_HandleDesktopFile_Private_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002460 File Offset: 0x00000660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183274, RefRangeEnd = 1183275, XrefRangeStart = 1183204, XrefRangeEnd = 1183274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleMimefile(List<FileExtension> fileExtensions, string desktopFilename, string mimeapps)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileExtensions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(desktopFilename);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mimeapps);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_HandleMimefile_Private_Void_List_1_FileExtension_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024EC File Offset: 0x000006EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183275, XrefRangeEnd = 1183293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string RemoveMimeFromContent(List<FileExtension> fileExtensions, string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileExtensions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_RemoveMimeFromContent_Private_String_List_1_FileExtension_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002568 File Offset: 0x00000768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183293, XrefRangeEnd = 1183297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetMimeTypeFor(FileExtension fileExt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileExt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_GetMimeTypeFor_Private_String_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025CC File Offset: 0x000007CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183297, XrefRangeEnd = 1183302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add__fileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_add__fileReceived_Private_add_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002628 File Offset: 0x00000828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183302, XrefRangeEnd = 1183307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove__fileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_remove__fileReceived_Private_rem_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002684 File Offset: 0x00000884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183307, XrefRangeEnd = 1183314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026E0 File Offset: 0x000008E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000273C File Offset: 0x0000093C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183344, RefRangeEnd = 1183345, XrefRangeStart = 1183314, XrefRangeEnd = 1183344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckArguments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_CheckArguments_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002780 File Offset: 0x00000980
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PollInfoAfterPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027C4 File Offset: 0x000009C4
		[CallerCount(0)]
		public unsafe virtual void OnFileReceived(FileInformation obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LinuxFileProvider.NativeMethodInfoPtr_OnFileReceived_Protected_Virtual_New_Void_FileInformation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002828 File Offset: 0x00000A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183345, XrefRangeEnd = 1183360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _CheckArguments_b__23_0(string a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.NativeMethodInfoPtr__CheckArguments_b__23_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002890 File Offset: 0x00000A90
		// Note: this type is marked as 'beforefieldinit'.
		static LinuxFileProvider()
		{
			Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Platform.dll", "ImaginationOverflow.UniversalFileAssociation.Providers", "LinuxFileProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr);
			LinuxFileProvider.NativeFieldInfoPtr__steamBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, "_steamBuild");
			LinuxFileProvider.NativeFieldInfoPtr__associations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, "_associations");
			LinuxFileProvider.NativeFieldInfoPtr__fileReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, "_fileReceived");
			LinuxFileProvider.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663299);
			LinuxFileProvider.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663300);
			LinuxFileProvider.NativeMethodInfoPtr_GetPrevVersion_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663301);
			LinuxFileProvider.NativeMethodInfoPtr_RegisterAllNewMimetypes_Private_Void_List_1_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663302);
			LinuxFileProvider.NativeMethodInfoPtr_SetupMimeType_Private_Void_List_1_FileExtension_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663303);
			LinuxFileProvider.NativeMethodInfoPtr_StartProcessWithDebug_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663304);
			LinuxFileProvider.NativeMethodInfoPtr_HandleDesktopFile_Private_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663305);
			LinuxFileProvider.NativeMethodInfoPtr_HandleMimefile_Private_Void_List_1_FileExtension_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663306);
			LinuxFileProvider.NativeMethodInfoPtr_RemoveMimeFromContent_Private_String_List_1_FileExtension_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663307);
			LinuxFileProvider.NativeMethodInfoPtr_GetMimeTypeFor_Private_String_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663308);
			LinuxFileProvider.NativeMethodInfoPtr_add__fileReceived_Private_add_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663309);
			LinuxFileProvider.NativeMethodInfoPtr_remove__fileReceived_Private_rem_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663310);
			LinuxFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663311);
			LinuxFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663312);
			LinuxFileProvider.NativeMethodInfoPtr_CheckArguments_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663313);
			LinuxFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663314);
			LinuxFileProvider.NativeMethodInfoPtr_OnFileReceived_Protected_Virtual_New_Void_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663315);
			LinuxFileProvider.NativeMethodInfoPtr__CheckArguments_b__23_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, 100663316);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002170 File Offset: 0x00000370
		public LinuxFileProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002A64 File Offset: 0x00000C64
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002A8C File Offset: 0x00000C8C
		public unsafe bool _steamBuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.NativeFieldInfoPtr__steamBuild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.NativeFieldInfoPtr__steamBuild)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002AB0 File Offset: 0x00000CB0
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002AE4 File Offset: 0x00000CE4
		public unsafe List<FileExtension> _associations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.NativeFieldInfoPtr__associations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.NativeFieldInfoPtr__associations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002B0C File Offset: 0x00000D0C
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002B40 File Offset: 0x00000D40
		public unsafe Action<FileInformation> _fileReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.NativeFieldInfoPtr__fileReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<FileInformation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.NativeFieldInfoPtr__fileReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr__steamBuild;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr__associations;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr__fileReceived;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_GetPrevVersion_Private_Static_String_String_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_RegisterAllNewMimetypes_Private_Void_List_1_FileExtension_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_SetupMimeType_Private_Void_List_1_FileExtension_String_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_StartProcessWithDebug_Private_Void_String_String_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_HandleDesktopFile_Private_Static_Void_String_String_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_HandleMimefile_Private_Void_List_1_FileExtension_String_String_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMimeFromContent_Private_String_List_1_FileExtension_String_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_GetMimeTypeFor_Private_String_FileExtension_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_add__fileReceived_Private_add_Void_Action_1_FileInformation_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_remove__fileReceived_Private_rem_Void_Action_1_FileInformation_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_CheckArguments_Private_Void_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_OnFileReceived_Protected_Virtual_New_Void_FileInformation_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr__CheckArguments_b__23_0_Private_Boolean_String_0;

		// Token: 0x02000004 RID: 4
		[ObfuscatedName("ImaginationOverflow.UniversalFileAssociation.Providers.LinuxFileProvider/<>c__DisplayClass23_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStaUnique : Object
		{
			// Token: 0x06000021 RID: 33 RVA: 0x00002B68 File Offset: 0x00000D68
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002BB4 File Offset: 0x00000DB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182996, XrefRangeEnd = 1183009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CheckArguments_b__1(FileExtension ass)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ass);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeMethodInfoPtr__CheckArguments_b__1_Internal_Boolean_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000023 RID: 35 RVA: 0x00002C1C File Offset: 0x00000E1C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStaUnique()
			{
				Il2CppClassPointerStore<LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LinuxFileProvider>.NativeClassPtr, "<>c__DisplayClass23_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique>.NativeClassPtr);
				LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique>.NativeClassPtr, "a");
				LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique>.NativeClassPtr, 100663317);
				LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeMethodInfoPtr__CheckArguments_b__1_Internal_Boolean_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique>.NativeClassPtr, 100663318);
			}

			// Token: 0x06000024 RID: 36 RVA: 0x00002170 File Offset: 0x00000370
			public ObjectCompilerGeneratedNPrivateSealedStaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000025 RID: 37 RVA: 0x00002C84 File Offset: 0x00000E84
			// (set) Token: 0x06000026 RID: 38 RVA: 0x00002CAD File Offset: 0x00000EAD
			public unsafe string a
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeFieldInfoPtr_a);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LinuxFileProvider.ObjectCompilerGeneratedNPrivateSealedStaUnique.NativeFieldInfoPtr_a), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000019 RID: 25
			private static readonly IntPtr NativeFieldInfoPtr_a;

			// Token: 0x0400001A RID: 26
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400001B RID: 27
			private static readonly IntPtr NativeMethodInfoPtr__CheckArguments_b__1_Internal_Boolean_FileExtension_0;
		}
	}
}
