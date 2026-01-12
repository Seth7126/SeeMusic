using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005F9 RID: 1529
	public sealed class MemberFilter : MulticastDelegate
	{
		// Token: 0x060046A9 RID: 18089 RVA: 0x0017BAE4 File Offset: 0x00179CE4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 740218, RefRangeEnd = 740234, XrefRangeStart = 740218, XrefRangeEnd = 740234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberFilter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberFilter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberFilter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060046AA RID: 18090 RVA: 0x0017BB5C File Offset: 0x00179D5C
		[CallerCount(0)]
		public unsafe bool Invoke(MemberInfo m, Object filterCriteria)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberFilter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_MemberInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060046AB RID: 18091 RVA: 0x0017BBDC File Offset: 0x00179DDC
		// Note: this type is marked as 'beforefieldinit'.
		static MemberFilter()
		{
			Il2CppClassPointerStore<MemberFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "MemberFilter");
			MemberFilter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberFilter>.NativeClassPtr, 100672605);
			MemberFilter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_MemberInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberFilter>.NativeClassPtr, 100672606);
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x00005EF1 File Offset: 0x000040F1
		public MemberFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060046AD RID: 18093 RVA: 0x0017BC2A File Offset: 0x00179E2A
		public static implicit operator MemberFilter(Func<MemberInfo, Object, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<MemberFilter>(A_0);
		}

		// Token: 0x060046AE RID: 18094 RVA: 0x0017BC32 File Offset: 0x00179E32
		public static MemberFilter operator +(MemberFilter A_0, MemberFilter A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MemberFilter>();
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x0017BC40 File Offset: 0x00179E40
		public static MemberFilter operator -(MemberFilter A_0, MemberFilter A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MemberFilter>();
			}
			return delegate2;
		}

		// Token: 0x04003AC3 RID: 15043
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04003AC4 RID: 15044
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_MemberInfo_Object_0;
	}
}
