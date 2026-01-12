using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation.Providers
{
	// Token: 0x02000008 RID: 8
	public class EditorFileProvider : Object
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00003574 File Offset: 0x00001774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183585, XrefRangeEnd = 1183591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorFileProvider.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000035C4 File Offset: 0x000017C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183591, XrefRangeEnd = 1183596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003620 File Offset: 0x00001820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183596, XrefRangeEnd = 1183601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000367C File Offset: 0x0000187C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183601, XrefRangeEnd = 1183607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PollInfoAfterPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000036C0 File Offset: 0x000018C0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EditorFileProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorFileProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000370C File Offset: 0x0000190C
		// Note: this type is marked as 'beforefieldinit'.
		static EditorFileProvider()
		{
			Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Platform.dll", "ImaginationOverflow.UniversalFileAssociation.Providers", "EditorFileProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr);
			EditorFileProvider.NativeFieldInfoPtr_FileReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr, "FileReceived");
			EditorFileProvider.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr, 100663334);
			EditorFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr, 100663335);
			EditorFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr, 100663336);
			EditorFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr, 100663337);
			EditorFileProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorFileProvider>.NativeClassPtr, 100663338);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002170 File Offset: 0x00000370
		public EditorFileProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000037B4 File Offset: 0x000019B4
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000037E8 File Offset: 0x000019E8
		public unsafe Action<FileInformation> FileReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EditorFileProvider.NativeFieldInfoPtr_FileReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<FileInformation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EditorFileProvider.NativeFieldInfoPtr_FileReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_FileReceived;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_add_FileReceived_Public_Virtual_Final_New_add_Void_Action_1_FileInformation_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_remove_FileReceived_Public_Virtual_Final_New_rem_Void_Action_1_FileInformation_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_PollInfoAfterPause_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
