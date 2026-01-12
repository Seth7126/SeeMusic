using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000157 RID: 343
	public class ListView : BaseVerticalCollectionView
	{
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x00056864 File Offset: 0x00054A64
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x000568B4 File Offset: 0x00054AB4
		public unsafe bool showBoundCollectionSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_get_showBoundCollectionSize_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641233, XrefRangeEnd = 641234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_set_showBoundCollectionSize_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x00056908 File Offset: 0x00054B08
		public unsafe override bool sourceIncludesArraySize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.NativeMethodInfoPtr_get_sourceIncludesArraySize_Internal_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x00056964 File Offset: 0x00054B64
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x000569B4 File Offset: 0x00054BB4
		public unsafe bool showFoldoutHeader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_get_showFoldoutHeader_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641260, RefRangeEnd = 641261, XrefRangeStart = 641234, XrefRangeEnd = 641260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_set_showFoldoutHeader_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00056A08 File Offset: 0x00054C08
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 641287, RefRangeEnd = 641290, XrefRangeStart = 641261, XrefRangeEnd = 641287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupArraySizeField()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_SetupArraySizeField_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x00058011 File Offset: 0x00056211
		// (set) Token: 0x06001191 RID: 4497 RVA: 0x00056A4C File Offset: 0x00054C4C
		public unsafe string headerTitle
		{
			get
			{
				return this.m_HeaderTitle;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641290, XrefRangeEnd = 641292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_set_headerTitle_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x00056AA8 File Offset: 0x00054CA8
		// (set) Token: 0x06001193 RID: 4499 RVA: 0x00056AF8 File Offset: 0x00054CF8
		public unsafe bool showAddRemoveFooter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_get_showAddRemoveFooter_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641292, XrefRangeEnd = 641293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_set_showAddRemoveFooter_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x00056B4C File Offset: 0x00054D4C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 641313, RefRangeEnd = 641316, XrefRangeStart = 641293, XrefRangeEnd = 641313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableFooter(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_EnableFooter_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00056BA0 File Offset: 0x00054DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641316, XrefRangeEnd = 641317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddItems(int itemCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref itemCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_AddItems_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x00056BF4 File Offset: 0x00054DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641317, XrefRangeEnd = 641320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnArraySizeFieldChanged(ChangeEvent<string> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_OnArraySizeFieldChanged_Private_Void_ChangeEvent_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00056C50 File Offset: 0x00054E50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 641321, RefRangeEnd = 641322, XrefRangeStart = 641320, XrefRangeEnd = 641321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateArraySizeField()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_UpdateArraySizeField_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00056C94 File Offset: 0x00054E94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 641338, RefRangeEnd = 641340, XrefRangeStart = 641322, XrefRangeEnd = 641338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_UpdateEmpty_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x00056CD8 File Offset: 0x00054ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641340, XrefRangeEnd = 641354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAddClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_OnAddClicked_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x00056D1C File Offset: 0x00054F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641354, XrefRangeEnd = 641363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRemoveClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_OnRemoveClicked_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x00056D60 File Offset: 0x00054F60
		public new unsafe ListViewController viewController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_get_viewController_Internal_get_ListViewController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ListViewController>(intPtr3) : null;
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00056DB8 File Offset: 0x00054FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641363, XrefRangeEnd = 641366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CreateVirtualizationController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.NativeMethodInfoPtr_CreateVirtualizationController_FamAndAssem_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00056E08 File Offset: 0x00055008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641366, XrefRangeEnd = 641372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CreateViewController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.NativeMethodInfoPtr_CreateViewController_FamAndAssem_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00056E58 File Offset: 0x00055058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 641400, RefRangeEnd = 641401, XrefRangeStart = 641372, XrefRangeEnd = 641400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewController(ListViewController controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_SetViewController_Internal_Void_ListViewController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00056EB4 File Offset: 0x000550B4
		[CallerCount(0)]
		public unsafe void OnItemAdded(IEnumerable<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_OnItemAdded_Private_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00056F10 File Offset: 0x00055110
		[CallerCount(0)]
		public unsafe void OnItemsRemoved(IEnumerable<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_OnItemsRemoved_Private_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00056F6C File Offset: 0x0005516C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemsSourceSizeChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_OnItemsSourceSizeChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00056FB0 File Offset: 0x000551B0
		// (set) Token: 0x060011A3 RID: 4515 RVA: 0x00057000 File Offset: 0x00055200
		public unsafe ListViewReorderMode reorderMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_get_reorderMode_Public_get_ListViewReorderMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641401, XrefRangeEnd = 641410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr_set_reorderMode_Public_set_Void_ListViewReorderMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00057054 File Offset: 0x00055254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641410, XrefRangeEnd = 641415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ListViewDragger CreateDragger()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.NativeMethodInfoPtr_CreateDragger_Internal_Virtual_ListViewDragger_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ListViewDragger>(intPtr3) : null;
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000570B8 File Offset: 0x000552B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641415, XrefRangeEnd = 641419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ICollectionDragAndDropController CreateDragAndDropController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.NativeMethodInfoPtr_CreateDragAndDropController_Internal_Virtual_ICollectionDragAndDropController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollectionDragAndDropController>(intPtr3) : null;
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0005711C File Offset: 0x0005531C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 641428, RefRangeEnd = 641430, XrefRangeStart = 641419, XrefRangeEnd = 641428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00057168 File Offset: 0x00055368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641430, XrefRangeEnd = 641442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PostRefresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.NativeMethodInfoPtr_PostRefresh_FamAndAssem_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x000571B8 File Offset: 0x000553B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641442, XrefRangeEnd = 641448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _OnAddClicked_b__35_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.NativeMethodInfoPtr__OnAddClicked_b__35_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x000571FC File Offset: 0x000553FC
		// Note: this type is marked as 'beforefieldinit'.
		static ListView()
		{
			Il2CppClassPointerStore<ListView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ListView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListView>.NativeClassPtr);
			ListView.NativeFieldInfoPtr_m_ShowBoundCollectionSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ShowBoundCollectionSize");
			ListView.NativeFieldInfoPtr_m_ShowFoldoutHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ShowFoldoutHeader");
			ListView.NativeFieldInfoPtr_m_HeaderTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_HeaderTitle");
			ListView.NativeFieldInfoPtr_itemsAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "itemsAdded");
			ListView.NativeFieldInfoPtr_itemsRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "itemsRemoved");
			ListView.NativeFieldInfoPtr_m_EmptyListLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_EmptyListLabel");
			ListView.NativeFieldInfoPtr_m_Foldout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_Foldout");
			ListView.NativeFieldInfoPtr_m_ArraySizeField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ArraySizeField");
			ListView.NativeFieldInfoPtr_m_Footer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_Footer");
			ListView.NativeFieldInfoPtr_m_AddButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_AddButton");
			ListView.NativeFieldInfoPtr_m_RemoveButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_RemoveButton");
			ListView.NativeFieldInfoPtr_m_ItemAddedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ItemAddedCallback");
			ListView.NativeFieldInfoPtr_m_ItemRemovedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ItemRemovedCallback");
			ListView.NativeFieldInfoPtr_m_ItemsSourceSizeChangedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ItemsSourceSizeChangedCallback");
			ListView.NativeFieldInfoPtr_m_ListViewController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ListViewController");
			ListView.NativeFieldInfoPtr_m_ReorderMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "m_ReorderMode");
			ListView.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "ussClassName");
			ListView.NativeFieldInfoPtr_itemUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "itemUssClassName");
			ListView.NativeFieldInfoPtr_emptyLabelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "emptyLabelUssClassName");
			ListView.NativeFieldInfoPtr_reorderableUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "reorderableUssClassName");
			ListView.NativeFieldInfoPtr_reorderableItemUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "reorderableItemUssClassName");
			ListView.NativeFieldInfoPtr_reorderableItemContainerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "reorderableItemContainerUssClassName");
			ListView.NativeFieldInfoPtr_reorderableItemHandleUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "reorderableItemHandleUssClassName");
			ListView.NativeFieldInfoPtr_reorderableItemHandleBarUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "reorderableItemHandleBarUssClassName");
			ListView.NativeFieldInfoPtr_footerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "footerUssClassName");
			ListView.NativeFieldInfoPtr_foldoutHeaderUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "foldoutHeaderUssClassName");
			ListView.NativeFieldInfoPtr_arraySizeFieldUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "arraySizeFieldUssClassName");
			ListView.NativeFieldInfoPtr_listViewWithHeaderUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "listViewWithHeaderUssClassName");
			ListView.NativeFieldInfoPtr_listViewWithFooterUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "listViewWithFooterUssClassName");
			ListView.NativeFieldInfoPtr_scrollViewWithFooterUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "scrollViewWithFooterUssClassName");
			ListView.NativeFieldInfoPtr_footerAddButtonName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "footerAddButtonName");
			ListView.NativeFieldInfoPtr_footerRemoveButtonName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView>.NativeClassPtr, "footerRemoveButtonName");
			ListView.NativeMethodInfoPtr_get_showBoundCollectionSize_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665394);
			ListView.NativeMethodInfoPtr_set_showBoundCollectionSize_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665395);
			ListView.NativeMethodInfoPtr_get_sourceIncludesArraySize_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665396);
			ListView.NativeMethodInfoPtr_get_showFoldoutHeader_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665397);
			ListView.NativeMethodInfoPtr_set_showFoldoutHeader_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665398);
			ListView.NativeMethodInfoPtr_SetupArraySizeField_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665399);
			ListView.NativeMethodInfoPtr_set_headerTitle_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665400);
			ListView.NativeMethodInfoPtr_get_showAddRemoveFooter_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665401);
			ListView.NativeMethodInfoPtr_set_showAddRemoveFooter_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665402);
			ListView.NativeMethodInfoPtr_EnableFooter_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665403);
			ListView.NativeMethodInfoPtr_AddItems_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665404);
			ListView.NativeMethodInfoPtr_OnArraySizeFieldChanged_Private_Void_ChangeEvent_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665405);
			ListView.NativeMethodInfoPtr_UpdateArraySizeField_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665406);
			ListView.NativeMethodInfoPtr_UpdateEmpty_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665407);
			ListView.NativeMethodInfoPtr_OnAddClicked_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665408);
			ListView.NativeMethodInfoPtr_OnRemoveClicked_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665409);
			ListView.NativeMethodInfoPtr_get_viewController_Internal_get_ListViewController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665410);
			ListView.NativeMethodInfoPtr_CreateVirtualizationController_FamAndAssem_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665411);
			ListView.NativeMethodInfoPtr_CreateViewController_FamAndAssem_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665412);
			ListView.NativeMethodInfoPtr_SetViewController_Internal_Void_ListViewController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665413);
			ListView.NativeMethodInfoPtr_OnItemAdded_Private_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665414);
			ListView.NativeMethodInfoPtr_OnItemsRemoved_Private_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665415);
			ListView.NativeMethodInfoPtr_OnItemsSourceSizeChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665416);
			ListView.NativeMethodInfoPtr_get_reorderMode_Public_get_ListViewReorderMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665417);
			ListView.NativeMethodInfoPtr_set_reorderMode_Public_set_Void_ListViewReorderMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665418);
			ListView.NativeMethodInfoPtr_CreateDragger_Internal_Virtual_ListViewDragger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665419);
			ListView.NativeMethodInfoPtr_CreateDragAndDropController_Internal_Virtual_ICollectionDragAndDropController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665420);
			ListView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665421);
			ListView.NativeMethodInfoPtr_PostRefresh_FamAndAssem_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665422);
			ListView.NativeMethodInfoPtr__OnAddClicked_b__35_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView>.NativeClassPtr, 100665424);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00057704 File Offset: 0x00055904
		public ListView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x00057710 File Offset: 0x00055910
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x00057738 File Offset: 0x00055938
		public unsafe bool m_ShowBoundCollectionSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ShowBoundCollectionSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ShowBoundCollectionSize)) = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0005775C File Offset: 0x0005595C
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x00057784 File Offset: 0x00055984
		public unsafe bool m_ShowFoldoutHeader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ShowFoldoutHeader);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ShowFoldoutHeader)) = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x000577A8 File Offset: 0x000559A8
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x000577D1 File Offset: 0x000559D1
		public unsafe string m_HeaderTitle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_HeaderTitle);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_HeaderTitle), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x000577F8 File Offset: 0x000559F8
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0005782C File Offset: 0x00055A2C
		public unsafe Action<IEnumerable<int>> itemsAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_itemsAdded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_itemsAdded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x00057854 File Offset: 0x00055A54
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x00057888 File Offset: 0x00055A88
		public unsafe Action<IEnumerable<int>> itemsRemoved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_itemsRemoved);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_itemsRemoved), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x000578B0 File Offset: 0x00055AB0
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x000578E4 File Offset: 0x00055AE4
		public unsafe Label m_EmptyListLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_EmptyListLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Label>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_EmptyListLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0005790C File Offset: 0x00055B0C
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x00057940 File Offset: 0x00055B40
		public unsafe Foldout m_Foldout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_Foldout);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Foldout>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_Foldout), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x00057968 File Offset: 0x00055B68
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0005799C File Offset: 0x00055B9C
		public unsafe TextField m_ArraySizeField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ArraySizeField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextField>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ArraySizeField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x000579C4 File Offset: 0x00055BC4
		// (set) Token: 0x060011BC RID: 4540 RVA: 0x000579F8 File Offset: 0x00055BF8
		public unsafe VisualElement m_Footer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_Footer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_Footer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00057A20 File Offset: 0x00055C20
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x00057A54 File Offset: 0x00055C54
		public unsafe Button m_AddButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_AddButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Button>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_AddButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x00057A7C File Offset: 0x00055C7C
		// (set) Token: 0x060011C0 RID: 4544 RVA: 0x00057AB0 File Offset: 0x00055CB0
		public unsafe Button m_RemoveButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_RemoveButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Button>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_RemoveButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x00057AD8 File Offset: 0x00055CD8
		// (set) Token: 0x060011C2 RID: 4546 RVA: 0x00057B0C File Offset: 0x00055D0C
		public unsafe Action<IEnumerable<int>> m_ItemAddedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ItemAddedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ItemAddedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x00057B34 File Offset: 0x00055D34
		// (set) Token: 0x060011C4 RID: 4548 RVA: 0x00057B68 File Offset: 0x00055D68
		public unsafe Action<IEnumerable<int>> m_ItemRemovedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ItemRemovedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ItemRemovedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x00057B90 File Offset: 0x00055D90
		// (set) Token: 0x060011C6 RID: 4550 RVA: 0x00057BC4 File Offset: 0x00055DC4
		public unsafe Action m_ItemsSourceSizeChangedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ItemsSourceSizeChangedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ItemsSourceSizeChangedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x00057BEC File Offset: 0x00055DEC
		// (set) Token: 0x060011C8 RID: 4552 RVA: 0x00057C20 File Offset: 0x00055E20
		public unsafe ListViewController m_ListViewController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ListViewController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListViewController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ListViewController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x00057C48 File Offset: 0x00055E48
		// (set) Token: 0x060011CA RID: 4554 RVA: 0x00057C70 File Offset: 0x00055E70
		public unsafe ListViewReorderMode m_ReorderMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ReorderMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.NativeFieldInfoPtr_m_ReorderMode)) = value;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060011CB RID: 4555 RVA: 0x00057C94 File Offset: 0x00055E94
		// (set) Token: 0x060011CC RID: 4556 RVA: 0x00057CB4 File Offset: 0x00055EB4
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x00057CCC File Offset: 0x00055ECC
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x00057CEC File Offset: 0x00055EEC
		public new unsafe static string itemUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_itemUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_itemUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x00057D04 File Offset: 0x00055F04
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x00057D24 File Offset: 0x00055F24
		public unsafe static string emptyLabelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_emptyLabelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_emptyLabelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x00057D3C File Offset: 0x00055F3C
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x00057D5C File Offset: 0x00055F5C
		public unsafe static string reorderableUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_reorderableUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_reorderableUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x00057D74 File Offset: 0x00055F74
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x00057D94 File Offset: 0x00055F94
		public unsafe static string reorderableItemUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_reorderableItemUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_reorderableItemUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x00057DAC File Offset: 0x00055FAC
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x00057DCC File Offset: 0x00055FCC
		public unsafe static string reorderableItemContainerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_reorderableItemContainerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_reorderableItemContainerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x00057DE4 File Offset: 0x00055FE4
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x00057E04 File Offset: 0x00056004
		public unsafe static string reorderableItemHandleUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_reorderableItemHandleUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_reorderableItemHandleUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x00057E1C File Offset: 0x0005601C
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x00057E3C File Offset: 0x0005603C
		public unsafe static string reorderableItemHandleBarUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_reorderableItemHandleBarUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_reorderableItemHandleBarUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x00057E54 File Offset: 0x00056054
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x00057E74 File Offset: 0x00056074
		public unsafe static string footerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_footerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_footerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x00057E8C File Offset: 0x0005608C
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x00057EAC File Offset: 0x000560AC
		public unsafe static string foldoutHeaderUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_foldoutHeaderUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_foldoutHeaderUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x00057EC4 File Offset: 0x000560C4
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x00057EE4 File Offset: 0x000560E4
		public unsafe static string arraySizeFieldUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_arraySizeFieldUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_arraySizeFieldUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x00057EFC File Offset: 0x000560FC
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x00057F1C File Offset: 0x0005611C
		public unsafe static string listViewWithHeaderUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_listViewWithHeaderUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_listViewWithHeaderUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x00057F34 File Offset: 0x00056134
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x00057F54 File Offset: 0x00056154
		public unsafe static string listViewWithFooterUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_listViewWithFooterUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_listViewWithFooterUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00057F6C File Offset: 0x0005616C
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x00057F8C File Offset: 0x0005618C
		public unsafe static string scrollViewWithFooterUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_scrollViewWithFooterUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_scrollViewWithFooterUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x00057FA4 File Offset: 0x000561A4
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x00057FC4 File Offset: 0x000561C4
		public unsafe static string footerAddButtonName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_footerAddButtonName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_footerAddButtonName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00057FDC File Offset: 0x000561DC
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x00057FFC File Offset: 0x000561FC
		public unsafe static string footerRemoveButtonName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListView.NativeFieldInfoPtr_footerRemoveButtonName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListView.NativeFieldInfoPtr_footerRemoveButtonName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x00058019 File Offset: 0x00056219
		public Foldout headerFoldout
		{
			get
			{
				return this.m_Foldout;
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00003789 File Offset: 0x00001989
		public void add_itemsAdded(Action<IEnumerable<int>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_itemsAdded(Action<IEnumerable<int>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00003789 File Offset: 0x00001989
		public void add_itemsRemoved(Action<IEnumerable<int>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_itemsRemoved(Action<IEnumerable<int>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00058021 File Offset: 0x00056221
		public void RemoveItems(List<int> indices)
		{
			this.viewController.RemoveItems(indices);
		}

		// Token: 0x04000C68 RID: 3176
		private static readonly IntPtr NativeFieldInfoPtr_m_ShowBoundCollectionSize;

		// Token: 0x04000C69 RID: 3177
		private static readonly IntPtr NativeFieldInfoPtr_m_ShowFoldoutHeader;

		// Token: 0x04000C6A RID: 3178
		private static readonly IntPtr NativeFieldInfoPtr_m_HeaderTitle;

		// Token: 0x04000C6B RID: 3179
		private static readonly IntPtr NativeFieldInfoPtr_itemsAdded;

		// Token: 0x04000C6C RID: 3180
		private static readonly IntPtr NativeFieldInfoPtr_itemsRemoved;

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeFieldInfoPtr_m_EmptyListLabel;

		// Token: 0x04000C6E RID: 3182
		private static readonly IntPtr NativeFieldInfoPtr_m_Foldout;

		// Token: 0x04000C6F RID: 3183
		private static readonly IntPtr NativeFieldInfoPtr_m_ArraySizeField;

		// Token: 0x04000C70 RID: 3184
		private static readonly IntPtr NativeFieldInfoPtr_m_Footer;

		// Token: 0x04000C71 RID: 3185
		private static readonly IntPtr NativeFieldInfoPtr_m_AddButton;

		// Token: 0x04000C72 RID: 3186
		private static readonly IntPtr NativeFieldInfoPtr_m_RemoveButton;

		// Token: 0x04000C73 RID: 3187
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemAddedCallback;

		// Token: 0x04000C74 RID: 3188
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemRemovedCallback;

		// Token: 0x04000C75 RID: 3189
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemsSourceSizeChangedCallback;

		// Token: 0x04000C76 RID: 3190
		private static readonly IntPtr NativeFieldInfoPtr_m_ListViewController;

		// Token: 0x04000C77 RID: 3191
		private static readonly IntPtr NativeFieldInfoPtr_m_ReorderMode;

		// Token: 0x04000C78 RID: 3192
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000C79 RID: 3193
		private static readonly IntPtr NativeFieldInfoPtr_itemUssClassName;

		// Token: 0x04000C7A RID: 3194
		private static readonly IntPtr NativeFieldInfoPtr_emptyLabelUssClassName;

		// Token: 0x04000C7B RID: 3195
		private static readonly IntPtr NativeFieldInfoPtr_reorderableUssClassName;

		// Token: 0x04000C7C RID: 3196
		private static readonly IntPtr NativeFieldInfoPtr_reorderableItemUssClassName;

		// Token: 0x04000C7D RID: 3197
		private static readonly IntPtr NativeFieldInfoPtr_reorderableItemContainerUssClassName;

		// Token: 0x04000C7E RID: 3198
		private static readonly IntPtr NativeFieldInfoPtr_reorderableItemHandleUssClassName;

		// Token: 0x04000C7F RID: 3199
		private static readonly IntPtr NativeFieldInfoPtr_reorderableItemHandleBarUssClassName;

		// Token: 0x04000C80 RID: 3200
		private static readonly IntPtr NativeFieldInfoPtr_footerUssClassName;

		// Token: 0x04000C81 RID: 3201
		private static readonly IntPtr NativeFieldInfoPtr_foldoutHeaderUssClassName;

		// Token: 0x04000C82 RID: 3202
		private static readonly IntPtr NativeFieldInfoPtr_arraySizeFieldUssClassName;

		// Token: 0x04000C83 RID: 3203
		private static readonly IntPtr NativeFieldInfoPtr_listViewWithHeaderUssClassName;

		// Token: 0x04000C84 RID: 3204
		private static readonly IntPtr NativeFieldInfoPtr_listViewWithFooterUssClassName;

		// Token: 0x04000C85 RID: 3205
		private static readonly IntPtr NativeFieldInfoPtr_scrollViewWithFooterUssClassName;

		// Token: 0x04000C86 RID: 3206
		private static readonly IntPtr NativeFieldInfoPtr_footerAddButtonName;

		// Token: 0x04000C87 RID: 3207
		private static readonly IntPtr NativeFieldInfoPtr_footerRemoveButtonName;

		// Token: 0x04000C88 RID: 3208
		private static readonly IntPtr NativeMethodInfoPtr_get_showBoundCollectionSize_Public_get_Boolean_0;

		// Token: 0x04000C89 RID: 3209
		private static readonly IntPtr NativeMethodInfoPtr_set_showBoundCollectionSize_Public_set_Void_Boolean_0;

		// Token: 0x04000C8A RID: 3210
		private static readonly IntPtr NativeMethodInfoPtr_get_sourceIncludesArraySize_Internal_Virtual_get_Boolean_0;

		// Token: 0x04000C8B RID: 3211
		private static readonly IntPtr NativeMethodInfoPtr_get_showFoldoutHeader_Public_get_Boolean_0;

		// Token: 0x04000C8C RID: 3212
		private static readonly IntPtr NativeMethodInfoPtr_set_showFoldoutHeader_Public_set_Void_Boolean_0;

		// Token: 0x04000C8D RID: 3213
		private static readonly IntPtr NativeMethodInfoPtr_SetupArraySizeField_Private_Void_0;

		// Token: 0x04000C8E RID: 3214
		private static readonly IntPtr NativeMethodInfoPtr_set_headerTitle_Public_set_Void_String_0;

		// Token: 0x04000C8F RID: 3215
		private static readonly IntPtr NativeMethodInfoPtr_get_showAddRemoveFooter_Public_get_Boolean_0;

		// Token: 0x04000C90 RID: 3216
		private static readonly IntPtr NativeMethodInfoPtr_set_showAddRemoveFooter_Public_set_Void_Boolean_0;

		// Token: 0x04000C91 RID: 3217
		private static readonly IntPtr NativeMethodInfoPtr_EnableFooter_Private_Void_Boolean_0;

		// Token: 0x04000C92 RID: 3218
		private static readonly IntPtr NativeMethodInfoPtr_AddItems_Private_Void_Int32_0;

		// Token: 0x04000C93 RID: 3219
		private static readonly IntPtr NativeMethodInfoPtr_OnArraySizeFieldChanged_Private_Void_ChangeEvent_1_String_0;

		// Token: 0x04000C94 RID: 3220
		private static readonly IntPtr NativeMethodInfoPtr_UpdateArraySizeField_Private_Void_0;

		// Token: 0x04000C95 RID: 3221
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEmpty_Private_Void_0;

		// Token: 0x04000C96 RID: 3222
		private static readonly IntPtr NativeMethodInfoPtr_OnAddClicked_Private_Void_0;

		// Token: 0x04000C97 RID: 3223
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoveClicked_Private_Void_0;

		// Token: 0x04000C98 RID: 3224
		private static readonly IntPtr NativeMethodInfoPtr_get_viewController_Internal_get_ListViewController_0;

		// Token: 0x04000C99 RID: 3225
		private static readonly IntPtr NativeMethodInfoPtr_CreateVirtualizationController_FamAndAssem_Virtual_Void_0;

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_CreateViewController_FamAndAssem_Virtual_Void_0;

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_SetViewController_Internal_Void_ListViewController_0;

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeMethodInfoPtr_OnItemAdded_Private_Void_IEnumerable_1_Int32_0;

		// Token: 0x04000C9D RID: 3229
		private static readonly IntPtr NativeMethodInfoPtr_OnItemsRemoved_Private_Void_IEnumerable_1_Int32_0;

		// Token: 0x04000C9E RID: 3230
		private static readonly IntPtr NativeMethodInfoPtr_OnItemsSourceSizeChanged_Private_Void_0;

		// Token: 0x04000C9F RID: 3231
		private static readonly IntPtr NativeMethodInfoPtr_get_reorderMode_Public_get_ListViewReorderMode_0;

		// Token: 0x04000CA0 RID: 3232
		private static readonly IntPtr NativeMethodInfoPtr_set_reorderMode_Public_set_Void_ListViewReorderMode_0;

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeMethodInfoPtr_CreateDragger_Internal_Virtual_ListViewDragger_0;

		// Token: 0x04000CA2 RID: 3234
		private static readonly IntPtr NativeMethodInfoPtr_CreateDragAndDropController_Internal_Virtual_ICollectionDragAndDropController_0;

		// Token: 0x04000CA3 RID: 3235
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeMethodInfoPtr_PostRefresh_FamAndAssem_Virtual_Void_0;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr__OnAddClicked_b__35_0_Private_Void_0;

		// Token: 0x02000158 RID: 344
		public new class UxmlFactory : UxmlFactory<ListView, ListView.UxmlTraits>
		{
			// Token: 0x060011F2 RID: 4594 RVA: 0x00058034 File Offset: 0x00056234
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641067, RefRangeEnd = 641068, XrefRangeStart = 641064, XrefRangeEnd = 641067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListView.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011F3 RID: 4595 RVA: 0x0005807F File Offset: 0x0005627F
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<ListView.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ListView>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListView.UxmlFactory>.NativeClassPtr);
				ListView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView.UxmlFactory>.NativeClassPtr, 100665425);
			}

			// Token: 0x060011F4 RID: 4596 RVA: 0x000580B3 File Offset: 0x000562B3
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CA6 RID: 3238
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000159 RID: 345
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x060011F5 RID: 4597 RVA: 0x000580BC File Offset: 0x000562BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641068, XrefRangeEnd = 641106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011F6 RID: 4598 RVA: 0x00058158 File Offset: 0x00056358
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641106, XrefRangeEnd = 641233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011F7 RID: 4599 RVA: 0x000581A4 File Offset: 0x000563A4
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ListView>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr);
				ListView.UxmlTraits.NativeFieldInfoPtr_m_FixedItemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_FixedItemHeight");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_VirtualizationMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_VirtualizationMethod");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_ShowBorder");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_SelectionType");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_ShowAlternatingRowBackgrounds");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowFoldoutHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_ShowFoldoutHeader");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_HeaderTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_HeaderTitle");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowAddRemoveFooter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_ShowAddRemoveFooter");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_Reorderable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_Reorderable");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_ReorderMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_ReorderMode");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowBoundCollectionSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_ShowBoundCollectionSize");
				ListView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalScrollingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, "m_HorizontalScrollingEnabled");
				ListView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, 100665426);
				ListView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListView.UxmlTraits>.NativeClassPtr, 100665427);
			}

			// Token: 0x060011F8 RID: 4600 RVA: 0x000310C3 File Offset: 0x0002F2C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000548 RID: 1352
			// (get) Token: 0x060011F9 RID: 4601 RVA: 0x000582E8 File Offset: 0x000564E8
			// (set) Token: 0x060011FA RID: 4602 RVA: 0x0005831C File Offset: 0x0005651C
			public unsafe UxmlIntAttributeDescription m_FixedItemHeight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_FixedItemHeight);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_FixedItemHeight), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000549 RID: 1353
			// (get) Token: 0x060011FB RID: 4603 RVA: 0x00058344 File Offset: 0x00056544
			// (set) Token: 0x060011FC RID: 4604 RVA: 0x00058378 File Offset: 0x00056578
			public unsafe UxmlEnumAttributeDescription<CollectionVirtualizationMethod> m_VirtualizationMethod
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_VirtualizationMethod);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<CollectionVirtualizationMethod>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_VirtualizationMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054A RID: 1354
			// (get) Token: 0x060011FD RID: 4605 RVA: 0x000583A0 File Offset: 0x000565A0
			// (set) Token: 0x060011FE RID: 4606 RVA: 0x000583D4 File Offset: 0x000565D4
			public unsafe UxmlBoolAttributeDescription m_ShowBorder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054B RID: 1355
			// (get) Token: 0x060011FF RID: 4607 RVA: 0x000583FC File Offset: 0x000565FC
			// (set) Token: 0x06001200 RID: 4608 RVA: 0x00058430 File Offset: 0x00056630
			public unsafe UxmlEnumAttributeDescription<SelectionType> m_SelectionType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<SelectionType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x06001201 RID: 4609 RVA: 0x00058458 File Offset: 0x00056658
			// (set) Token: 0x06001202 RID: 4610 RVA: 0x0005848C File Offset: 0x0005668C
			public unsafe UxmlEnumAttributeDescription<AlternatingRowBackground> m_ShowAlternatingRowBackgrounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<AlternatingRowBackground>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054D RID: 1357
			// (get) Token: 0x06001203 RID: 4611 RVA: 0x000584B4 File Offset: 0x000566B4
			// (set) Token: 0x06001204 RID: 4612 RVA: 0x000584E8 File Offset: 0x000566E8
			public unsafe UxmlBoolAttributeDescription m_ShowFoldoutHeader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowFoldoutHeader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowFoldoutHeader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x06001205 RID: 4613 RVA: 0x00058510 File Offset: 0x00056710
			// (set) Token: 0x06001206 RID: 4614 RVA: 0x00058544 File Offset: 0x00056744
			public unsafe UxmlStringAttributeDescription m_HeaderTitle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_HeaderTitle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_HeaderTitle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054F RID: 1359
			// (get) Token: 0x06001207 RID: 4615 RVA: 0x0005856C File Offset: 0x0005676C
			// (set) Token: 0x06001208 RID: 4616 RVA: 0x000585A0 File Offset: 0x000567A0
			public unsafe UxmlBoolAttributeDescription m_ShowAddRemoveFooter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowAddRemoveFooter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowAddRemoveFooter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000550 RID: 1360
			// (get) Token: 0x06001209 RID: 4617 RVA: 0x000585C8 File Offset: 0x000567C8
			// (set) Token: 0x0600120A RID: 4618 RVA: 0x000585FC File Offset: 0x000567FC
			public unsafe UxmlBoolAttributeDescription m_Reorderable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_Reorderable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_Reorderable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000551 RID: 1361
			// (get) Token: 0x0600120B RID: 4619 RVA: 0x00058624 File Offset: 0x00056824
			// (set) Token: 0x0600120C RID: 4620 RVA: 0x00058658 File Offset: 0x00056858
			public unsafe UxmlEnumAttributeDescription<ListViewReorderMode> m_ReorderMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ReorderMode);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<ListViewReorderMode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ReorderMode), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000552 RID: 1362
			// (get) Token: 0x0600120D RID: 4621 RVA: 0x00058680 File Offset: 0x00056880
			// (set) Token: 0x0600120E RID: 4622 RVA: 0x000586B4 File Offset: 0x000568B4
			public unsafe UxmlBoolAttributeDescription m_ShowBoundCollectionSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowBoundCollectionSize);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_ShowBoundCollectionSize), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000553 RID: 1363
			// (get) Token: 0x0600120F RID: 4623 RVA: 0x000586DC File Offset: 0x000568DC
			// (set) Token: 0x06001210 RID: 4624 RVA: 0x00058710 File Offset: 0x00056910
			public unsafe UxmlBoolAttributeDescription m_HorizontalScrollingEnabled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalScrollingEnabled);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalScrollingEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000CA7 RID: 3239
			private static readonly IntPtr NativeFieldInfoPtr_m_FixedItemHeight;

			// Token: 0x04000CA8 RID: 3240
			private static readonly IntPtr NativeFieldInfoPtr_m_VirtualizationMethod;

			// Token: 0x04000CA9 RID: 3241
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowBorder;

			// Token: 0x04000CAA RID: 3242
			private static readonly IntPtr NativeFieldInfoPtr_m_SelectionType;

			// Token: 0x04000CAB RID: 3243
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds;

			// Token: 0x04000CAC RID: 3244
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowFoldoutHeader;

			// Token: 0x04000CAD RID: 3245
			private static readonly IntPtr NativeFieldInfoPtr_m_HeaderTitle;

			// Token: 0x04000CAE RID: 3246
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowAddRemoveFooter;

			// Token: 0x04000CAF RID: 3247
			private static readonly IntPtr NativeFieldInfoPtr_m_Reorderable;

			// Token: 0x04000CB0 RID: 3248
			private static readonly IntPtr NativeFieldInfoPtr_m_ReorderMode;

			// Token: 0x04000CB1 RID: 3249
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowBoundCollectionSize;

			// Token: 0x04000CB2 RID: 3250
			private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalScrollingEnabled;

			// Token: 0x04000CB3 RID: 3251
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000CB4 RID: 3252
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200015A RID: 346
			public sealed class <get_uxmlChildElementsDescription>d__13
			{
			}
		}
	}
}
