using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000096 RID: 150
	public class UIFakeStore : FakeStore
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x0001B0E0 File Offset: 0x000192E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067108, XrefRangeEnd = 1067109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIFakeStore()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001B12C File Offset: 0x0001932C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067109, XrefRangeEnd = 1067187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool StartUI<T>(Object model, FakeStore.DialogType dialogType, Action<bool, T> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dialogType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIFakeStore.MethodInfoStoreGeneric_StartUI_Protected_Virtual_Boolean_Object_DialogType_Action_2_Boolean_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001B1CC File Offset: 0x000193CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067198, RefRangeEnd = 1067199, XrefRangeStart = 1067187, XrefRangeEnd = 1067198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartUI(string queryText, string okayButtonText, string cancelButtonText, List<string> options, Action<bool, int> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(queryText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(okayButtonText);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cancelButtonText);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_StartUI_Private_Boolean_String_String_String_List_1_String_Action_2_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001B294 File Offset: 0x00019494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067252, RefRangeEnd = 1067253, XrefRangeStart = 1067199, XrefRangeEnd = 1067252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InstantiateDialog()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_InstantiateDialog_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001B2D8 File Offset: 0x000194D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067253, XrefRangeEnd = 1067285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIFakeStoreWindow GetOrCreateFakeStoreWindow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_GetOrCreateFakeStoreWindow_Private_UIFakeStoreWindow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UIFakeStoreWindow>(intPtr3) : null;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001B330 File Offset: 0x00019530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067285, XrefRangeEnd = 1067296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLifeCycleNotifierAndSetDestroyCallback(GameObject gameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_AddLifeCycleNotifierAndSetDestroyCallback_Private_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001B38C File Offset: 0x0001958C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067326, RefRangeEnd = 1067327, XrefRangeStart = 1067296, XrefRangeEnd = 1067326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureEventSystemCreated(Transform rootTransform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootTransform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_EnsureEventSystemCreated_Private_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001B3E8 File Offset: 0x000195E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067370, RefRangeEnd = 1067371, XrefRangeStart = 1067327, XrefRangeEnd = 1067370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureDialogWindow(UIFakeStoreWindow dialogWindow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dialogWindow);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_ConfigureDialogWindow_Private_Void_UIFakeStoreWindow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001B444 File Offset: 0x00019644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067371, XrefRangeEnd = 1067392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureDialogWindowCallbacks(UIFakeStoreWindow dialogWindow, bool assignCancelCallback, bool assignDropDownCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dialogWindow);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assignCancelCallback;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assignDropDownCallback;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_ConfigureDialogWindowCallbacks_Private_Void_UIFakeStoreWindow_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001B4C4 File Offset: 0x000196C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067392, XrefRangeEnd = 1067419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateEventSystem(Transform rootTransform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootTransform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_CreateEventSystem_Private_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001B520 File Offset: 0x00019720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067425, RefRangeEnd = 1067426, XrefRangeStart = 1067419, XrefRangeEnd = 1067425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreatePurchaseQuestion(ProductDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_CreatePurchaseQuestion_Private_String_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001B584 File Offset: 0x00019784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067466, RefRangeEnd = 1067467, XrefRangeStart = 1067426, XrefRangeEnd = 1067466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateRetrieveProductsQuestion(ReadOnlyCollection<ProductDefinition> definitions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(definitions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_CreateRetrieveProductsQuestion_Private_String_ReadOnlyCollection_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001B5E8 File Offset: 0x000197E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067467, XrefRangeEnd = 1067473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OkayButtonClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_OkayButtonClicked_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001B62C File Offset: 0x0001982C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067473, XrefRangeEnd = 1067479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelButtonClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_CancelButtonClicked_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001B670 File Offset: 0x00019870
		[CallerCount(0)]
		public unsafe void DropdownValueChanged(int selectedItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selectedItem;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_DropdownValueChanged_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001B6C4 File Offset: 0x000198C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1067487, RefRangeEnd = 1067489, XrefRangeStart = 1067479, XrefRangeEnd = 1067487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseDialog()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_CloseDialog_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001B708 File Offset: 0x00019908
		[CallerCount(0)]
		public unsafe bool IsShowingDialog()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr_IsShowingDialog_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001B758 File Offset: 0x00019958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067489, XrefRangeEnd = 1067490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _AddLifeCycleNotifierAndSetDestroyCallback_b__14_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.NativeMethodInfoPtr__AddLifeCycleNotifierAndSetDestroyCallback_b__14_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001B79C File Offset: 0x0001999C
		// Note: this type is marked as 'beforefieldinit'.
		static UIFakeStore()
		{
			Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UIFakeStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr);
			UIFakeStore.NativeFieldInfoPtr_m_CurrentDialog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, "m_CurrentDialog");
			UIFakeStore.NativeFieldInfoPtr_m_LastSelectedDropdownIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, "m_LastSelectedDropdownIndex");
			UIFakeStore.NativeFieldInfoPtr_m_UIFakeStoreWindowObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, "m_UIFakeStoreWindowObject");
			UIFakeStore.NativeFieldInfoPtr_m_EventSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, "m_EventSystem");
			UIFakeStore.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663821);
			UIFakeStore.NativeMethodInfoPtr_StartUI_Protected_Virtual_Boolean_Object_DialogType_Action_2_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663822);
			UIFakeStore.NativeMethodInfoPtr_StartUI_Private_Boolean_String_String_String_List_1_String_Action_2_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663823);
			UIFakeStore.NativeMethodInfoPtr_InstantiateDialog_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663824);
			UIFakeStore.NativeMethodInfoPtr_GetOrCreateFakeStoreWindow_Private_UIFakeStoreWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663825);
			UIFakeStore.NativeMethodInfoPtr_AddLifeCycleNotifierAndSetDestroyCallback_Private_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663826);
			UIFakeStore.NativeMethodInfoPtr_EnsureEventSystemCreated_Private_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663827);
			UIFakeStore.NativeMethodInfoPtr_ConfigureDialogWindow_Private_Void_UIFakeStoreWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663828);
			UIFakeStore.NativeMethodInfoPtr_ConfigureDialogWindowCallbacks_Private_Void_UIFakeStoreWindow_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663829);
			UIFakeStore.NativeMethodInfoPtr_CreateEventSystem_Private_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663830);
			UIFakeStore.NativeMethodInfoPtr_CreatePurchaseQuestion_Private_String_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663831);
			UIFakeStore.NativeMethodInfoPtr_CreateRetrieveProductsQuestion_Private_String_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663832);
			UIFakeStore.NativeMethodInfoPtr_OkayButtonClicked_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663833);
			UIFakeStore.NativeMethodInfoPtr_CancelButtonClicked_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663834);
			UIFakeStore.NativeMethodInfoPtr_DropdownValueChanged_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663835);
			UIFakeStore.NativeMethodInfoPtr_CloseDialog_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663836);
			UIFakeStore.NativeMethodInfoPtr_IsShowingDialog_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663837);
			UIFakeStore.NativeMethodInfoPtr__AddLifeCycleNotifierAndSetDestroyCallback_b__14_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, 100663838);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001B984 File Offset: 0x00019B84
		public UIFakeStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001B990 File Offset: 0x00019B90
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0001B9C4 File Offset: 0x00019BC4
		public unsafe DialogRequest m_CurrentDialog
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_CurrentDialog);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DialogRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_CurrentDialog), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001B9EC File Offset: 0x00019BEC
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001BA14 File Offset: 0x00019C14
		public unsafe int m_LastSelectedDropdownIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_LastSelectedDropdownIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_LastSelectedDropdownIndex)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001BA38 File Offset: 0x00019C38
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001BA6C File Offset: 0x00019C6C
		public unsafe GameObject m_UIFakeStoreWindowObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_UIFakeStoreWindowObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_UIFakeStoreWindowObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001BA94 File Offset: 0x00019C94
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0001BAC8 File Offset: 0x00019CC8
		public unsafe GameObject m_EventSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_EventSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.NativeFieldInfoPtr_m_EventSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentDialog;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr_m_LastSelectedDropdownIndex;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr_m_UIFakeStoreWindowObject;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr_m_EventSystem;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_StartUI_Protected_Virtual_Boolean_Object_DialogType_Action_2_Boolean_T_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_StartUI_Private_Boolean_String_String_String_List_1_String_Action_2_Boolean_Int32_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateDialog_Private_Void_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateFakeStoreWindow_Private_UIFakeStoreWindow_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_AddLifeCycleNotifierAndSetDestroyCallback_Private_Void_GameObject_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_EnsureEventSystemCreated_Private_Void_Transform_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureDialogWindow_Private_Void_UIFakeStoreWindow_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureDialogWindowCallbacks_Private_Void_UIFakeStoreWindow_Boolean_Boolean_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_CreateEventSystem_Private_Void_Transform_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_CreatePurchaseQuestion_Private_String_ProductDefinition_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_CreateRetrieveProductsQuestion_Private_String_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_OkayButtonClicked_Private_Void_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_CancelButtonClicked_Private_Void_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_DropdownValueChanged_Private_Void_Int32_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_CloseDialog_Private_Void_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_IsShowingDialog_Public_Boolean_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr__AddLifeCycleNotifierAndSetDestroyCallback_b__14_0_Private_Void_0;

		// Token: 0x02000097 RID: 151
		[ObfuscatedName("UnityEngine.Purchasing.UIFakeStore/<>c__DisplayClass10_0`1")]
		public sealed class __c__DisplayClass10_0<T> : Object
		{
			// Token: 0x060005BB RID: 1467 RVA: 0x0001BAF0 File Offset: 0x00019CF0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIFakeStore.__c__DisplayClass10_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.__c__DisplayClass10_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x0001BB3C File Offset: 0x00019D3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067103, XrefRangeEnd = 1067108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _StartUI_b__0(bool result, int codeValue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref codeValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.__c__DisplayClass10_0<T>.NativeMethodInfoPtr__StartUI_b__0_Internal_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x0001BBA4 File Offset: 0x00019DA4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<UIFakeStore.__c__DisplayClass10_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, "<>c__DisplayClass10_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIFakeStore.__c__DisplayClass10_0<T>>.NativeClassPtr);
				UIFakeStore.__c__DisplayClass10_0<T>.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore.__c__DisplayClass10_0<T>>.NativeClassPtr, "callback");
				UIFakeStore.__c__DisplayClass10_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore.__c__DisplayClass10_0<T>>.NativeClassPtr, 100663839);
				UIFakeStore.__c__DisplayClass10_0<T>.NativeMethodInfoPtr__StartUI_b__0_Internal_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore.__c__DisplayClass10_0<T>>.NativeClassPtr, 100663840);
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x00002510 File Offset: 0x00000710
			public __c__DisplayClass10_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x060005BF RID: 1471 RVA: 0x0001BC48 File Offset: 0x00019E48
			// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001BC7C File Offset: 0x00019E7C
			public unsafe Action<bool, T> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.__c__DisplayClass10_0<T>.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStore.__c__DisplayClass10_0<T>.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000379 RID: 889
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x0400037A RID: 890
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400037B RID: 891
			private static readonly IntPtr NativeMethodInfoPtr__StartUI_b__0_Internal_Void_Boolean_Int32_0;
		}

		// Token: 0x02000098 RID: 152
		[ObfuscatedName("UnityEngine.Purchasing.UIFakeStore/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique : Object
		{
			// Token: 0x060005C1 RID: 1473 RVA: 0x0001BCA4 File Offset: 0x00019EA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C2 RID: 1474 RVA: 0x0001BCF0 File Offset: 0x00019EF0
			[CallerCount(0)]
			public unsafe string _CreateRetrieveProductsQuestion_b__20_0(ProductDefinition pid)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pid);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__CreateRetrieveProductsQuestion_b__20_0_Internal_String_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x0001BD54 File Offset: 0x00019F54
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique()
			{
				Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr);
				UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, "<>9");
				UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, "<>9__20_0");
				UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, 100663842);
				UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__CreateRetrieveProductsQuestion_b__20_0_Internal_String_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, 100663843);
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001BDD0 File Offset: 0x00019FD0
			// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0001BDFB File Offset: 0x00019FFB
			public unsafe static UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001BE10 File Offset: 0x0001A010
			// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0001BE3B File Offset: 0x0001A03B
			public unsafe static Func<ProductDefinition, string> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIFakeStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400037C RID: 892
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400037D RID: 893
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x0400037E RID: 894
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400037F RID: 895
			private static readonly IntPtr NativeMethodInfoPtr__CreateRetrieveProductsQuestion_b__20_0_Internal_String_ProductDefinition_0;
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_StartUI_Protected_Virtual_Boolean_Object_DialogType_Action_2_Boolean_T_0<T>
		{
			// Token: 0x04000380 RID: 896
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UIFakeStore.NativeMethodInfoPtr_StartUI_Protected_Virtual_Boolean_Object_DialogType_Action_2_Boolean_T_0, Il2CppClassPointerStore<UIFakeStore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
