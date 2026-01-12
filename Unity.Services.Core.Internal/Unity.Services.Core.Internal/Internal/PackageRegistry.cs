using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200003E RID: 62
	public class PackageRegistry : Object
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000071A4 File Offset: 0x000053A4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000071FC File Offset: 0x000053FC
		public unsafe virtual DependencyTree Tree
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.NativeMethodInfoPtr_get_Tree_Public_Virtual_Final_New_get_DependencyTree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.NativeMethodInfoPtr_set_Tree_Public_Virtual_Final_New_set_Void_DependencyTree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00007258 File Offset: 0x00005458
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PackageRegistry(DependencyTree tree)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000072BC File Offset: 0x000054BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160359, XrefRangeEnd = 1160376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual CoreRegistration RegisterPackage<TPackage>(TPackage package)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TPackage).IsValueType)
				{
					TPackage tpackage = package;
					intPtr = ((tpackage is string) ? IL2CPP.ManagedStringToIl2Cpp(tpackage as string) : IL2CPP.Il2CppObjectBaseToPtr(tpackage as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref package;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.MethodInfoStoreGeneric_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0<TPackage>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return new CoreRegistration(intPtr2);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000735C File Offset: 0x0000555C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160376, XrefRangeEnd = 1160389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterDependency<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.MethodInfoStoreGeneric_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000073B0 File Offset: 0x000055B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160389, XrefRangeEnd = 1160401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterOptionalDependency<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.MethodInfoStoreGeneric_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007404 File Offset: 0x00005604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160401, XrefRangeEnd = 1160409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterProvision<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.MethodInfoStoreGeneric_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007458 File Offset: 0x00005658
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1160417, RefRangeEnd = 1160419, XrefRangeStart = 1160409, XrefRangeEnd = 1160417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddComponentDependencyToPackage(int componentTypeHash, int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref componentTypeHash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packageTypeHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageRegistry.NativeMethodInfoPtr_AddComponentDependencyToPackage_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000074C0 File Offset: 0x000056C0
		// Note: this type is marked as 'beforefieldinit'.
		static PackageRegistry()
		{
			Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "PackageRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr);
			PackageRegistry.NativeFieldInfoPtr_field_Private_DependencyTree_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, "<Tree>k__BackingField");
			PackageRegistry.NativeMethodInfoPtr_get_Tree_Public_Virtual_Final_New_get_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663404);
			PackageRegistry.NativeMethodInfoPtr_set_Tree_Public_Virtual_Final_New_set_Void_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663405);
			PackageRegistry.NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663406);
			PackageRegistry.NativeMethodInfoPtr_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663407);
			PackageRegistry.NativeMethodInfoPtr_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663408);
			PackageRegistry.NativeMethodInfoPtr_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663409);
			PackageRegistry.NativeMethodInfoPtr_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663410);
			PackageRegistry.NativeMethodInfoPtr_AddComponentDependencyToPackage_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr, 100663411);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002E68 File Offset: 0x00001068
		public PackageRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000075A4 File Offset: 0x000057A4
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000075D8 File Offset: 0x000057D8
		public unsafe DependencyTree field_Private_DependencyTree_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackageRegistry.NativeFieldInfoPtr_field_Private_DependencyTree_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackageRegistry.NativeFieldInfoPtr_field_Private_DependencyTree_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DependencyTree_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_get_Tree_Public_Virtual_Final_New_get_DependencyTree_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_set_Tree_Public_Virtual_Final_New_set_Void_DependencyTree_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_AddComponentDependencyToPackage_Private_Void_Int32_Int32_0;

		// Token: 0x0200003F RID: 63
		private sealed class MethodInfoStoreGeneric_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0<TPackage>
		{
			// Token: 0x040000B4 RID: 180
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PackageRegistry.NativeMethodInfoPtr_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0, Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPackage>.NativeClassPtr)) }))));
		}

		// Token: 0x02000040 RID: 64
		private sealed class MethodInfoStoreGeneric_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>
		{
			// Token: 0x040000B5 RID: 181
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PackageRegistry.NativeMethodInfoPtr_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0, Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000041 RID: 65
		private sealed class MethodInfoStoreGeneric_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>
		{
			// Token: 0x040000B6 RID: 182
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PackageRegistry.NativeMethodInfoPtr_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0, Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000042 RID: 66
		private sealed class MethodInfoStoreGeneric_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0<TComponent>
		{
			// Token: 0x040000B7 RID: 183
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PackageRegistry.NativeMethodInfoPtr_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0, Il2CppClassPointerStore<PackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
