using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005A RID: 90
	public sealed class TimeMsFunction : MulticastDelegate
	{
		// Token: 0x060003F2 RID: 1010 RVA: 0x00014104 File Offset: 0x00012304
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 517771, RefRangeEnd = 517827, XrefRangeStart = 517771, XrefRangeEnd = 517827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeMsFunction(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeMsFunction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeMsFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0001417C File Offset: 0x0001237C
		[CallerCount(0)]
		public unsafe long Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeMsFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000141CC File Offset: 0x000123CC
		// Note: this type is marked as 'beforefieldinit'.
		static TimeMsFunction()
		{
			Il2CppClassPointerStore<TimeMsFunction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TimeMsFunction");
			TimeMsFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeMsFunction>.NativeClassPtr, 100663748);
			TimeMsFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeMsFunction>.NativeClassPtr, 100663749);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00002ABA File Offset: 0x00000CBA
		public TimeMsFunction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001421A File Offset: 0x0001241A
		public static implicit operator TimeMsFunction(Func<long> A_0)
		{
			return DelegateSupport.ConvertDelegate<TimeMsFunction>(A_0);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00014222 File Offset: 0x00012422
		public static TimeMsFunction operator +(TimeMsFunction A_0, TimeMsFunction A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<TimeMsFunction>();
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00014230 File Offset: 0x00012430
		public static TimeMsFunction operator -(TimeMsFunction A_0, TimeMsFunction A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<TimeMsFunction>();
			}
			return delegate2;
		}

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int64_0;
	}
}
