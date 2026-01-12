using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x020000B8 RID: 184
	public sealed class Comparison<T> : MulticastDelegate
	{
		// Token: 0x060007D1 RID: 2001 RVA: 0x0002F44C File Offset: 0x0002D64C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1216822, RefRangeEnd = 1216825, XrefRangeStart = 1216816, XrefRangeEnd = 1216822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Comparison(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Comparison<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Comparison<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0002F4C4 File Offset: 0x0002D6C4
		[CallerCount(0)]
		public unsafe int Invoke(T x, T y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = x;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref x;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = y;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref y;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Comparison<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_T_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0002F5C0 File Offset: 0x0002D7C0
		// Note: this type is marked as 'beforefieldinit'.
		static Comparison()
		{
			Il2CppClassPointerStore<Comparison<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Comparison`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			Comparison<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Comparison<T>>.NativeClassPtr, 100664334);
			Comparison<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Comparison<T>>.NativeClassPtr, 100664335);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00005EF1 File Offset: 0x000040F1
		public Comparison(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0002F649 File Offset: 0x0002D849
		public static implicit operator Comparison<T>(Func<T, T, int> A_0)
		{
			return DelegateSupport.ConvertDelegate<Comparison<T>>(A_0);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0002F651 File Offset: 0x0002D851
		public static Comparison<T>operator +(Comparison<T> A_0, Comparison<T> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<Comparison<T>>();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0002F65F File Offset: 0x0002D85F
		public static Comparison<T>operator -(Comparison<T> A_0, Comparison<T> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<Comparison<T>>();
			}
			return delegate2;
		}

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_T_T_0;
	}
}
