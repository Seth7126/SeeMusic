using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x020000AF RID: 175
	public sealed class Func<TResult> : MulticastDelegate
	{
		// Token: 0x06000792 RID: 1938 RVA: 0x0002D880 File Offset: 0x0002BA80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216778, XrefRangeEnd = 1216784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Func(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Func<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Func<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002D8F8 File Offset: 0x0002BAF8
		[CallerCount(0)]
		public unsafe TResult Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Func<TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0002D948 File Offset: 0x0002BB48
		// Note: this type is marked as 'beforefieldinit'.
		static Func()
		{
			Il2CppClassPointerStore<Func<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Func`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			Func<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Func<TResult>>.NativeClassPtr, 100664316);
			Func<TResult>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Func<TResult>>.NativeClassPtr, 100664317);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00005EF1 File Offset: 0x000040F1
		public Func(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0002D9D1 File Offset: 0x0002BBD1
		public static implicit operator Func<TResult>(Func<TResult> A_0)
		{
			return DelegateSupport.ConvertDelegate<Func<TResult>>(A_0);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0002D9D9 File Offset: 0x0002BBD9
		public static Func<TResult>operator +(Func<TResult> A_0, Func<TResult> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<Func<TResult>>();
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002D9E7 File Offset: 0x0002BBE7
		public static Func<TResult>operator -(Func<TResult> A_0, Func<TResult> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<Func<TResult>>();
			}
			return delegate2;
		}

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TResult_0;
	}
}
