using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200001F RID: 31
	public class IGoogleCachedQuerySkuDetailsService : Il2CppObjectBase
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00006FBC File Offset: 0x000051BC
		[CallerCount(0)]
		public unsafe virtual IEnumerable<AndroidJavaObject> GetCachedQueriedSkus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Abstract_Virtual_New_IEnumerable_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007020 File Offset: 0x00005220
		[CallerCount(0)]
		public unsafe virtual IEnumerable<AndroidJavaObject> GetCachedQueriedSkus(IEnumerable<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Abstract_Virtual_New_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00007098 File Offset: 0x00005298
		[CallerCount(0)]
		public unsafe virtual bool Contains(ProductDefinition products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_Contains_Public_Abstract_Virtual_New_Boolean_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000710C File Offset: 0x0000530C
		[CallerCount(0)]
		public unsafe virtual void AddCachedQueriedSkus(IEnumerable<AndroidJavaObject> queriedSkus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(queriedSkus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_AddCachedQueriedSkus_Public_Abstract_Virtual_New_Void_IEnumerable_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007170 File Offset: 0x00005370
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleCachedQuerySkuDetailsService()
		{
			Il2CppClassPointerStore<IGoogleCachedQuerySkuDetailsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IGoogleCachedQuerySkuDetailsService");
			IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Abstract_Virtual_New_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663392);
			IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Abstract_Virtual_New_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663393);
			IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_Contains_Public_Abstract_Virtual_New_Boolean_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663394);
			IGoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_AddCachedQueriedSkus_Public_Abstract_Virtual_New_Void_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663395);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleCachedQuerySkuDetailsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Abstract_Virtual_New_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Abstract_Virtual_New_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Abstract_Virtual_New_Boolean_ProductDefinition_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_AddCachedQueriedSkus_Public_Abstract_Virtual_New_Void_IEnumerable_1_AndroidJavaObject_0;
	}
}
