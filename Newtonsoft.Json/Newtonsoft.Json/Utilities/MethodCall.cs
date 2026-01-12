using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000095 RID: 149
	public sealed class MethodCall<T, TResult> : MulticastDelegate
	{
		// Token: 0x06000701 RID: 1793 RVA: 0x00026EA8 File Offset: 0x000250A8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 871282, RefRangeEnd = 871292, XrefRangeStart = 871282, XrefRangeEnd = 871292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodCall(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodCall<T, TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodCall<T, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00026F20 File Offset: 0x00025120
		[CallerCount(0)]
		public unsafe TResult Invoke(T target, Il2CppReferenceArray<Object> args = null)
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
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = target;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref target;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MethodCall<T, TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_T_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<TResult>(intPtr2, false, true);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00026FF0 File Offset: 0x000251F0
		// Note: this type is marked as 'beforefieldinit'.
		static MethodCall()
		{
			Il2CppClassPointerStore<MethodCall<T, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "MethodCall`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			})).TypeHandle.value);
			MethodCall<T, TResult>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodCall<T, TResult>>.NativeClassPtr, 100664165);
			MethodCall<T, TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodCall<T, TResult>>.NativeClassPtr, 100664166);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		public MethodCall(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0002708B File Offset: 0x0002528B
		public static implicit operator MethodCall<T, TResult>(Func<T, Il2CppReferenceArray<Object>, TResult> A_0)
		{
			return DelegateSupport.ConvertDelegate<MethodCall<T, TResult>>(A_0);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00027093 File Offset: 0x00025293
		public static MethodCall<T, TResult>operator +(MethodCall<T, TResult> A_0, MethodCall<T, TResult> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MethodCall<T, TResult>>();
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000270A1 File Offset: 0x000252A1
		public static MethodCall<T, TResult>operator -(MethodCall<T, TResult> A_0, MethodCall<T, TResult> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MethodCall<T, TResult>>();
			}
			return delegate2;
		}

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000592 RID: 1426
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_T_Il2CppReferenceArray_1_Object_0;
	}
}
