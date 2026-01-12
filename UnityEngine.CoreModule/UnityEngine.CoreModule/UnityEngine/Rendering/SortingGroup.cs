using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200090F RID: 2319
	public sealed class SortingGroup : Behaviour
	{
		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x0600317F RID: 12671 RVA: 0x000A0350 File Offset: 0x0009E550
		public unsafe static int invalidSortingGroupID
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 845185, RefRangeEnd = 845189, XrefRangeStart = 845183, XrefRangeEnd = 845185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingGroup.NativeMethodInfoPtr_get_invalidSortingGroupID_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x000A0394 File Offset: 0x0009E594
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845191, RefRangeEnd = 845192, XrefRangeStart = 845189, XrefRangeEnd = 845191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SortingGroup GetSortingGroupByIndex(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingGroup.NativeMethodInfoPtr_GetSortingGroupByIndex_Internal_Static_SortingGroup_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortingGroup>(intPtr3) : null;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06003181 RID: 12673 RVA: 0x000A03F0 File Offset: 0x0009E5F0
		// (set) Token: 0x06003189 RID: 12681 RVA: 0x000A0639 File Offset: 0x0009E839
		public unsafe int sortingLayerID
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 845194, RefRangeEnd = 845195, XrefRangeStart = 845192, XrefRangeEnd = 845194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingGroup.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				SortingGroup.set_sortingLayerIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06003182 RID: 12674 RVA: 0x000A0440 File Offset: 0x0009E640
		// (set) Token: 0x0600318A RID: 12682 RVA: 0x000A064F File Offset: 0x0009E84F
		public unsafe int sortingOrder
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 845197, RefRangeEnd = 845198, XrefRangeStart = 845195, XrefRangeEnd = 845197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingGroup.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				SortingGroup.set_sortingOrderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x000A0490 File Offset: 0x0009E690
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortingGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x000A04DC File Offset: 0x0009E6DC
		// Note: this type is marked as 'beforefieldinit'.
		static SortingGroup()
		{
			Il2CppClassPointerStore<SortingGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "SortingGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr);
			SortingGroup.NativeMethodInfoPtr_get_invalidSortingGroupID_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr, 100666962);
			SortingGroup.NativeMethodInfoPtr_GetSortingGroupByIndex_Internal_Static_SortingGroup_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr, 100666963);
			SortingGroup.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr, 100666964);
			SortingGroup.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr, 100666965);
			SortingGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingGroup>.NativeClassPtr, 100666966);
			SortingGroup.UpdateAllSortingGroupsDelegateField = IL2CPP.ResolveICall<SortingGroup.UpdateAllSortingGroupsDelegate>("UnityEngine.Rendering.SortingGroup::UpdateAllSortingGroups");
			SortingGroup.get_sortingLayerNameDelegateField = IL2CPP.ResolveICall<SortingGroup.get_sortingLayerNameDelegate>("UnityEngine.Rendering.SortingGroup::get_sortingLayerName");
			SortingGroup.set_sortingLayerNameDelegateField = IL2CPP.ResolveICall<SortingGroup.set_sortingLayerNameDelegate>("UnityEngine.Rendering.SortingGroup::set_sortingLayerName");
			SortingGroup.set_sortingLayerIDDelegateField = IL2CPP.ResolveICall<SortingGroup.set_sortingLayerIDDelegate>("UnityEngine.Rendering.SortingGroup::set_sortingLayerID");
			SortingGroup.set_sortingOrderDelegateField = IL2CPP.ResolveICall<SortingGroup.set_sortingOrderDelegate>("UnityEngine.Rendering.SortingGroup::set_sortingOrder");
			SortingGroup.get_sortingGroupIDDelegateField = IL2CPP.ResolveICall<SortingGroup.get_sortingGroupIDDelegate>("UnityEngine.Rendering.SortingGroup::get_sortingGroupID");
			SortingGroup.get_sortingGroupOrderDelegateField = IL2CPP.ResolveICall<SortingGroup.get_sortingGroupOrderDelegate>("UnityEngine.Rendering.SortingGroup::get_sortingGroupOrder");
			SortingGroup.get_indexDelegateField = IL2CPP.ResolveICall<SortingGroup.get_indexDelegate>("UnityEngine.Rendering.SortingGroup::get_index");
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x000133D1 File Offset: 0x000115D1
		public SortingGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x000A05E8 File Offset: 0x0009E7E8
		public static void UpdateAllSortingGroups()
		{
			SortingGroup.UpdateAllSortingGroupsDelegateField();
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06003187 RID: 12679 RVA: 0x000A05F4 File Offset: 0x0009E7F4
		// (set) Token: 0x06003188 RID: 12680 RVA: 0x000A061E File Offset: 0x0009E81E
		public string sortingLayerName
		{
			get
			{
				IntPtr intPtr = SortingGroup.get_sortingLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				SortingGroup.set_sortingLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x000A0665 File Offset: 0x0009E865
		public int sortingGroupID
		{
			get
			{
				return SortingGroup.get_sortingGroupIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x000A0677 File Offset: 0x0009E877
		public int sortingGroupOrder
		{
			get
			{
				return SortingGroup.get_sortingGroupOrderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x0600318D RID: 12685 RVA: 0x000A0689 File Offset: 0x0009E889
		public int index
		{
			get
			{
				return SortingGroup.get_indexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04001F69 RID: 8041
		private static readonly IntPtr NativeMethodInfoPtr_get_invalidSortingGroupID_Internal_Static_get_Int32_0;

		// Token: 0x04001F6A RID: 8042
		private static readonly IntPtr NativeMethodInfoPtr_GetSortingGroupByIndex_Internal_Static_SortingGroup_Int32_0;

		// Token: 0x04001F6B RID: 8043
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0;

		// Token: 0x04001F6C RID: 8044
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0;

		// Token: 0x04001F6D RID: 8045
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001F6E RID: 8046
		private static readonly SortingGroup.UpdateAllSortingGroupsDelegate UpdateAllSortingGroupsDelegateField;

		// Token: 0x04001F6F RID: 8047
		private static readonly SortingGroup.get_sortingLayerNameDelegate get_sortingLayerNameDelegateField;

		// Token: 0x04001F70 RID: 8048
		private static readonly SortingGroup.set_sortingLayerNameDelegate set_sortingLayerNameDelegateField;

		// Token: 0x04001F71 RID: 8049
		private static readonly SortingGroup.set_sortingLayerIDDelegate set_sortingLayerIDDelegateField;

		// Token: 0x04001F72 RID: 8050
		private static readonly SortingGroup.set_sortingOrderDelegate set_sortingOrderDelegateField;

		// Token: 0x04001F73 RID: 8051
		private static readonly SortingGroup.get_sortingGroupIDDelegate get_sortingGroupIDDelegateField;

		// Token: 0x04001F74 RID: 8052
		private static readonly SortingGroup.get_sortingGroupOrderDelegate get_sortingGroupOrderDelegateField;

		// Token: 0x04001F75 RID: 8053
		private static readonly SortingGroup.get_indexDelegate get_indexDelegateField;

		// Token: 0x02000910 RID: 2320
		// (Invoke) Token: 0x0600318F RID: 12687
		private delegate void UpdateAllSortingGroupsDelegate();

		// Token: 0x02000911 RID: 2321
		// (Invoke) Token: 0x06003191 RID: 12689
		private delegate IntPtr get_sortingLayerNameDelegate(IntPtr @this);

		// Token: 0x02000912 RID: 2322
		// (Invoke) Token: 0x06003193 RID: 12691
		private delegate void set_sortingLayerNameDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000913 RID: 2323
		// (Invoke) Token: 0x06003195 RID: 12693
		private delegate void set_sortingLayerIDDelegate(IntPtr @this, int value);

		// Token: 0x02000914 RID: 2324
		// (Invoke) Token: 0x06003197 RID: 12695
		private delegate void set_sortingOrderDelegate(IntPtr @this, int value);

		// Token: 0x02000915 RID: 2325
		// (Invoke) Token: 0x06003199 RID: 12697
		private delegate int get_sortingGroupIDDelegate(IntPtr @this);

		// Token: 0x02000916 RID: 2326
		// (Invoke) Token: 0x0600319B RID: 12699
		private delegate int get_sortingGroupOrderDelegate(IntPtr @this);

		// Token: 0x02000917 RID: 2327
		// (Invoke) Token: 0x0600319D RID: 12701
		private delegate int get_indexDelegate(IntPtr @this);
	}
}
