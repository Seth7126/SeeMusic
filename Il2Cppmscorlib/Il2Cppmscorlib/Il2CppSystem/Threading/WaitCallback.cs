using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000297 RID: 663
	public sealed class WaitCallback : MulticastDelegate
	{
		// Token: 0x06002075 RID: 8309 RVA: 0x000BDE84 File Offset: 0x000BC084
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaitCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaitCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000BDEFC File Offset: 0x000BC0FC
		[CallerCount(0)]
		public unsafe void Invoke(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000BDF58 File Offset: 0x000BC158
		// Note: this type is marked as 'beforefieldinit'.
		static WaitCallback()
		{
			Il2CppClassPointerStore<WaitCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "WaitCallback");
			WaitCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitCallback>.NativeClassPtr, 100668194);
			WaitCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitCallback>.NativeClassPtr, 100668195);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x00005EF1 File Offset: 0x000040F1
		public WaitCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000BDFA6 File Offset: 0x000BC1A6
		public static implicit operator WaitCallback(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<WaitCallback>(A_0);
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000BDFAE File Offset: 0x000BC1AE
		public static WaitCallback operator +(WaitCallback A_0, WaitCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<WaitCallback>();
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000BDFBC File Offset: 0x000BC1BC
		public static WaitCallback operator -(WaitCallback A_0, WaitCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<WaitCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001EF2 RID: 7922
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001EF3 RID: 7923
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
