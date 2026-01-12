using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000009 RID: 9
	public class CodelessIAPStoreListener : Object
	{
		// Token: 0x0600003F RID: 63 RVA: 0x000032F4 File Offset: 0x000014F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176875, XrefRangeEnd = 1176880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeCodelessPurchasingOnLoad()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_InitializeCodelessPurchasingOnLoad_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003328 File Offset: 0x00001528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1176907, RefRangeEnd = 1176908, XrefRangeStart = 1176880, XrefRangeEnd = 1176907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializePurchasing()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_InitializePurchasing_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000335C File Offset: 0x0000155C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176908, XrefRangeEnd = 1176909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetStoreConfiguration<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.MethodInfoStoreGeneric_GetStoreConfiguration_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000033AC File Offset: 0x000015AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1176911, RefRangeEnd = 1176912, XrefRangeStart = 1176909, XrefRangeEnd = 1176911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetStoreExtensions<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.MethodInfoStoreGeneric_GetStoreExtensions_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000033FC File Offset: 0x000015FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176912, XrefRangeEnd = 1176937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodelessIAPStoreListener()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003448 File Offset: 0x00001648
		public unsafe static CodelessIAPStoreListener Instance
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1176941, RefRangeEnd = 1176942, XrefRangeStart = 1176937, XrefRangeEnd = 1176941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_get_Instance_Public_Static_get_CodelessIAPStoreListener_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CodelessIAPStoreListener>(intPtr3) : null;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003490 File Offset: 0x00001690
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1176947, RefRangeEnd = 1176967, XrefRangeStart = 1176942, XrefRangeEnd = 1176947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateCodelessIAPStoreListenerInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_CreateCodelessIAPStoreListenerInstance_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000034C4 File Offset: 0x000016C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176967, XrefRangeEnd = 1176986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task AutoInitializeUnityGamingServicesIfEnabled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_AutoInitializeUnityGamingServicesIfEnabled_Private_Static_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000350C File Offset: 0x0000170C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176986, XrefRangeEnd = 1176990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldAutoInitUgs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_ShouldAutoInitUgs_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003550 File Offset: 0x00001750
		public unsafe IStoreController StoreController
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_get_StoreController_Public_get_IStoreController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStoreController>(intPtr3) : null;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000035A8 File Offset: 0x000017A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177003, RefRangeEnd = 1177004, XrefRangeStart = 1176990, XrefRangeEnd = 1177003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasProductInCatalog(string productID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_HasProductInCatalog_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003610 File Offset: 0x00001810
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1177018, RefRangeEnd = 1177020, XrefRangeStart = 1177004, XrefRangeEnd = 1177018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Product GetProduct(string productID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_GetProduct_Public_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003680 File Offset: 0x00001880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177020, XrefRangeEnd = 1177024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddButton(IAPButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_AddButton_Public_Void_IAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000036DC File Offset: 0x000018DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177024, XrefRangeEnd = 1177028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddButton(CodelessIAPButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_AddButton_Public_Void_CodelessIAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003738 File Offset: 0x00001938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177028, XrefRangeEnd = 1177032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveButton(IAPButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_RemoveButton_Public_Void_IAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003794 File Offset: 0x00001994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177032, XrefRangeEnd = 1177036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveButton(CodelessIAPButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_RemoveButton_Public_Void_CodelessIAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000037F0 File Offset: 0x000019F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177036, XrefRangeEnd = 1177040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddListener(IAPListener listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_AddListener_Public_Void_IAPListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000384C File Offset: 0x00001A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177040, XrefRangeEnd = 1177044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveListener(IAPListener listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_RemoveListener_Public_Void_IAPListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000038A8 File Offset: 0x00001AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177044, XrefRangeEnd = 1177055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitiatePurchase(string productID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_InitiatePurchase_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003904 File Offset: 0x00001B04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177125, RefRangeEnd = 1177126, XrefRangeStart = 1177055, XrefRangeEnd = 1177125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendPurchaseFailedEventsToAllButtons(string productID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productID);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_SendPurchaseFailedEventsToAllButtons_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003960 File Offset: 0x00001B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177126, XrefRangeEnd = 1177152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_OnInitialized_Public_Virtual_Final_New_Void_IStoreController_IExtensionProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000039D4 File Offset: 0x00001BD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177180, RefRangeEnd = 1177181, XrefRangeStart = 1177152, XrefRangeEnd = 1177180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleOnInitForAllButtons()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_HandleOnInitForAllButtons_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003A18 File Offset: 0x00001C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177181, XrefRangeEnd = 1177194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnInitializeFailed(InitializationFailureReason error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003A6C File Offset: 0x00001C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177194, XrefRangeEnd = 1177209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnInitializeFailed(InitializationFailureReason error, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003AD8 File Offset: 0x00001CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177209, XrefRangeEnd = 1177293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_ProcessPurchase_Public_Virtual_Final_New_PurchaseProcessingResult_PurchaseEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003B40 File Offset: 0x00001D40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177363, RefRangeEnd = 1177364, XrefRangeStart = 1177293, XrefRangeEnd = 1177363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003BAC File Offset: 0x00001DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177364, XrefRangeEnd = 1177417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(Product product, PurchaseFailureDescription description)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(description);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003C20 File Offset: 0x00001E20
		// Note: this type is marked as 'beforefieldinit'.
		static CodelessIAPStoreListener()
		{
			Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Codeless.dll", "UnityEngine.Purchasing", "CodelessIAPStoreListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr);
			CodelessIAPStoreListener.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "instance");
			CodelessIAPStoreListener.NativeFieldInfoPtr_activeButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "activeButtons");
			CodelessIAPStoreListener.NativeFieldInfoPtr_activeCodelessButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "activeCodelessButtons");
			CodelessIAPStoreListener.NativeFieldInfoPtr_activeListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "activeListeners");
			CodelessIAPStoreListener.NativeFieldInfoPtr_unityPurchasingInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "unityPurchasingInitialized");
			CodelessIAPStoreListener.NativeFieldInfoPtr_controller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "controller");
			CodelessIAPStoreListener.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "extensions");
			CodelessIAPStoreListener.NativeFieldInfoPtr_m_Builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "m_Builder");
			CodelessIAPStoreListener.NativeFieldInfoPtr_catalog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "catalog");
			CodelessIAPStoreListener.NativeFieldInfoPtr_initializationComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "initializationComplete");
			CodelessIAPStoreListener.NativeMethodInfoPtr_InitializeCodelessPurchasingOnLoad_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663331);
			CodelessIAPStoreListener.NativeMethodInfoPtr_InitializePurchasing_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663332);
			CodelessIAPStoreListener.NativeMethodInfoPtr_GetStoreConfiguration_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663333);
			CodelessIAPStoreListener.NativeMethodInfoPtr_GetStoreExtensions_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663334);
			CodelessIAPStoreListener.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663335);
			CodelessIAPStoreListener.NativeMethodInfoPtr_get_Instance_Public_Static_get_CodelessIAPStoreListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663336);
			CodelessIAPStoreListener.NativeMethodInfoPtr_CreateCodelessIAPStoreListenerInstance_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663337);
			CodelessIAPStoreListener.NativeMethodInfoPtr_AutoInitializeUnityGamingServicesIfEnabled_Private_Static_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663338);
			CodelessIAPStoreListener.NativeMethodInfoPtr_ShouldAutoInitUgs_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663339);
			CodelessIAPStoreListener.NativeMethodInfoPtr_get_StoreController_Public_get_IStoreController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663340);
			CodelessIAPStoreListener.NativeMethodInfoPtr_HasProductInCatalog_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663341);
			CodelessIAPStoreListener.NativeMethodInfoPtr_GetProduct_Public_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663342);
			CodelessIAPStoreListener.NativeMethodInfoPtr_AddButton_Public_Void_IAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663343);
			CodelessIAPStoreListener.NativeMethodInfoPtr_AddButton_Public_Void_CodelessIAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663344);
			CodelessIAPStoreListener.NativeMethodInfoPtr_RemoveButton_Public_Void_IAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663345);
			CodelessIAPStoreListener.NativeMethodInfoPtr_RemoveButton_Public_Void_CodelessIAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663346);
			CodelessIAPStoreListener.NativeMethodInfoPtr_AddListener_Public_Void_IAPListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663347);
			CodelessIAPStoreListener.NativeMethodInfoPtr_RemoveListener_Public_Void_IAPListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663348);
			CodelessIAPStoreListener.NativeMethodInfoPtr_InitiatePurchase_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663349);
			CodelessIAPStoreListener.NativeMethodInfoPtr_SendPurchaseFailedEventsToAllButtons_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663350);
			CodelessIAPStoreListener.NativeMethodInfoPtr_OnInitialized_Public_Virtual_Final_New_Void_IStoreController_IExtensionProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663351);
			CodelessIAPStoreListener.NativeMethodInfoPtr_HandleOnInitForAllButtons_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663352);
			CodelessIAPStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663353);
			CodelessIAPStoreListener.NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663354);
			CodelessIAPStoreListener.NativeMethodInfoPtr_ProcessPurchase_Public_Virtual_Final_New_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663355);
			CodelessIAPStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663356);
			CodelessIAPStoreListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, 100663357);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003F34 File Offset: 0x00002134
		public CodelessIAPStoreListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003F40 File Offset: 0x00002140
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003F6B File Offset: 0x0000216B
		public unsafe static CodelessIAPStoreListener instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CodelessIAPStoreListener.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodelessIAPStoreListener>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodelessIAPStoreListener.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00003F80 File Offset: 0x00002180
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003FB4 File Offset: 0x000021B4
		public unsafe List<IAPButton> activeButtons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_activeButtons);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IAPButton>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_activeButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003FDC File Offset: 0x000021DC
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00004010 File Offset: 0x00002210
		public unsafe List<CodelessIAPButton> activeCodelessButtons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_activeCodelessButtons);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CodelessIAPButton>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_activeCodelessButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00004038 File Offset: 0x00002238
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000406C File Offset: 0x0000226C
		public unsafe List<IAPListener> activeListeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_activeListeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IAPListener>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_activeListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00004094 File Offset: 0x00002294
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000040B2 File Offset: 0x000022B2
		public unsafe static bool unityPurchasingInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CodelessIAPStoreListener.NativeFieldInfoPtr_unityPurchasingInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodelessIAPStoreListener.NativeFieldInfoPtr_unityPurchasingInitialized, (void*)(&value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000040C4 File Offset: 0x000022C4
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000040F8 File Offset: 0x000022F8
		public unsafe IStoreController controller
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_controller);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_controller), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004120 File Offset: 0x00002320
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00004154 File Offset: 0x00002354
		public unsafe IExtensionProvider extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExtensionProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000417C File Offset: 0x0000237C
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000041B0 File Offset: 0x000023B0
		public unsafe ConfigurationBuilder m_Builder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_m_Builder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfigurationBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_m_Builder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000041D8 File Offset: 0x000023D8
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000420C File Offset: 0x0000240C
		public unsafe ProductCatalog catalog
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_catalog);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductCatalog>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.NativeFieldInfoPtr_catalog), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004234 File Offset: 0x00002434
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00004252 File Offset: 0x00002452
		public unsafe static bool initializationComplete
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CodelessIAPStoreListener.NativeFieldInfoPtr_initializationComplete, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodelessIAPStoreListener.NativeFieldInfoPtr_initializationComplete, (void*)(&value));
			}
		}

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_activeButtons;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_activeCodelessButtons;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_activeListeners;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_unityPurchasingInitialized;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_controller;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_extensions;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_m_Builder;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_catalog;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_initializationComplete;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_InitializeCodelessPurchasingOnLoad_Private_Static_Void_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_InitializePurchasing_Private_Static_Void_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_GetStoreConfiguration_Public_T_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_GetStoreExtensions_Public_T_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_CodelessIAPStoreListener_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_CreateCodelessIAPStoreListenerInstance_Private_Static_Void_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_AutoInitializeUnityGamingServicesIfEnabled_Private_Static_Task_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_ShouldAutoInitUgs_Private_Static_Boolean_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_get_StoreController_Public_get_IStoreController_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_HasProductInCatalog_Public_Boolean_String_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_GetProduct_Public_Product_String_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_AddButton_Public_Void_IAPButton_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_AddButton_Public_Void_CodelessIAPButton_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_RemoveButton_Public_Void_IAPButton_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_RemoveButton_Public_Void_CodelessIAPButton_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_AddListener_Public_Void_IAPListener_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_RemoveListener_Public_Void_IAPListener_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_InitiatePurchase_Public_Void_String_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_SendPurchaseFailedEventsToAllButtons_Private_Void_String_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialized_Public_Virtual_Final_New_Void_IStoreController_IExtensionProvider_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_HandleOnInitForAllButtons_Private_Void_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_Virtual_Final_New_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureReason_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0;

		// Token: 0x0200000A RID: 10
		[ObfuscatedName("UnityEngine.Purchasing.CodelessIAPStoreListener/<CreateCodelessIAPStoreListenerInstance>d__17")]
		public sealed class _CreateCodelessIAPStoreListenerInstance_d__17 : ValueType
		{
			// Token: 0x06000070 RID: 112 RVA: 0x00004264 File Offset: 0x00002464
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176813, XrefRangeEnd = 1176871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000071 RID: 113 RVA: 0x000042AC File Offset: 0x000024AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000072 RID: 114 RVA: 0x0000430C File Offset: 0x0000250C
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateCodelessIAPStoreListenerInstance_d__17()
			{
				Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "<CreateCodelessIAPStoreListenerInstance>d__17");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr);
				CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr, "<>1__state");
				CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr, "<>t__builder");
				CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr, "<>u__1");
				CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr, 100663358);
				CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr, 100663359);
			}

			// Token: 0x06000073 RID: 115 RVA: 0x0000439B File Offset: 0x0000259B
			public _CreateCodelessIAPStoreListenerInstance_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000074 RID: 116 RVA: 0x000043A4 File Offset: 0x000025A4
			public _CreateCodelessIAPStoreListenerInstance_d__17()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17>.NativeClassPtr))
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000075 RID: 117 RVA: 0x000043B8 File Offset: 0x000025B8
			// (set) Token: 0x06000076 RID: 118 RVA: 0x000043E0 File Offset: 0x000025E0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000077 RID: 119 RVA: 0x00004404 File Offset: 0x00002604
			// (set) Token: 0x06000078 RID: 120 RVA: 0x00004436 File Offset: 0x00002636
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000079 RID: 121 RVA: 0x0000446C File Offset: 0x0000266C
			// (set) Token: 0x0600007A RID: 122 RVA: 0x0000449E File Offset: 0x0000269E
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener._CreateCodelessIAPStoreListenerInstance_d__17.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000B RID: 11
		[ObfuscatedName("UnityEngine.Purchasing.CodelessIAPStoreListener/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique : Object
		{
			// Token: 0x0600007B RID: 123 RVA: 0x000044D4 File Offset: 0x000026D4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00004520 File Offset: 0x00002720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SendPurchaseFailedEventsToAllButtons_b__0(IAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__SendPurchaseFailedEventsToAllButtons_b__0_Internal_Boolean_IAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00004588 File Offset: 0x00002788
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SendPurchaseFailedEventsToAllButtons_b__1(CodelessIAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__SendPurchaseFailedEventsToAllButtons_b__1_Internal_Boolean_CodelessIAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600007E RID: 126 RVA: 0x000045F0 File Offset: 0x000027F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique()
			{
				Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr_productID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr, "productID");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr, "<>9__0");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr, "<>9__1");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr, 100663360);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__SendPurchaseFailedEventsToAllButtons_b__0_Internal_Boolean_IAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr, 100663361);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__SendPurchaseFailedEventsToAllButtons_b__1_Internal_Boolean_CodelessIAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique>.NativeClassPtr, 100663362);
			}

			// Token: 0x0600007F RID: 127 RVA: 0x00003F34 File Offset: 0x00002134
			public ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000080 RID: 128 RVA: 0x00004694 File Offset: 0x00002894
			// (set) Token: 0x06000081 RID: 129 RVA: 0x000046BD File Offset: 0x000028BD
			public unsafe string productID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr_productID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr_productID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000082 RID: 130 RVA: 0x000046E4 File Offset: 0x000028E4
			// (set) Token: 0x06000083 RID: 131 RVA: 0x00004718 File Offset: 0x00002918
			public unsafe Func<IAPButton, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAPButton, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000084 RID: 132 RVA: 0x00004740 File Offset: 0x00002940
			// (set) Token: 0x06000085 RID: 133 RVA: 0x00004774 File Offset: 0x00002974
			public unsafe Func<CodelessIAPButton, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CodelessIAPButton, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedStprFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeFieldInfoPtr_productID;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeMethodInfoPtr__SendPurchaseFailedEventsToAllButtons_b__0_Internal_Boolean_IAPButton_0;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeMethodInfoPtr__SendPurchaseFailedEventsToAllButtons_b__1_Internal_Boolean_CodelessIAPButton_0;
		}

		// Token: 0x0200000C RID: 12
		[ObfuscatedName("UnityEngine.Purchasing.CodelessIAPStoreListener/<>c__DisplayClass36_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique : Object
		{
			// Token: 0x06000086 RID: 134 RVA: 0x0000479C File Offset: 0x0000299C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000087 RID: 135 RVA: 0x000047E8 File Offset: 0x000029E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176871, XrefRangeEnd = 1176873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ProcessPurchase_b__0(IAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ProcessPurchase_b__0_Internal_Boolean_IAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00004850 File Offset: 0x00002A50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ProcessPurchase_b__1(CodelessIAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ProcessPurchase_b__1_Internal_Boolean_CodelessIAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000089 RID: 137 RVA: 0x000048B8 File Offset: 0x00002AB8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique()
			{
				Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "<>c__DisplayClass36_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr_e = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr, "e");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr, "<>9__0");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr, "<>9__1");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr, 100663363);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ProcessPurchase_b__0_Internal_Boolean_IAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr, 100663364);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeMethodInfoPtr__ProcessPurchase_b__1_Internal_Boolean_CodelessIAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique>.NativeClassPtr, 100663365);
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00003F34 File Offset: 0x00002134
			public ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600008B RID: 139 RVA: 0x0000495C File Offset: 0x00002B5C
			// (set) Token: 0x0600008C RID: 140 RVA: 0x00004990 File Offset: 0x00002B90
			public unsafe PurchaseEventArgs e
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr_e);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PurchaseEventArgs>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr_e), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600008D RID: 141 RVA: 0x000049B8 File Offset: 0x00002BB8
			// (set) Token: 0x0600008E RID: 142 RVA: 0x000049EC File Offset: 0x00002BEC
			public unsafe Func<IAPButton, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAPButton, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600008F RID: 143 RVA: 0x00004A14 File Offset: 0x00002C14
			// (set) Token: 0x06000090 RID: 144 RVA: 0x00004A48 File Offset: 0x00002C48
			public unsafe Func<CodelessIAPButton, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CodelessIAPButton, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPueFu2IABoCoFu2BoUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeFieldInfoPtr_e;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeMethodInfoPtr__ProcessPurchase_b__0_Internal_Boolean_IAPButton_0;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeMethodInfoPtr__ProcessPurchase_b__1_Internal_Boolean_CodelessIAPButton_0;
		}

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("UnityEngine.Purchasing.CodelessIAPStoreListener/<>c__DisplayClass37_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique : Object
		{
			// Token: 0x06000091 RID: 145 RVA: 0x00004A70 File Offset: 0x00002C70
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000092 RID: 146 RVA: 0x00004ABC File Offset: 0x00002CBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176873, XrefRangeEnd = 1176875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _OnPurchaseFailed_b__1(IAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__1_Internal_Boolean_IAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000093 RID: 147 RVA: 0x00004B24 File Offset: 0x00002D24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _OnPurchaseFailed_b__0(CodelessIAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Boolean_CodelessIAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000094 RID: 148 RVA: 0x00004B8C File Offset: 0x00002D8C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique()
			{
				Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "<>c__DisplayClass37_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr, "product");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr, "<>9__1");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr, 100663366);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__1_Internal_Boolean_IAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr, 100663367);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Boolean_CodelessIAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique>.NativeClassPtr, 100663368);
			}

			// Token: 0x06000095 RID: 149 RVA: 0x00003F34 File Offset: 0x00002134
			public ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000096 RID: 150 RVA: 0x00004C1C File Offset: 0x00002E1C
			// (set) Token: 0x06000097 RID: 151 RVA: 0x00004C50 File Offset: 0x00002E50
			public unsafe Product product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000098 RID: 152 RVA: 0x00004C78 File Offset: 0x00002E78
			// (set) Token: 0x06000099 RID: 153 RVA: 0x00004CAC File Offset: 0x00002EAC
			public unsafe Func<IAPButton, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAPButton, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2IABoUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeMethodInfoPtr__OnPurchaseFailed_b__1_Internal_Boolean_IAPButton_0;

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Boolean_CodelessIAPButton_0;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("UnityEngine.Purchasing.CodelessIAPStoreListener/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique : Object
		{
			// Token: 0x0600009A RID: 154 RVA: 0x00004CD4 File Offset: 0x00002ED4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600009B RID: 155 RVA: 0x00004D20 File Offset: 0x00002F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _OnPurchaseFailed_b__0(CodelessIAPButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Boolean_CodelessIAPButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600009C RID: 156 RVA: 0x00004D88 File Offset: 0x00002F88
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique()
			{
				Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr, "product");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr, "<>9__0");
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr, 100663369);
				CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Boolean_CodelessIAPButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique>.NativeClassPtr, 100663370);
			}

			// Token: 0x0600009D RID: 157 RVA: 0x00003F34 File Offset: 0x00002134
			public ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x0600009E RID: 158 RVA: 0x00004E04 File Offset: 0x00003004
			// (set) Token: 0x0600009F RID: 159 RVA: 0x00004E38 File Offset: 0x00003038
			public unsafe Product product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004E60 File Offset: 0x00003060
			// (set) Token: 0x060000A1 RID: 161 RVA: 0x00004E94 File Offset: 0x00003094
			public unsafe Func<CodelessIAPButton, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CodelessIAPButton, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPStoreListener.ObjectCompilerGeneratedNPrivateSealedPrprFu2CoBoUnique.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000069 RID: 105
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Boolean_CodelessIAPButton_0;
		}

		// Token: 0x0200000F RID: 15
		private sealed class MethodInfoStoreGeneric_GetStoreConfiguration_Public_T_0<T>
		{
			// Token: 0x0400006D RID: 109
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CodelessIAPStoreListener.NativeMethodInfoPtr_GetStoreConfiguration_Public_T_0, Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000010 RID: 16
		private sealed class MethodInfoStoreGeneric_GetStoreExtensions_Public_T_0<T>
		{
			// Token: 0x0400006E RID: 110
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CodelessIAPStoreListener.NativeMethodInfoPtr_GetStoreExtensions_Public_T_0, Il2CppClassPointerStore<CodelessIAPStoreListener>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
