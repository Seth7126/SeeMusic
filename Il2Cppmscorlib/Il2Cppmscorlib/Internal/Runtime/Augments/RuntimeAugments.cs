using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Internal.Runtime.Augments
{
	// Token: 0x02000092 RID: 146
	public class RuntimeAugments : Object
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x0001F01C File Offset: 0x0001D21C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192837, RefRangeEnd = 1192838, XrefRangeStart = 1192825, XrefRangeEnd = 1192837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReportUnhandledException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAugments.NativeMethodInfoPtr_ReportUnhandledException_Public_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001F068 File Offset: 0x0001D268
		public unsafe static ReflectionExecutionDomainCallbacks Callbacks
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192838, XrefRangeEnd = 1192842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAugments.NativeMethodInfoPtr_get_Callbacks_Internal_Static_get_ReflectionExecutionDomainCallbacks_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectionExecutionDomainCallbacks>(intPtr3) : null;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001F0B0 File Offset: 0x0001D2B0
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeAugments()
		{
			Il2CppClassPointerStore<RuntimeAugments>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Internal.Runtime.Augments", "RuntimeAugments");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeAugments>.NativeClassPtr);
			RuntimeAugments.NativeFieldInfoPtr_s_reflectionExecutionDomainCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAugments>.NativeClassPtr, "s_reflectionExecutionDomainCallbacks");
			RuntimeAugments.NativeMethodInfoPtr_ReportUnhandledException_Public_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAugments>.NativeClassPtr, 100663944);
			RuntimeAugments.NativeMethodInfoPtr_get_Callbacks_Internal_Static_get_ReflectionExecutionDomainCallbacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAugments>.NativeClassPtr, 100663945);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeAugments(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001F11C File Offset: 0x0001D31C
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0001F147 File Offset: 0x0001D347
		public unsafe static ReflectionExecutionDomainCallbacks s_reflectionExecutionDomainCallbacks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RuntimeAugments.NativeFieldInfoPtr_s_reflectionExecutionDomainCallbacks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionExecutionDomainCallbacks>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeAugments.NativeFieldInfoPtr_s_reflectionExecutionDomainCallbacks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeFieldInfoPtr_s_reflectionExecutionDomainCallbacks;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_ReportUnhandledException_Public_Static_Void_Exception_0;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeMethodInfoPtr_get_Callbacks_Internal_Static_get_ReflectionExecutionDomainCallbacks_0;
	}
}
