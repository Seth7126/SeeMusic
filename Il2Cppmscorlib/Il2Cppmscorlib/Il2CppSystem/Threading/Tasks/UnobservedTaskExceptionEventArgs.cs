using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000332 RID: 818
	public class UnobservedTaskExceptionEventArgs : EventArgs
	{
		// Token: 0x060026A5 RID: 9893 RVA: 0x000DCBA8 File Offset: 0x000DADA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302382, RefRangeEnd = 1302383, XrefRangeStart = 1302375, XrefRangeEnd = 1302382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnobservedTaskExceptionEventArgs(AggregateException exception)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnobservedTaskExceptionEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnobservedTaskExceptionEventArgs.NativeMethodInfoPtr__ctor_Public_Void_AggregateException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000DCC0C File Offset: 0x000DAE0C
		// Note: this type is marked as 'beforefieldinit'.
		static UnobservedTaskExceptionEventArgs()
		{
			Il2CppClassPointerStore<UnobservedTaskExceptionEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "UnobservedTaskExceptionEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnobservedTaskExceptionEventArgs>.NativeClassPtr);
			UnobservedTaskExceptionEventArgs.NativeFieldInfoPtr_m_exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnobservedTaskExceptionEventArgs>.NativeClassPtr, "m_exception");
			UnobservedTaskExceptionEventArgs.NativeFieldInfoPtr_m_observed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnobservedTaskExceptionEventArgs>.NativeClassPtr, "m_observed");
			UnobservedTaskExceptionEventArgs.NativeMethodInfoPtr__ctor_Public_Void_AggregateException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnobservedTaskExceptionEventArgs>.NativeClassPtr, 100668877);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000328E4 File Offset: 0x00030AE4
		public UnobservedTaskExceptionEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060026A8 RID: 9896 RVA: 0x000DCC78 File Offset: 0x000DAE78
		// (set) Token: 0x060026A9 RID: 9897 RVA: 0x000DCCAC File Offset: 0x000DAEAC
		public unsafe AggregateException m_exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnobservedTaskExceptionEventArgs.NativeFieldInfoPtr_m_exception);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateException>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnobservedTaskExceptionEventArgs.NativeFieldInfoPtr_m_exception), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060026AA RID: 9898 RVA: 0x000DCCD4 File Offset: 0x000DAED4
		// (set) Token: 0x060026AB RID: 9899 RVA: 0x000DCCFC File Offset: 0x000DAEFC
		public unsafe bool m_observed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnobservedTaskExceptionEventArgs.NativeFieldInfoPtr_m_observed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnobservedTaskExceptionEventArgs.NativeFieldInfoPtr_m_observed)) = value;
			}
		}

		// Token: 0x04002322 RID: 8994
		private static readonly IntPtr NativeFieldInfoPtr_m_exception;

		// Token: 0x04002323 RID: 8995
		private static readonly IntPtr NativeFieldInfoPtr_m_observed;

		// Token: 0x04002324 RID: 8996
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AggregateException_0;
	}
}
