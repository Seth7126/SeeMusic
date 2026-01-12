using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.SceneManagement;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000034 RID: 52
	[Serializable]
	public class ProbeVolumeSceneData : Object
	{
		// Token: 0x060002AF RID: 687 RVA: 0x0000D684 File Offset: 0x0000B884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923730, XrefRangeEnd = 923740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetSceneGUID(Scene scene)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_GetSceneGUID_Private_String_Scene_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923740, XrefRangeEnd = 923808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolumeSceneData(Object parentAsset, string parentSceneDataPropertyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parentSceneDataPropertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr__ctor_Public_Void_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D760 File Offset: 0x0000B960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923808, XrefRangeEnd = 923811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParentObject(Object parent, string parentSceneDataPropertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parentSceneDataPropertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_SetParentObject_Public_Void_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923811, XrefRangeEnd = 923931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000D818 File Offset: 0x0000BA18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 923991, RefRangeEnd = 923993, XrefRangeStart = 923931, XrefRangeEnd = 923991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBakingSets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_UpdateBakingSets_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000D85C File Offset: 0x0000BA5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923993, XrefRangeEnd = 924121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924121, XrefRangeEnd = 924136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolumeSceneData.BakingSet CreateNewBakingSet(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_CreateNewBakingSet_Internal_BakingSet_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProbeVolumeSceneData.BakingSet>(intPtr3) : null;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000D910 File Offset: 0x0000BB10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 924141, RefRangeEnd = 924144, XrefRangeStart = 924136, XrefRangeEnd = 924141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeBakingSet(ProbeVolumeSceneData.BakingSet set, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(set);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_InitializeBakingSet_Private_Void_BakingSet_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000D984 File Offset: 0x0000BB84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924178, RefRangeEnd = 924179, XrefRangeStart = 924144, XrefRangeEnd = 924178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SyncBakingSetSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.NativeMethodInfoPtr_SyncBakingSetSettings_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumeSceneData()
		{
			Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumeSceneData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr);
			ProbeVolumeSceneData.NativeFieldInfoPtr_s_SceneGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "s_SceneGUID");
			ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "serializedBounds");
			ProbeVolumeSceneData.NativeFieldInfoPtr_serializedHasVolumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "serializedHasVolumes");
			ProbeVolumeSceneData.NativeFieldInfoPtr_serializedProfiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "serializedProfiles");
			ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBakeSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "serializedBakeSettings");
			ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBakingSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "serializedBakingSets");
			ProbeVolumeSceneData.NativeFieldInfoPtr_parentAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "parentAsset");
			ProbeVolumeSceneData.NativeFieldInfoPtr_parentSceneDataPropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "parentSceneDataPropertyName");
			ProbeVolumeSceneData.NativeFieldInfoPtr_sceneBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "sceneBounds");
			ProbeVolumeSceneData.NativeFieldInfoPtr_hasProbeVolumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "hasProbeVolumes");
			ProbeVolumeSceneData.NativeFieldInfoPtr_sceneProfiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "sceneProfiles");
			ProbeVolumeSceneData.NativeFieldInfoPtr_sceneBakingSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "sceneBakingSettings");
			ProbeVolumeSceneData.NativeFieldInfoPtr_bakingSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "bakingSets");
			ProbeVolumeSceneData.NativeMethodInfoPtr_GetSceneGUID_Private_String_Scene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663523);
			ProbeVolumeSceneData.NativeMethodInfoPtr__ctor_Public_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663524);
			ProbeVolumeSceneData.NativeMethodInfoPtr_SetParentObject_Public_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663525);
			ProbeVolumeSceneData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663526);
			ProbeVolumeSceneData.NativeMethodInfoPtr_UpdateBakingSets_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663527);
			ProbeVolumeSceneData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663528);
			ProbeVolumeSceneData.NativeMethodInfoPtr_CreateNewBakingSet_Internal_BakingSet_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663529);
			ProbeVolumeSceneData.NativeMethodInfoPtr_InitializeBakingSet_Private_Void_BakingSet_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663530);
			ProbeVolumeSceneData.NativeMethodInfoPtr_SyncBakingSetSettings_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, 100663531);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProbeVolumeSceneData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000DBDB File Offset: 0x0000BDDB
		public unsafe static PropertyInfo s_SceneGUID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ProbeVolumeSceneData.NativeFieldInfoPtr_s_SceneGUID, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeVolumeSceneData.NativeFieldInfoPtr_s_SceneGUID, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000DC24 File Offset: 0x0000BE24
		public unsafe List<ProbeVolumeSceneData.SerializableBoundItem> serializedBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumeSceneData.SerializableBoundItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000DC4C File Offset: 0x0000BE4C
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000DC80 File Offset: 0x0000BE80
		public unsafe List<ProbeVolumeSceneData.SerializableHasPVItem> serializedHasVolumes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedHasVolumes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumeSceneData.SerializableHasPVItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedHasVolumes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000DCDC File Offset: 0x0000BEDC
		public unsafe List<ProbeVolumeSceneData.SerializablePVProfile> serializedProfiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedProfiles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumeSceneData.SerializablePVProfile>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedProfiles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000DD04 File Offset: 0x0000BF04
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000DD38 File Offset: 0x0000BF38
		public unsafe List<ProbeVolumeSceneData.SerializablePVBakeSettings> serializedBakeSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBakeSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumeSceneData.SerializablePVBakeSettings>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBakeSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000DD60 File Offset: 0x0000BF60
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000DD94 File Offset: 0x0000BF94
		public unsafe List<ProbeVolumeSceneData.BakingSet> serializedBakingSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBakingSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumeSceneData.BakingSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_serializedBakingSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
		public unsafe Object parentAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_parentAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_parentAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000DE18 File Offset: 0x0000C018
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000DE41 File Offset: 0x0000C041
		public unsafe string parentSceneDataPropertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_parentSceneDataPropertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_parentSceneDataPropertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000DE68 File Offset: 0x0000C068
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000DE9C File Offset: 0x0000C09C
		public unsafe Dictionary<string, Bounds> sceneBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_sceneBounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Bounds>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_sceneBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		public unsafe Dictionary<string, bool> hasProbeVolumes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_hasProbeVolumes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_hasProbeVolumes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000DF20 File Offset: 0x0000C120
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000DF54 File Offset: 0x0000C154
		public unsafe Dictionary<string, ProbeReferenceVolumeProfile> sceneProfiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_sceneProfiles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ProbeReferenceVolumeProfile>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_sceneProfiles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000DF7C File Offset: 0x0000C17C
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000DFB0 File Offset: 0x0000C1B0
		public unsafe Dictionary<string, ProbeVolumeBakingProcessSettings> sceneBakingSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_sceneBakingSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ProbeVolumeBakingProcessSettings>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_sceneBakingSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000E00C File Offset: 0x0000C20C
		public unsafe List<ProbeVolumeSceneData.BakingSet> bakingSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_bakingSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeVolumeSceneData.BakingSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.NativeFieldInfoPtr_bakingSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeFieldInfoPtr_s_SceneGUID;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeFieldInfoPtr_serializedBounds;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeFieldInfoPtr_serializedHasVolumes;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeFieldInfoPtr_serializedProfiles;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeFieldInfoPtr_serializedBakeSettings;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeFieldInfoPtr_serializedBakingSets;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeFieldInfoPtr_parentAsset;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeFieldInfoPtr_parentSceneDataPropertyName;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeFieldInfoPtr_sceneBounds;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeFieldInfoPtr_hasProbeVolumes;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeFieldInfoPtr_sceneProfiles;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeFieldInfoPtr_sceneBakingSettings;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeFieldInfoPtr_bakingSets;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_GetSceneGUID_Private_String_Scene_0;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_String_0;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_SetParentObject_Public_Void_Object_String_0;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBakingSets_Private_Void_0;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewBakingSet_Internal_BakingSet_String_0;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr_InitializeBakingSet_Private_Void_BakingSet_String_0;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeMethodInfoPtr_SyncBakingSetSettings_Internal_Void_0;

		// Token: 0x02000035 RID: 53
		[Serializable]
		public sealed class SerializableBoundItem : ValueType
		{
			// Token: 0x060002D4 RID: 724 RVA: 0x0000E034 File Offset: 0x0000C234
			// Note: this type is marked as 'beforefieldinit'.
			static SerializableBoundItem()
			{
				Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableBoundItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "SerializableBoundItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableBoundItem>.NativeClassPtr);
				ProbeVolumeSceneData.SerializableBoundItem.NativeFieldInfoPtr_sceneGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableBoundItem>.NativeClassPtr, "sceneGUID");
				ProbeVolumeSceneData.SerializableBoundItem.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableBoundItem>.NativeClassPtr, "bounds");
			}

			// Token: 0x060002D5 RID: 725 RVA: 0x0000415B File Offset: 0x0000235B
			public SerializableBoundItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002D6 RID: 726 RVA: 0x0000E087 File Offset: 0x0000C287
			public SerializableBoundItem()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableBoundItem>.NativeClassPtr))
			{
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000E09C File Offset: 0x0000C29C
			// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000E0C5 File Offset: 0x0000C2C5
			public unsafe string sceneGUID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableBoundItem.NativeFieldInfoPtr_sceneGUID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableBoundItem.NativeFieldInfoPtr_sceneGUID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000E0EC File Offset: 0x0000C2EC
			// (set) Token: 0x060002DA RID: 730 RVA: 0x0000E114 File Offset: 0x0000C314
			public unsafe Bounds bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableBoundItem.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableBoundItem.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x0400022C RID: 556
			private static readonly IntPtr NativeFieldInfoPtr_sceneGUID;

			// Token: 0x0400022D RID: 557
			private static readonly IntPtr NativeFieldInfoPtr_bounds;
		}

		// Token: 0x02000036 RID: 54
		[Serializable]
		public sealed class SerializableHasPVItem : ValueType
		{
			// Token: 0x060002DB RID: 731 RVA: 0x0000E138 File Offset: 0x0000C338
			// Note: this type is marked as 'beforefieldinit'.
			static SerializableHasPVItem()
			{
				Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableHasPVItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "SerializableHasPVItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableHasPVItem>.NativeClassPtr);
				ProbeVolumeSceneData.SerializableHasPVItem.NativeFieldInfoPtr_sceneGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableHasPVItem>.NativeClassPtr, "sceneGUID");
				ProbeVolumeSceneData.SerializableHasPVItem.NativeFieldInfoPtr_hasProbeVolumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableHasPVItem>.NativeClassPtr, "hasProbeVolumes");
			}

			// Token: 0x060002DC RID: 732 RVA: 0x0000415B File Offset: 0x0000235B
			public SerializableHasPVItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002DD RID: 733 RVA: 0x0000E18B File Offset: 0x0000C38B
			public SerializableHasPVItem()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializableHasPVItem>.NativeClassPtr))
			{
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x060002DE RID: 734 RVA: 0x0000E1A0 File Offset: 0x0000C3A0
			// (set) Token: 0x060002DF RID: 735 RVA: 0x0000E1C9 File Offset: 0x0000C3C9
			public unsafe string sceneGUID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableHasPVItem.NativeFieldInfoPtr_sceneGUID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableHasPVItem.NativeFieldInfoPtr_sceneGUID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000E1F0 File Offset: 0x0000C3F0
			// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000E218 File Offset: 0x0000C418
			public unsafe bool hasProbeVolumes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableHasPVItem.NativeFieldInfoPtr_hasProbeVolumes);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializableHasPVItem.NativeFieldInfoPtr_hasProbeVolumes)) = value;
				}
			}

			// Token: 0x0400022E RID: 558
			private static readonly IntPtr NativeFieldInfoPtr_sceneGUID;

			// Token: 0x0400022F RID: 559
			private static readonly IntPtr NativeFieldInfoPtr_hasProbeVolumes;
		}

		// Token: 0x02000037 RID: 55
		[Serializable]
		public sealed class SerializablePVProfile : ValueType
		{
			// Token: 0x060002E2 RID: 738 RVA: 0x0000E23C File Offset: 0x0000C43C
			// Note: this type is marked as 'beforefieldinit'.
			static SerializablePVProfile()
			{
				Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVProfile>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "SerializablePVProfile");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVProfile>.NativeClassPtr);
				ProbeVolumeSceneData.SerializablePVProfile.NativeFieldInfoPtr_sceneGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVProfile>.NativeClassPtr, "sceneGUID");
				ProbeVolumeSceneData.SerializablePVProfile.NativeFieldInfoPtr_profile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVProfile>.NativeClassPtr, "profile");
			}

			// Token: 0x060002E3 RID: 739 RVA: 0x0000415B File Offset: 0x0000235B
			public SerializablePVProfile(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002E4 RID: 740 RVA: 0x0000E28F File Offset: 0x0000C48F
			public SerializablePVProfile()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVProfile>.NativeClassPtr))
			{
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000E2A4 File Offset: 0x0000C4A4
			// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000E2CD File Offset: 0x0000C4CD
			public unsafe string sceneGUID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVProfile.NativeFieldInfoPtr_sceneGUID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVProfile.NativeFieldInfoPtr_sceneGUID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
			// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000E328 File Offset: 0x0000C528
			public unsafe ProbeReferenceVolumeProfile profile
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVProfile.NativeFieldInfoPtr_profile);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeReferenceVolumeProfile>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVProfile.NativeFieldInfoPtr_profile), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeFieldInfoPtr_sceneGUID;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeFieldInfoPtr_profile;
		}

		// Token: 0x02000038 RID: 56
		[Serializable]
		public sealed class SerializablePVBakeSettings : ValueType
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x0000E350 File Offset: 0x0000C550
			// Note: this type is marked as 'beforefieldinit'.
			static SerializablePVBakeSettings()
			{
				Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVBakeSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "SerializablePVBakeSettings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVBakeSettings>.NativeClassPtr);
				ProbeVolumeSceneData.SerializablePVBakeSettings.NativeFieldInfoPtr_sceneGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVBakeSettings>.NativeClassPtr, "sceneGUID");
				ProbeVolumeSceneData.SerializablePVBakeSettings.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVBakeSettings>.NativeClassPtr, "settings");
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0000415B File Offset: 0x0000235B
			public SerializablePVBakeSettings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002EB RID: 747 RVA: 0x0000E3A3 File Offset: 0x0000C5A3
			public SerializablePVBakeSettings()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData.SerializablePVBakeSettings>.NativeClassPtr))
			{
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x060002EC RID: 748 RVA: 0x0000E3B8 File Offset: 0x0000C5B8
			// (set) Token: 0x060002ED RID: 749 RVA: 0x0000E3E1 File Offset: 0x0000C5E1
			public unsafe string sceneGUID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVBakeSettings.NativeFieldInfoPtr_sceneGUID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVBakeSettings.NativeFieldInfoPtr_sceneGUID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x060002EE RID: 750 RVA: 0x0000E408 File Offset: 0x0000C608
			// (set) Token: 0x060002EF RID: 751 RVA: 0x0000E430 File Offset: 0x0000C630
			public unsafe ProbeVolumeBakingProcessSettings settings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVBakeSettings.NativeFieldInfoPtr_settings);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.SerializablePVBakeSettings.NativeFieldInfoPtr_settings)) = value;
				}
			}

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeFieldInfoPtr_sceneGUID;

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeFieldInfoPtr_settings;
		}

		// Token: 0x02000039 RID: 57
		[Serializable]
		public class BakingSet : Object
		{
			// Token: 0x060002F0 RID: 752 RVA: 0x0000E454 File Offset: 0x0000C654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923721, XrefRangeEnd = 923730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BakingSet()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.BakingSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F1 RID: 753 RVA: 0x0000E4A0 File Offset: 0x0000C6A0
			// Note: this type is marked as 'beforefieldinit'.
			static BakingSet()
			{
				Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "BakingSet");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr);
				ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr, "name");
				ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_sceneGUIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr, "sceneGUIDs");
				ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr, "settings");
				ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_profile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr, "profile");
				ProbeVolumeSceneData.BakingSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData.BakingSet>.NativeClassPtr, 100663533);
			}

			// Token: 0x060002F2 RID: 754 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public BakingSet(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000E530 File Offset: 0x0000C730
			// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000E559 File Offset: 0x0000C759
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000E580 File Offset: 0x0000C780
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
			public unsafe List<string> sceneGUIDs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_sceneGUIDs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_sceneGUIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000E5DC File Offset: 0x0000C7DC
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000E604 File Offset: 0x0000C804
			public unsafe ProbeVolumeBakingProcessSettings settings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_settings);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_settings)) = value;
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000E628 File Offset: 0x0000C828
			// (set) Token: 0x060002FA RID: 762 RVA: 0x0000E65C File Offset: 0x0000C85C
			public unsafe ProbeReferenceVolumeProfile profile
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_profile);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeReferenceVolumeProfile>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSceneData.BakingSet.NativeFieldInfoPtr_profile), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000235 RID: 565
			private static readonly IntPtr NativeFieldInfoPtr_sceneGUIDs;

			// Token: 0x04000236 RID: 566
			private static readonly IntPtr NativeFieldInfoPtr_settings;

			// Token: 0x04000237 RID: 567
			private static readonly IntPtr NativeFieldInfoPtr_profile;

			// Token: 0x04000238 RID: 568
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200003A RID: 58
		[ObfuscatedName("UnityEngine.Experimental.Rendering.ProbeVolumeSceneData/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique : Object
		{
			// Token: 0x060002FB RID: 763 RVA: 0x0000E684 File Offset: 0x0000C884
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
			[CallerCount(0)]
			public unsafe string _UpdateBakingSets_b__22_0(ProbeVolumeSceneData.SerializablePVProfile s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeMethodInfoPtr__UpdateBakingSets_b__22_0_Internal_String_SerializablePVProfile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060002FD RID: 765 RVA: 0x0000E738 File Offset: 0x0000C938
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique()
			{
				Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeVolumeSceneData>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr);
				ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr, "<>9");
				ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr, "<>9__22_0");
				ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr, 100663535);
				ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeMethodInfoPtr__UpdateBakingSets_b__22_0_Internal_String_SerializablePVProfile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>.NativeClassPtr, 100663536);
			}

			// Token: 0x060002FE RID: 766 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x060002FF RID: 767 RVA: 0x0000E7B4 File Offset: 0x0000C9B4
			// (set) Token: 0x06000300 RID: 768 RVA: 0x0000E7DF File Offset: 0x0000C9DF
			public unsafe static ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x06000301 RID: 769 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
			// (set) Token: 0x06000302 RID: 770 RVA: 0x0000E81F File Offset: 0x0000CA1F
			public unsafe static Func<ProbeVolumeSceneData.SerializablePVProfile, string> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProbeVolumeSceneData.SerializablePVProfile, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeVolumeSceneData.ObjectCompilerGeneratedNPrivateSealedObFu2SeStUnique.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000239 RID: 569
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400023A RID: 570
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x0400023B RID: 571
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400023C RID: 572
			private static readonly IntPtr NativeMethodInfoPtr__UpdateBakingSets_b__22_0_Internal_String_SerializablePVProfile_0;
		}
	}
}
