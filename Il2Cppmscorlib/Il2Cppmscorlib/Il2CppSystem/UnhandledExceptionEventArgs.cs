using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000168 RID: 360
	[Serializable]
	public class UnhandledExceptionEventArgs : EventArgs
	{
		// Token: 0x06001311 RID: 4881 RVA: 0x00074018 File Offset: 0x00072218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1253714, XrefRangeEnd = 1253719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnhandledExceptionEventArgs(Object exception, bool isTerminating)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTerminating;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x00074090 File Offset: 0x00072290
		public unsafe Object ExceptionObject
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionEventArgs.NativeMethodInfoPtr_get_ExceptionObject_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x000740E8 File Offset: 0x000722E8
		public unsafe bool IsTerminating
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionEventArgs.NativeMethodInfoPtr_get_IsTerminating_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00074138 File Offset: 0x00072338
		// Note: this type is marked as 'beforefieldinit'.
		static UnhandledExceptionEventArgs()
		{
			Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "UnhandledExceptionEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr);
			UnhandledExceptionEventArgs.NativeFieldInfoPtr__exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr, "_exception");
			UnhandledExceptionEventArgs.NativeFieldInfoPtr__isTerminating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr, "_isTerminating");
			UnhandledExceptionEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr, 100666316);
			UnhandledExceptionEventArgs.NativeMethodInfoPtr_get_ExceptionObject_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr, 100666317);
			UnhandledExceptionEventArgs.NativeMethodInfoPtr_get_IsTerminating_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionEventArgs>.NativeClassPtr, 100666318);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x000328E4 File Offset: 0x00030AE4
		public UnhandledExceptionEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x000741CC File Offset: 0x000723CC
		// (set) Token: 0x06001317 RID: 4887 RVA: 0x00074200 File Offset: 0x00072400
		public unsafe Object _exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnhandledExceptionEventArgs.NativeFieldInfoPtr__exception);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnhandledExceptionEventArgs.NativeFieldInfoPtr__exception), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x00074228 File Offset: 0x00072428
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x00074250 File Offset: 0x00072450
		public unsafe bool _isTerminating
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnhandledExceptionEventArgs.NativeFieldInfoPtr__isTerminating);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnhandledExceptionEventArgs.NativeFieldInfoPtr__isTerminating)) = value;
			}
		}

		// Token: 0x0400114B RID: 4427
		private static readonly IntPtr NativeFieldInfoPtr__exception;

		// Token: 0x0400114C RID: 4428
		private static readonly IntPtr NativeFieldInfoPtr__isTerminating;

		// Token: 0x0400114D RID: 4429
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Boolean_0;

		// Token: 0x0400114E RID: 4430
		private static readonly IntPtr NativeMethodInfoPtr_get_ExceptionObject_Public_get_Object_0;

		// Token: 0x0400114F RID: 4431
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTerminating_Public_get_Boolean_0;
	}
}
