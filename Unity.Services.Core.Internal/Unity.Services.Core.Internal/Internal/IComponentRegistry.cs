using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000016 RID: 22
	public class IComponentRegistry : Il2CppObjectBase
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003328 File Offset: 0x00001528
		[CallerCount(0)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComponentRegistry.MethodInfoStoreGeneric_RegisterServiceComponent_Public_Abstract_Virtual_New_Void_TComponent_0<TComponent>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000033CC File Offset: 0x000015CC
		[CallerCount(0)]
		public unsafe virtual TComponent GetServiceComponent<TComponent>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComponentRegistry.MethodInfoStoreGeneric_GetServiceComponent_Public_Abstract_Virtual_New_TComponent_0<TComponent>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TComponent>(intPtr, false, true);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003424 File Offset: 0x00001624
		[CallerCount(0)]
		public unsafe virtual void ResetProvidedComponents(IDictionary<int, IServiceComponent> componentTypeHashToInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentTypeHashToInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComponentRegistry.NativeMethodInfoPtr_ResetProvidedComponents_Public_Abstract_Virtual_New_Void_IDictionary_2_Int32_IServiceComponent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003488 File Offset: 0x00001688
		// Note: this type is marked as 'beforefieldinit'.
		static IComponentRegistry()
		{
			Il2CppClassPointerStore<IComponentRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "IComponentRegistry");
			IComponentRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Abstract_Virtual_New_Void_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComponentRegistry>.NativeClassPtr, 100663326);
			IComponentRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_Abstract_Virtual_New_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComponentRegistry>.NativeClassPtr, 100663327);
			IComponentRegistry.NativeMethodInfoPtr_ResetProvidedComponents_Public_Abstract_Virtual_New_Void_IDictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComponentRegistry>.NativeClassPtr, 100663328);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000206B File Offset: 0x0000026B
		public IComponentRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_RegisterServiceComponent_Public_Abstract_Virtual_New_Void_TComponent_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_GetServiceComponent_Public_Abstract_Virtual_New_TComponent_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_ResetProvidedComponents_Public_Abstract_Virtual_New_Void_IDictionary_2_Int32_IServiceComponent_0;

		// Token: 0x02000017 RID: 23
		private sealed class MethodInfoStoreGeneric_RegisterServiceComponent_Public_Abstract_Virtual_New_Void_TComponent_0<TComponent>
		{
			// Token: 0x04000026 RID: 38
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IComponentRegistry.NativeMethodInfoPtr_RegisterServiceComponent_Public_Abstract_Virtual_New_Void_TComponent_0, Il2CppClassPointerStore<IComponentRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_GetServiceComponent_Public_Abstract_Virtual_New_TComponent_0<TComponent>
		{
			// Token: 0x04000027 RID: 39
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IComponentRegistry.NativeMethodInfoPtr_GetServiceComponent_Public_Abstract_Virtual_New_TComponent_0, Il2CppClassPointerStore<IComponentRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
