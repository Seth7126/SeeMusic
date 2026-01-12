using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200001C RID: 28
	public sealed class CoreRegistration : ValueType
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00003940 File Offset: 0x00001B40
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560081, XrefRangeEnd = 560105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistration(IPackageRegistry registry, int packageHash)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packageHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistration.NativeMethodInfoPtr__ctor_Internal_Void_IPackageRegistry_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000039BC File Offset: 0x00001BBC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1159560, RefRangeEnd = 1159572, XrefRangeStart = 1159559, XrefRangeEnd = 1159560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistration DependsOn<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistration.MethodInfoStoreGeneric_DependsOn_Public_CoreRegistration_0<T>.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CoreRegistration(intPtr);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003A0C File Offset: 0x00001C0C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1159560, RefRangeEnd = 1159572, XrefRangeStart = 1159560, XrefRangeEnd = 1159572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistration OptionallyDependsOn<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistration.MethodInfoStoreGeneric_OptionallyDependsOn_Public_CoreRegistration_0<T>.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CoreRegistration(intPtr);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003A5C File Offset: 0x00001C5C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1159560, RefRangeEnd = 1159572, XrefRangeStart = 1159560, XrefRangeEnd = 1159572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistration ProvidesComponent<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistration.MethodInfoStoreGeneric_ProvidesComponent_Public_CoreRegistration_0<T>.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CoreRegistration(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003AAC File Offset: 0x00001CAC
		// Note: this type is marked as 'beforefieldinit'.
		static CoreRegistration()
		{
			Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CoreRegistration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr);
			CoreRegistration.NativeFieldInfoPtr_m_Registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr, "m_Registry");
			CoreRegistration.NativeFieldInfoPtr_m_PackageHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr, "m_PackageHash");
			CoreRegistration.NativeMethodInfoPtr__ctor_Internal_Void_IPackageRegistry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr, 100663334);
			CoreRegistration.NativeMethodInfoPtr_DependsOn_Public_CoreRegistration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr, 100663335);
			CoreRegistration.NativeMethodInfoPtr_OptionallyDependsOn_Public_CoreRegistration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr, 100663336);
			CoreRegistration.NativeMethodInfoPtr_ProvidesComponent_Public_CoreRegistration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr, 100663337);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003B54 File Offset: 0x00001D54
		public CoreRegistration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003B5D File Offset: 0x00001D5D
		public CoreRegistration()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr))
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003B70 File Offset: 0x00001D70
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003BA4 File Offset: 0x00001DA4
		public unsafe IPackageRegistry m_Registry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistration.NativeFieldInfoPtr_m_Registry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPackageRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistration.NativeFieldInfoPtr_m_Registry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003BCC File Offset: 0x00001DCC
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public unsafe int m_PackageHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistration.NativeFieldInfoPtr_m_PackageHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistration.NativeFieldInfoPtr_m_PackageHash)) = value;
			}
		}

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_m_Registry;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_m_PackageHash;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IPackageRegistry_Int32_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_DependsOn_Public_CoreRegistration_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_OptionallyDependsOn_Public_CoreRegistration_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_ProvidesComponent_Public_CoreRegistration_0;

		// Token: 0x0200001D RID: 29
		private sealed class MethodInfoStoreGeneric_DependsOn_Public_CoreRegistration_0<T>
		{
			// Token: 0x04000036 RID: 54
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreRegistration.NativeMethodInfoPtr_DependsOn_Public_CoreRegistration_0, Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001E RID: 30
		private sealed class MethodInfoStoreGeneric_OptionallyDependsOn_Public_CoreRegistration_0<T>
		{
			// Token: 0x04000037 RID: 55
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreRegistration.NativeMethodInfoPtr_OptionallyDependsOn_Public_CoreRegistration_0, Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001F RID: 31
		private sealed class MethodInfoStoreGeneric_ProvidesComponent_Public_CoreRegistration_0<T>
		{
			// Token: 0x04000038 RID: 56
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreRegistration.NativeMethodInfoPtr_ProvidesComponent_Public_CoreRegistration_0, Il2CppClassPointerStore<CoreRegistration>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
