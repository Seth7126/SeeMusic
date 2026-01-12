using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Internal.Serialization
{
	// Token: 0x02000054 RID: 84
	public class IJsonSerializer : Il2CppObjectBase
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0000AD98 File Offset: 0x00008F98
		[CallerCount(0)]
		public unsafe virtual string SerializeObject<T>(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonSerializer.MethodInfoStoreGeneric_SerializeObject_Public_Abstract_Virtual_New_String_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000AE44 File Offset: 0x00009044
		[CallerCount(0)]
		public unsafe virtual T DeserializeObject<T>(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonSerializer.MethodInfoStoreGeneric_DeserializeObject_Public_Abstract_Virtual_New_T_String_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000AEB4 File Offset: 0x000090B4
		// Note: this type is marked as 'beforefieldinit'.
		static IJsonSerializer()
		{
			Il2CppClassPointerStore<IJsonSerializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal.Serialization", "IJsonSerializer");
			IJsonSerializer.NativeMethodInfoPtr_SerializeObject_Public_Abstract_Virtual_New_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonSerializer>.NativeClassPtr, 100663477);
			IJsonSerializer.NativeMethodInfoPtr_DeserializeObject_Public_Abstract_Virtual_New_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonSerializer>.NativeClassPtr, 100663478);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000206B File Offset: 0x0000026B
		public IJsonSerializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Abstract_Virtual_New_String_T_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Public_Abstract_Virtual_New_T_String_0;

		// Token: 0x02000055 RID: 85
		private sealed class MethodInfoStoreGeneric_SerializeObject_Public_Abstract_Virtual_New_String_T_0<T>
		{
			// Token: 0x04000131 RID: 305
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IJsonSerializer.NativeMethodInfoPtr_SerializeObject_Public_Abstract_Virtual_New_String_T_0, Il2CppClassPointerStore<IJsonSerializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000056 RID: 86
		private sealed class MethodInfoStoreGeneric_DeserializeObject_Public_Abstract_Virtual_New_T_String_0<T>
		{
			// Token: 0x04000132 RID: 306
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IJsonSerializer.NativeMethodInfoPtr_DeserializeObject_Public_Abstract_Virtual_New_T_String_0, Il2CppClassPointerStore<IJsonSerializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
