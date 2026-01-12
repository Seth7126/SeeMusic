using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000277 RID: 631
	public class Lock : Object
	{
		// Token: 0x06001EA4 RID: 7844 RVA: 0x000B5294 File Offset: 0x000B3494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290638, RefRangeEnd = 1290639, XrefRangeStart = 1290637, XrefRangeEnd = 1290638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lock.NativeMethodInfoPtr_Acquire_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000B52D8 File Offset: 0x000B34D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290640, RefRangeEnd = 1290642, XrefRangeStart = 1290639, XrefRangeEnd = 1290640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lock.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000B531C File Offset: 0x000B351C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290642, XrefRangeEnd = 1290649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lock()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lock>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lock.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000B5368 File Offset: 0x000B3568
		// Note: this type is marked as 'beforefieldinit'.
		static Lock()
		{
			Il2CppClassPointerStore<Lock>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Lock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lock>.NativeClassPtr);
			Lock.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lock>.NativeClassPtr, "_lock");
			Lock.NativeMethodInfoPtr_Acquire_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lock>.NativeClassPtr, 100667962);
			Lock.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lock>.NativeClassPtr, 100667963);
			Lock.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lock>.NativeClassPtr, 100667964);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x0000215C File Offset: 0x0000035C
		public Lock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x000B53E8 File Offset: 0x000B35E8
		// (set) Token: 0x06001EAA RID: 7850 RVA: 0x000B541C File Offset: 0x000B361C
		public unsafe Object _lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lock.NativeFieldInfoPtr__lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lock.NativeFieldInfoPtr__lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001DA7 RID: 7591
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x04001DA8 RID: 7592
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Void_0;

		// Token: 0x04001DA9 RID: 7593
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04001DAA RID: 7594
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
