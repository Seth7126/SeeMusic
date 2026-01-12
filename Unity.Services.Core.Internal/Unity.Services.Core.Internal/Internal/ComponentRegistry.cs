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
	// Token: 0x02000013 RID: 19
	public class ComponentRegistry : Object
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002F04 File Offset: 0x00001104
		public unsafe Dictionary<int, IServiceComponent> ComponentTypeHashToInstance
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentRegistry.NativeMethodInfoPtr_get_ComponentTypeHashToInstance_Internal_get_Dictionary_2_Int32_IServiceComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<int, IServiceComponent>>(intPtr3) : null;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002F5C File Offset: 0x0000115C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentRegistry(Dictionary<int, IServiceComponent> componentTypeHashToInstance)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentTypeHashToInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentRegistry.NativeMethodInfoPtr__ctor_Public_Void_Dictionary_2_Int32_IServiceComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002FC0 File Offset: 0x000011C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159489, XrefRangeEnd = 1159518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ComponentRegistry.MethodInfoStoreGeneric_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003058 File Offset: 0x00001258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159518, XrefRangeEnd = 1159529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TComponent GetServiceComponent<TComponent>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentRegistry.MethodInfoStoreGeneric_GetServiceComponent_Public_Virtual_Final_New_TComponent_0<TComponent>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TComponent>(intPtr, false, true);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000030A8 File Offset: 0x000012A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159535, RefRangeEnd = 1159536, XrefRangeStart = 1159529, XrefRangeEnd = 1159535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsComponentTypeRegistered(int componentTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref componentTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentRegistry.NativeMethodInfoPtr_IsComponentTypeRegistered_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000310C File Offset: 0x0000130C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159536, XrefRangeEnd = 1159543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetProvidedComponents(IDictionary<int, IServiceComponent> componentTypeHashToInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentTypeHashToInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentRegistry.NativeMethodInfoPtr_ResetProvidedComponents_Public_Virtual_Final_New_Void_IDictionary_2_Int32_IServiceComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003168 File Offset: 0x00001368
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentRegistry()
		{
			Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "ComponentRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr);
			ComponentRegistry.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, "<ComponentTypeHashToInstance>k__BackingField");
			ComponentRegistry.NativeMethodInfoPtr_get_ComponentTypeHashToInstance_Internal_get_Dictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, 100663320);
			ComponentRegistry.NativeMethodInfoPtr__ctor_Public_Void_Dictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, 100663321);
			ComponentRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, 100663322);
			ComponentRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_Virtual_Final_New_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, 100663323);
			ComponentRegistry.NativeMethodInfoPtr_IsComponentTypeRegistered_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, 100663324);
			ComponentRegistry.NativeMethodInfoPtr_ResetProvidedComponents_Public_Virtual_Final_New_Void_IDictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr, 100663325);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002E68 File Offset: 0x00001068
		public ComponentRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003224 File Offset: 0x00001424
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003258 File Offset: 0x00001458
		public unsafe Dictionary<int, IServiceComponent> field_Private_Dictionary_2_Int32_IServiceComponent_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentRegistry.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_IServiceComponent_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, IServiceComponent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentRegistry.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_IServiceComponent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_IServiceComponent_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_get_ComponentTypeHashToInstance_Internal_get_Dictionary_2_Int32_IServiceComponent_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Dictionary_2_Int32_IServiceComponent_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_GetServiceComponent_Public_Virtual_Final_New_TComponent_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_IsComponentTypeRegistered_Private_Boolean_Int32_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_ResetProvidedComponents_Public_Virtual_Final_New_Void_IDictionary_2_Int32_IServiceComponent_0;

		// Token: 0x02000014 RID: 20
		private sealed class MethodInfoStoreGeneric_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0<TComponent>
		{
			// Token: 0x04000021 RID: 33
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ComponentRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Virtual_Final_New_Void_TComponent_0, Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000015 RID: 21
		private sealed class MethodInfoStoreGeneric_GetServiceComponent_Public_Virtual_Final_New_TComponent_0<TComponent>
		{
			// Token: 0x04000022 RID: 34
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ComponentRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_Virtual_Final_New_TComponent_0, Il2CppClassPointerStore<ComponentRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
