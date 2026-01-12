using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000019 RID: 25
	public class LockedComponentRegistry : Object
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003594 File Offset: 0x00001794
		public unsafe IComponentRegistry Registry
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedComponentRegistry.NativeMethodInfoPtr_get_Registry_Internal_get_IComponentRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComponentRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000035EC File Offset: 0x000017EC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockedComponentRegistry(IComponentRegistry registryToLock)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registryToLock);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedComponentRegistry.NativeMethodInfoPtr__ctor_Public_Void_IComponentRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003650 File Offset: 0x00001850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159543, XrefRangeEnd = 1159550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterServiceComponent<TComponent>(TComponent component)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LockedComponentRegistry.MethodInfoStoreGeneric_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000036E8 File Offset: 0x000018E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159550, XrefRangeEnd = 1159552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TComponent GetServiceComponent<TComponent>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedComponentRegistry.MethodInfoStoreGeneric_GetServiceComponent_Public_Virtual_Final_New_TComponent_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TComponent>(intPtr, false, true);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003738 File Offset: 0x00001938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159552, XrefRangeEnd = 1159559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetProvidedComponents(IDictionary<int, IServiceComponent> componentTypeHashToInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentTypeHashToInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockedComponentRegistry.NativeMethodInfoPtr_ResetProvidedComponents_Public_Virtual_Final_New_Void_IDictionary_2_Int32_IServiceComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003794 File Offset: 0x00001994
		// Note: this type is marked as 'beforefieldinit'.
		static LockedComponentRegistry()
		{
			Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "LockedComponentRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr);
			LockedComponentRegistry.NativeFieldInfoPtr_field_Private_IComponentRegistry_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr, "<Registry>k__BackingField");
			LockedComponentRegistry.NativeMethodInfoPtr_get_Registry_Internal_get_IComponentRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr, 100663329);
			LockedComponentRegistry.NativeMethodInfoPtr__ctor_Public_Void_IComponentRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr, 100663330);
			LockedComponentRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr, 100663331);
			LockedComponentRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_Virtual_Final_New_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr, 100663332);
			LockedComponentRegistry.NativeMethodInfoPtr_ResetProvidedComponents_Public_Virtual_Final_New_Void_IDictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr, 100663333);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002E68 File Offset: 0x00001068
		public LockedComponentRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000383C File Offset: 0x00001A3C
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00003870 File Offset: 0x00001A70
		public unsafe IComponentRegistry field_Private_IComponentRegistry_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockedComponentRegistry.NativeFieldInfoPtr_field_Private_IComponentRegistry_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IComponentRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockedComponentRegistry.NativeFieldInfoPtr_field_Private_IComponentRegistry_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IComponentRegistry_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_get_Registry_Internal_get_IComponentRegistry_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IComponentRegistry_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_GetServiceComponent_Public_Virtual_Final_New_TComponent_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_ResetProvidedComponents_Public_Virtual_Final_New_Void_IDictionary_2_Int32_IServiceComponent_0;

		// Token: 0x0200001A RID: 26
		private sealed class MethodInfoStoreGeneric_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0<TComponent>
		{
			// Token: 0x0400002E RID: 46
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LockedComponentRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0, Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001B RID: 27
		private sealed class MethodInfoStoreGeneric_GetServiceComponent_Public_Virtual_Final_New_TComponent_0<TComponent>
		{
			// Token: 0x0400002F RID: 47
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LockedComponentRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_Virtual_Final_New_TComponent_0, Il2CppClassPointerStore<LockedComponentRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
