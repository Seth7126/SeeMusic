using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002B2 RID: 690
	public sealed class TimerCallback : MulticastDelegate
	{
		// Token: 0x06002228 RID: 8744 RVA: 0x000C5BE0 File Offset: 0x000C3DE0
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimerCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x000C5C58 File Offset: 0x000C3E58
		[CallerCount(0)]
		public unsafe void Invoke(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x000C5CB4 File Offset: 0x000C3EB4
		// Note: this type is marked as 'beforefieldinit'.
		static TimerCallback()
		{
			Il2CppClassPointerStore<TimerCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "TimerCallback");
			TimerCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerCallback>.NativeClassPtr, 100668359);
			TimerCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerCallback>.NativeClassPtr, 100668360);
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00005EF1 File Offset: 0x000040F1
		public TimerCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x000C5D02 File Offset: 0x000C3F02
		public static implicit operator TimerCallback(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<TimerCallback>(A_0);
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x000C5D0A File Offset: 0x000C3F0A
		public static TimerCallback operator +(TimerCallback A_0, TimerCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<TimerCallback>();
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x000C5D18 File Offset: 0x000C3F18
		public static TimerCallback operator -(TimerCallback A_0, TimerCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<TimerCallback>();
			}
			return delegate2;
		}

		// Token: 0x04002002 RID: 8194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04002003 RID: 8195
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
