using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000177 RID: 375
	public sealed class ConsoleCancelEventHandler : MulticastDelegate
	{
		// Token: 0x06001402 RID: 5122 RVA: 0x0007AD4C File Offset: 0x00078F4C
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleCancelEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConsoleCancelEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleCancelEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0007ADC4 File Offset: 0x00078FC4
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, ConsoleCancelEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleCancelEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ConsoleCancelEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0007AE38 File Offset: 0x00079038
		// Note: this type is marked as 'beforefieldinit'.
		static ConsoleCancelEventHandler()
		{
			Il2CppClassPointerStore<ConsoleCancelEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ConsoleCancelEventHandler");
			ConsoleCancelEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleCancelEventHandler>.NativeClassPtr, 100666460);
			ConsoleCancelEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ConsoleCancelEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleCancelEventHandler>.NativeClassPtr, 100666461);
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00005EF1 File Offset: 0x000040F1
		public ConsoleCancelEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0007AE86 File Offset: 0x00079086
		public static implicit operator ConsoleCancelEventHandler(Action<Object, ConsoleCancelEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<ConsoleCancelEventHandler>(A_0);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0007AE8E File Offset: 0x0007908E
		public static ConsoleCancelEventHandler operator +(ConsoleCancelEventHandler A_0, ConsoleCancelEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ConsoleCancelEventHandler>();
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0007AE9C File Offset: 0x0007909C
		public static ConsoleCancelEventHandler operator -(ConsoleCancelEventHandler A_0, ConsoleCancelEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ConsoleCancelEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040011F8 RID: 4600
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040011F9 RID: 4601
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ConsoleCancelEventArgs_0;
	}
}
