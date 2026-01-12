using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation.Providers
{
	// Token: 0x02000006 RID: 6
	public class WindowsFileProvider : Object
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00002D6C File Offset: 0x00000F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsFileProvider(bool steamBuild)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref steamBuild;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002DCC File Offset: 0x00000FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183376, XrefRangeEnd = 1183465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002E1C File Offset: 0x0000101C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183511, RefRangeEnd = 1183512, XrefRangeStart = 1183465, XrefRangeEnd = 1183511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetExe(bool fromSteam, string steamAppId, out string args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromSteam;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(steamAppId);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_GetExe_Private_String_Boolean_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			args = IL2CPP.Il2CppStringToManaged(intPtr);
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002EB8 File Offset: 0x000010B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183512, XrefRangeEnd = 1183517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add__fileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_add__fileReceived_Public_add_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002F14 File Offset: 0x00001114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183517, XrefRangeEnd = 1183522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove__fileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_remove__fileReceived_Public_rem_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002F70 File Offset: 0x00001170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183522, XrefRangeEnd = 1183551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002FCC File Offset: 0x000011CC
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003028 File Offset: 0x00001228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183551, XrefRangeEnd = 1183575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckArguments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_CheckArguments_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000306C File Offset: 0x0000126C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PollInfoAfterPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000030B0 File Offset: 0x000012B0
		[CallerCount(0)]
		public unsafe virtual void OnLinkReceived(FileInformation obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsFileProvider.NativeMethodInfoPtr_OnLinkReceived_Protected_Virtual_New_Void_FileInformation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003114 File Offset: 0x00001314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183575, XrefRangeEnd = 1183585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _CheckArguments_b__11_0(string a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.NativeMethodInfoPtr__CheckArguments_b__11_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000317C File Offset: 0x0000137C
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsFileProvider()
		{
			Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Platform.dll", "ImaginationOverflow.UniversalFileAssociation.Providers", "WindowsFileProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr);
			WindowsFileProvider.NativeFieldInfoPtr__steamBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, "_steamBuild");
			WindowsFileProvider.NativeFieldInfoPtr__extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, "_extensions");
			WindowsFileProvider.NativeFieldInfoPtr__fileReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, "_fileReceived");
			WindowsFileProvider.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663320);
			WindowsFileProvider.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663321);
			WindowsFileProvider.NativeMethodInfoPtr_GetExe_Private_String_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663322);
			WindowsFileProvider.NativeMethodInfoPtr_add__fileReceived_Public_add_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663323);
			WindowsFileProvider.NativeMethodInfoPtr_remove__fileReceived_Public_rem_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663324);
			WindowsFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663325);
			WindowsFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663326);
			WindowsFileProvider.NativeMethodInfoPtr_CheckArguments_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663327);
			WindowsFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663328);
			WindowsFileProvider.NativeMethodInfoPtr_OnLinkReceived_Protected_Virtual_New_Void_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663329);
			WindowsFileProvider.NativeMethodInfoPtr__CheckArguments_b__11_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, 100663330);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002170 File Offset: 0x00000370
		public WindowsFileProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000032C4 File Offset: 0x000014C4
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000032EC File Offset: 0x000014EC
		public unsafe bool _steamBuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsFileProvider.NativeFieldInfoPtr__steamBuild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsFileProvider.NativeFieldInfoPtr__steamBuild)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003310 File Offset: 0x00001510
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00003344 File Offset: 0x00001544
		public unsafe Il2CppStringArray _extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsFileProvider.NativeFieldInfoPtr__extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsFileProvider.NativeFieldInfoPtr__extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000336C File Offset: 0x0000156C
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000033A0 File Offset: 0x000015A0
		public unsafe Action<FileInformation> _fileReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsFileProvider.NativeFieldInfoPtr__fileReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<FileInformation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsFileProvider.NativeFieldInfoPtr__fileReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr__steamBuild;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr__extensions;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr__fileReceived;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_GetExe_Private_String_Boolean_String_byref_String_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_add__fileReceived_Public_add_Void_Action_1_FileInformation_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_remove__fileReceived_Public_rem_Void_Action_1_FileInformation_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_CheckArguments_Private_Void_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_OnLinkReceived_Protected_Virtual_New_Void_FileInformation_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr__CheckArguments_b__11_0_Private_Boolean_String_0;

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("ImaginationOverflow.UniversalFileAssociation.Providers.WindowsFileProvider/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique : Object
		{
			// Token: 0x0600003D RID: 61 RVA: 0x000033C8 File Offset: 0x000015C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600003E RID: 62 RVA: 0x00003414 File Offset: 0x00001614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183372, XrefRangeEnd = 1183376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Initialize_b__3_0(FileExtension s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeMethodInfoPtr__Initialize_b__3_0_Internal_String_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600003F RID: 63 RVA: 0x00003478 File Offset: 0x00001678
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique()
			{
				Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsFileProvider>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr);
				WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr, "<>9");
				WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr, "<>9__3_0");
				WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr, 100663332);
				WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeMethodInfoPtr__Initialize_b__3_0_Internal_String_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>.NativeClassPtr, 100663333);
			}

			// Token: 0x06000040 RID: 64 RVA: 0x00002170 File Offset: 0x00000370
			public ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000041 RID: 65 RVA: 0x000034F4 File Offset: 0x000016F4
			// (set) Token: 0x06000042 RID: 66 RVA: 0x0000351F File Offset: 0x0000171F
			public unsafe static WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000043 RID: 67 RVA: 0x00003534 File Offset: 0x00001734
			// (set) Token: 0x06000044 RID: 68 RVA: 0x0000355F File Offset: 0x0000175F
			public unsafe static Func<FileExtension, string> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileExtension, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WindowsFileProvider.ObjectCompilerGeneratedNPrivateSealedObFu2FiStUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeMethodInfoPtr__Initialize_b__3_0_Internal_String_FileExtension_0;
		}
	}
}
