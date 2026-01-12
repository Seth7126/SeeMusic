using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200008D RID: 141
	public class NativeStoreProvider : Object
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x00019E58 File Offset: 0x00018058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066783, XrefRangeEnd = 1066784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref store;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeStoreProvider.NativeMethodInfoPtr_GetAndroidStore_Public_Virtual_Final_New_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<INativeStore>(intPtr3) : null;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00019F08 File Offset: 0x00018108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066863, RefRangeEnd = 1066864, XrefRangeStart = 1066784, XrefRangeEnd = 1066863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe INativeStore GetAndroidStoreHelper(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref store;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeStoreProvider.NativeMethodInfoPtr_GetAndroidStoreHelper_Private_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<INativeStore>(intPtr3) : null;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00019FB8 File Offset: 0x000181B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066864, XrefRangeEnd = 1066871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual INativeAppleStore GetStorekit(IUnityCallback callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeStoreProvider.NativeMethodInfoPtr_GetStorekit_Public_Virtual_Final_New_INativeAppleStore_IUnityCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<INativeAppleStore>(intPtr3) : null;
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001A028 File Offset: 0x00018228
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeStoreProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeStoreProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001A074 File Offset: 0x00018274
		// Note: this type is marked as 'beforefieldinit'.
		static NativeStoreProvider()
		{
			Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "NativeStoreProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr);
			NativeStoreProvider.NativeMethodInfoPtr_GetAndroidStore_Public_Virtual_Final_New_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr, 100663799);
			NativeStoreProvider.NativeMethodInfoPtr_GetAndroidStoreHelper_Private_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr, 100663800);
			NativeStoreProvider.NativeMethodInfoPtr_GetStorekit_Public_Virtual_Final_New_INativeAppleStore_IUnityCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr, 100663801);
			NativeStoreProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeStoreProvider>.NativeClassPtr, 100663802);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00002510 File Offset: 0x00000710
		public NativeStoreProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_GetAndroidStore_Public_Virtual_Final_New_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_GetAndroidStoreHelper_Private_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_GetStorekit_Public_Virtual_Final_New_INativeAppleStore_IUnityCallback_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
