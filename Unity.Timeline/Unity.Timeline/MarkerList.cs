using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public sealed class MarkerList : ValueType
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00012354 File Offset: 0x00010554
		public unsafe List<IMarker> markers
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135650, XrefRangeEnd = 1135651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_get_markers_Public_get_List_1_IMarker_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IMarker>>(intPtr3) : null;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000123B0 File Offset: 0x000105B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135665, RefRangeEnd = 1135666, XrefRangeStart = 1135651, XrefRangeEnd = 1135665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarkerList(int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarkerList>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00012414 File Offset: 0x00010614
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135673, RefRangeEnd = 1135675, XrefRangeStart = 1135666, XrefRangeEnd = 1135673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(ScriptableObject item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_Add_Public_Void_ScriptableObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00012474 File Offset: 0x00010674
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135685, RefRangeEnd = 1135686, XrefRangeStart = 1135675, XrefRangeEnd = 1135685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(IMarker item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_Remove_Public_Boolean_IMarker_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000124E0 File Offset: 0x000106E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135693, RefRangeEnd = 1135695, XrefRangeStart = 1135686, XrefRangeEnd = 1135693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(ScriptableObject item, TimelineAsset timelineAsset, PlayableAsset thingToDirty)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timelineAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(thingToDirty);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_Remove_Public_Boolean_ScriptableObject_TimelineAsset_PlayableAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001257C File Offset: 0x0001077C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135695, XrefRangeEnd = 1135697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000125C4 File Offset: 0x000107C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IMarker> GetMarkers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_GetMarkers_Public_IEnumerable_1_IMarker_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IMarker>>(intPtr3) : null;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00012620 File Offset: 0x00010820
		public unsafe int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135697, XrefRangeEnd = 1135699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000124 RID: 292
		public unsafe IMarker this[int idx]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135699, XrefRangeEnd = 1135704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref idx;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_get_Item_Public_get_IMarker_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMarker>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000126E8 File Offset: 0x000108E8
		[CallerCount(88)]
		[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ScriptableObject> GetRawMarkerList()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_GetRawMarkerList_Public_List_1_ScriptableObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ScriptableObject>>(intPtr3) : null;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00012744 File Offset: 0x00010944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135731, RefRangeEnd = 1135732, XrefRangeStart = 1135704, XrefRangeEnd = 1135731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMarker CreateMarker(Type type, double time, TrackAsset owner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(owner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_CreateMarker_Public_IMarker_Type_Double_TrackAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMarker>(intPtr3) : null;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000127E4 File Offset: 0x000109E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135732, XrefRangeEnd = 1135733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasNotifications()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_HasNotifications_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0001283C File Offset: 0x00010A3C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00012884 File Offset: 0x00010A84
		[CallerCount(0)]
		public unsafe void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000128CC File Offset: 0x00010ACC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1135768, RefRangeEnd = 1135787, XrefRangeStart = 1135733, XrefRangeEnd = 1135768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerList.NativeMethodInfoPtr_BuildCache_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00012914 File Offset: 0x00010B14
		// Note: this type is marked as 'beforefieldinit'.
		static MarkerList()
		{
			Il2CppClassPointerStore<MarkerList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "MarkerList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarkerList>.NativeClassPtr);
			MarkerList.NativeFieldInfoPtr_m_Objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, "m_Objects");
			MarkerList.NativeFieldInfoPtr_m_Cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, "m_Cache");
			MarkerList.NativeFieldInfoPtr_m_CacheDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, "m_CacheDirty");
			MarkerList.NativeFieldInfoPtr_m_HasNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, "m_HasNotifications");
			MarkerList.NativeMethodInfoPtr_get_markers_Public_get_List_1_IMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663754);
			MarkerList.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663755);
			MarkerList.NativeMethodInfoPtr_Add_Public_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663756);
			MarkerList.NativeMethodInfoPtr_Remove_Public_Boolean_IMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663757);
			MarkerList.NativeMethodInfoPtr_Remove_Public_Boolean_ScriptableObject_TimelineAsset_PlayableAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663758);
			MarkerList.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663759);
			MarkerList.NativeMethodInfoPtr_GetMarkers_Public_IEnumerable_1_IMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663760);
			MarkerList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663761);
			MarkerList.NativeMethodInfoPtr_get_Item_Public_get_IMarker_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663762);
			MarkerList.NativeMethodInfoPtr_GetRawMarkerList_Public_List_1_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663763);
			MarkerList.NativeMethodInfoPtr_CreateMarker_Public_IMarker_Type_Double_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663764);
			MarkerList.NativeMethodInfoPtr_HasNotifications_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663765);
			MarkerList.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663766);
			MarkerList.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663767);
			MarkerList.NativeMethodInfoPtr_BuildCache_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, 100663768);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000F007 File Offset: 0x0000D207
		public MarkerList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00012AC0 File Offset: 0x00010CC0
		public MarkerList()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarkerList>.NativeClassPtr))
		{
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00012AD4 File Offset: 0x00010CD4
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00012B08 File Offset: 0x00010D08
		public unsafe List<ScriptableObject> m_Objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_Objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptableObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_Objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00012B30 File Offset: 0x00010D30
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00012B64 File Offset: 0x00010D64
		public unsafe List<IMarker> m_Cache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_Cache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IMarker>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_Cache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00012B8C File Offset: 0x00010D8C
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00012BB4 File Offset: 0x00010DB4
		public unsafe bool m_CacheDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_CacheDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_CacheDirty)) = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00012BD8 File Offset: 0x00010DD8
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00012C00 File Offset: 0x00010E00
		public unsafe bool m_HasNotifications
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_HasNotifications);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarkerList.NativeFieldInfoPtr_m_HasNotifications)) = value;
			}
		}

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeFieldInfoPtr_m_Objects;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeFieldInfoPtr_m_Cache;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheDirty;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_m_HasNotifications;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_get_markers_Public_get_List_1_IMarker_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_ScriptableObject_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_IMarker_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_ScriptableObject_TimelineAsset_PlayableAsset_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_GetMarkers_Public_IEnumerable_1_IMarker_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_IMarker_Int32_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_GetRawMarkerList_Public_List_1_ScriptableObject_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_CreateMarker_Public_IMarker_Type_Double_TrackAsset_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_HasNotifications_Public_Boolean_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_BuildCache_Private_Void_0;
	}
}
