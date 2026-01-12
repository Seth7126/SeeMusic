using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Burst
{
	// Token: 0x02000005 RID: 5
	public static class BurstCompiler : Object
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000021E8 File Offset: 0x000003E8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DummyMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompiler.NativeMethodInfoPtr_DummyMethod_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000221C File Offset: 0x0000041C
		// Note: this type is marked as 'beforefieldinit'.
		static BurstCompiler()
		{
			Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Burst.dll", "Unity.Burst", "BurstCompiler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr);
			BurstCompiler.NativeFieldInfoPtr__IsEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr, "_IsEnabled");
			BurstCompiler.NativeFieldInfoPtr_Options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr, "Options");
			BurstCompiler.NativeFieldInfoPtr_DummyMethodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr, "DummyMethodInfo");
			BurstCompiler.NativeMethodInfoPtr_DummyMethod_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr, 100663300);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000229C File Offset: 0x0000049C
		public BurstCompiler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000022A8 File Offset: 0x000004A8
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000022C6 File Offset: 0x000004C6
		public unsafe static bool _IsEnabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BurstCompiler.NativeFieldInfoPtr__IsEnabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstCompiler.NativeFieldInfoPtr__IsEnabled, (void*)(&value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000022D8 File Offset: 0x000004D8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002303 File Offset: 0x00000503
		public unsafe static BurstCompilerOptions Options
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstCompiler.NativeFieldInfoPtr_Options, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BurstCompilerOptions>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstCompiler.NativeFieldInfoPtr_Options, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002318 File Offset: 0x00000518
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002343 File Offset: 0x00000543
		public unsafe static MethodInfo DummyMethodInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BurstCompiler.NativeFieldInfoPtr_DummyMethodInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstCompiler.NativeFieldInfoPtr_DummyMethodInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr__IsEnabled;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_Options;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_DummyMethodInfo;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_DummyMethod_Private_Static_Void_0;

		// Token: 0x02000006 RID: 6
		public class FakeDelegate : Object
		{
			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000013 RID: 19 RVA: 0x00002358 File Offset: 0x00000558
			public unsafe MethodInfo Method
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompiler.FakeDelegate.NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
				}
			}

			// Token: 0x06000014 RID: 20 RVA: 0x000023B0 File Offset: 0x000005B0
			// Note: this type is marked as 'beforefieldinit'.
			static FakeDelegate()
			{
				Il2CppClassPointerStore<BurstCompiler.FakeDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BurstCompiler>.NativeClassPtr, "FakeDelegate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstCompiler.FakeDelegate>.NativeClassPtr);
				BurstCompiler.FakeDelegate.NativeFieldInfoPtr_field_Private_MethodInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompiler.FakeDelegate>.NativeClassPtr, "<Method>k__BackingField");
				BurstCompiler.FakeDelegate.NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompiler.FakeDelegate>.NativeClassPtr, 100663302);
			}

			// Token: 0x06000015 RID: 21 RVA: 0x0000229C File Offset: 0x0000049C
			public FakeDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000016 RID: 22 RVA: 0x00002404 File Offset: 0x00000604
			// (set) Token: 0x06000017 RID: 23 RVA: 0x00002438 File Offset: 0x00000638
			public unsafe MethodInfo field_Private_MethodInfo_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompiler.FakeDelegate.NativeFieldInfoPtr_field_Private_MethodInfo_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompiler.FakeDelegate.NativeFieldInfoPtr_field_Private_MethodInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000008 RID: 8
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodInfo_0;

			// Token: 0x04000009 RID: 9
			private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0;
		}
	}
}
