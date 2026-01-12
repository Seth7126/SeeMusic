using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000298 RID: 664
	public sealed class WaitOrTimerCallback : MulticastDelegate
	{
		// Token: 0x0600207C RID: 8316 RVA: 0x000BDFD0 File Offset: 0x000BC1D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 159272, RefRangeEnd = 159278, XrefRangeStart = 159272, XrefRangeEnd = 159278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaitOrTimerCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaitOrTimerCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitOrTimerCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000BE048 File Offset: 0x000BC248
		[CallerCount(0)]
		public unsafe void Invoke(Object state, bool timedOut)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timedOut;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitOrTimerCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000BE0B4 File Offset: 0x000BC2B4
		// Note: this type is marked as 'beforefieldinit'.
		static WaitOrTimerCallback()
		{
			Il2CppClassPointerStore<WaitOrTimerCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "WaitOrTimerCallback");
			WaitOrTimerCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitOrTimerCallback>.NativeClassPtr, 100668196);
			WaitOrTimerCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitOrTimerCallback>.NativeClassPtr, 100668197);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x00005EF1 File Offset: 0x000040F1
		public WaitOrTimerCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000BE102 File Offset: 0x000BC302
		public static implicit operator WaitOrTimerCallback(Action<Object, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<WaitOrTimerCallback>(A_0);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000BE10A File Offset: 0x000BC30A
		public static WaitOrTimerCallback operator +(WaitOrTimerCallback A_0, WaitOrTimerCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<WaitOrTimerCallback>();
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000BE118 File Offset: 0x000BC318
		public static WaitOrTimerCallback operator -(WaitOrTimerCallback A_0, WaitOrTimerCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<WaitOrTimerCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001EF4 RID: 7924
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001EF5 RID: 7925
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Boolean_0;
	}
}
