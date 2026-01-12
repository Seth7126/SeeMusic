using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000252 RID: 594
	public sealed class ParameterizedThreadStart : MulticastDelegate
	{
		// Token: 0x06001D06 RID: 7430 RVA: 0x000AE23C File Offset: 0x000AC43C
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParameterizedThreadStart(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterizedThreadStart>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedThreadStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x000AE2B4 File Offset: 0x000AC4B4
		[CallerCount(0)]
		public unsafe void Invoke(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedThreadStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x000AE310 File Offset: 0x000AC510
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterizedThreadStart()
		{
			Il2CppClassPointerStore<ParameterizedThreadStart>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ParameterizedThreadStart");
			ParameterizedThreadStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedThreadStart>.NativeClassPtr, 100667791);
			ParameterizedThreadStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedThreadStart>.NativeClassPtr, 100667792);
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00005EF1 File Offset: 0x000040F1
		public ParameterizedThreadStart(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x000AE35E File Offset: 0x000AC55E
		public static implicit operator ParameterizedThreadStart(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<ParameterizedThreadStart>(A_0);
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x000AE366 File Offset: 0x000AC566
		public static ParameterizedThreadStart operator +(ParameterizedThreadStart A_0, ParameterizedThreadStart A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ParameterizedThreadStart>();
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x000AE374 File Offset: 0x000AC574
		public static ParameterizedThreadStart operator -(ParameterizedThreadStart A_0, ParameterizedThreadStart A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ParameterizedThreadStart>();
			}
			return delegate2;
		}

		// Token: 0x04001C98 RID: 7320
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001C99 RID: 7321
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
