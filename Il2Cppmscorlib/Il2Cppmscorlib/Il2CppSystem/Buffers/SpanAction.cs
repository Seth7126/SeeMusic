using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Buffers
{
	// Token: 0x02000747 RID: 1863
	public sealed class SpanAction<T, TArg> : MulticastDelegate
	{
		// Token: 0x06005B7F RID: 23423 RVA: 0x001F2D18 File Offset: 0x001F0F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1365676, RefRangeEnd = 1365677, XrefRangeStart = 1365670, XrefRangeEnd = 1365676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpanAction(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpanAction<T, TArg>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanAction<T, TArg>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B80 RID: 23424 RVA: 0x001F2D90 File Offset: 0x001F0F90
		[CallerCount(0)]
		public unsafe void Invoke(Span<T> span, TArg arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TArg).IsValueType)
			{
				TArg targ = arg;
				intPtr = ((targ is string) ? IL2CPP.ManagedStringToIl2Cpp(targ as string) : IL2CPP.Il2CppObjectBaseToPtr(targ as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SpanAction<T, TArg>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Span_1_T_TArg_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06005B81 RID: 23425 RVA: 0x001F2E44 File Offset: 0x001F1044
		// Note: this type is marked as 'beforefieldinit'.
		static SpanAction()
		{
			Il2CppClassPointerStore<SpanAction<T, TArg>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "SpanAction`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg>.NativeClassPtr))
			})).TypeHandle.value);
			SpanAction<T, TArg>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanAction<T, TArg>>.NativeClassPtr, 100675582);
			SpanAction<T, TArg>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Span_1_T_TArg_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanAction<T, TArg>>.NativeClassPtr, 100675583);
		}

		// Token: 0x06005B82 RID: 23426 RVA: 0x00005EF1 File Offset: 0x000040F1
		public SpanAction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005B83 RID: 23427 RVA: 0x001F2EDF File Offset: 0x001F10DF
		public static implicit operator SpanAction<T, TArg>(Action<Span<T>, TArg> A_0)
		{
			return DelegateSupport.ConvertDelegate<SpanAction<T, TArg>>(A_0);
		}

		// Token: 0x06005B84 RID: 23428 RVA: 0x001F2EE7 File Offset: 0x001F10E7
		public static SpanAction<T, TArg>operator +(SpanAction<T, TArg> A_0, SpanAction<T, TArg> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SpanAction<T, TArg>>();
		}

		// Token: 0x06005B85 RID: 23429 RVA: 0x001F2EF5 File Offset: 0x001F10F5
		public static SpanAction<T, TArg>operator -(SpanAction<T, TArg> A_0, SpanAction<T, TArg> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SpanAction<T, TArg>>();
			}
			return delegate2;
		}

		// Token: 0x04004C83 RID: 19587
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04004C84 RID: 19588
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Span_1_T_TArg_0;
	}
}
