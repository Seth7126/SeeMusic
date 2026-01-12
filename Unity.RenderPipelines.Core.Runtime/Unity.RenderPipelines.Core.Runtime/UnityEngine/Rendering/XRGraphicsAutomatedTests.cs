using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020001A1 RID: 417
	public static class XRGraphicsAutomatedTests : Object
	{
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x0005DD4C File Offset: 0x0005BF4C
		public unsafe static bool activatedFromCommandLine
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphicsAutomatedTests.NativeMethodInfoPtr_get_activatedFromCommandLine_Private_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0005DD90 File Offset: 0x0005BF90
		public unsafe static bool enabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939485, XrefRangeEnd = 939489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphicsAutomatedTests.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0005DDD4 File Offset: 0x0005BFD4
		// Note: this type is marked as 'beforefieldinit'.
		static XRGraphicsAutomatedTests()
		{
			Il2CppClassPointerStore<XRGraphicsAutomatedTests>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "XRGraphicsAutomatedTests");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRGraphicsAutomatedTests>.NativeClassPtr);
			XRGraphicsAutomatedTests.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRGraphicsAutomatedTests>.NativeClassPtr, "<enabled>k__BackingField");
			XRGraphicsAutomatedTests.NativeFieldInfoPtr_running = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRGraphicsAutomatedTests>.NativeClassPtr, "running");
			XRGraphicsAutomatedTests.NativeMethodInfoPtr_get_activatedFromCommandLine_Private_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphicsAutomatedTests>.NativeClassPtr, 100665372);
			XRGraphicsAutomatedTests.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphicsAutomatedTests>.NativeClassPtr, 100665373);
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public XRGraphicsAutomatedTests(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0005DE54 File Offset: 0x0005C054
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x0005DE72 File Offset: 0x0005C072
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(XRGraphicsAutomatedTests.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRGraphicsAutomatedTests.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x0005DE84 File Offset: 0x0005C084
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x0005DEA2 File Offset: 0x0005C0A2
		public unsafe static bool running
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(XRGraphicsAutomatedTests.NativeFieldInfoPtr_running, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRGraphicsAutomatedTests.NativeFieldInfoPtr_running, (void*)(&value));
			}
		}

		// Token: 0x04000DEF RID: 3567
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x04000DF0 RID: 3568
		private static readonly IntPtr NativeFieldInfoPtr_running;

		// Token: 0x04000DF1 RID: 3569
		private static readonly IntPtr NativeMethodInfoPtr_get_activatedFromCommandLine_Private_Static_get_Boolean_0;

		// Token: 0x04000DF2 RID: 3570
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0;
	}
}
