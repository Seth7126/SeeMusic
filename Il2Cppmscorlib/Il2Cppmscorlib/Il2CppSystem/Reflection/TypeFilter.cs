using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000617 RID: 1559
	public sealed class TypeFilter : MulticastDelegate
	{
		// Token: 0x06004868 RID: 18536 RVA: 0x0018706C File Offset: 0x0018526C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 740218, RefRangeEnd = 740234, XrefRangeStart = 740218, XrefRangeEnd = 740234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeFilter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeFilter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeFilter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004869 RID: 18537 RVA: 0x001870E4 File Offset: 0x001852E4
		[CallerCount(0)]
		public unsafe bool Invoke(Type m, Object filterCriteria)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filterCriteria);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeFilter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600486A RID: 18538 RVA: 0x00187164 File Offset: 0x00185364
		// Note: this type is marked as 'beforefieldinit'.
		static TypeFilter()
		{
			Il2CppClassPointerStore<TypeFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "TypeFilter");
			TypeFilter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeFilter>.NativeClassPtr, 100672959);
			TypeFilter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeFilter>.NativeClassPtr, 100672960);
		}

		// Token: 0x0600486B RID: 18539 RVA: 0x00005EF1 File Offset: 0x000040F1
		public TypeFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600486C RID: 18540 RVA: 0x001871B2 File Offset: 0x001853B2
		public static implicit operator TypeFilter(Func<Type, Object, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<TypeFilter>(A_0);
		}

		// Token: 0x0600486D RID: 18541 RVA: 0x001871BA File Offset: 0x001853BA
		public static TypeFilter operator +(TypeFilter A_0, TypeFilter A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<TypeFilter>();
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x001871C8 File Offset: 0x001853C8
		public static TypeFilter operator -(TypeFilter A_0, TypeFilter A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<TypeFilter>();
			}
			return delegate2;
		}

		// Token: 0x04003CAC RID: 15532
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04003CAD RID: 15533
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Type_Object_0;
	}
}
