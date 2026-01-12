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
	// Token: 0x02000020 RID: 32
	public sealed class CoreRegistry : Object
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003D14 File Offset: 0x00001F14
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003D5C File Offset: 0x00001F5C
		public unsafe static CoreRegistry Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159572, XrefRangeEnd = 1159574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159574, XrefRangeEnd = 1159578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreRegistry_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003DA8 File Offset: 0x00001FA8
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003E00 File Offset: 0x00002000
		public unsafe IPackageRegistry PackageRegistry
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_get_PackageRegistry_Internal_get_IPackageRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPackageRegistry>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_set_PackageRegistry_Private_set_Void_IPackageRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003E5C File Offset: 0x0000205C
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003EB4 File Offset: 0x000020B4
		public unsafe IComponentRegistry ComponentRegistry
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_get_ComponentRegistry_Internal_get_IComponentRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComponentRegistry>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_set_ComponentRegistry_Private_set_Void_IComponentRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003F10 File Offset: 0x00002110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159633, RefRangeEnd = 1159634, XrefRangeStart = 1159578, XrefRangeEnd = 1159633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003F5C File Offset: 0x0000215C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1159636, RefRangeEnd = 1159638, XrefRangeStart = 1159634, XrefRangeEnd = 1159636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistration RegisterPackage<TPackage>(TPackage package)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.MethodInfoStoreGeneric_RegisterPackage_Public_CoreRegistration_TPackage_0<TPackage>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return new CoreRegistration(intPtr2);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003FFC File Offset: 0x000021FC
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1159640, RefRangeEnd = 1159658, XrefRangeStart = 1159638, XrefRangeEnd = 1159640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterServiceComponent<TComponent>(TComponent component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TComponent).IsValueType)
				{
					TComponent tcomponent = component;
					intPtr = ((tcomponent is string) ? IL2CPP.ManagedStringToIl2Cpp(tcomponent as string) : IL2CPP.Il2CppObjectBaseToPtr(tcomponent as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref component;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.MethodInfoStoreGeneric_RegisterServiceComponent_Public_Void_TComponent_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004094 File Offset: 0x00002294
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1159660, RefRangeEnd = 1159665, XrefRangeStart = 1159658, XrefRangeEnd = 1159660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TComponent GetServiceComponent<TComponent>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.MethodInfoStoreGeneric_GetServiceComponent_Public_TComponent_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TComponent>(intPtr, false, true);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000040E4 File Offset: 0x000022E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159665, XrefRangeEnd = 1159671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LockPackageRegistration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_LockPackageRegistration_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004128 File Offset: 0x00002328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159671, XrefRangeEnd = 1159677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LockComponentRegistration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistry.NativeMethodInfoPtr_LockComponentRegistration_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000416C File Offset: 0x0000236C
		// Note: this type is marked as 'beforefieldinit'.
		static CoreRegistry()
		{
			Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CoreRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr);
			CoreRegistry.NativeFieldInfoPtr_field_Private_Static_CoreRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, "<Instance>k__BackingField");
			CoreRegistry.NativeFieldInfoPtr_field_Private_IPackageRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, "<PackageRegistry>k__BackingField");
			CoreRegistry.NativeFieldInfoPtr_field_Private_IComponentRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, "<ComponentRegistry>k__BackingField");
			CoreRegistry.NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663338);
			CoreRegistry.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663339);
			CoreRegistry.NativeMethodInfoPtr_get_PackageRegistry_Internal_get_IPackageRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663340);
			CoreRegistry.NativeMethodInfoPtr_set_PackageRegistry_Private_set_Void_IPackageRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663341);
			CoreRegistry.NativeMethodInfoPtr_get_ComponentRegistry_Internal_get_IComponentRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663342);
			CoreRegistry.NativeMethodInfoPtr_set_ComponentRegistry_Private_set_Void_IComponentRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663343);
			CoreRegistry.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663344);
			CoreRegistry.NativeMethodInfoPtr_RegisterPackage_Public_CoreRegistration_TPackage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663345);
			CoreRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Void_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663346);
			CoreRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663347);
			CoreRegistry.NativeMethodInfoPtr_LockPackageRegistration_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663348);
			CoreRegistry.NativeMethodInfoPtr_LockComponentRegistration_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr, 100663349);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002E68 File Offset: 0x00001068
		public CoreRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000042C8 File Offset: 0x000024C8
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000042F3 File Offset: 0x000024F3
		public unsafe static CoreRegistry field_Private_Static_CoreRegistry_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreRegistry.NativeFieldInfoPtr_field_Private_Static_CoreRegistry_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreRegistry.NativeFieldInfoPtr_field_Private_Static_CoreRegistry_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00004308 File Offset: 0x00002508
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000433C File Offset: 0x0000253C
		public unsafe IPackageRegistry field_Private_IPackageRegistry_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistry.NativeFieldInfoPtr_field_Private_IPackageRegistry_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPackageRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistry.NativeFieldInfoPtr_field_Private_IPackageRegistry_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004364 File Offset: 0x00002564
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00004398 File Offset: 0x00002598
		public unsafe IComponentRegistry field_Private_IComponentRegistry_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistry.NativeFieldInfoPtr_field_Private_IComponentRegistry_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IComponentRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistry.NativeFieldInfoPtr_field_Private_IComponentRegistry_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_CoreRegistry_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IPackageRegistry_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IComponentRegistry_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreRegistry_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreRegistry_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_get_PackageRegistry_Internal_get_IPackageRegistry_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_set_PackageRegistry_Private_set_Void_IPackageRegistry_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_get_ComponentRegistry_Internal_get_IComponentRegistry_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_set_ComponentRegistry_Private_set_Void_IComponentRegistry_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPackage_Public_CoreRegistration_TPackage_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_RegisterServiceComponent_Public_Void_TComponent_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_GetServiceComponent_Public_TComponent_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_LockPackageRegistration_Internal_Void_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_LockComponentRegistration_Internal_Void_0;

		// Token: 0x02000021 RID: 33
		private sealed class MethodInfoStoreGeneric_RegisterPackage_Public_CoreRegistration_TPackage_0<TPackage>
		{
			// Token: 0x04000048 RID: 72
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreRegistry.NativeMethodInfoPtr_RegisterPackage_Public_CoreRegistration_TPackage_0, Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPackage>.NativeClassPtr)) }))));
		}

		// Token: 0x02000022 RID: 34
		private sealed class MethodInfoStoreGeneric_RegisterServiceComponent_Public_Void_TComponent_0<TComponent>
		{
			// Token: 0x04000049 RID: 73
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Void_TComponent_0, Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000023 RID: 35
		private sealed class MethodInfoStoreGeneric_GetServiceComponent_Public_TComponent_0<TComponent>
		{
			// Token: 0x0400004A RID: 74
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_TComponent_0, Il2CppClassPointerStore<CoreRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
