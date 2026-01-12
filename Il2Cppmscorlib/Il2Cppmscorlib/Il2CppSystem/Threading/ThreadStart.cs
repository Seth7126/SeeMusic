using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000256 RID: 598
	public sealed class ThreadStart : MulticastDelegate
	{
		// Token: 0x06001D1D RID: 7453 RVA: 0x000AE794 File Offset: 0x000AC994
		[CallerCount(1182)]
		[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadStart(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadStart>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000AE80C File Offset: 0x000ACA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000AE850 File Offset: 0x000ACA50
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadStart()
		{
			Il2CppClassPointerStore<ThreadStart>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadStart");
			ThreadStart.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadStart>.NativeClassPtr, 100667800);
			ThreadStart.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadStart>.NativeClassPtr, 100667801);
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x00005EF1 File Offset: 0x000040F1
		public ThreadStart(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x000AE89E File Offset: 0x000ACA9E
		public static implicit operator ThreadStart(Action A_0)
		{
			return DelegateSupport.ConvertDelegate<ThreadStart>(A_0);
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x000AE8A6 File Offset: 0x000ACAA6
		public static ThreadStart operator +(ThreadStart A_0, ThreadStart A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ThreadStart>();
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000AE8B4 File Offset: 0x000ACAB4
		public static ThreadStart operator -(ThreadStart A_0, ThreadStart A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ThreadStart>();
			}
			return delegate2;
		}

		// Token: 0x04001CA1 RID: 7329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001CA2 RID: 7330
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
	}
}
