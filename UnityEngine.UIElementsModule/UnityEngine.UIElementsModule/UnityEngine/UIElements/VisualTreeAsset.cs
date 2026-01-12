using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002EB RID: 747
	[Serializable]
	public class VisualTreeAsset : ScriptableObject
	{
		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x000B7D94 File Offset: 0x000B5F94
		// (set) Token: 0x06002702 RID: 9986 RVA: 0x000B7DE4 File Offset: 0x000B5FE4
		public unsafe bool importedWithErrors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_importedWithErrors_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_importedWithErrors_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x000B7E38 File Offset: 0x000B6038
		// (set) Token: 0x06002704 RID: 9988 RVA: 0x000B7E88 File Offset: 0x000B6088
		public unsafe bool importedWithWarnings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_importedWithWarnings_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_importedWithWarnings_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000B7EDC File Offset: 0x000B60DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664376, XrefRangeEnd = 664379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetNextChildSerialNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_GetNextChildSerialNumber_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x000B7F2C File Offset: 0x000B612C
		public unsafe IEnumerable<VisualTreeAsset> templateDependencies
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664379, XrefRangeEnd = 664386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_templateDependencies_Public_get_IEnumerable_1_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<VisualTreeAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x000B7F84 File Offset: 0x000B6184
		public unsafe IEnumerable<StyleSheet> stylesheets
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664386, XrefRangeEnd = 664393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_stylesheets_Public_get_IEnumerable_1_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<StyleSheet>>(intPtr3) : null;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06002708 RID: 9992 RVA: 0x000B7FDC File Offset: 0x000B61DC
		// (set) Token: 0x06002709 RID: 9993 RVA: 0x000B8034 File Offset: 0x000B6234
		public unsafe List<VisualElementAsset> visualElementAssets
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627315, RefRangeEnd = 627322, XrefRangeStart = 627315, XrefRangeEnd = 627322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_visualElementAssets_Internal_get_List_1_VisualElementAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<VisualElementAsset>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_visualElementAssets_Internal_set_Void_List_1_VisualElementAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x0600270A RID: 9994 RVA: 0x000B8090 File Offset: 0x000B6290
		// (set) Token: 0x0600270B RID: 9995 RVA: 0x000B80E8 File Offset: 0x000B62E8
		public unsafe List<TemplateAsset> templateAssets
		{
			[CallerCount(41)]
			[CachedScanResults(RefRangeStart = 628198, RefRangeEnd = 628239, XrefRangeStart = 628198, XrefRangeEnd = 628239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_templateAssets_Internal_get_List_1_TemplateAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TemplateAsset>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_templateAssets_Internal_set_Void_List_1_TemplateAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x0600270C RID: 9996 RVA: 0x000B8144 File Offset: 0x000B6344
		// (set) Token: 0x0600270D RID: 9997 RVA: 0x000B819C File Offset: 0x000B639C
		public unsafe List<VisualTreeAsset.SlotDefinition> slots
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 663735, RefRangeEnd = 663753, XrefRangeStart = 663735, XrefRangeEnd = 663753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_slots_Internal_get_List_1_SlotDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<VisualTreeAsset.SlotDefinition>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_slots_Internal_set_Void_List_1_SlotDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x0600270E RID: 9998 RVA: 0x000B81F8 File Offset: 0x000B63F8
		// (set) Token: 0x0600270F RID: 9999 RVA: 0x000B8248 File Offset: 0x000B6448
		public unsafe int contentContainerId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_contentContainerId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_contentContainerId_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000B829C File Offset: 0x000B649C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 664415, RefRangeEnd = 664419, XrefRangeStart = 664393, XrefRangeEnd = 664415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TemplateContainer Instantiate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_Instantiate_Public_TemplateContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TemplateContainer>(intPtr3) : null;
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000B82F4 File Offset: 0x000B64F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664419, XrefRangeEnd = 664421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TemplateContainer Instantiate(string bindingPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(bindingPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_Instantiate_Public_TemplateContainer_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TemplateContainer>(intPtr3) : null;
			}
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000B8364 File Offset: 0x000B6564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664421, XrefRangeEnd = 664422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TemplateContainer CloneTree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_TemplateContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TemplateContainer>(intPtr3) : null;
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x000B83BC File Offset: 0x000B65BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TemplateContainer CloneTree(string bindingPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(bindingPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_TemplateContainer_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TemplateContainer>(intPtr3) : null;
			}
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x000B842C File Offset: 0x000B662C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664422, XrefRangeEnd = 664423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloneTree(VisualElement target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000B8488 File Offset: 0x000B6688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 664433, RefRangeEnd = 664434, XrefRangeStart = 664423, XrefRangeEnd = 664433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloneTree(VisualElement target, out int firstElementIndex, out int elementAddedCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &firstElementIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &elementAddedCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_Void_VisualElement_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000B850C File Offset: 0x000B670C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 664533, RefRangeEnd = 664536, XrefRangeStart = 664434, XrefRangeEnd = 664533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloneTree(VisualElement target, Dictionary<string, VisualElement> slotInsertionPoints, List<TemplateAsset.AttributeOverride> attributeOverrides)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slotInsertionPoints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeOverrides);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Internal_Void_VisualElement_Dictionary_2_String_VisualElement_List_1_AttributeOverride_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000B8598 File Offset: 0x000B6798
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 664687, RefRangeEnd = 664689, XrefRangeStart = 664536, XrefRangeEnd = 664687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement CloneSetupRecursively(VisualElementAsset root, Dictionary<int, List<VisualElementAsset>> idToChildren, CreationContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(idToChildren);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CloneSetupRecursively_Private_VisualElement_VisualElementAsset_Dictionary_2_Int32_List_1_VisualElementAsset_CreationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x000B863C File Offset: 0x000B683C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664689, XrefRangeEnd = 664690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareForOrder(VisualElementAsset a, VisualElementAsset b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_CompareForOrder_Private_Static_Int32_VisualElementAsset_VisualElementAsset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x000B86AC File Offset: 0x000B68AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664690, XrefRangeEnd = 664698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetSlotInsertionPoint(int insertionPointId, out string slotName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref insertionPointId;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_TryGetSlotInsertionPoint_Internal_Boolean_Int32_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			slotName = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x000B8738 File Offset: 0x000B6938
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 664739, RefRangeEnd = 664740, XrefRangeStart = 664698, XrefRangeEnd = 664739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeAsset ResolveTemplate(string templateName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(templateName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_ResolveTemplate_Internal_VisualTreeAsset_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr3) : null;
			}
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x000B87A8 File Offset: 0x000B69A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 664850, RefRangeEnd = 664851, XrefRangeStart = 664740, XrefRangeEnd = 664850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement Create(VisualElementAsset asset, CreationContext ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_Create_Internal_Static_VisualElement_VisualElementAsset_CreationContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x000B8824 File Offset: 0x000B6A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664851, XrefRangeEnd = 664853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssignClassListFromAssetToElement(VisualElementAsset asset, VisualElement element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_AssignClassListFromAssetToElement_Private_Static_Void_VisualElementAsset_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x000B8888 File Offset: 0x000B6A88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 664901, RefRangeEnd = 664903, XrefRangeStart = 664853, XrefRangeEnd = 664901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssignStyleSheetFromAssetToElement(VisualElementAsset asset, VisualElement element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_AssignStyleSheetFromAssetToElement_Private_Static_Void_VisualElementAsset_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x0600271E RID: 10014 RVA: 0x000B88EC File Offset: 0x000B6AEC
		// (set) Token: 0x0600271F RID: 10015 RVA: 0x000B893C File Offset: 0x000B6B3C
		public unsafe int contentHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_get_contentHash_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr_set_contentHash_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x000B8990 File Offset: 0x000B6B90
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x000B89DC File Offset: 0x000B6BDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 664921, RefRangeEnd = 664924, XrefRangeStart = 664903, XrefRangeEnd = 664921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement _Create_g__CreateError_49_0(ref VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique A_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.NativeMethodInfoPtr__Create_g__CreateError_49_0_Internal_Static_VisualElement_byref_ValueTypeCompilerGeneratedNPrivateSealedViasUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x000B8A3C File Offset: 0x000B6C3C
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeAsset()
		{
			Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr);
			VisualTreeAsset.NativeFieldInfoPtr_LinkedVEAInTemplatePropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "LinkedVEAInTemplatePropertyName");
			VisualTreeAsset.NativeFieldInfoPtr_m_ImportedWithErrors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_ImportedWithErrors");
			VisualTreeAsset.NativeFieldInfoPtr_m_ImportedWithWarnings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_ImportedWithWarnings");
			VisualTreeAsset.NativeFieldInfoPtr_s_TemporarySlotInsertionPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "s_TemporarySlotInsertionPoints");
			VisualTreeAsset.NativeFieldInfoPtr_m_Usings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_Usings");
			VisualTreeAsset.NativeFieldInfoPtr_inlineSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "inlineSheet");
			VisualTreeAsset.NativeFieldInfoPtr_m_VisualElementAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_VisualElementAssets");
			VisualTreeAsset.NativeFieldInfoPtr_m_TemplateAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_TemplateAssets");
			VisualTreeAsset.NativeFieldInfoPtr_m_Slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_Slots");
			VisualTreeAsset.NativeFieldInfoPtr_m_ContentContainerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_ContentContainerId");
			VisualTreeAsset.NativeFieldInfoPtr_m_ContentHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "m_ContentHash");
			VisualTreeAsset.NativeMethodInfoPtr_get_importedWithErrors_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667858);
			VisualTreeAsset.NativeMethodInfoPtr_set_importedWithErrors_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667859);
			VisualTreeAsset.NativeMethodInfoPtr_get_importedWithWarnings_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667860);
			VisualTreeAsset.NativeMethodInfoPtr_set_importedWithWarnings_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667861);
			VisualTreeAsset.NativeMethodInfoPtr_GetNextChildSerialNumber_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667862);
			VisualTreeAsset.NativeMethodInfoPtr_get_templateDependencies_Public_get_IEnumerable_1_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667863);
			VisualTreeAsset.NativeMethodInfoPtr_get_stylesheets_Public_get_IEnumerable_1_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667864);
			VisualTreeAsset.NativeMethodInfoPtr_get_visualElementAssets_Internal_get_List_1_VisualElementAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667865);
			VisualTreeAsset.NativeMethodInfoPtr_set_visualElementAssets_Internal_set_Void_List_1_VisualElementAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667866);
			VisualTreeAsset.NativeMethodInfoPtr_get_templateAssets_Internal_get_List_1_TemplateAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667867);
			VisualTreeAsset.NativeMethodInfoPtr_set_templateAssets_Internal_set_Void_List_1_TemplateAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667868);
			VisualTreeAsset.NativeMethodInfoPtr_get_slots_Internal_get_List_1_SlotDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667869);
			VisualTreeAsset.NativeMethodInfoPtr_set_slots_Internal_set_Void_List_1_SlotDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667870);
			VisualTreeAsset.NativeMethodInfoPtr_get_contentContainerId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667871);
			VisualTreeAsset.NativeMethodInfoPtr_set_contentContainerId_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667872);
			VisualTreeAsset.NativeMethodInfoPtr_Instantiate_Public_TemplateContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667873);
			VisualTreeAsset.NativeMethodInfoPtr_Instantiate_Public_TemplateContainer_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667874);
			VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_TemplateContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667875);
			VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_TemplateContainer_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667876);
			VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667877);
			VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Public_Void_VisualElement_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667878);
			VisualTreeAsset.NativeMethodInfoPtr_CloneTree_Internal_Void_VisualElement_Dictionary_2_String_VisualElement_List_1_AttributeOverride_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667879);
			VisualTreeAsset.NativeMethodInfoPtr_CloneSetupRecursively_Private_VisualElement_VisualElementAsset_Dictionary_2_Int32_List_1_VisualElementAsset_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667880);
			VisualTreeAsset.NativeMethodInfoPtr_CompareForOrder_Private_Static_Int32_VisualElementAsset_VisualElementAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667881);
			VisualTreeAsset.NativeMethodInfoPtr_TryGetSlotInsertionPoint_Internal_Boolean_Int32_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667882);
			VisualTreeAsset.NativeMethodInfoPtr_ResolveTemplate_Internal_VisualTreeAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667883);
			VisualTreeAsset.NativeMethodInfoPtr_Create_Internal_Static_VisualElement_VisualElementAsset_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667884);
			VisualTreeAsset.NativeMethodInfoPtr_AssignClassListFromAssetToElement_Private_Static_Void_VisualElementAsset_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667885);
			VisualTreeAsset.NativeMethodInfoPtr_AssignStyleSheetFromAssetToElement_Private_Static_Void_VisualElementAsset_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667886);
			VisualTreeAsset.NativeMethodInfoPtr_get_contentHash_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667887);
			VisualTreeAsset.NativeMethodInfoPtr_set_contentHash_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667888);
			VisualTreeAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667889);
			VisualTreeAsset.NativeMethodInfoPtr__Create_g__CreateError_49_0_Internal_Static_VisualElement_byref_ValueTypeCompilerGeneratedNPrivateSealedViasUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, 100667891);
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x00038548 File Offset: 0x00036748
		public VisualTreeAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06002724 RID: 10020 RVA: 0x000B8DDC File Offset: 0x000B6FDC
		// (set) Token: 0x06002725 RID: 10021 RVA: 0x000B8DFC File Offset: 0x000B6FFC
		public unsafe static string LinkedVEAInTemplatePropertyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeAsset.NativeFieldInfoPtr_LinkedVEAInTemplatePropertyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeAsset.NativeFieldInfoPtr_LinkedVEAInTemplatePropertyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06002726 RID: 10022 RVA: 0x000B8E14 File Offset: 0x000B7014
		// (set) Token: 0x06002727 RID: 10023 RVA: 0x000B8E3C File Offset: 0x000B703C
		public unsafe bool m_ImportedWithErrors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ImportedWithErrors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ImportedWithErrors)) = value;
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06002728 RID: 10024 RVA: 0x000B8E60 File Offset: 0x000B7060
		// (set) Token: 0x06002729 RID: 10025 RVA: 0x000B8E88 File Offset: 0x000B7088
		public unsafe bool m_ImportedWithWarnings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ImportedWithWarnings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ImportedWithWarnings)) = value;
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x0600272A RID: 10026 RVA: 0x000B8EAC File Offset: 0x000B70AC
		// (set) Token: 0x0600272B RID: 10027 RVA: 0x000B8ED7 File Offset: 0x000B70D7
		public unsafe static Dictionary<string, VisualElement> s_TemporarySlotInsertionPoints
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualTreeAsset.NativeFieldInfoPtr_s_TemporarySlotInsertionPoints, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, VisualElement>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualTreeAsset.NativeFieldInfoPtr_s_TemporarySlotInsertionPoints, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x000B8EEC File Offset: 0x000B70EC
		// (set) Token: 0x0600272D RID: 10029 RVA: 0x000B8F20 File Offset: 0x000B7120
		public unsafe List<VisualTreeAsset.UsingEntry> m_Usings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_Usings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualTreeAsset.UsingEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_Usings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x000B8F48 File Offset: 0x000B7148
		// (set) Token: 0x0600272F RID: 10031 RVA: 0x000B8F7C File Offset: 0x000B717C
		public unsafe StyleSheet inlineSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_inlineSheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_inlineSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x000B8FA4 File Offset: 0x000B71A4
		// (set) Token: 0x06002731 RID: 10033 RVA: 0x000B8FD8 File Offset: 0x000B71D8
		public unsafe List<VisualElementAsset> m_VisualElementAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_VisualElementAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElementAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_VisualElementAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x000B9000 File Offset: 0x000B7200
		// (set) Token: 0x06002733 RID: 10035 RVA: 0x000B9034 File Offset: 0x000B7234
		public unsafe List<TemplateAsset> m_TemplateAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_TemplateAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TemplateAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_TemplateAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x000B905C File Offset: 0x000B725C
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x000B9090 File Offset: 0x000B7290
		public unsafe List<VisualTreeAsset.SlotDefinition> m_Slots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_Slots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualTreeAsset.SlotDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_Slots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x000B90B8 File Offset: 0x000B72B8
		// (set) Token: 0x06002737 RID: 10039 RVA: 0x000B90E0 File Offset: 0x000B72E0
		public unsafe int m_ContentContainerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ContentContainerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ContentContainerId)) = value;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x000B9104 File Offset: 0x000B7304
		// (set) Token: 0x06002739 RID: 10041 RVA: 0x000B912C File Offset: 0x000B732C
		public unsafe int m_ContentHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ContentHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.NativeFieldInfoPtr_m_ContentHash)) = value;
			}
		}

		// Token: 0x04001B3B RID: 6971
		private static readonly IntPtr NativeFieldInfoPtr_LinkedVEAInTemplatePropertyName;

		// Token: 0x04001B3C RID: 6972
		private static readonly IntPtr NativeFieldInfoPtr_m_ImportedWithErrors;

		// Token: 0x04001B3D RID: 6973
		private static readonly IntPtr NativeFieldInfoPtr_m_ImportedWithWarnings;

		// Token: 0x04001B3E RID: 6974
		private static readonly IntPtr NativeFieldInfoPtr_s_TemporarySlotInsertionPoints;

		// Token: 0x04001B3F RID: 6975
		private static readonly IntPtr NativeFieldInfoPtr_m_Usings;

		// Token: 0x04001B40 RID: 6976
		private static readonly IntPtr NativeFieldInfoPtr_inlineSheet;

		// Token: 0x04001B41 RID: 6977
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualElementAssets;

		// Token: 0x04001B42 RID: 6978
		private static readonly IntPtr NativeFieldInfoPtr_m_TemplateAssets;

		// Token: 0x04001B43 RID: 6979
		private static readonly IntPtr NativeFieldInfoPtr_m_Slots;

		// Token: 0x04001B44 RID: 6980
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentContainerId;

		// Token: 0x04001B45 RID: 6981
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentHash;

		// Token: 0x04001B46 RID: 6982
		private static readonly IntPtr NativeMethodInfoPtr_get_importedWithErrors_Public_get_Boolean_0;

		// Token: 0x04001B47 RID: 6983
		private static readonly IntPtr NativeMethodInfoPtr_set_importedWithErrors_Internal_set_Void_Boolean_0;

		// Token: 0x04001B48 RID: 6984
		private static readonly IntPtr NativeMethodInfoPtr_get_importedWithWarnings_Public_get_Boolean_0;

		// Token: 0x04001B49 RID: 6985
		private static readonly IntPtr NativeMethodInfoPtr_set_importedWithWarnings_Internal_set_Void_Boolean_0;

		// Token: 0x04001B4A RID: 6986
		private static readonly IntPtr NativeMethodInfoPtr_GetNextChildSerialNumber_Internal_Int32_0;

		// Token: 0x04001B4B RID: 6987
		private static readonly IntPtr NativeMethodInfoPtr_get_templateDependencies_Public_get_IEnumerable_1_VisualTreeAsset_0;

		// Token: 0x04001B4C RID: 6988
		private static readonly IntPtr NativeMethodInfoPtr_get_stylesheets_Public_get_IEnumerable_1_StyleSheet_0;

		// Token: 0x04001B4D RID: 6989
		private static readonly IntPtr NativeMethodInfoPtr_get_visualElementAssets_Internal_get_List_1_VisualElementAsset_0;

		// Token: 0x04001B4E RID: 6990
		private static readonly IntPtr NativeMethodInfoPtr_set_visualElementAssets_Internal_set_Void_List_1_VisualElementAsset_0;

		// Token: 0x04001B4F RID: 6991
		private static readonly IntPtr NativeMethodInfoPtr_get_templateAssets_Internal_get_List_1_TemplateAsset_0;

		// Token: 0x04001B50 RID: 6992
		private static readonly IntPtr NativeMethodInfoPtr_set_templateAssets_Internal_set_Void_List_1_TemplateAsset_0;

		// Token: 0x04001B51 RID: 6993
		private static readonly IntPtr NativeMethodInfoPtr_get_slots_Internal_get_List_1_SlotDefinition_0;

		// Token: 0x04001B52 RID: 6994
		private static readonly IntPtr NativeMethodInfoPtr_set_slots_Internal_set_Void_List_1_SlotDefinition_0;

		// Token: 0x04001B53 RID: 6995
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainerId_Internal_get_Int32_0;

		// Token: 0x04001B54 RID: 6996
		private static readonly IntPtr NativeMethodInfoPtr_set_contentContainerId_Internal_set_Void_Int32_0;

		// Token: 0x04001B55 RID: 6997
		private static readonly IntPtr NativeMethodInfoPtr_Instantiate_Public_TemplateContainer_0;

		// Token: 0x04001B56 RID: 6998
		private static readonly IntPtr NativeMethodInfoPtr_Instantiate_Public_TemplateContainer_String_0;

		// Token: 0x04001B57 RID: 6999
		private static readonly IntPtr NativeMethodInfoPtr_CloneTree_Public_TemplateContainer_0;

		// Token: 0x04001B58 RID: 7000
		private static readonly IntPtr NativeMethodInfoPtr_CloneTree_Public_TemplateContainer_String_0;

		// Token: 0x04001B59 RID: 7001
		private static readonly IntPtr NativeMethodInfoPtr_CloneTree_Public_Void_VisualElement_0;

		// Token: 0x04001B5A RID: 7002
		private static readonly IntPtr NativeMethodInfoPtr_CloneTree_Public_Void_VisualElement_byref_Int32_byref_Int32_0;

		// Token: 0x04001B5B RID: 7003
		private static readonly IntPtr NativeMethodInfoPtr_CloneTree_Internal_Void_VisualElement_Dictionary_2_String_VisualElement_List_1_AttributeOverride_0;

		// Token: 0x04001B5C RID: 7004
		private static readonly IntPtr NativeMethodInfoPtr_CloneSetupRecursively_Private_VisualElement_VisualElementAsset_Dictionary_2_Int32_List_1_VisualElementAsset_CreationContext_0;

		// Token: 0x04001B5D RID: 7005
		private static readonly IntPtr NativeMethodInfoPtr_CompareForOrder_Private_Static_Int32_VisualElementAsset_VisualElementAsset_0;

		// Token: 0x04001B5E RID: 7006
		private static readonly IntPtr NativeMethodInfoPtr_TryGetSlotInsertionPoint_Internal_Boolean_Int32_byref_String_0;

		// Token: 0x04001B5F RID: 7007
		private static readonly IntPtr NativeMethodInfoPtr_ResolveTemplate_Internal_VisualTreeAsset_String_0;

		// Token: 0x04001B60 RID: 7008
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_VisualElement_VisualElementAsset_CreationContext_0;

		// Token: 0x04001B61 RID: 7009
		private static readonly IntPtr NativeMethodInfoPtr_AssignClassListFromAssetToElement_Private_Static_Void_VisualElementAsset_VisualElement_0;

		// Token: 0x04001B62 RID: 7010
		private static readonly IntPtr NativeMethodInfoPtr_AssignStyleSheetFromAssetToElement_Private_Static_Void_VisualElementAsset_VisualElement_0;

		// Token: 0x04001B63 RID: 7011
		private static readonly IntPtr NativeMethodInfoPtr_get_contentHash_Public_get_Int32_0;

		// Token: 0x04001B64 RID: 7012
		private static readonly IntPtr NativeMethodInfoPtr_set_contentHash_Public_set_Void_Int32_0;

		// Token: 0x04001B65 RID: 7013
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001B66 RID: 7014
		private static readonly IntPtr NativeMethodInfoPtr__Create_g__CreateError_49_0_Internal_Static_VisualElement_byref_ValueTypeCompilerGeneratedNPrivateSealedViasUnique_0;

		// Token: 0x020002EC RID: 748
		[Serializable]
		public sealed class UsingEntry : ValueType
		{
			// Token: 0x0600273A RID: 10042 RVA: 0x000B9150 File Offset: 0x000B7350
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664139, XrefRangeEnd = 664142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UsingEntry(string alias, string path)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(alias);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.UsingEntry.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600273B RID: 10043 RVA: 0x000B91D0 File Offset: 0x000B73D0
			// Note: this type is marked as 'beforefieldinit'.
			static UsingEntry()
			{
				Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "UsingEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr);
				VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, "comparer");
				VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_alias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, "alias");
				VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, "path");
				VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, "asset");
				VisualTreeAsset.UsingEntry.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, 100667892);
			}

			// Token: 0x0600273C RID: 10044 RVA: 0x0000679C File Offset: 0x0000499C
			public UsingEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600273D RID: 10045 RVA: 0x000B925F File Offset: 0x000B745F
			public UsingEntry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr))
			{
			}

			// Token: 0x17000C30 RID: 3120
			// (get) Token: 0x0600273E RID: 10046 RVA: 0x000B9274 File Offset: 0x000B7474
			// (set) Token: 0x0600273F RID: 10047 RVA: 0x000B929F File Offset: 0x000B749F
			public unsafe static IComparer<VisualTreeAsset.UsingEntry> comparer
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_comparer, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IComparer<VisualTreeAsset.UsingEntry>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_comparer, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C31 RID: 3121
			// (get) Token: 0x06002740 RID: 10048 RVA: 0x000B92B4 File Offset: 0x000B74B4
			// (set) Token: 0x06002741 RID: 10049 RVA: 0x000B92DD File Offset: 0x000B74DD
			public unsafe string alias
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_alias);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_alias), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000C32 RID: 3122
			// (get) Token: 0x06002742 RID: 10050 RVA: 0x000B9304 File Offset: 0x000B7504
			// (set) Token: 0x06002743 RID: 10051 RVA: 0x000B932D File Offset: 0x000B752D
			public unsafe string path
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_path);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000C33 RID: 3123
			// (get) Token: 0x06002744 RID: 10052 RVA: 0x000B9354 File Offset: 0x000B7554
			// (set) Token: 0x06002745 RID: 10053 RVA: 0x000B9388 File Offset: 0x000B7588
			public unsafe VisualTreeAsset asset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_asset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.UsingEntry.NativeFieldInfoPtr_asset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001B67 RID: 7015
			private static readonly IntPtr NativeFieldInfoPtr_comparer;

			// Token: 0x04001B68 RID: 7016
			private static readonly IntPtr NativeFieldInfoPtr_alias;

			// Token: 0x04001B69 RID: 7017
			private static readonly IntPtr NativeFieldInfoPtr_path;

			// Token: 0x04001B6A RID: 7018
			private static readonly IntPtr NativeFieldInfoPtr_asset;

			// Token: 0x04001B6B RID: 7019
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
		}

		// Token: 0x020002ED RID: 749
		public class UsingEntryComparer : Object
		{
			// Token: 0x06002746 RID: 10054 RVA: 0x000B93B0 File Offset: 0x000B75B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664142, XrefRangeEnd = 664152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Compare(VisualTreeAsset.UsingEntry x, VisualTreeAsset.UsingEntry y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.UsingEntryComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_UsingEntry_UsingEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002747 RID: 10055 RVA: 0x000B943C File Offset: 0x000B763C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UsingEntryComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.UsingEntryComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.UsingEntryComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002748 RID: 10056 RVA: 0x000B9488 File Offset: 0x000B7688
			// Note: this type is marked as 'beforefieldinit'.
			static UsingEntryComparer()
			{
				Il2CppClassPointerStore<VisualTreeAsset.UsingEntryComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "UsingEntryComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset.UsingEntryComparer>.NativeClassPtr);
				VisualTreeAsset.UsingEntryComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_UsingEntry_UsingEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset.UsingEntryComparer>.NativeClassPtr, 100667894);
				VisualTreeAsset.UsingEntryComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset.UsingEntryComparer>.NativeClassPtr, 100667895);
			}

			// Token: 0x06002749 RID: 10057 RVA: 0x000022B4 File Offset: 0x000004B4
			public UsingEntryComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001B6C RID: 7020
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_UsingEntry_UsingEntry_0;

			// Token: 0x04001B6D RID: 7021
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002EE RID: 750
		[Serializable]
		public sealed class SlotDefinition : ValueType
		{
			// Token: 0x0600274A RID: 10058 RVA: 0x000B94DC File Offset: 0x000B76DC
			// Note: this type is marked as 'beforefieldinit'.
			static SlotDefinition()
			{
				Il2CppClassPointerStore<VisualTreeAsset.SlotDefinition>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "SlotDefinition");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset.SlotDefinition>.NativeClassPtr);
				VisualTreeAsset.SlotDefinition.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.SlotDefinition>.NativeClassPtr, "name");
				VisualTreeAsset.SlotDefinition.NativeFieldInfoPtr_insertionPointId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.SlotDefinition>.NativeClassPtr, "insertionPointId");
			}

			// Token: 0x0600274B RID: 10059 RVA: 0x0000679C File Offset: 0x0000499C
			public SlotDefinition(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600274C RID: 10060 RVA: 0x000B952F File Offset: 0x000B772F
			public SlotDefinition()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.SlotDefinition>.NativeClassPtr))
			{
			}

			// Token: 0x17000C34 RID: 3124
			// (get) Token: 0x0600274D RID: 10061 RVA: 0x000B9544 File Offset: 0x000B7744
			// (set) Token: 0x0600274E RID: 10062 RVA: 0x000B956D File Offset: 0x000B776D
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotDefinition.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotDefinition.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000C35 RID: 3125
			// (get) Token: 0x0600274F RID: 10063 RVA: 0x000B9594 File Offset: 0x000B7794
			// (set) Token: 0x06002750 RID: 10064 RVA: 0x000B95BC File Offset: 0x000B77BC
			public unsafe int insertionPointId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotDefinition.NativeFieldInfoPtr_insertionPointId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotDefinition.NativeFieldInfoPtr_insertionPointId)) = value;
				}
			}

			// Token: 0x04001B6E RID: 7022
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04001B6F RID: 7023
			private static readonly IntPtr NativeFieldInfoPtr_insertionPointId;
		}

		// Token: 0x020002EF RID: 751
		[Serializable]
		public sealed class SlotUsageEntry : ValueType
		{
			// Token: 0x06002751 RID: 10065 RVA: 0x000B95E0 File Offset: 0x000B77E0
			// Note: this type is marked as 'beforefieldinit'.
			static SlotUsageEntry()
			{
				Il2CppClassPointerStore<VisualTreeAsset.SlotUsageEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "SlotUsageEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset.SlotUsageEntry>.NativeClassPtr);
				VisualTreeAsset.SlotUsageEntry.NativeFieldInfoPtr_slotName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.SlotUsageEntry>.NativeClassPtr, "slotName");
				VisualTreeAsset.SlotUsageEntry.NativeFieldInfoPtr_assetId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.SlotUsageEntry>.NativeClassPtr, "assetId");
			}

			// Token: 0x06002752 RID: 10066 RVA: 0x0000679C File Offset: 0x0000499C
			public SlotUsageEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002753 RID: 10067 RVA: 0x000B9633 File Offset: 0x000B7833
			public SlotUsageEntry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.SlotUsageEntry>.NativeClassPtr))
			{
			}

			// Token: 0x17000C36 RID: 3126
			// (get) Token: 0x06002754 RID: 10068 RVA: 0x000B9648 File Offset: 0x000B7848
			// (set) Token: 0x06002755 RID: 10069 RVA: 0x000B9671 File Offset: 0x000B7871
			public unsafe string slotName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotUsageEntry.NativeFieldInfoPtr_slotName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotUsageEntry.NativeFieldInfoPtr_slotName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000C37 RID: 3127
			// (get) Token: 0x06002756 RID: 10070 RVA: 0x000B9698 File Offset: 0x000B7898
			// (set) Token: 0x06002757 RID: 10071 RVA: 0x000B96C0 File Offset: 0x000B78C0
			public unsafe int assetId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotUsageEntry.NativeFieldInfoPtr_assetId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.SlotUsageEntry.NativeFieldInfoPtr_assetId)) = value;
				}
			}

			// Token: 0x04001B70 RID: 7024
			private static readonly IntPtr NativeFieldInfoPtr_slotName;

			// Token: 0x04001B71 RID: 7025
			private static readonly IntPtr NativeFieldInfoPtr_assetId;
		}

		// Token: 0x020002F0 RID: 752
		[ObfuscatedName("UnityEngine.UIElements.VisualTreeAsset/<get_templateDependencies>d__17")]
		public sealed class _get_templateDependencies_d__17 : Object
		{
			// Token: 0x06002758 RID: 10072 RVA: 0x000B96E4 File Offset: 0x000B78E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_templateDependencies_d__17(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002759 RID: 10073 RVA: 0x000B9744 File Offset: 0x000B7944
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664152, XrefRangeEnd = 664159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600275A RID: 10074 RVA: 0x000B9788 File Offset: 0x000B7988
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664159, XrefRangeEnd = 664229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600275B RID: 10075 RVA: 0x000B97D8 File Offset: 0x000B79D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664229, XrefRangeEnd = 664232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000C40 RID: 3136
			// (get) Token: 0x0600275C RID: 10076 RVA: 0x000B981C File Offset: 0x000B7A1C
			public unsafe VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_VisualTreeAsset__get_Current_Private_Virtual_Final_New_get_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr3) : null;
				}
			}

			// Token: 0x0600275D RID: 10077 RVA: 0x000B9874 File Offset: 0x000B7A74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664232, XrefRangeEnd = 664238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000C41 RID: 3137
			// (get) Token: 0x0600275E RID: 10078 RVA: 0x000B98B8 File Offset: 0x000B7AB8
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600275F RID: 10079 RVA: 0x000B9910 File Offset: 0x000B7B10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664238, XrefRangeEnd = 664241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<VisualTreeAsset> System_Collections_Generic_IEnumerable_UnityEngine_UIElements_VisualTreeAsset__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_VisualTreeAsset__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<VisualTreeAsset>>(intPtr3) : null;
			}

			// Token: 0x06002760 RID: 10080 RVA: 0x000B9968 File Offset: 0x000B7B68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06002761 RID: 10081 RVA: 0x000B99C0 File Offset: 0x000B7BC0
			// Note: this type is marked as 'beforefieldinit'.
			static _get_templateDependencies_d__17()
			{
				Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "<get_templateDependencies>d__17");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr);
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<>1__state");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_VisualTreeAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<>2__current");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<>l__initialThreadId");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Public_VisualTreeAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<>4__this");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__sent_5__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<sent>5__1");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr___s__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<>s__2");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__entry_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<entry>5__3");
				VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__vta_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, "<vta>5__4");
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667896);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667897);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667898);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667899);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_VisualTreeAsset__get_Current_Private_Virtual_Final_New_get_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667900);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667901);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667902);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_VisualTreeAsset__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667903);
				VisualTreeAsset._get_templateDependencies_d__17.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_templateDependencies_d__17>.NativeClassPtr, 100667904);
			}

			// Token: 0x06002762 RID: 10082 RVA: 0x000022B4 File Offset: 0x000004B4
			public _get_templateDependencies_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C38 RID: 3128
			// (get) Token: 0x06002763 RID: 10083 RVA: 0x000B9B40 File Offset: 0x000B7D40
			// (set) Token: 0x06002764 RID: 10084 RVA: 0x000B9B68 File Offset: 0x000B7D68
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000C39 RID: 3129
			// (get) Token: 0x06002765 RID: 10085 RVA: 0x000B9B8C File Offset: 0x000B7D8C
			// (set) Token: 0x06002766 RID: 10086 RVA: 0x000B9BC0 File Offset: 0x000B7DC0
			public unsafe VisualTreeAsset field_Private_VisualTreeAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_VisualTreeAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_VisualTreeAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C3A RID: 3130
			// (get) Token: 0x06002767 RID: 10087 RVA: 0x000B9BE8 File Offset: 0x000B7DE8
			// (set) Token: 0x06002768 RID: 10088 RVA: 0x000B9C10 File Offset: 0x000B7E10
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000C3B RID: 3131
			// (get) Token: 0x06002769 RID: 10089 RVA: 0x000B9C34 File Offset: 0x000B7E34
			// (set) Token: 0x0600276A RID: 10090 RVA: 0x000B9C68 File Offset: 0x000B7E68
			public unsafe VisualTreeAsset field_Public_VisualTreeAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Public_VisualTreeAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr_field_Public_VisualTreeAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C3C RID: 3132
			// (get) Token: 0x0600276B RID: 10091 RVA: 0x000B9C90 File Offset: 0x000B7E90
			// (set) Token: 0x0600276C RID: 10092 RVA: 0x000B9CC4 File Offset: 0x000B7EC4
			public unsafe HashSet<VisualTreeAsset> _sent_5__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__sent_5__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualTreeAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__sent_5__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C3D RID: 3133
			// (get) Token: 0x0600276D RID: 10093 RVA: 0x000B9CEC File Offset: 0x000B7EEC
			// (set) Token: 0x0600276E RID: 10094 RVA: 0x000B9D20 File Offset: 0x000B7F20
			public unsafe List<VisualTreeAsset.UsingEntry>.Enumerator __s__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr___s__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualTreeAsset.UsingEntry>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr___s__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C3E RID: 3134
			// (get) Token: 0x0600276F RID: 10095 RVA: 0x000B9D48 File Offset: 0x000B7F48
			// (set) Token: 0x06002770 RID: 10096 RVA: 0x000B9D7A File Offset: 0x000B7F7A
			public VisualTreeAsset.UsingEntry _entry_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__entry_5__3);
					return new VisualTreeAsset.UsingEntry(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__entry_5__3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<VisualTreeAsset.UsingEntry>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000C3F RID: 3135
			// (get) Token: 0x06002771 RID: 10097 RVA: 0x000B9DB0 File Offset: 0x000B7FB0
			// (set) Token: 0x06002772 RID: 10098 RVA: 0x000B9DE4 File Offset: 0x000B7FE4
			public unsafe VisualTreeAsset _vta_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__vta_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_templateDependencies_d__17.NativeFieldInfoPtr__vta_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001B72 RID: 7026
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04001B73 RID: 7027
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualTreeAsset_0;

			// Token: 0x04001B74 RID: 7028
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04001B75 RID: 7029
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VisualTreeAsset_0;

			// Token: 0x04001B76 RID: 7030
			private static readonly IntPtr NativeFieldInfoPtr__sent_5__1;

			// Token: 0x04001B77 RID: 7031
			private static readonly IntPtr NativeFieldInfoPtr___s__2;

			// Token: 0x04001B78 RID: 7032
			private static readonly IntPtr NativeFieldInfoPtr__entry_5__3;

			// Token: 0x04001B79 RID: 7033
			private static readonly IntPtr NativeFieldInfoPtr__vta_5__4;

			// Token: 0x04001B7A RID: 7034
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001B7B RID: 7035
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001B7C RID: 7036
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001B7D RID: 7037
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04001B7E RID: 7038
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_VisualTreeAsset__get_Current_Private_Virtual_Final_New_get_VisualTreeAsset_0;

			// Token: 0x04001B7F RID: 7039
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001B80 RID: 7040
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001B81 RID: 7041
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_VisualTreeAsset__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_VisualTreeAsset_0;

			// Token: 0x04001B82 RID: 7042
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020002F1 RID: 753
		[ObfuscatedName("UnityEngine.UIElements.VisualTreeAsset/<get_stylesheets>d__21")]
		public sealed class _get_stylesheets_d__21 : Object
		{
			// Token: 0x06002773 RID: 10099 RVA: 0x000B9E0C File Offset: 0x000B800C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_stylesheets_d__21(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002774 RID: 10100 RVA: 0x000B9E6C File Offset: 0x000B806C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664241, XrefRangeEnd = 664265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002775 RID: 10101 RVA: 0x000B9EB0 File Offset: 0x000B80B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664265, XrefRangeEnd = 664358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002776 RID: 10102 RVA: 0x000B9F00 File Offset: 0x000B8100
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664358, XrefRangeEnd = 664361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002777 RID: 10103 RVA: 0x000B9F44 File Offset: 0x000B8144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664361, XrefRangeEnd = 664364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002778 RID: 10104 RVA: 0x000B9F88 File Offset: 0x000B8188
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664364, XrefRangeEnd = 664367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr___m__Finally3_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000C4E RID: 3150
			// (get) Token: 0x06002779 RID: 10105 RVA: 0x000B9FCC File Offset: 0x000B81CC
			public unsafe StyleSheet System.Collections.Generic.IEnumerator<UnityEngine.UIElements.StyleSheet>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_StyleSheet__get_Current_Private_Virtual_Final_New_get_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr3) : null;
				}
			}

			// Token: 0x0600277A RID: 10106 RVA: 0x000BA024 File Offset: 0x000B8224
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664367, XrefRangeEnd = 664373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000C4F RID: 3151
			// (get) Token: 0x0600277B RID: 10107 RVA: 0x000BA068 File Offset: 0x000B8268
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600277C RID: 10108 RVA: 0x000BA0C0 File Offset: 0x000B82C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664373, XrefRangeEnd = 664376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<StyleSheet> System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StyleSheet__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StyleSheet__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<StyleSheet>>(intPtr3) : null;
			}

			// Token: 0x0600277D RID: 10109 RVA: 0x000BA118 File Offset: 0x000B8318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600277E RID: 10110 RVA: 0x000BA170 File Offset: 0x000B8370
			// Note: this type is marked as 'beforefieldinit'.
			static _get_stylesheets_d__21()
			{
				Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "<get_stylesheets>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr);
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>1__state");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_StyleSheet_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>2__current");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>l__initialThreadId");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Public_VisualTreeAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>4__this");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__sent_5__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<sent>5__1");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>s__2");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__vea_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<vea>5__3");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>s__4");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheet_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<stylesheet>5__5");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<>s__6");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheetPath_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<stylesheetPath>5__7");
				VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheet_5__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, "<stylesheet>5__8");
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667905);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667906);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667907);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667908);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667909);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr___m__Finally3_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667910);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_StyleSheet__get_Current_Private_Virtual_Final_New_get_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667911);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667912);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667913);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StyleSheet__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667914);
				VisualTreeAsset._get_stylesheets_d__21.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset._get_stylesheets_d__21>.NativeClassPtr, 100667915);
			}

			// Token: 0x0600277F RID: 10111 RVA: 0x000022B4 File Offset: 0x000004B4
			public _get_stylesheets_d__21(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C42 RID: 3138
			// (get) Token: 0x06002780 RID: 10112 RVA: 0x000BA368 File Offset: 0x000B8568
			// (set) Token: 0x06002781 RID: 10113 RVA: 0x000BA390 File Offset: 0x000B8590
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000C43 RID: 3139
			// (get) Token: 0x06002782 RID: 10114 RVA: 0x000BA3B4 File Offset: 0x000B85B4
			// (set) Token: 0x06002783 RID: 10115 RVA: 0x000BA3E8 File Offset: 0x000B85E8
			public unsafe StyleSheet field_Private_StyleSheet_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_StyleSheet_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_StyleSheet_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C44 RID: 3140
			// (get) Token: 0x06002784 RID: 10116 RVA: 0x000BA410 File Offset: 0x000B8610
			// (set) Token: 0x06002785 RID: 10117 RVA: 0x000BA438 File Offset: 0x000B8638
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000C45 RID: 3141
			// (get) Token: 0x06002786 RID: 10118 RVA: 0x000BA45C File Offset: 0x000B865C
			// (set) Token: 0x06002787 RID: 10119 RVA: 0x000BA490 File Offset: 0x000B8690
			public unsafe VisualTreeAsset field_Public_VisualTreeAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Public_VisualTreeAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr_field_Public_VisualTreeAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C46 RID: 3142
			// (get) Token: 0x06002788 RID: 10120 RVA: 0x000BA4B8 File Offset: 0x000B86B8
			// (set) Token: 0x06002789 RID: 10121 RVA: 0x000BA4EC File Offset: 0x000B86EC
			public unsafe HashSet<StyleSheet> _sent_5__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__sent_5__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<StyleSheet>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__sent_5__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C47 RID: 3143
			// (get) Token: 0x0600278A RID: 10122 RVA: 0x000BA514 File Offset: 0x000B8714
			// (set) Token: 0x0600278B RID: 10123 RVA: 0x000BA548 File Offset: 0x000B8748
			public unsafe List<VisualElementAsset>.Enumerator __s__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElementAsset>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C48 RID: 3144
			// (get) Token: 0x0600278C RID: 10124 RVA: 0x000BA570 File Offset: 0x000B8770
			// (set) Token: 0x0600278D RID: 10125 RVA: 0x000BA5A4 File Offset: 0x000B87A4
			public unsafe VisualElementAsset _vea_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__vea_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__vea_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C49 RID: 3145
			// (get) Token: 0x0600278E RID: 10126 RVA: 0x000BA5CC File Offset: 0x000B87CC
			// (set) Token: 0x0600278F RID: 10127 RVA: 0x000BA600 File Offset: 0x000B8800
			public unsafe List<StyleSheet>.Enumerator __s__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C4A RID: 3146
			// (get) Token: 0x06002790 RID: 10128 RVA: 0x000BA628 File Offset: 0x000B8828
			// (set) Token: 0x06002791 RID: 10129 RVA: 0x000BA65C File Offset: 0x000B885C
			public unsafe StyleSheet _stylesheet_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheet_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheet_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C4B RID: 3147
			// (get) Token: 0x06002792 RID: 10130 RVA: 0x000BA684 File Offset: 0x000B8884
			// (set) Token: 0x06002793 RID: 10131 RVA: 0x000BA6B8 File Offset: 0x000B88B8
			public unsafe List<string>.Enumerator __s__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr___s__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C4C RID: 3148
			// (get) Token: 0x06002794 RID: 10132 RVA: 0x000BA6E0 File Offset: 0x000B88E0
			// (set) Token: 0x06002795 RID: 10133 RVA: 0x000BA709 File Offset: 0x000B8909
			public unsafe string _stylesheetPath_5__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheetPath_5__7);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheetPath_5__7), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000C4D RID: 3149
			// (get) Token: 0x06002796 RID: 10134 RVA: 0x000BA730 File Offset: 0x000B8930
			// (set) Token: 0x06002797 RID: 10135 RVA: 0x000BA764 File Offset: 0x000B8964
			public unsafe StyleSheet _stylesheet_5__8
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheet_5__8);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset._get_stylesheets_d__21.NativeFieldInfoPtr__stylesheet_5__8), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001B83 RID: 7043
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04001B84 RID: 7044
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_StyleSheet_0;

			// Token: 0x04001B85 RID: 7045
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04001B86 RID: 7046
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VisualTreeAsset_0;

			// Token: 0x04001B87 RID: 7047
			private static readonly IntPtr NativeFieldInfoPtr__sent_5__1;

			// Token: 0x04001B88 RID: 7048
			private static readonly IntPtr NativeFieldInfoPtr___s__2;

			// Token: 0x04001B89 RID: 7049
			private static readonly IntPtr NativeFieldInfoPtr__vea_5__3;

			// Token: 0x04001B8A RID: 7050
			private static readonly IntPtr NativeFieldInfoPtr___s__4;

			// Token: 0x04001B8B RID: 7051
			private static readonly IntPtr NativeFieldInfoPtr__stylesheet_5__5;

			// Token: 0x04001B8C RID: 7052
			private static readonly IntPtr NativeFieldInfoPtr___s__6;

			// Token: 0x04001B8D RID: 7053
			private static readonly IntPtr NativeFieldInfoPtr__stylesheetPath_5__7;

			// Token: 0x04001B8E RID: 7054
			private static readonly IntPtr NativeFieldInfoPtr__stylesheet_5__8;

			// Token: 0x04001B8F RID: 7055
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001B90 RID: 7056
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001B91 RID: 7057
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001B92 RID: 7058
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04001B93 RID: 7059
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x04001B94 RID: 7060
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally3_Private_Void_0;

			// Token: 0x04001B95 RID: 7061
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_StyleSheet__get_Current_Private_Virtual_Final_New_get_StyleSheet_0;

			// Token: 0x04001B96 RID: 7062
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001B97 RID: 7063
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001B98 RID: 7064
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StyleSheet__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StyleSheet_0;

			// Token: 0x04001B99 RID: 7065
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020002F2 RID: 754
		[ObfuscatedName("UnityEngine.UIElements.VisualTreeAsset/<>c__DisplayClass45_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedVichUnique : Object
		{
			// Token: 0x06002798 RID: 10136 RVA: 0x000BA78C File Offset: 0x000B898C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedVichUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002799 RID: 10137 RVA: 0x000BA7D8 File Offset: 0x000B89D8
			[CallerCount(0)]
			public unsafe bool _CloneSetupRecursively_b__0(VisualTreeAsset.SlotUsageEntry u)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(u));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeMethodInfoPtr__CloneSetupRecursively_b__0_Internal_Boolean_SlotUsageEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600279A RID: 10138 RVA: 0x000BA844 File Offset: 0x000B8A44
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedVichUnique()
			{
				Il2CppClassPointerStore<VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "<>c__DisplayClass45_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique>.NativeClassPtr);
				VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeFieldInfoPtr_childVea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique>.NativeClassPtr, "childVea");
				VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique>.NativeClassPtr, 100667916);
				VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeMethodInfoPtr__CloneSetupRecursively_b__0_Internal_Boolean_SlotUsageEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique>.NativeClassPtr, 100667917);
			}

			// Token: 0x0600279B RID: 10139 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedVichUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C50 RID: 3152
			// (get) Token: 0x0600279C RID: 10140 RVA: 0x000BA8AC File Offset: 0x000B8AAC
			// (set) Token: 0x0600279D RID: 10141 RVA: 0x000BA8E0 File Offset: 0x000B8AE0
			public unsafe VisualElementAsset childVea
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeFieldInfoPtr_childVea);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.ObjectCompilerGeneratedNPrivateSealedVichUnique.NativeFieldInfoPtr_childVea), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001B9A RID: 7066
			private static readonly IntPtr NativeFieldInfoPtr_childVea;

			// Token: 0x04001B9B RID: 7067
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001B9C RID: 7068
			private static readonly IntPtr NativeMethodInfoPtr__CloneSetupRecursively_b__0_Internal_Boolean_SlotUsageEntry_0;
		}

		// Token: 0x020002F3 RID: 755
		[ObfuscatedName("UnityEngine.UIElements.VisualTreeAsset/<>c__DisplayClass49_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedViasUnique : ValueType
		{
			// Token: 0x0600279E RID: 10142 RVA: 0x000BA905 File Offset: 0x000B8B05
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedViasUnique()
			{
				Il2CppClassPointerStore<VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeAsset>.NativeClassPtr, "<>c__DisplayClass49_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique>.NativeClassPtr);
				VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique.NativeFieldInfoPtr_asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique>.NativeClassPtr, "asset");
			}

			// Token: 0x0600279F RID: 10143 RVA: 0x0000679C File Offset: 0x0000499C
			public ValueTypeCompilerGeneratedNPrivateSealedViasUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060027A0 RID: 10144 RVA: 0x000BA939 File Offset: 0x000B8B39
			public ValueTypeCompilerGeneratedNPrivateSealedViasUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000C51 RID: 3153
			// (get) Token: 0x060027A1 RID: 10145 RVA: 0x000BA94C File Offset: 0x000B8B4C
			// (set) Token: 0x060027A2 RID: 10146 RVA: 0x000BA980 File Offset: 0x000B8B80
			public unsafe VisualElementAsset asset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique.NativeFieldInfoPtr_asset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeAsset.ValueTypeCompilerGeneratedNPrivateSealedViasUnique.NativeFieldInfoPtr_asset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001B9D RID: 7069
			private static readonly IntPtr NativeFieldInfoPtr_asset;
		}

		// Token: 0x020002F4 RID: 756
		public sealed class <get_templateDependencies>d__17
		{
		}

		// Token: 0x020002F5 RID: 757
		public sealed class <get_stylesheets>d__21
		{
		}

		// Token: 0x020002F6 RID: 758
		public sealed class <>c__DisplayClass45_0
		{
		}
	}
}
