using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x02000126 RID: 294
	public class BaseVerticalCollectionView : BindableElement
	{
		// Token: 0x06000EF5 RID: 3829 RVA: 0x0004BBFC File Offset: 0x00049DFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638227, RefRangeEnd = 638229, XrefRangeStart = 638222, XrefRangeEnd = 638227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onItemsChosen(Action<IEnumerable<Object>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_add_onItemsChosen_Public_add_Void_Action_1_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0004BC58 File Offset: 0x00049E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638229, XrefRangeEnd = 638234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onItemsChosen(Action<IEnumerable<Object>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_remove_onItemsChosen_Public_rem_Void_Action_1_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0004BCB4 File Offset: 0x00049EB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638239, RefRangeEnd = 638241, XrefRangeStart = 638234, XrefRangeEnd = 638239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onSelectionChange(Action<IEnumerable<Object>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_add_onSelectionChange_Public_add_Void_Action_1_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0004BD10 File Offset: 0x00049F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638241, XrefRangeEnd = 638246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onSelectionChange(Action<IEnumerable<Object>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_remove_onSelectionChange_Public_rem_Void_Action_1_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x0004BD6C File Offset: 0x00049F6C
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x0004BDC4 File Offset: 0x00049FC4
		public unsafe Func<int, int> getItemId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_getItemId_Internal_get_Func_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 638248, RefRangeEnd = 638250, XrefRangeStart = 638246, XrefRangeEnd = 638248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_getItemId_Internal_set_Void_Func_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x0004BE20 File Offset: 0x0004A020
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x0004BE78 File Offset: 0x0004A078
		public unsafe IList itemsSource
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 638250, RefRangeEnd = 638258, XrefRangeStart = 638250, XrefRangeEnd = 638250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_itemsSource_Public_get_IList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 638260, RefRangeEnd = 638262, XrefRangeStart = 638258, XrefRangeEnd = 638260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_itemsSource_Public_set_Void_IList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x0004BED4 File Offset: 0x0004A0D4
		public unsafe virtual bool sourceIncludesArraySize
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_get_sourceIncludesArraySize_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x0004BF30 File Offset: 0x0004A130
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x0004BF88 File Offset: 0x0004A188
		public unsafe Func<VisualElement> makeItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_makeItem_Public_get_Func_1_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<VisualElement>>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 638265, RefRangeEnd = 638267, XrefRangeStart = 638262, XrefRangeEnd = 638265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_makeItem_Public_set_Void_Func_1_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x0004BFE4 File Offset: 0x0004A1E4
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x0004C03C File Offset: 0x0004A23C
		public unsafe Action<VisualElement, int> bindItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_bindItem_Public_get_Action_2_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, int>>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 638270, RefRangeEnd = 638272, XrefRangeStart = 638267, XrefRangeEnd = 638270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_bindItem_Public_set_Void_Action_2_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0004C098 File Offset: 0x0004A298
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x0004C0F0 File Offset: 0x0004A2F0
		public unsafe Action<VisualElement, int> unbindItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, int>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638272, XrefRangeEnd = 638273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_unbindItem_Public_set_Void_Action_2_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0004C14C File Offset: 0x0004A34C
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe Action<VisualElement> destroyItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_destroyItem_Public_get_Action_1_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<VisualElement>>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x0004C1A4 File Offset: 0x0004A3A4
		public unsafe override VisualElement contentContainer
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x0004C208 File Offset: 0x0004A408
		// (set) Token: 0x06000F07 RID: 3847 RVA: 0x0004C258 File Offset: 0x0004A458
		public unsafe SelectionType selectionType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 638273, RefRangeEnd = 638274, XrefRangeStart = 638273, XrefRangeEnd = 638273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectionType_Public_get_SelectionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 638280, RefRangeEnd = 638285, XrefRangeStart = 638274, XrefRangeEnd = 638280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x0004C2AC File Offset: 0x0004A4AC
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x0004C2FC File Offset: 0x0004A4FC
		public unsafe int selectedIndex
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 638287, RefRangeEnd = 638294, XrefRangeStart = 638285, XrefRangeEnd = 638287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectedIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638294, XrefRangeEnd = 638295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_selectedIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x0004C350 File Offset: 0x0004A550
		public unsafe IEnumerable<int> selectedIndices
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectedIndices_Public_get_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x0004C3A8 File Offset: 0x0004A5A8
		public unsafe List<int> selectedIds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectedIds_Internal_get_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr3) : null;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x0004C400 File Offset: 0x0004A600
		public unsafe IEnumerable<ReusableCollectionItem> activeItems
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 638299, RefRangeEnd = 638309, XrefRangeStart = 638295, XrefRangeEnd = 638299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_activeItems_Internal_get_IEnumerable_1_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ReusableCollectionItem>>(intPtr3) : null;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0004C458 File Offset: 0x0004A658
		public unsafe ScrollView scrollView
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_scrollView_Internal_get_ScrollView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr3) : null;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x0004C4B0 File Offset: 0x0004A6B0
		public unsafe ListViewDragger dragger
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_dragger_Internal_get_ListViewDragger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ListViewDragger>(intPtr3) : null;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0004C508 File Offset: 0x0004A708
		public unsafe CollectionViewController viewController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_viewController_Internal_get_CollectionViewController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CollectionViewController>(intPtr3) : null;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x0004C560 File Offset: 0x0004A760
		public unsafe CollectionVirtualizationController virtualizationController
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 638309, RefRangeEnd = 638316, XrefRangeStart = 638309, XrefRangeEnd = 638309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_virtualizationController_Internal_get_CollectionVirtualizationController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CollectionVirtualizationController>(intPtr3) : null;
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0004C5B8 File Offset: 0x0004A7B8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 638318, RefRangeEnd = 638324, XrefRangeStart = 638316, XrefRangeEnd = 638318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ResolveItemHeight(float height = -1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref height;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ResolveItemHeight_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0004F502 File Offset: 0x0004D702
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x0004C61C File Offset: 0x0004A81C
		public unsafe bool showBorder
		{
			get
			{
				return this.m_ScrollView.ClassListContains(BaseVerticalCollectionView.borderUssClassName);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 638330, RefRangeEnd = 638334, XrefRangeStart = 638324, XrefRangeEnd = 638330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0004C670 File Offset: 0x0004A870
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x0004C6C0 File Offset: 0x0004A8C0
		public unsafe bool reorderable
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 638341, RefRangeEnd = 638343, XrefRangeStart = 638334, XrefRangeEnd = 638341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_reorderable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638343, XrefRangeEnd = 638349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_reorderable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0004F514 File Offset: 0x0004D714
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x0004C714 File Offset: 0x0004A914
		public unsafe bool horizontalScrollingEnabled
		{
			get
			{
				return this.m_HorizontalScrollingEnabled;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638349, XrefRangeEnd = 638350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_horizontalScrollingEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x0004C768 File Offset: 0x0004A968
		// (set) Token: 0x06000F17 RID: 3863 RVA: 0x0004C7B8 File Offset: 0x0004A9B8
		public unsafe AlternatingRowBackground showAlternatingRowBackgrounds
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 638350, RefRangeEnd = 638352, XrefRangeStart = 638350, XrefRangeEnd = 638350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_showAlternatingRowBackgrounds_Public_get_AlternatingRowBackground_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 638353, RefRangeEnd = 638357, XrefRangeStart = 638352, XrefRangeEnd = 638353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x0004C80C File Offset: 0x0004AA0C
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0004C85C File Offset: 0x0004AA5C
		public unsafe CollectionVirtualizationMethod virtualizationMethod
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_virtualizationMethod_Public_get_CollectionVirtualizationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638357, XrefRangeEnd = 638358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_virtualizationMethod_Public_set_Void_CollectionVirtualizationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0004C8B0 File Offset: 0x0004AAB0
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0004C900 File Offset: 0x0004AB00
		public unsafe float fixedItemHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_fixedItemHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 638362, RefRangeEnd = 638366, XrefRangeStart = 638358, XrefRangeEnd = 638362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_set_fixedItemHeight_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0004C954 File Offset: 0x0004AB54
		public unsafe float lastHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_get_lastHeight_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x0004C9A4 File Offset: 0x0004ABA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638366, XrefRangeEnd = 638369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CreateVirtualizationController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_CreateVirtualizationController_FamAndAssem_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0004C9F4 File Offset: 0x0004ABF4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 638309, RefRangeEnd = 638316, XrefRangeStart = 638309, XrefRangeEnd = 638316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CollectionVirtualizationController GetOrCreateVirtualizationController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_GetOrCreateVirtualizationController_Internal_CollectionVirtualizationController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CollectionVirtualizationController>(intPtr3) : null;
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x0004CA4C File Offset: 0x0004AC4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638372, RefRangeEnd = 638374, XrefRangeStart = 638369, XrefRangeEnd = 638372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateVirtualizationController<T>() where T : ReusableCollectionItem, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.MethodInfoStoreGeneric_CreateVirtualizationController_Internal_Void_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0004CA90 File Offset: 0x0004AC90
		[CallerCount(0)]
		public unsafe CollectionViewController GetOrCreateViewController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_GetOrCreateViewController_Internal_CollectionViewController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CollectionViewController>(intPtr3) : null;
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0004CAE8 File Offset: 0x0004ACE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638374, XrefRangeEnd = 638380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CreateViewController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_CreateViewController_FamAndAssem_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0004CB38 File Offset: 0x0004AD38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638386, RefRangeEnd = 638388, XrefRangeStart = 638380, XrefRangeEnd = 638386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewController(CollectionViewController controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_SetViewController_Internal_Void_CollectionViewController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0004CB94 File Offset: 0x0004AD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638388, XrefRangeEnd = 638392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ListViewDragger CreateDragger()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_CreateDragger_Internal_Virtual_New_ListViewDragger_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ListViewDragger>(intPtr3) : null;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0004CBF8 File Offset: 0x0004ADF8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 638400, RefRangeEnd = 638403, XrefRangeStart = 638392, XrefRangeEnd = 638400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeDragAndDropController(bool enableReordering)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enableReordering;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_InitializeDragAndDropController_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0004CC4C File Offset: 0x0004AE4C
		[CallerCount(0)]
		public unsafe virtual ICollectionDragAndDropController CreateDragAndDropController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_CreateDragAndDropController_Internal_Abstract_Virtual_New_ICollectionDragAndDropController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollectionDragAndDropController>(intPtr3) : null;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0004CCB0 File Offset: 0x0004AEB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 638511, RefRangeEnd = 638512, XrefRangeStart = 638403, XrefRangeEnd = 638511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseVerticalCollectionView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0004CCFC File Offset: 0x0004AEFC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 638526, RefRangeEnd = 638529, XrefRangeStart = 638512, XrefRangeEnd = 638526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetRootElementForId(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_GetRootElementForId_Public_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0004CD64 File Offset: 0x0004AF64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 638529, RefRangeEnd = 638532, XrefRangeStart = 638529, XrefRangeEnd = 638529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasValidDataAndBindings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_HasValidDataAndBindings_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0004CDB4 File Offset: 0x0004AFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638532, XrefRangeEnd = 638533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemIndexChanged(int srcIndex, int dstIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref srcIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnItemIndexChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0004CE1C File Offset: 0x0004B01C
		[CallerCount(0)]
		public unsafe void OnItemsSourceChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnItemsSourceChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0004CE60 File Offset: 0x0004B060
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 638534, RefRangeEnd = 638558, XrefRangeStart = 638533, XrefRangeEnd = 638534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_RefreshItems_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0004CEA4 File Offset: 0x0004B0A4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 638559, RefRangeEnd = 638571, XrefRangeStart = 638558, XrefRangeEnd = 638559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rebuild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_Rebuild_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0004CEE8 File Offset: 0x0004B0E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638587, RefRangeEnd = 638589, XrefRangeStart = 638571, XrefRangeEnd = 638587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_RefreshSelection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0004CF2C File Offset: 0x0004B12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638589, XrefRangeEnd = 638599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PostRefresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_PostRefresh_FamAndAssem_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0004CF7C File Offset: 0x0004B17C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 638599, RefRangeEnd = 638602, XrefRangeStart = 638599, XrefRangeEnd = 638599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScrollToItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ScrollToItem_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0004CFD0 File Offset: 0x0004B1D0
		[CallerCount(0)]
		public unsafe void OnScroll(Vector2 offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnScroll_Private_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0004D024 File Offset: 0x0004B224
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 638603, RefRangeEnd = 638606, XrefRangeStart = 638602, XrefRangeEnd = 638603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Resize(Vector2 size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_Resize_Private_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0004D078 File Offset: 0x0004B278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638606, XrefRangeEnd = 638655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAttachToPanel(AttachToPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0004D0D4 File Offset: 0x0004B2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638655, XrefRangeEnd = 638693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDetachFromPanel(DetachFromPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0004D130 File Offset: 0x0004B330
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 638729, RefRangeEnd = 638730, XrefRangeStart = 638693, XrefRangeEnd = 638729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Apply(KeyboardNavigationOperation op, bool shiftKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shiftKey;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_Apply_Private_Boolean_KeyboardNavigationOperation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0004D1A8 File Offset: 0x0004B3A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638730, XrefRangeEnd = 638739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(KeyboardNavigationOperation op, EventBase sourceEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_Apply_Private_Void_KeyboardNavigationOperation_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0004D214 File Offset: 0x0004B414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638739, XrefRangeEnd = 638742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerMove(PointerMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0004D270 File Offset: 0x0004B470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638742, XrefRangeEnd = 638750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerDown(PointerDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0004D2CC File Offset: 0x0004B4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638750, XrefRangeEnd = 638752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerCancel(PointerCancelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerCancel_Private_Void_PointerCancelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0004D328 File Offset: 0x0004B528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638752, XrefRangeEnd = 638760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerUp(PointerUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0004D384 File Offset: 0x0004B584
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638781, RefRangeEnd = 638783, XrefRangeStart = 638760, XrefRangeEnd = 638781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPointerDown(IPointerEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ProcessPointerDown_Private_Void_IPointerEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0004D3E0 File Offset: 0x0004B5E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 638819, RefRangeEnd = 638820, XrefRangeStart = 638783, XrefRangeEnd = 638819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPointerUp(IPointerEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ProcessPointerUp_Private_Void_IPointerEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0004D43C File Offset: 0x0004B63C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638832, RefRangeEnd = 638834, XrefRangeStart = 638820, XrefRangeEnd = 638832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoSelect(Vector2 localPosition, int clickCount, bool actionKey, bool shiftKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref localPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clickCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actionKey;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shiftKey;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_DoSelect_Private_Void_Vector2_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0004D4CC File Offset: 0x0004B6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 638853, RefRangeEnd = 638854, XrefRangeStart = 638834, XrefRangeEnd = 638853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoRangeSelection(int rangeSelectionFinalIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeSelectionFinalIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_DoRangeSelection_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0004D520 File Offset: 0x0004B720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessSingleClick(int clickedIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clickedIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ProcessSingleClick_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0004D574 File Offset: 0x0004B774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 638889, RefRangeEnd = 638890, XrefRangeStart = 638854, XrefRangeEnd = 638889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectAll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_SelectAll_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0004D5B8 File Offset: 0x0004B7B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638890, XrefRangeEnd = 638896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_AddToSelection_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0004D60C File Offset: 0x0004B80C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638920, RefRangeEnd = 638922, XrefRangeStart = 638896, XrefRangeEnd = 638920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToSelection(IList<int> indexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_AddToSelection_Internal_Void_IList_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0004D668 File Offset: 0x0004B868
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638951, RefRangeEnd = 638953, XrefRangeStart = 638922, XrefRangeEnd = 638951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToSelectionWithoutValidation(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_AddToSelectionWithoutValidation_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0004D6BC File Offset: 0x0004B8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638953, XrefRangeEnd = 638956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_RemoveFromSelection_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0004D710 File Offset: 0x0004B910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 638985, RefRangeEnd = 638986, XrefRangeStart = 638956, XrefRangeEnd = 638985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromSelectionWithoutValidation(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_RemoveFromSelectionWithoutValidation_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x0004D764 File Offset: 0x0004B964
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 638991, RefRangeEnd = 639001, XrefRangeStart = 638986, XrefRangeEnd = 638991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelection_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0004D7B8 File Offset: 0x0004B9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639001, XrefRangeEnd = 639002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSelection(IEnumerable<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelection_Public_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0004D814 File Offset: 0x0004BA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639002, XrefRangeEnd = 639003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSelectionWithoutNotify(IEnumerable<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelectionWithoutNotify_Public_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0004D870 File Offset: 0x0004BA70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 639026, RefRangeEnd = 639029, XrefRangeStart = 639003, XrefRangeEnd = 639026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSelectionInternal(IEnumerable<int> indices, bool sendNotification)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendNotification;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelectionInternal_Internal_Void_IEnumerable_1_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0004D8DC File Offset: 0x0004BADC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 639029, RefRangeEnd = 639033, XrefRangeStart = 639029, XrefRangeEnd = 639029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyOfSelectionChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_NotifyOfSelectionChange_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0004D920 File Offset: 0x0004BB20
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 639036, RefRangeEnd = 639042, XrefRangeStart = 639033, XrefRangeEnd = 639036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ClearSelection_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0004D964 File Offset: 0x0004BB64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 639063, RefRangeEnd = 639066, XrefRangeStart = 639042, XrefRangeEnd = 639063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearSelectionWithoutValidation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_ClearSelectionWithoutValidation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0004D9A8 File Offset: 0x0004BBA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639066, XrefRangeEnd = 639069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0004D9F8 File Offset: 0x0004BBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639069, XrefRangeEnd = 639099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVerticalCollectionView.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0004DA5C File Offset: 0x0004BC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639099, XrefRangeEnd = 639107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSizeChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnSizeChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0004DAB8 File Offset: 0x0004BCB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639107, XrefRangeEnd = 639119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0004DB14 File Offset: 0x0004BD14
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0004DB58 File Offset: 0x0004BD58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639119, XrefRangeEnd = 639208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0004DB9C File Offset: 0x0004BD9C
		[CallerCount(0)]
		public unsafe void __ctor_b__146_0(float v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr___ctor_b__146_0_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0004DBF0 File Offset: 0x0004BDF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 639216, RefRangeEnd = 639218, XrefRangeStart = 639208, XrefRangeEnd = 639216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Apply_g__HandleSelectionAndScroll_167_0(int index, ref BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique A_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.NativeMethodInfoPtr__Apply_g__HandleSelectionAndScroll_167_0_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0004DC60 File Offset: 0x0004BE60
		// Note: this type is marked as 'beforefieldinit'.
		static BaseVerticalCollectionView()
		{
			Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseVerticalCollectionView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr);
			BaseVerticalCollectionView.NativeFieldInfoPtr_onItemsChosen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "onItemsChosen");
			BaseVerticalCollectionView.NativeFieldInfoPtr_onSelectionChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "onSelectionChange");
			BaseVerticalCollectionView.NativeFieldInfoPtr_onSelectedIndicesChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "onSelectedIndicesChange");
			BaseVerticalCollectionView.NativeFieldInfoPtr_itemIndexChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "itemIndexChanged");
			BaseVerticalCollectionView.NativeFieldInfoPtr_itemsSourceChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "itemsSourceChanged");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_GetItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_GetItemId");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_MakeItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_MakeItem");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_BindItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_BindItem");
			BaseVerticalCollectionView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "<unbindItem>k__BackingField");
			BaseVerticalCollectionView.NativeFieldInfoPtr_field_Private_Action_1_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "<destroyItem>k__BackingField");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_SelectionType");
			BaseVerticalCollectionView.NativeFieldInfoPtr_serializedVirtualizationData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "serializedVirtualizationData");
			BaseVerticalCollectionView.NativeFieldInfoPtr_k_EmptyItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "k_EmptyItems");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_HorizontalScrollingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_HorizontalScrollingEnabled");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ShowAlternatingRowBackgrounds");
			BaseVerticalCollectionView.NativeFieldInfoPtr_s_DefaultItemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "s_DefaultItemHeight");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_FixedItemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_FixedItemHeight");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemHeightIsInline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ItemHeightIsInline");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_VirtualizationMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_VirtualizationMethod");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ScrollView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ScrollView");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ViewController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ViewController");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_VirtualizationController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_VirtualizationController");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_NavigationManipulator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_NavigationManipulator");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ScrollOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ScrollOffset");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_SelectedIds");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_SelectedIndices");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_SelectedItems");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_LastHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_LastHeight");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_IsRangeSelectionDirectionUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_IsRangeSelectionDirectionUp");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_Dragger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_Dragger");
			BaseVerticalCollectionView.NativeFieldInfoPtr_s_ItemHeightProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "s_ItemHeightProperty");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemIndexChangedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ItemIndexChangedCallback");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemsSourceChangedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_ItemsSourceChangedCallback");
			BaseVerticalCollectionView.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "ussClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_borderUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "borderUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_itemUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "itemUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_dragHoverBarUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "dragHoverBarUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_dragHoverMarkerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "dragHoverMarkerUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_itemDragHoverUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "itemDragHoverUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_itemSelectedVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "itemSelectedVariantUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_itemAlternativeBackgroundUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "itemAlternativeBackgroundUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_listScrollViewUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "listScrollViewUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_backgroundFillUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "backgroundFillUssClassName");
			BaseVerticalCollectionView.NativeFieldInfoPtr_m_TouchDownPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "m_TouchDownPosition");
			BaseVerticalCollectionView.NativeMethodInfoPtr_add_onItemsChosen_Public_add_Void_Action_1_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665147);
			BaseVerticalCollectionView.NativeMethodInfoPtr_remove_onItemsChosen_Public_rem_Void_Action_1_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665148);
			BaseVerticalCollectionView.NativeMethodInfoPtr_add_onSelectionChange_Public_add_Void_Action_1_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665149);
			BaseVerticalCollectionView.NativeMethodInfoPtr_remove_onSelectionChange_Public_rem_Void_Action_1_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665150);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_getItemId_Internal_get_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665151);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_getItemId_Internal_set_Void_Func_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665152);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_itemsSource_Public_get_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665153);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_itemsSource_Public_set_Void_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665154);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_sourceIncludesArraySize_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665155);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_makeItem_Public_get_Func_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665156);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_makeItem_Public_set_Void_Func_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665157);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_bindItem_Public_get_Action_2_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665158);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_bindItem_Public_set_Void_Action_2_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665159);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665160);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_unbindItem_Public_set_Void_Action_2_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665161);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_destroyItem_Public_get_Action_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665162);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665163);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectionType_Public_get_SelectionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665164);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665165);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectedIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665166);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_selectedIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665167);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectedIndices_Public_get_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665168);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_selectedIds_Internal_get_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665169);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_activeItems_Internal_get_IEnumerable_1_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665170);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_scrollView_Internal_get_ScrollView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665171);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_dragger_Internal_get_ListViewDragger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665172);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_viewController_Internal_get_CollectionViewController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665173);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_virtualizationController_Internal_get_CollectionVirtualizationController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665174);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ResolveItemHeight_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665175);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665176);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_reorderable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665177);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_reorderable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665178);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_horizontalScrollingEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665179);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_showAlternatingRowBackgrounds_Public_get_AlternatingRowBackground_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665180);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665181);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_virtualizationMethod_Public_get_CollectionVirtualizationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665182);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_virtualizationMethod_Public_set_Void_CollectionVirtualizationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665183);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_fixedItemHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665184);
			BaseVerticalCollectionView.NativeMethodInfoPtr_set_fixedItemHeight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665185);
			BaseVerticalCollectionView.NativeMethodInfoPtr_get_lastHeight_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665186);
			BaseVerticalCollectionView.NativeMethodInfoPtr_CreateVirtualizationController_FamAndAssem_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665187);
			BaseVerticalCollectionView.NativeMethodInfoPtr_GetOrCreateVirtualizationController_Internal_CollectionVirtualizationController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665188);
			BaseVerticalCollectionView.NativeMethodInfoPtr_CreateVirtualizationController_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665189);
			BaseVerticalCollectionView.NativeMethodInfoPtr_GetOrCreateViewController_Internal_CollectionViewController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665190);
			BaseVerticalCollectionView.NativeMethodInfoPtr_CreateViewController_FamAndAssem_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665191);
			BaseVerticalCollectionView.NativeMethodInfoPtr_SetViewController_Internal_Void_CollectionViewController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665192);
			BaseVerticalCollectionView.NativeMethodInfoPtr_CreateDragger_Internal_Virtual_New_ListViewDragger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665193);
			BaseVerticalCollectionView.NativeMethodInfoPtr_InitializeDragAndDropController_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665194);
			BaseVerticalCollectionView.NativeMethodInfoPtr_CreateDragAndDropController_Internal_Abstract_Virtual_New_ICollectionDragAndDropController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665195);
			BaseVerticalCollectionView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665196);
			BaseVerticalCollectionView.NativeMethodInfoPtr_GetRootElementForId_Public_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665197);
			BaseVerticalCollectionView.NativeMethodInfoPtr_HasValidDataAndBindings_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665198);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnItemIndexChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665199);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnItemsSourceChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665200);
			BaseVerticalCollectionView.NativeMethodInfoPtr_RefreshItems_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665201);
			BaseVerticalCollectionView.NativeMethodInfoPtr_Rebuild_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665202);
			BaseVerticalCollectionView.NativeMethodInfoPtr_RefreshSelection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665203);
			BaseVerticalCollectionView.NativeMethodInfoPtr_PostRefresh_FamAndAssem_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665204);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ScrollToItem_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665205);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnScroll_Private_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665206);
			BaseVerticalCollectionView.NativeMethodInfoPtr_Resize_Private_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665207);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665208);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665209);
			BaseVerticalCollectionView.NativeMethodInfoPtr_Apply_Private_Boolean_KeyboardNavigationOperation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665210);
			BaseVerticalCollectionView.NativeMethodInfoPtr_Apply_Private_Void_KeyboardNavigationOperation_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665211);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665212);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665213);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerCancel_Private_Void_PointerCancelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665214);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665215);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ProcessPointerDown_Private_Void_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665216);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ProcessPointerUp_Private_Void_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665217);
			BaseVerticalCollectionView.NativeMethodInfoPtr_DoSelect_Private_Void_Vector2_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665218);
			BaseVerticalCollectionView.NativeMethodInfoPtr_DoRangeSelection_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665219);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ProcessSingleClick_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665220);
			BaseVerticalCollectionView.NativeMethodInfoPtr_SelectAll_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665221);
			BaseVerticalCollectionView.NativeMethodInfoPtr_AddToSelection_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665222);
			BaseVerticalCollectionView.NativeMethodInfoPtr_AddToSelection_Internal_Void_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665223);
			BaseVerticalCollectionView.NativeMethodInfoPtr_AddToSelectionWithoutValidation_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665224);
			BaseVerticalCollectionView.NativeMethodInfoPtr_RemoveFromSelection_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665225);
			BaseVerticalCollectionView.NativeMethodInfoPtr_RemoveFromSelectionWithoutValidation_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665226);
			BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelection_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665227);
			BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelection_Public_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665228);
			BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelectionWithoutNotify_Public_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665229);
			BaseVerticalCollectionView.NativeMethodInfoPtr_SetSelectionInternal_Internal_Void_IEnumerable_1_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665230);
			BaseVerticalCollectionView.NativeMethodInfoPtr_NotifyOfSelectionChange_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665231);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ClearSelection_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665232);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ClearSelectionWithoutValidation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665233);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665234);
			BaseVerticalCollectionView.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665235);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnSizeChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665236);
			BaseVerticalCollectionView.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665237);
			BaseVerticalCollectionView.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665238);
			BaseVerticalCollectionView.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665239);
			BaseVerticalCollectionView.NativeMethodInfoPtr___ctor_b__146_0_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665241);
			BaseVerticalCollectionView.NativeMethodInfoPtr__Apply_g__HandleSelectionAndScroll_167_0_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, 100665242);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00030CEC File Offset: 0x0002EEEC
		public BaseVerticalCollectionView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x0004E76C File Offset: 0x0004C96C
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x0004E7A0 File Offset: 0x0004C9A0
		public unsafe Action<IEnumerable<Object>> onItemsChosen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_onItemsChosen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<Object>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_onItemsChosen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x0004E7C8 File Offset: 0x0004C9C8
		// (set) Token: 0x06000F59 RID: 3929 RVA: 0x0004E7FC File Offset: 0x0004C9FC
		public unsafe Action<IEnumerable<Object>> onSelectionChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_onSelectionChange);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<Object>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_onSelectionChange), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x0004E824 File Offset: 0x0004CA24
		// (set) Token: 0x06000F5B RID: 3931 RVA: 0x0004E858 File Offset: 0x0004CA58
		public unsafe Action<IEnumerable<int>> onSelectedIndicesChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_onSelectedIndicesChange);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_onSelectedIndicesChange), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x0004E880 File Offset: 0x0004CA80
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x0004E8B4 File Offset: 0x0004CAB4
		public unsafe Action<int, int> itemIndexChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_itemIndexChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_itemIndexChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x0004E8DC File Offset: 0x0004CADC
		// (set) Token: 0x06000F5F RID: 3935 RVA: 0x0004E910 File Offset: 0x0004CB10
		public unsafe Action itemsSourceChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_itemsSourceChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_itemsSourceChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x0004E938 File Offset: 0x0004CB38
		// (set) Token: 0x06000F61 RID: 3937 RVA: 0x0004E96C File Offset: 0x0004CB6C
		public unsafe Func<int, int> m_GetItemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_GetItemId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_GetItemId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000F62 RID: 3938 RVA: 0x0004E994 File Offset: 0x0004CB94
		// (set) Token: 0x06000F63 RID: 3939 RVA: 0x0004E9C8 File Offset: 0x0004CBC8
		public unsafe Func<VisualElement> m_MakeItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_MakeItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_MakeItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000F64 RID: 3940 RVA: 0x0004E9F0 File Offset: 0x0004CBF0
		// (set) Token: 0x06000F65 RID: 3941 RVA: 0x0004EA24 File Offset: 0x0004CC24
		public unsafe Action<VisualElement, int> m_BindItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_BindItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_BindItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x0004EA4C File Offset: 0x0004CC4C
		// (set) Token: 0x06000F67 RID: 3943 RVA: 0x0004EA80 File Offset: 0x0004CC80
		public unsafe Action<VisualElement, int> field_Private_Action_2_VisualElement_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x0004EAA8 File Offset: 0x0004CCA8
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x0004EADC File Offset: 0x0004CCDC
		public unsafe Action<VisualElement> field_Private_Action_1_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_field_Private_Action_1_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_field_Private_Action_1_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x0004EB04 File Offset: 0x0004CD04
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x0004EB2C File Offset: 0x0004CD2C
		public unsafe SelectionType m_SelectionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectionType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectionType)) = value;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x0004EB50 File Offset: 0x0004CD50
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x0004EB84 File Offset: 0x0004CD84
		public unsafe SerializedVirtualizationData serializedVirtualizationData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_serializedVirtualizationData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializedVirtualizationData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_serializedVirtualizationData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0004EBAC File Offset: 0x0004CDAC
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x0004EBD7 File Offset: 0x0004CDD7
		public unsafe static List<ReusableCollectionItem> k_EmptyItems
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_k_EmptyItems, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ReusableCollectionItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_k_EmptyItems, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0004EBEC File Offset: 0x0004CDEC
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x0004EC14 File Offset: 0x0004CE14
		public unsafe bool m_HorizontalScrollingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_HorizontalScrollingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_HorizontalScrollingEnabled)) = value;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0004EC38 File Offset: 0x0004CE38
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x0004EC60 File Offset: 0x0004CE60
		public unsafe AlternatingRowBackground m_ShowAlternatingRowBackgrounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds)) = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0004EC84 File Offset: 0x0004CE84
		// (set) Token: 0x06000F75 RID: 3957 RVA: 0x0004ECA2 File Offset: 0x0004CEA2
		public unsafe static int s_DefaultItemHeight
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_s_DefaultItemHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_s_DefaultItemHeight, (void*)(&value));
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x0004ECB4 File Offset: 0x0004CEB4
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x0004ECDC File Offset: 0x0004CEDC
		public unsafe float m_FixedItemHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_FixedItemHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_FixedItemHeight)) = value;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0004ED00 File Offset: 0x0004CF00
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x0004ED28 File Offset: 0x0004CF28
		public unsafe bool m_ItemHeightIsInline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemHeightIsInline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemHeightIsInline)) = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0004ED4C File Offset: 0x0004CF4C
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x0004ED74 File Offset: 0x0004CF74
		public unsafe CollectionVirtualizationMethod m_VirtualizationMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_VirtualizationMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_VirtualizationMethod)) = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0004ED98 File Offset: 0x0004CF98
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x0004EDCC File Offset: 0x0004CFCC
		public unsafe ScrollView m_ScrollView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ScrollView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ScrollView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0004EDF4 File Offset: 0x0004CFF4
		// (set) Token: 0x06000F7F RID: 3967 RVA: 0x0004EE28 File Offset: 0x0004D028
		public unsafe CollectionViewController m_ViewController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ViewController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionViewController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ViewController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0004EE50 File Offset: 0x0004D050
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x0004EE84 File Offset: 0x0004D084
		public unsafe CollectionVirtualizationController m_VirtualizationController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_VirtualizationController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionVirtualizationController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_VirtualizationController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x0004EEAC File Offset: 0x0004D0AC
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x0004EEE0 File Offset: 0x0004D0E0
		public unsafe KeyboardNavigationManipulator m_NavigationManipulator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_NavigationManipulator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardNavigationManipulator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_NavigationManipulator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0004EF08 File Offset: 0x0004D108
		// (set) Token: 0x06000F85 RID: 3973 RVA: 0x0004EF30 File Offset: 0x0004D130
		public unsafe Vector2 m_ScrollOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ScrollOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ScrollOffset)) = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x0004EF54 File Offset: 0x0004D154
		// (set) Token: 0x06000F87 RID: 3975 RVA: 0x0004EF88 File Offset: 0x0004D188
		public unsafe List<int> m_SelectedIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0004EFB0 File Offset: 0x0004D1B0
		// (set) Token: 0x06000F89 RID: 3977 RVA: 0x0004EFE4 File Offset: 0x0004D1E4
		public unsafe List<int> m_SelectedIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x0004F00C File Offset: 0x0004D20C
		// (set) Token: 0x06000F8B RID: 3979 RVA: 0x0004F040 File Offset: 0x0004D240
		public unsafe List<Object> m_SelectedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_SelectedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x0004F068 File Offset: 0x0004D268
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x0004F090 File Offset: 0x0004D290
		public unsafe float m_LastHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_LastHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_LastHeight)) = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0004F0B4 File Offset: 0x0004D2B4
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x0004F0DC File Offset: 0x0004D2DC
		public unsafe bool m_IsRangeSelectionDirectionUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_IsRangeSelectionDirectionUp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_IsRangeSelectionDirectionUp)) = value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x0004F100 File Offset: 0x0004D300
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x0004F134 File Offset: 0x0004D334
		public unsafe ListViewDragger m_Dragger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_Dragger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListViewDragger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_Dragger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x0004F15C File Offset: 0x0004D35C
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x0004F19F File Offset: 0x0004D39F
		public unsafe static CustomStyleProperty<int> s_ItemHeightProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<int>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_s_ItemHeightProperty, intPtr);
				return new CustomStyleProperty<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_s_ItemHeightProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x0004F1BC File Offset: 0x0004D3BC
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x0004F1F0 File Offset: 0x0004D3F0
		public unsafe Action<int, int> m_ItemIndexChangedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemIndexChangedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemIndexChangedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0004F218 File Offset: 0x0004D418
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x0004F24C File Offset: 0x0004D44C
		public unsafe Action m_ItemsSourceChangedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemsSourceChangedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_ItemsSourceChangedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x0004F274 File Offset: 0x0004D474
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x0004F294 File Offset: 0x0004D494
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x0004F2AC File Offset: 0x0004D4AC
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x0004F2CC File Offset: 0x0004D4CC
		public unsafe static string borderUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_borderUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_borderUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x0004F2E4 File Offset: 0x0004D4E4
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x0004F304 File Offset: 0x0004D504
		public unsafe static string itemUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0004F31C File Offset: 0x0004D51C
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x0004F33C File Offset: 0x0004D53C
		public unsafe static string dragHoverBarUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_dragHoverBarUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_dragHoverBarUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0004F354 File Offset: 0x0004D554
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x0004F374 File Offset: 0x0004D574
		public unsafe static string dragHoverMarkerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_dragHoverMarkerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_dragHoverMarkerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x0004F38C File Offset: 0x0004D58C
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x0004F3AC File Offset: 0x0004D5AC
		public unsafe static string itemDragHoverUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemDragHoverUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemDragHoverUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0004F3C4 File Offset: 0x0004D5C4
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x0004F3E4 File Offset: 0x0004D5E4
		public unsafe static string itemSelectedVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemSelectedVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemSelectedVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0004F3FC File Offset: 0x0004D5FC
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x0004F41C File Offset: 0x0004D61C
		public unsafe static string itemAlternativeBackgroundUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemAlternativeBackgroundUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_itemAlternativeBackgroundUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0004F434 File Offset: 0x0004D634
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x0004F454 File Offset: 0x0004D654
		public unsafe static string listScrollViewUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_listScrollViewUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_listScrollViewUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x0004F46C File Offset: 0x0004D66C
		// (set) Token: 0x06000FAB RID: 4011 RVA: 0x0004F48C File Offset: 0x0004D68C
		public unsafe static string backgroundFillUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseVerticalCollectionView.NativeFieldInfoPtr_backgroundFillUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseVerticalCollectionView.NativeFieldInfoPtr_backgroundFillUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0004F4A4 File Offset: 0x0004D6A4
		// (set) Token: 0x06000FAD RID: 4013 RVA: 0x0004F4CC File Offset: 0x0004D6CC
		public unsafe Vector3 m_TouchDownPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_TouchDownPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.NativeFieldInfoPtr_m_TouchDownPosition)) = value;
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onItemChosen(Action<Object> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onItemChosen(Action<Object> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onSelectionChanged(Action<List<Object>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onSelectionChanged(Action<List<Object>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onSelectedIndicesChange(Action<IEnumerable<int>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onSelectedIndicesChange(Action<IEnumerable<int>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00003789 File Offset: 0x00001989
		public Object selectedItem
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0004F4ED File Offset: 0x0004D6ED
		public IEnumerable<Object> selectedItems
		{
			get
			{
				return this.m_SelectedItems;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0004F4F5 File Offset: 0x0004D6F5
		public float resolvedItemHeight
		{
			get
			{
				return this.ResolveItemHeight(-1f);
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0004F52C File Offset: 0x0004D72C
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0004F535 File Offset: 0x0004D735
		public int itemHeight
		{
			get
			{
				return (int)this.fixedItemHeight;
			}
			set
			{
				this.fixedItemHeight = (float)value;
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0004F540 File Offset: 0x0004D740
		public void SetDragAndDropController(ICollectionDragAndDropController dragAndDropController)
		{
			if (this.m_Dragger == null)
			{
				this.m_Dragger = this.CreateDragger();
			}
			this.m_Dragger.dragAndDropController = dragAndDropController;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0004F564 File Offset: 0x0004D764
		public ICollectionDragAndDropController GetDragAndDropController()
		{
			ListViewDragger dragger = this.m_Dragger;
			return (dragger != null) ? dragger.dragAndDropController : null;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0004F588 File Offset: 0x0004D788
		public VisualElement GetRootElementForIndex(int index)
		{
			return this.GetRootElementForId(this.viewController.GetIdForIndex(index));
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00003789 File Offset: 0x00001989
		public void RefreshItem(int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0004F5AC File Offset: 0x0004D7AC
		public void Refresh()
		{
			this.Rebuild();
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0004F5B6 File Offset: 0x0004D7B6
		public void ScrollTo(VisualElement visualElement)
		{
			this.m_ScrollView.ScrollTo(visualElement);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0004F5C8 File Offset: 0x0004D7C8
		public void ScrollToId(int id)
		{
			int indexForId = this.viewController.GetIndexForId(id);
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				this.virtualizationController.ScrollToItem(indexForId);
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0004F5FF File Offset: 0x0004D7FF
		public void OnKeyDown(KeyDownEvent evt)
		{
			this.m_NavigationManipulator.OnKeyDown(evt);
		}

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeFieldInfoPtr_onItemsChosen;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeFieldInfoPtr_onSelectionChange;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeFieldInfoPtr_onSelectedIndicesChange;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeFieldInfoPtr_itemIndexChanged;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeFieldInfoPtr_itemsSourceChanged;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeFieldInfoPtr_m_GetItemId;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeFieldInfoPtr_m_MakeItem;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeFieldInfoPtr_m_BindItem;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_2_VisualElement_Int32_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_VisualElement_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectionType;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeFieldInfoPtr_serializedVirtualizationData;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeFieldInfoPtr_k_EmptyItems;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalScrollingEnabled;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultItemHeight;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeFieldInfoPtr_m_FixedItemHeight;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemHeightIsInline;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeFieldInfoPtr_m_VirtualizationMethod;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollView;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeFieldInfoPtr_m_ViewController;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeFieldInfoPtr_m_VirtualizationController;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeFieldInfoPtr_m_NavigationManipulator;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollOffset;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedIds;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedIndices;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedItems;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeFieldInfoPtr_m_LastHeight;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeFieldInfoPtr_m_IsRangeSelectionDirectionUp;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeFieldInfoPtr_m_Dragger;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemHeightProperty;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemIndexChangedCallback;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemsSourceChangedCallback;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeFieldInfoPtr_borderUssClassName;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeFieldInfoPtr_itemUssClassName;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeFieldInfoPtr_dragHoverBarUssClassName;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeFieldInfoPtr_dragHoverMarkerUssClassName;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeFieldInfoPtr_itemDragHoverUssClassName;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeFieldInfoPtr_itemSelectedVariantUssClassName;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeFieldInfoPtr_itemAlternativeBackgroundUssClassName;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeFieldInfoPtr_listScrollViewUssClassName;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeFieldInfoPtr_backgroundFillUssClassName;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeFieldInfoPtr_m_TouchDownPosition;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeMethodInfoPtr_add_onItemsChosen_Public_add_Void_Action_1_IEnumerable_1_Object_0;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_remove_onItemsChosen_Public_rem_Void_Action_1_IEnumerable_1_Object_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_add_onSelectionChange_Public_add_Void_Action_1_IEnumerable_1_Object_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_remove_onSelectionChange_Public_rem_Void_Action_1_IEnumerable_1_Object_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr_get_getItemId_Internal_get_Func_2_Int32_Int32_0;

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeMethodInfoPtr_set_getItemId_Internal_set_Void_Func_2_Int32_Int32_0;

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeMethodInfoPtr_get_itemsSource_Public_get_IList_0;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeMethodInfoPtr_set_itemsSource_Public_set_Void_IList_0;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeMethodInfoPtr_get_sourceIncludesArraySize_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeMethodInfoPtr_get_makeItem_Public_get_Func_1_VisualElement_0;

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeMethodInfoPtr_set_makeItem_Public_set_Void_Func_1_VisualElement_0;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeMethodInfoPtr_get_bindItem_Public_get_Action_2_VisualElement_Int32_0;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeMethodInfoPtr_set_bindItem_Public_set_Void_Action_2_VisualElement_Int32_0;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_Int32_0;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeMethodInfoPtr_set_unbindItem_Public_set_Void_Action_2_VisualElement_Int32_0;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeMethodInfoPtr_get_destroyItem_Public_get_Action_1_VisualElement_0;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeMethodInfoPtr_get_selectionType_Public_get_SelectionType_0;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_get_selectedIndex_Public_get_Int32_0;

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeMethodInfoPtr_set_selectedIndex_Public_set_Void_Int32_0;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr_get_selectedIndices_Public_get_IEnumerable_1_Int32_0;

		// Token: 0x04000B20 RID: 2848
		private static readonly IntPtr NativeMethodInfoPtr_get_selectedIds_Internal_get_List_1_Int32_0;

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeMethodInfoPtr_get_activeItems_Internal_get_IEnumerable_1_ReusableCollectionItem_0;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollView_Internal_get_ScrollView_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_get_dragger_Internal_get_ListViewDragger_0;

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeMethodInfoPtr_get_viewController_Internal_get_CollectionViewController_0;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeMethodInfoPtr_get_virtualizationController_Internal_get_CollectionVirtualizationController_0;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeMethodInfoPtr_ResolveItemHeight_Internal_Single_Single_0;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeMethodInfoPtr_get_reorderable_Public_get_Boolean_0;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeMethodInfoPtr_set_reorderable_Public_set_Void_Boolean_0;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScrollingEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeMethodInfoPtr_get_showAlternatingRowBackgrounds_Public_get_AlternatingRowBackground_0;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeMethodInfoPtr_get_virtualizationMethod_Public_get_CollectionVirtualizationMethod_0;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr_set_virtualizationMethod_Public_set_Void_CollectionVirtualizationMethod_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedItemHeight_Public_get_Single_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr_set_fixedItemHeight_Public_set_Void_Single_0;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeMethodInfoPtr_get_lastHeight_Internal_get_Single_0;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeMethodInfoPtr_CreateVirtualizationController_FamAndAssem_Virtual_New_Void_0;

		// Token: 0x04000B33 RID: 2867
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateVirtualizationController_Internal_CollectionVirtualizationController_0;

		// Token: 0x04000B34 RID: 2868
		private static readonly IntPtr NativeMethodInfoPtr_CreateVirtualizationController_Internal_Void_0;

		// Token: 0x04000B35 RID: 2869
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateViewController_Internal_CollectionViewController_0;

		// Token: 0x04000B36 RID: 2870
		private static readonly IntPtr NativeMethodInfoPtr_CreateViewController_FamAndAssem_Virtual_New_Void_0;

		// Token: 0x04000B37 RID: 2871
		private static readonly IntPtr NativeMethodInfoPtr_SetViewController_Internal_Void_CollectionViewController_0;

		// Token: 0x04000B38 RID: 2872
		private static readonly IntPtr NativeMethodInfoPtr_CreateDragger_Internal_Virtual_New_ListViewDragger_0;

		// Token: 0x04000B39 RID: 2873
		private static readonly IntPtr NativeMethodInfoPtr_InitializeDragAndDropController_Internal_Void_Boolean_0;

		// Token: 0x04000B3A RID: 2874
		private static readonly IntPtr NativeMethodInfoPtr_CreateDragAndDropController_Internal_Abstract_Virtual_New_ICollectionDragAndDropController_0;

		// Token: 0x04000B3B RID: 2875
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000B3C RID: 2876
		private static readonly IntPtr NativeMethodInfoPtr_GetRootElementForId_Public_VisualElement_Int32_0;

		// Token: 0x04000B3D RID: 2877
		private static readonly IntPtr NativeMethodInfoPtr_HasValidDataAndBindings_Internal_Boolean_0;

		// Token: 0x04000B3E RID: 2878
		private static readonly IntPtr NativeMethodInfoPtr_OnItemIndexChanged_Private_Void_Int32_Int32_0;

		// Token: 0x04000B3F RID: 2879
		private static readonly IntPtr NativeMethodInfoPtr_OnItemsSourceChanged_Private_Void_0;

		// Token: 0x04000B40 RID: 2880
		private static readonly IntPtr NativeMethodInfoPtr_RefreshItems_Public_Void_0;

		// Token: 0x04000B41 RID: 2881
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Public_Void_0;

		// Token: 0x04000B42 RID: 2882
		private static readonly IntPtr NativeMethodInfoPtr_RefreshSelection_Private_Void_0;

		// Token: 0x04000B43 RID: 2883
		private static readonly IntPtr NativeMethodInfoPtr_PostRefresh_FamAndAssem_Virtual_New_Void_0;

		// Token: 0x04000B44 RID: 2884
		private static readonly IntPtr NativeMethodInfoPtr_ScrollToItem_Public_Void_Int32_0;

		// Token: 0x04000B45 RID: 2885
		private static readonly IntPtr NativeMethodInfoPtr_OnScroll_Private_Void_Vector2_0;

		// Token: 0x04000B46 RID: 2886
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Private_Void_Vector2_0;

		// Token: 0x04000B47 RID: 2887
		private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000B48 RID: 2888
		private static readonly IntPtr NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0;

		// Token: 0x04000B49 RID: 2889
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Private_Boolean_KeyboardNavigationOperation_Boolean_0;

		// Token: 0x04000B4A RID: 2890
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Private_Void_KeyboardNavigationOperation_EventBase_0;

		// Token: 0x04000B4B RID: 2891
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0;

		// Token: 0x04000B4C RID: 2892
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0;

		// Token: 0x04000B4D RID: 2893
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerCancel_Private_Void_PointerCancelEvent_0;

		// Token: 0x04000B4E RID: 2894
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0;

		// Token: 0x04000B4F RID: 2895
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPointerDown_Private_Void_IPointerEvent_0;

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPointerUp_Private_Void_IPointerEvent_0;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeMethodInfoPtr_DoSelect_Private_Void_Vector2_Int32_Boolean_Boolean_0;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeMethodInfoPtr_DoRangeSelection_Private_Void_Int32_0;

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSingleClick_Private_Void_Int32_0;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeMethodInfoPtr_SelectAll_Internal_Void_0;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeMethodInfoPtr_AddToSelection_Public_Void_Int32_0;

		// Token: 0x04000B56 RID: 2902
		private static readonly IntPtr NativeMethodInfoPtr_AddToSelection_Internal_Void_IList_1_Int32_0;

		// Token: 0x04000B57 RID: 2903
		private static readonly IntPtr NativeMethodInfoPtr_AddToSelectionWithoutValidation_Private_Void_Int32_0;

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromSelection_Public_Void_Int32_0;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromSelectionWithoutValidation_Private_Void_Int32_0;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeMethodInfoPtr_SetSelection_Public_Void_Int32_0;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeMethodInfoPtr_SetSelection_Public_Void_IEnumerable_1_Int32_0;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeMethodInfoPtr_SetSelectionWithoutNotify_Public_Void_IEnumerable_1_Int32_0;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeMethodInfoPtr_SetSelectionInternal_Internal_Void_IEnumerable_1_Int32_Boolean_0;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeMethodInfoPtr_NotifyOfSelectionChange_Private_Void_0;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeMethodInfoPtr_ClearSelection_Public_Void_0;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeMethodInfoPtr_ClearSelectionWithoutValidation_Private_Void_0;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeMethodInfoPtr_OnSizeChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeMethodInfoPtr___ctor_b__146_0_Private_Void_Single_0;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeMethodInfoPtr__Apply_g__HandleSelectionAndScroll_167_0_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique_0;

		// Token: 0x02000127 RID: 295
		[ObfuscatedName("UnityEngine.UIElements.BaseVerticalCollectionView/<>c__DisplayClass148_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInidUnique : Object
		{
			// Token: 0x06000FC4 RID: 4036 RVA: 0x0004F610 File Offset: 0x0004D810
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInidUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FC5 RID: 4037 RVA: 0x0004F65C File Offset: 0x0004D85C
			[CallerCount(0)]
			public unsafe bool _GetRootElementForId_b__0(ReusableCollectionItem t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeMethodInfoPtr__GetRootElementForId_b__0_Internal_Boolean_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FC6 RID: 4038 RVA: 0x0004F6C4 File Offset: 0x0004D8C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInidUnique()
			{
				Il2CppClassPointerStore<BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "<>c__DisplayClass148_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique>.NativeClassPtr);
				BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique>.NativeClassPtr, "id");
				BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique>.NativeClassPtr, 100665243);
				BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeMethodInfoPtr__GetRootElementForId_b__0_Internal_Boolean_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique>.NativeClassPtr, 100665244);
			}

			// Token: 0x06000FC7 RID: 4039 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedInidUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700049E RID: 1182
			// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x0004F72C File Offset: 0x0004D92C
			// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x0004F754 File Offset: 0x0004D954
			public unsafe int id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.ObjectCompilerGeneratedNPrivateSealedInidUnique.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x04000B69 RID: 2921
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04000B6A RID: 2922
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000B6B RID: 2923
			private static readonly IntPtr NativeMethodInfoPtr__GetRootElementForId_b__0_Internal_Boolean_ReusableCollectionItem_0;
		}

		// Token: 0x02000128 RID: 296
		[ObfuscatedName("UnityEngine.UIElements.BaseVerticalCollectionView/<>c__DisplayClass167_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique : ValueType
		{
			// Token: 0x06000FCA RID: 4042 RVA: 0x0004F778 File Offset: 0x0004D978
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique()
			{
				Il2CppClassPointerStore<BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr, "<>c__DisplayClass167_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique>.NativeClassPtr);
				BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique.NativeFieldInfoPtr_field_Public_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique>.NativeClassPtr, "<>4__this");
				BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique.NativeFieldInfoPtr_shiftKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique>.NativeClassPtr, "shiftKey");
			}

			// Token: 0x06000FCB RID: 4043 RVA: 0x0000679C File Offset: 0x0000499C
			public ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000FCC RID: 4044 RVA: 0x0004F7CB File Offset: 0x0004D9CB
			public ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique>.NativeClassPtr))
			{
			}

			// Token: 0x1700049F RID: 1183
			// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0004F7E0 File Offset: 0x0004D9E0
			// (set) Token: 0x06000FCE RID: 4046 RVA: 0x0004F814 File Offset: 0x0004DA14
			public unsafe BaseVerticalCollectionView field_Public_BaseVerticalCollectionView_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique.NativeFieldInfoPtr_field_Public_BaseVerticalCollectionView_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVerticalCollectionView>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique.NativeFieldInfoPtr_field_Public_BaseVerticalCollectionView_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0004F83C File Offset: 0x0004DA3C
			// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0004F864 File Offset: 0x0004DA64
			public unsafe bool shiftKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique.NativeFieldInfoPtr_shiftKey);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVerticalCollectionView.ValueTypeCompilerGeneratedNPrivateSealedBaBoshUnique.NativeFieldInfoPtr_shiftKey)) = value;
				}
			}

			// Token: 0x04000B6C RID: 2924
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BaseVerticalCollectionView_0;

			// Token: 0x04000B6D RID: 2925
			private static readonly IntPtr NativeFieldInfoPtr_shiftKey;
		}

		// Token: 0x02000129 RID: 297
		private sealed class MethodInfoStoreGeneric_CreateVirtualizationController_Internal_Void_0<T>
		{
			// Token: 0x04000B6E RID: 2926
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(BaseVerticalCollectionView.NativeMethodInfoPtr_CreateVirtualizationController_Internal_Void_0, Il2CppClassPointerStore<BaseVerticalCollectionView>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200012A RID: 298
		public sealed class <>c__DisplayClass148_0
		{
		}
	}
}
