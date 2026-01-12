using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing.Utils
{
	// Token: 0x020000E3 RID: 227
	public class IAndroidJavaObjectWrapper : Il2CppObjectBase
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x000273C8 File Offset: 0x000255C8
		[CallerCount(0)]
		public unsafe virtual !!0 Call(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAndroidJavaObjectWrapper.MethodInfoStoreGeneric_Call_Public_Abstract_Virtual_New_ReturnType_String_Il2CppReferenceArray_1_Object_0<!!0>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<!!0>(intPtr, false, true);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00027464 File Offset: 0x00025664
		public virtual ReturnType Call<ReturnType, ReturnType>(string methodName, params Object[] args)
		{
			return this.Call(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00027479 File Offset: 0x00025679
		// Note: this type is marked as 'beforefieldinit'.
		static IAndroidJavaObjectWrapper()
		{
			Il2CppClassPointerStore<IAndroidJavaObjectWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Utils", "IAndroidJavaObjectWrapper");
			IAndroidJavaObjectWrapper.NativeMethodInfoPtr_Call_Public_Abstract_Virtual_New_ReturnType_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAndroidJavaObjectWrapper>.NativeClassPtr, 100664108);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x000026D3 File Offset: 0x000008D3
		public IAndroidJavaObjectWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Abstract_Virtual_New_ReturnType_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x020000E4 RID: 228
		private sealed class MethodInfoStoreGeneric_Call_Public_Abstract_Virtual_New_ReturnType_String_Il2CppReferenceArray_1_Object_0<ReturnType>
		{
			// Token: 0x04000567 RID: 1383
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IAndroidJavaObjectWrapper.NativeMethodInfoPtr_Call_Public_Abstract_Virtual_New_ReturnType_String_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<IAndroidJavaObjectWrapper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}
	}
}
