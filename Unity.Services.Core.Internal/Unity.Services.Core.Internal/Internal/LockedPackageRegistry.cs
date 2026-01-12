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
	// Token: 0x02000039 RID: 57
	public class LockedPackageRegistry : Object
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006C08 File Offset: 0x00004E08
		public unsafe IPackageRegistry Registry
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.NativeMethodInfoPtr_get_Registry_Internal_get_IPackageRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPackageRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006C60 File Offset: 0x00004E60
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockedPackageRegistry(IPackageRegistry registryToLock)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registryToLock);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.NativeMethodInfoPtr__ctor_Public_Void_IPackageRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00006CC4 File Offset: 0x00004EC4
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00006D1C File Offset: 0x00004F1C
		public unsafe virtual DependencyTree Tree
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160323, XrefRangeEnd = 1160327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.NativeMethodInfoPtr_get_Tree_Public_Virtual_Final_New_get_DependencyTree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160327, XrefRangeEnd = 1160331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.NativeMethodInfoPtr_set_Tree_Public_Virtual_Final_New_set_Void_DependencyTree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006D78 File Offset: 0x00004F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160331, XrefRangeEnd = 1160338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.MethodInfoStoreGeneric_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0<TPackage>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return new CoreRegistration(intPtr2);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006E18 File Offset: 0x00005018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160338, XrefRangeEnd = 1160345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterDependency<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.MethodInfoStoreGeneric_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006E6C File Offset: 0x0000506C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160345, XrefRangeEnd = 1160352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterOptionalDependency<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.MethodInfoStoreGeneric_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006EC0 File Offset: 0x000050C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160352, XrefRangeEnd = 1160359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterProvision<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedPackageRegistry.MethodInfoStoreGeneric_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006F14 File Offset: 0x00005114
		// Note: this type is marked as 'beforefieldinit'.
		static LockedPackageRegistry()
		{
			Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "LockedPackageRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr);
			LockedPackageRegistry.NativeFieldInfoPtr_field_Private_IPackageRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, "<Registry>k__BackingField");
			LockedPackageRegistry.NativeMethodInfoPtr_get_Registry_Internal_get_IPackageRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663396);
			LockedPackageRegistry.NativeMethodInfoPtr__ctor_Public_Void_IPackageRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663397);
			LockedPackageRegistry.NativeMethodInfoPtr_get_Tree_Public_Virtual_Final_New_get_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663398);
			LockedPackageRegistry.NativeMethodInfoPtr_set_Tree_Public_Virtual_Final_New_set_Void_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663399);
			LockedPackageRegistry.NativeMethodInfoPtr_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663400);
			LockedPackageRegistry.NativeMethodInfoPtr_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663401);
			LockedPackageRegistry.NativeMethodInfoPtr_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663402);
			LockedPackageRegistry.NativeMethodInfoPtr_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr, 100663403);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002E68 File Offset: 0x00001068
		public LockedPackageRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00006FF8 File Offset: 0x000051F8
		// (set) Token: 0x0600011B RID: 283 RVA: 0x0000702C File Offset: 0x0000522C
		public unsafe IPackageRegistry field_Private_IPackageRegistry_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockedPackageRegistry.NativeFieldInfoPtr_field_Private_IPackageRegistry_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPackageRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockedPackageRegistry.NativeFieldInfoPtr_field_Private_IPackageRegistry_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IPackageRegistry_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_get_Registry_Internal_get_IPackageRegistry_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IPackageRegistry_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_get_Tree_Public_Virtual_Final_New_get_DependencyTree_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_set_Tree_Public_Virtual_Final_New_set_Void_DependencyTree_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x0200003A RID: 58
		private sealed class MethodInfoStoreGeneric_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0<TPackage>
		{
			// Token: 0x040000A7 RID: 167
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LockedPackageRegistry.NativeMethodInfoPtr_RegisterPackage_Public_Virtual_Final_New_CoreRegistration_TPackage_0, Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPackage>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003B RID: 59
		private sealed class MethodInfoStoreGeneric_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>
		{
			// Token: 0x040000A8 RID: 168
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LockedPackageRegistry.NativeMethodInfoPtr_RegisterDependency_Public_Virtual_Final_New_Void_Int32_0, Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003C RID: 60
		private sealed class MethodInfoStoreGeneric_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0<TComponent>
		{
			// Token: 0x040000A9 RID: 169
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LockedPackageRegistry.NativeMethodInfoPtr_RegisterOptionalDependency_Public_Virtual_Final_New_Void_Int32_0, Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003D RID: 61
		private sealed class MethodInfoStoreGeneric_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0<TComponent>
		{
			// Token: 0x040000AA RID: 170
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LockedPackageRegistry.NativeMethodInfoPtr_RegisterProvision_Public_Virtual_Final_New_Void_Int32_0, Il2CppClassPointerStore<LockedPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
