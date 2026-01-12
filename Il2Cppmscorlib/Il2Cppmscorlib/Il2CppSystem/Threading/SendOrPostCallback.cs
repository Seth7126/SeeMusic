using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000254 RID: 596
	public sealed class SendOrPostCallback : MulticastDelegate
	{
		// Token: 0x06001D11 RID: 7441 RVA: 0x000AE4AC File Offset: 0x000AC6AC
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SendOrPostCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SendOrPostCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendOrPostCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x000AE524 File Offset: 0x000AC724
		[CallerCount(0)]
		public unsafe void Invoke(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendOrPostCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x000AE580 File Offset: 0x000AC780
		// Note: this type is marked as 'beforefieldinit'.
		static SendOrPostCallback()
		{
			Il2CppClassPointerStore<SendOrPostCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SendOrPostCallback");
			SendOrPostCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendOrPostCallback>.NativeClassPtr, 100667795);
			SendOrPostCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendOrPostCallback>.NativeClassPtr, 100667796);
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00005EF1 File Offset: 0x000040F1
		public SendOrPostCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x000AE5CE File Offset: 0x000AC7CE
		public static implicit operator SendOrPostCallback(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<SendOrPostCallback>(A_0);
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x000AE5D6 File Offset: 0x000AC7D6
		public static SendOrPostCallback operator +(SendOrPostCallback A_0, SendOrPostCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SendOrPostCallback>();
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x000AE5E4 File Offset: 0x000AC7E4
		public static SendOrPostCallback operator -(SendOrPostCallback A_0, SendOrPostCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SendOrPostCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001C9C RID: 7324
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001C9D RID: 7325
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
