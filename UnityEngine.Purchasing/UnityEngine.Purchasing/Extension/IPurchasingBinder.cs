using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x0200004E RID: 78
	public class IPurchasingBinder : Il2CppObjectBase
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000D474 File Offset: 0x0000B674
		[CallerCount(0)]
		public unsafe virtual void RegisterStore(string name, IStore store)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPurchasingBinder.NativeMethodInfoPtr_RegisterStore_Public_Abstract_Virtual_New_Void_String_IStore_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000D4F0 File Offset: 0x0000B6F0
		[CallerCount(0)]
		public unsafe virtual void RegisterExtension<T>(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPurchasingBinder.MethodInfoStoreGeneric_RegisterExtension_Public_Abstract_Virtual_New_Void_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000D594 File Offset: 0x0000B794
		[CallerCount(0)]
		public unsafe virtual void RegisterConfiguration<T>(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPurchasingBinder.MethodInfoStoreGeneric_RegisterConfiguration_Public_Abstract_Virtual_New_Void_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000D638 File Offset: 0x0000B838
		// Note: this type is marked as 'beforefieldinit'.
		static IPurchasingBinder()
		{
			Il2CppClassPointerStore<IPurchasingBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Extension", "IPurchasingBinder");
			IPurchasingBinder.NativeMethodInfoPtr_RegisterStore_Public_Abstract_Virtual_New_Void_String_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPurchasingBinder>.NativeClassPtr, 100663544);
			IPurchasingBinder.NativeMethodInfoPtr_RegisterExtension_Public_Abstract_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPurchasingBinder>.NativeClassPtr, 100663545);
			IPurchasingBinder.NativeMethodInfoPtr_RegisterConfiguration_Public_Abstract_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPurchasingBinder>.NativeClassPtr, 100663546);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x000025C6 File Offset: 0x000007C6
		public IPurchasingBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStore_Public_Abstract_Virtual_New_Void_String_IStore_0;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeMethodInfoPtr_RegisterExtension_Public_Abstract_Virtual_New_Void_T_0;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_RegisterConfiguration_Public_Abstract_Virtual_New_Void_T_0;

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_RegisterExtension_Public_Abstract_Virtual_New_Void_T_0<T>
		{
			// Token: 0x04000195 RID: 405
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IPurchasingBinder.NativeMethodInfoPtr_RegisterExtension_Public_Abstract_Virtual_New_Void_T_0, Il2CppClassPointerStore<IPurchasingBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000050 RID: 80
		private sealed class MethodInfoStoreGeneric_RegisterConfiguration_Public_Abstract_Virtual_New_Void_T_0<T>
		{
			// Token: 0x04000196 RID: 406
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IPurchasingBinder.NativeMethodInfoPtr_RegisterConfiguration_Public_Abstract_Virtual_New_Void_T_0, Il2CppClassPointerStore<IPurchasingBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
