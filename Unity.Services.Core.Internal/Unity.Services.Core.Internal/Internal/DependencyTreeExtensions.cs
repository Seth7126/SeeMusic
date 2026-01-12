using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200002A RID: 42
	public static class DependencyTreeExtensions : Object
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000564C File Offset: 0x0000384C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1159996, RefRangeEnd = 1159998, XrefRangeStart = 1159897, XrefRangeEnd = 1159996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToJson(this DependencyTree tree, ICollection<int> order = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(order);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeExtensions.NativeMethodInfoPtr_ToJson_Internal_Static_String_DependencyTree_ICollection_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000056B8 File Offset: 0x000038B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160001, RefRangeEnd = 1160002, XrefRangeStart = 1159998, XrefRangeEnd = 1160001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOptional(this DependencyTree tree, int componentTypeHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref componentTypeHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeExtensions.NativeMethodInfoPtr_IsOptional_Internal_Static_Boolean_DependencyTree_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005724 File Offset: 0x00003924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160002, XrefRangeEnd = 1160006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsProvided(this DependencyTree tree, int componentTypeHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref componentTypeHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeExtensions.NativeMethodInfoPtr_IsProvided_Internal_Static_Boolean_DependencyTree_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005790 File Offset: 0x00003990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1160122, RefRangeEnd = 1160124, XrefRangeStart = 1160006, XrefRangeEnd = 1160122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JObject GetPackageJObject(DependencyTree tree, int packageHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packageHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeExtensions.NativeMethodInfoPtr_GetPackageJObject_Private_Static_JObject_DependencyTree_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JObject>(intPtr3) : null;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005804 File Offset: 0x00003A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160185, RefRangeEnd = 1160186, XrefRangeStart = 1160124, XrefRangeEnd = 1160185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JObject GetComponentJObject(DependencyTree tree, int componentHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref componentHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeExtensions.NativeMethodInfoPtr_GetComponentJObject_Private_Static_JObject_DependencyTree_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JObject>(intPtr3) : null;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005878 File Offset: 0x00003A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160186, XrefRangeEnd = 1160191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetComponentIdentifier(IServiceComponent component)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeExtensions.NativeMethodInfoPtr_GetComponentIdentifier_Private_Static_String_IServiceComponent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000058CC File Offset: 0x00003ACC
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyTreeExtensions()
		{
			Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DependencyTreeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr);
			DependencyTreeExtensions.NativeMethodInfoPtr_ToJson_Internal_Static_String_DependencyTree_ICollection_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr, 100663364);
			DependencyTreeExtensions.NativeMethodInfoPtr_IsOptional_Internal_Static_Boolean_DependencyTree_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr, 100663365);
			DependencyTreeExtensions.NativeMethodInfoPtr_IsProvided_Internal_Static_Boolean_DependencyTree_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr, 100663366);
			DependencyTreeExtensions.NativeMethodInfoPtr_GetPackageJObject_Private_Static_JObject_DependencyTree_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr, 100663367);
			DependencyTreeExtensions.NativeMethodInfoPtr_GetComponentJObject_Private_Static_JObject_DependencyTree_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr, 100663368);
			DependencyTreeExtensions.NativeMethodInfoPtr_GetComponentIdentifier_Private_Static_String_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeExtensions>.NativeClassPtr, 100663369);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00002E68 File Offset: 0x00001068
		public DependencyTreeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_ToJson_Internal_Static_String_DependencyTree_ICollection_1_Int32_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_IsOptional_Internal_Static_Boolean_DependencyTree_Int32_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_IsProvided_Internal_Static_Boolean_DependencyTree_Int32_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_GetPackageJObject_Private_Static_JObject_DependencyTree_Int32_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentJObject_Private_Static_JObject_DependencyTree_Int32_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentIdentifier_Private_Static_String_IServiceComponent_0;
	}
}
