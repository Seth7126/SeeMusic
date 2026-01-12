using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using ImaginationOverflow.UniversalFileAssociation.Data;
using UnityEngine;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000002 RID: 2
	public sealed class FileAssociationManager : global::Il2CppSystem.Object
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002098 File Offset: 0x00000298
		public unsafe static FileAssociationManager Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185172, XrefRangeEnd = 1185176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_get_Instance_Public_Static_get_FileAssociationManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileAssociationManager>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185176, XrefRangeEnd = 1185182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_set_Instance_Private_Static_set_Void_FileAssociationManager_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020E4 File Offset: 0x000002E4
		public unsafe bool IsSteamBuild
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_get_IsSteamBuild_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002134 File Offset: 0x00000334
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileAssociationManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002180 File Offset: 0x00000380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185188, RefRangeEnd = 1185189, XrefRangeStart = 1185182, XrefRangeEnd = 1185188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_FileActivated(FileActivationHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_add_FileActivated_Public_add_Void_FileActivationHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021DC File Offset: 0x000003DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185189, XrefRangeEnd = 1185193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_FileActivated(FileActivationHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_remove_FileActivated_Public_rem_Void_FileActivationHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002238 File Offset: 0x00000438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185193, XrefRangeEnd = 1185197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add__activated(FileActivationHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_add__activated_Private_add_Void_FileActivationHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002294 File Offset: 0x00000494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove__activated(FileActivationHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_remove__activated_Private_rem_Void_FileActivationHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022F0 File Offset: 0x000004F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185237, RefRangeEnd = 1185238, XrefRangeStart = 1185197, XrefRangeEnd = 1185237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterIfNecessary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_RegisterIfNecessary_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002334 File Offset: 0x00000534
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185267, RefRangeEnd = 1185269, XrefRangeStart = 1185238, XrefRangeEnd = 1185267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreatePauseGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_CreatePauseGameObject_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002378 File Offset: 0x00000578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185269, XrefRangeEnd = 1185271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CurrProviderFileReceived(FileInformation s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_CurrProviderFileReceived_Private_Void_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023D4 File Offset: 0x000005D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StoreActivation(FileInformation s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_StoreActivation_Private_Void_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002430 File Offset: 0x00000630
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185271, RefRangeEnd = 1185273, XrefRangeStart = 1185271, XrefRangeEnd = 1185271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OnActivated(FileInformation s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_OnActivated_Private_Boolean_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002498 File Offset: 0x00000698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185273, XrefRangeEnd = 1185276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GameCameFromPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationManager.NativeMethodInfoPtr_GameCameFromPause_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024DC File Offset: 0x000006DC
		// Note: this type is marked as 'beforefieldinit'.
		static FileAssociationManager()
		{
			Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.dll", "ImaginationOverflow.UniversalFileAssociation", "FileAssociationManager");
			FileAssociationManager.NativeFieldInfoPtr_field_Private_Static_FileAssociationManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, "<Instance>k__BackingField");
			FileAssociationManager.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, "<IsSteamBuild>k__BackingField");
			FileAssociationManager.NativeFieldInfoPtr__activated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, "_activated");
			FileAssociationManager.NativeFieldInfoPtr__currProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, "_currProvider");
			FileAssociationManager.NativeFieldInfoPtr__go = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, "_go");
			FileAssociationManager.NativeFieldInfoPtr__storedActivation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, "_storedActivation");
			FileAssociationManager.NativeMethodInfoPtr_get_Instance_Public_Static_get_FileAssociationManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663297);
			FileAssociationManager.NativeMethodInfoPtr_set_Instance_Private_Static_set_Void_FileAssociationManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663298);
			FileAssociationManager.NativeMethodInfoPtr_get_IsSteamBuild_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663299);
			FileAssociationManager.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663301);
			FileAssociationManager.NativeMethodInfoPtr_add_FileActivated_Public_add_Void_FileActivationHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663302);
			FileAssociationManager.NativeMethodInfoPtr_remove_FileActivated_Public_rem_Void_FileActivationHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663303);
			FileAssociationManager.NativeMethodInfoPtr_add__activated_Private_add_Void_FileActivationHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663304);
			FileAssociationManager.NativeMethodInfoPtr_remove__activated_Private_rem_Void_FileActivationHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663305);
			FileAssociationManager.NativeMethodInfoPtr_RegisterIfNecessary_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663306);
			FileAssociationManager.NativeMethodInfoPtr_CreatePauseGameObject_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663307);
			FileAssociationManager.NativeMethodInfoPtr_CurrProviderFileReceived_Private_Void_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663308);
			FileAssociationManager.NativeMethodInfoPtr_StoreActivation_Private_Void_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663309);
			FileAssociationManager.NativeMethodInfoPtr_OnActivated_Private_Boolean_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663310);
			FileAssociationManager.NativeMethodInfoPtr_GameCameFromPause_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationManager>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002692 File Offset: 0x00000892
		public FileAssociationManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000269C File Offset: 0x0000089C
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000026C7 File Offset: 0x000008C7
		public unsafe static FileAssociationManager field_Private_Static_FileAssociationManager_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileAssociationManager.NativeFieldInfoPtr_field_Private_Static_FileAssociationManager_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileAssociationManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileAssociationManager.NativeFieldInfoPtr_field_Private_Static_FileAssociationManager_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002704 File Offset: 0x00000904
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002728 File Offset: 0x00000928
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000275C File Offset: 0x0000095C
		public unsafe FileActivationHandler _activated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__activated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileActivationHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__activated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002784 File Offset: 0x00000984
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000027B8 File Offset: 0x000009B8
		public unsafe IFileProvider _currProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__currProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFileProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__currProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000027E0 File Offset: 0x000009E0
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002814 File Offset: 0x00000A14
		public unsafe GameObject _go
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__go);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__go), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000283C File Offset: 0x00000A3C
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002870 File Offset: 0x00000A70
		public unsafe FileInformation _storedActivation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__storedActivation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileInformation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationManager.NativeFieldInfoPtr__storedActivation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_FileAssociationManager_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr__activated;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr__currProvider;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr__go;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr__storedActivation;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_FileAssociationManager_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Private_Static_set_Void_FileAssociationManager_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSteamBuild_Public_get_Boolean_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_add_FileActivated_Public_add_Void_FileActivationHandler_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_remove_FileActivated_Public_rem_Void_FileActivationHandler_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_add__activated_Private_add_Void_FileActivationHandler_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_remove__activated_Private_rem_Void_FileActivationHandler_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_RegisterIfNecessary_Private_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_CreatePauseGameObject_Private_Void_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_CurrProviderFileReceived_Private_Void_FileInformation_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_StoreActivation_Private_Void_FileInformation_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_OnActivated_Private_Boolean_FileInformation_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_GameCameFromPause_Internal_Void_0;
	}
}
