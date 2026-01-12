using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x0200036B RID: 875
	public sealed class PipeStreamImpersonationWorker : MulticastDelegate
	{
		// Token: 0x06001D03 RID: 7427 RVA: 0x000A2D34 File Offset: 0x000A0F34
		[CallerCount(1182)]
		[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PipeStreamImpersonationWorker(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeStreamImpersonationWorker>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeStreamImpersonationWorker.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x000A2DAC File Offset: 0x000A0FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeStreamImpersonationWorker.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x000A2DF0 File Offset: 0x000A0FF0
		// Note: this type is marked as 'beforefieldinit'.
		static PipeStreamImpersonationWorker()
		{
			Il2CppClassPointerStore<PipeStreamImpersonationWorker>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "PipeStreamImpersonationWorker");
			PipeStreamImpersonationWorker.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeStreamImpersonationWorker>.NativeClassPtr, 100666897);
			PipeStreamImpersonationWorker.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeStreamImpersonationWorker>.NativeClassPtr, 100666898);
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x000032D6 File Offset: 0x000014D6
		public PipeStreamImpersonationWorker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x000A2E3E File Offset: 0x000A103E
		public static implicit operator PipeStreamImpersonationWorker(Action A_0)
		{
			return DelegateSupport.ConvertDelegate<PipeStreamImpersonationWorker>(A_0);
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x000A2E46 File Offset: 0x000A1046
		public static PipeStreamImpersonationWorker operator +(PipeStreamImpersonationWorker A_0, PipeStreamImpersonationWorker A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<PipeStreamImpersonationWorker>();
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x000A2E54 File Offset: 0x000A1054
		public static PipeStreamImpersonationWorker operator -(PipeStreamImpersonationWorker A_0, PipeStreamImpersonationWorker A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<PipeStreamImpersonationWorker>();
			}
			return delegate2;
		}

		// Token: 0x0400139C RID: 5020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400139D RID: 5021
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
	}
}
