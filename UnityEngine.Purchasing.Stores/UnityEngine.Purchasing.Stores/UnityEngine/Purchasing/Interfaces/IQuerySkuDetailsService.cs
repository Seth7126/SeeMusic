using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000DF RID: 223
	public class IQuerySkuDetailsService : Il2CppObjectBase
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x00026F8C File Offset: 0x0002518C
		[CallerCount(0)]
		public unsafe virtual void QueryAsyncSku(ProductDefinition product, Action<List<AndroidJavaObject>> onSkuDetailsResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IQuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Abstract_Virtual_New_Void_ProductDefinition_Action_1_List_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00027008 File Offset: 0x00025208
		[CallerCount(0)]
		public unsafe virtual void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onSkuDetailsResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IQuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Abstract_Virtual_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00027084 File Offset: 0x00025284
		// Note: this type is marked as 'beforefieldinit'.
		static IQuerySkuDetailsService()
		{
			Il2CppClassPointerStore<IQuerySkuDetailsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IQuerySkuDetailsService");
			IQuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Abstract_Virtual_New_Void_ProductDefinition_Action_1_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IQuerySkuDetailsService>.NativeClassPtr, 100664101);
			IQuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Abstract_Virtual_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IQuerySkuDetailsService>.NativeClassPtr, 100664102);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000026D3 File Offset: 0x000008D3
		public IQuerySkuDetailsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_QueryAsyncSku_Public_Abstract_Virtual_New_Void_ProductDefinition_Action_1_List_1_AndroidJavaObject_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_QueryAsyncSku_Public_Abstract_Virtual_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_0;
	}
}
