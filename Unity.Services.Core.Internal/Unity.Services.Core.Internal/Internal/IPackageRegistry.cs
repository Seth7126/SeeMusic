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
	// Token: 0x02000034 RID: 52
	public class IPackageRegistry : Il2CppObjectBase
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006784 File Offset: 0x00004984
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000067E8 File Offset: 0x000049E8
		public unsafe virtual DependencyTree Tree
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPackageRegistry.NativeMethodInfoPtr_get_Tree_Public_Abstract_Virtual_New_get_DependencyTree_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPackageRegistry.NativeMethodInfoPtr_set_Tree_Public_Abstract_Virtual_New_set_Void_DependencyTree_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000684C File Offset: 0x00004A4C
		[CallerCount(0)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPackageRegistry.MethodInfoStoreGeneric_RegisterPackage_Public_Abstract_Virtual_New_CoreRegistration_TPackage_0<TPackage>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return new CoreRegistration(intPtr2);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000068F8 File Offset: 0x00004AF8
		[CallerCount(0)]
		public unsafe virtual void RegisterDependency<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPackageRegistry.MethodInfoStoreGeneric_RegisterDependency_Public_Abstract_Virtual_New_Void_Int32_0<TComponent>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006958 File Offset: 0x00004B58
		[CallerCount(0)]
		public unsafe virtual void RegisterOptionalDependency<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPackageRegistry.MethodInfoStoreGeneric_RegisterOptionalDependency_Public_Abstract_Virtual_New_Void_Int32_0<TComponent>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000069B8 File Offset: 0x00004BB8
		[CallerCount(0)]
		public unsafe virtual void RegisterProvision<TComponent>(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPackageRegistry.MethodInfoStoreGeneric_RegisterProvision_Public_Abstract_Virtual_New_Void_Int32_0<TComponent>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006A18 File Offset: 0x00004C18
		// Note: this type is marked as 'beforefieldinit'.
		static IPackageRegistry()
		{
			Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "IPackageRegistry");
			IPackageRegistry.NativeMethodInfoPtr_get_Tree_Public_Abstract_Virtual_New_get_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr, 100663390);
			IPackageRegistry.NativeMethodInfoPtr_set_Tree_Public_Abstract_Virtual_New_set_Void_DependencyTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr, 100663391);
			IPackageRegistry.NativeMethodInfoPtr_RegisterPackage_Public_Abstract_Virtual_New_CoreRegistration_TPackage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr, 100663392);
			IPackageRegistry.NativeMethodInfoPtr_RegisterDependency_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr, 100663393);
			IPackageRegistry.NativeMethodInfoPtr_RegisterOptionalDependency_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr, 100663394);
			IPackageRegistry.NativeMethodInfoPtr_RegisterProvision_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr, 100663395);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000206B File Offset: 0x0000026B
		public IPackageRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_get_Tree_Public_Abstract_Virtual_New_get_DependencyTree_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_set_Tree_Public_Abstract_Virtual_New_set_Void_DependencyTree_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPackage_Public_Abstract_Virtual_New_CoreRegistration_TPackage_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDependency_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOptionalDependency_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_RegisterProvision_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x02000035 RID: 53
		private sealed class MethodInfoStoreGeneric_RegisterPackage_Public_Abstract_Virtual_New_CoreRegistration_TPackage_0<TPackage>
		{
			// Token: 0x0400009A RID: 154
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IPackageRegistry.NativeMethodInfoPtr_RegisterPackage_Public_Abstract_Virtual_New_CoreRegistration_TPackage_0, Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPackage>.NativeClassPtr)) }))));
		}

		// Token: 0x02000036 RID: 54
		private sealed class MethodInfoStoreGeneric_RegisterDependency_Public_Abstract_Virtual_New_Void_Int32_0<TComponent>
		{
			// Token: 0x0400009B RID: 155
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IPackageRegistry.NativeMethodInfoPtr_RegisterDependency_Public_Abstract_Virtual_New_Void_Int32_0, Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000037 RID: 55
		private sealed class MethodInfoStoreGeneric_RegisterOptionalDependency_Public_Abstract_Virtual_New_Void_Int32_0<TComponent>
		{
			// Token: 0x0400009C RID: 156
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IPackageRegistry.NativeMethodInfoPtr_RegisterOptionalDependency_Public_Abstract_Virtual_New_Void_Int32_0, Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000038 RID: 56
		private sealed class MethodInfoStoreGeneric_RegisterProvision_Public_Abstract_Virtual_New_Void_Int32_0<TComponent>
		{
			// Token: 0x0400009D RID: 157
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IPackageRegistry.NativeMethodInfoPtr_RegisterProvision_Public_Abstract_Virtual_New_Void_Int32_0, Il2CppClassPointerStore<IPackageRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
