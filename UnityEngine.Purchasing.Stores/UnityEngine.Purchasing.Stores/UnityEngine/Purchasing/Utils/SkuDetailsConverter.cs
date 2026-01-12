using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing.Utils
{
	// Token: 0x020000EB RID: 235
	public class SkuDetailsConverter : Object
	{
		// Token: 0x06000884 RID: 2180 RVA: 0x00027EDC File Offset: 0x000260DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069826, XrefRangeEnd = 1069839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<ProductDescription> ConvertOnQuerySkuDetailsResponse(IEnumerable<AndroidJavaObject> skus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsConverter.NativeMethodInfoPtr_ConvertOnQuerySkuDetailsResponse_Public_Virtual_Final_New_List_1_ProductDescription_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr3) : null;
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00027F4C File Offset: 0x0002614C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069839, XrefRangeEnd = 1069846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProductDescription ToProductDescription(AndroidJavaObject skusDetails)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skusDetails);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsConverter.NativeMethodInfoPtr_ToProductDescription_Private_Static_ProductDescription_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductDescription>(intPtr3) : null;
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00027FAC File Offset: 0x000261AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1069947, RefRangeEnd = 1069948, XrefRangeStart = 1069846, XrefRangeEnd = 1069947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProductDescription BuildProductDescription(IAndroidJavaObjectWrapper skuDetails)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skuDetails);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsConverter.NativeMethodInfoPtr_BuildProductDescription_Internal_Static_ProductDescription_IAndroidJavaObjectWrapper_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductDescription>(intPtr3) : null;
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0002800C File Offset: 0x0002620C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SkuDetailsConverter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsConverter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00028058 File Offset: 0x00026258
		// Note: this type is marked as 'beforefieldinit'.
		static SkuDetailsConverter()
		{
			Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Utils", "SkuDetailsConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr);
			SkuDetailsConverter.NativeMethodInfoPtr_ConvertOnQuerySkuDetailsResponse_Public_Virtual_Final_New_List_1_ProductDescription_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr, 100664122);
			SkuDetailsConverter.NativeMethodInfoPtr_ToProductDescription_Private_Static_ProductDescription_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr, 100664123);
			SkuDetailsConverter.NativeMethodInfoPtr_BuildProductDescription_Internal_Static_ProductDescription_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr, 100664124);
			SkuDetailsConverter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsConverter>.NativeClassPtr, 100664125);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00002510 File Offset: 0x00000710
		public SkuDetailsConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_ConvertOnQuerySkuDetailsResponse_Public_Virtual_Final_New_List_1_ProductDescription_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_ToProductDescription_Private_Static_ProductDescription_AndroidJavaObject_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_BuildProductDescription_Internal_Static_ProductDescription_IAndroidJavaObjectWrapper_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
