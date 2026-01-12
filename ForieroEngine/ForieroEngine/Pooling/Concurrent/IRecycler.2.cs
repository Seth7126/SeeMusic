using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace ForieroEngine.Pooling.Concurrent
{
	// Token: 0x020000A8 RID: 168
	public class IRecycler<T> : Il2CppObjectBase where T : class
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x00017350 File Offset: 0x00015550
		[CallerCount(0)]
		public unsafe virtual T Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler<T>.NativeMethodInfoPtr_Acquire_Public_Abstract_Virtual_New_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000173A8 File Offset: 0x000155A8
		[CallerCount(0)]
		public unsafe virtual void Release(T instance)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler<T>.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001744C File Offset: 0x0001564C
		// Note: this type is marked as 'beforefieldinit'.
		static IRecycler()
		{
			Il2CppClassPointerStore<IRecycler<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Pooling.Concurrent", "IRecycler`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IRecycler<T>.NativeMethodInfoPtr_Acquire_Public_Abstract_Virtual_New_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler<T>>.NativeClassPtr, 100663759);
			IRecycler<T>.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler<T>>.NativeClassPtr, 100663760);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000BB70 File Offset: 0x00009D70
		public IRecycler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Abstract_Virtual_New_T_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_T_0;
	}
}
