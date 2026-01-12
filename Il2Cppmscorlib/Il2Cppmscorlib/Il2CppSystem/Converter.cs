using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x020000B9 RID: 185
	public sealed class Converter<TInput, TOutput> : MulticastDelegate
	{
		// Token: 0x060007D8 RID: 2008 RVA: 0x0002F670 File Offset: 0x0002D870
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 20700, RefRangeEnd = 20732, XrefRangeStart = 20700, XrefRangeEnd = 20732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Converter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Converter<TInput, TOutput>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter<TInput, TOutput>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0002F6E8 File Offset: 0x0002D8E8
		[CallerCount(0)]
		public unsafe TOutput Invoke(TInput input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TInput).IsValueType)
				{
					TInput tinput = input;
					intPtr = ((tinput is string) ? IL2CPP.ManagedStringToIl2Cpp(tinput as string) : IL2CPP.Il2CppObjectBaseToPtr(tinput as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref input;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Converter<TInput, TOutput>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TOutput_TInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TOutput>(intPtr2, false, true);
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0002F78C File Offset: 0x0002D98C
		// Note: this type is marked as 'beforefieldinit'.
		static Converter()
		{
			Il2CppClassPointerStore<Converter<TInput, TOutput>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Converter`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInput>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOutput>.NativeClassPtr))
			})).TypeHandle.value);
			Converter<TInput, TOutput>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter<TInput, TOutput>>.NativeClassPtr, 100664336);
			Converter<TInput, TOutput>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_TOutput_TInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter<TInput, TOutput>>.NativeClassPtr, 100664337);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00005EF1 File Offset: 0x000040F1
		public Converter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0002F827 File Offset: 0x0002DA27
		public static implicit operator Converter<TInput, TOutput>(Func<TInput, TOutput> A_0)
		{
			return DelegateSupport.ConvertDelegate<Converter<TInput, TOutput>>(A_0);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0002F82F File Offset: 0x0002DA2F
		public static Converter<TInput, TOutput>operator +(Converter<TInput, TOutput> A_0, Converter<TInput, TOutput> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<Converter<TInput, TOutput>>();
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0002F83D File Offset: 0x0002DA3D
		public static Converter<TInput, TOutput>operator -(Converter<TInput, TOutput> A_0, Converter<TInput, TOutput> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<Converter<TInput, TOutput>>();
			}
			return delegate2;
		}

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_TOutput_TInput_0;
	}
}
