using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x0200002F RID: 47
	public static class DependencyInjector : Object
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00006498 File Offset: 0x00004698
		public unsafe static ISystemDependencyProvider SystemProvider
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1186984, RefRangeEnd = 1186985, XrefRangeStart = 1186941, XrefRangeEnd = 1186984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyInjector.NativeMethodInfoPtr_get_SystemProvider_Internal_Static_get_ISystemDependencyProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISystemDependencyProvider>(intPtr3) : null;
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000064E0 File Offset: 0x000046E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187002, RefRangeEnd = 1187004, XrefRangeStart = 1186985, XrefRangeEnd = 1187002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(ISystemDependencyProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyInjector.NativeMethodInfoPtr_Register_Internal_Static_Void_ISystemDependencyProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000652C File Offset: 0x0000472C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187004, XrefRangeEnd = 1187022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISystemDependencyProvider ReflectionLoad()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyInjector.NativeMethodInfoPtr_ReflectionLoad_Private_Static_ISystemDependencyProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISystemDependencyProvider>(intPtr3) : null;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006574 File Offset: 0x00004774
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyInjector()
		{
			Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "DependencyInjector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr);
			DependencyInjector.NativeFieldInfoPtr_locker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr, "locker");
			DependencyInjector.NativeFieldInfoPtr_systemDependency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr, "systemDependency");
			DependencyInjector.NativeMethodInfoPtr_get_SystemProvider_Internal_Static_get_ISystemDependencyProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr, 100663387);
			DependencyInjector.NativeMethodInfoPtr_Register_Internal_Static_Void_ISystemDependencyProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr, 100663388);
			DependencyInjector.NativeMethodInfoPtr_ReflectionLoad_Private_Static_ISystemDependencyProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyInjector>.NativeClassPtr, 100663389);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000215C File Offset: 0x0000035C
		public DependencyInjector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00006608 File Offset: 0x00004808
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00006633 File Offset: 0x00004833
		public unsafe static Object locker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DependencyInjector.NativeFieldInfoPtr_locker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DependencyInjector.NativeFieldInfoPtr_locker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00006648 File Offset: 0x00004848
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00006673 File Offset: 0x00004873
		public unsafe static ISystemDependencyProvider systemDependency
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DependencyInjector.NativeFieldInfoPtr_systemDependency, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISystemDependencyProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DependencyInjector.NativeFieldInfoPtr_systemDependency, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeFieldInfoPtr_locker;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeFieldInfoPtr_systemDependency;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_get_SystemProvider_Internal_Static_get_ISystemDependencyProvider_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_Register_Internal_Static_Void_ISystemDependencyProvider_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_ReflectionLoad_Private_Static_ISystemDependencyProvider_0;
	}
}
