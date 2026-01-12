using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000041 RID: 65
	public class RenderGraphDebugParams : Object
	{
		// Token: 0x0600035C RID: 860 RVA: 0x0000FCA4 File Offset: 0x0000DEA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924383, RefRangeEnd = 924384, XrefRangeStart = 924237, XrefRangeEnd = 924383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDebug(string name, DebugUI.Panel debugPanel = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(debugPanel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr_RegisterDebug_Public_Void_String_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000FD18 File Offset: 0x0000DF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924384, XrefRangeEnd = 924390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnRegisterDebug(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr_UnRegisterDebug_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000FD74 File Offset: 0x0000DF74
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphDebugParams()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000FDC0 File Offset: 0x0000DFC0
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__10_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_0_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000FE10 File Offset: 0x0000E010
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__10_1(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_1_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000FE64 File Offset: 0x0000E064
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__10_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_2_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__10_3(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_3_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000FF08 File Offset: 0x0000E108
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__10_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_4_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000FF58 File Offset: 0x0000E158
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__10_5(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_5_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000FFAC File Offset: 0x0000E1AC
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__10_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_6_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__10_7(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_7_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00010050 File Offset: 0x0000E250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924390, XrefRangeEnd = 924396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RegisterDebug_b__10_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_8_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00010094 File Offset: 0x0000E294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924396, XrefRangeEnd = 924402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RegisterDebug_b__10_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_9_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000100D8 File Offset: 0x0000E2D8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphDebugParams()
		{
			Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphDebugParams");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr);
			RenderGraphDebugParams.NativeFieldInfoPtr_m_DebugItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "m_DebugItems");
			RenderGraphDebugParams.NativeFieldInfoPtr_m_DebugPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "m_DebugPanel");
			RenderGraphDebugParams.NativeFieldInfoPtr_clearRenderTargetsAtCreation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "clearRenderTargetsAtCreation");
			RenderGraphDebugParams.NativeFieldInfoPtr_clearRenderTargetsAtRelease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "clearRenderTargetsAtRelease");
			RenderGraphDebugParams.NativeFieldInfoPtr_disablePassCulling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "disablePassCulling");
			RenderGraphDebugParams.NativeFieldInfoPtr_immediateMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "immediateMode");
			RenderGraphDebugParams.NativeFieldInfoPtr_enableLogging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "enableLogging");
			RenderGraphDebugParams.NativeFieldInfoPtr_logFrameInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "logFrameInformation");
			RenderGraphDebugParams.NativeFieldInfoPtr_logResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "logResources");
			RenderGraphDebugParams.NativeMethodInfoPtr_RegisterDebug_Public_Void_String_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663555);
			RenderGraphDebugParams.NativeMethodInfoPtr_UnRegisterDebug_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663556);
			RenderGraphDebugParams.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663557);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_0_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663558);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_1_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663559);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_2_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663560);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_3_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663561);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_4_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663562);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_5_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663563);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_6_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663564);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_7_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663565);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_8_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663566);
			RenderGraphDebugParams.NativeMethodInfoPtr__RegisterDebug_b__10_9_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, 100663567);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphDebugParams(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600036B RID: 875 RVA: 0x000102C0 File Offset: 0x0000E4C0
		// (set) Token: 0x0600036C RID: 876 RVA: 0x000102F4 File Offset: 0x0000E4F4
		public unsafe Il2CppReferenceArray<DebugUI.Widget> m_DebugItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_m_DebugItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugUI.Widget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_m_DebugItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0001031C File Offset: 0x0000E51C
		// (set) Token: 0x0600036E RID: 878 RVA: 0x00010350 File Offset: 0x0000E550
		public unsafe DebugUI.Panel m_DebugPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_m_DebugPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_m_DebugPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00010378 File Offset: 0x0000E578
		// (set) Token: 0x06000370 RID: 880 RVA: 0x000103A0 File Offset: 0x0000E5A0
		public unsafe bool clearRenderTargetsAtCreation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_clearRenderTargetsAtCreation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_clearRenderTargetsAtCreation)) = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000103C4 File Offset: 0x0000E5C4
		// (set) Token: 0x06000372 RID: 882 RVA: 0x000103EC File Offset: 0x0000E5EC
		public unsafe bool clearRenderTargetsAtRelease
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_clearRenderTargetsAtRelease);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_clearRenderTargetsAtRelease)) = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00010410 File Offset: 0x0000E610
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00010438 File Offset: 0x0000E638
		public unsafe bool disablePassCulling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_disablePassCulling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_disablePassCulling)) = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0001045C File Offset: 0x0000E65C
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00010484 File Offset: 0x0000E684
		public unsafe bool immediateMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_immediateMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_immediateMode)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000377 RID: 887 RVA: 0x000104A8 File Offset: 0x0000E6A8
		// (set) Token: 0x06000378 RID: 888 RVA: 0x000104D0 File Offset: 0x0000E6D0
		public unsafe bool enableLogging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_enableLogging);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_enableLogging)) = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000104F4 File Offset: 0x0000E6F4
		// (set) Token: 0x0600037A RID: 890 RVA: 0x0001051C File Offset: 0x0000E71C
		public unsafe bool logFrameInformation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_logFrameInformation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_logFrameInformation)) = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00010540 File Offset: 0x0000E740
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00010568 File Offset: 0x0000E768
		public unsafe bool logResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_logResources);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDebugParams.NativeFieldInfoPtr_logResources)) = value;
			}
		}

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugItems;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugPanel;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_clearRenderTargetsAtCreation;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_clearRenderTargetsAtRelease;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_disablePassCulling;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeFieldInfoPtr_immediateMode;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeFieldInfoPtr_enableLogging;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_logFrameInformation;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeFieldInfoPtr_logResources;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDebug_Public_Void_String_Panel_0;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr_UnRegisterDebug_Public_Void_String_0;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_0_Private_Boolean_0;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_1_Private_Void_Boolean_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_2_Private_Boolean_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_3_Private_Void_Boolean_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_4_Private_Boolean_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_5_Private_Void_Boolean_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_6_Private_Boolean_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_7_Private_Void_Boolean_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_8_Private_Void_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__10_9_Private_Void_0;

		// Token: 0x02000042 RID: 66
		public static class Strings : Object
		{
			// Token: 0x0600037D RID: 893 RVA: 0x0001058C File Offset: 0x0000E78C
			// Note: this type is marked as 'beforefieldinit'.
			static Strings()
			{
				Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphDebugParams>.NativeClassPtr, "Strings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr);
				RenderGraphDebugParams.Strings.NativeFieldInfoPtr_ClearRenderTargetsAtCreation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr, "ClearRenderTargetsAtCreation");
				RenderGraphDebugParams.Strings.NativeFieldInfoPtr_DisablePassCulling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr, "DisablePassCulling");
				RenderGraphDebugParams.Strings.NativeFieldInfoPtr_ImmediateMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr, "ImmediateMode");
				RenderGraphDebugParams.Strings.NativeFieldInfoPtr_EnableLogging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr, "EnableLogging");
				RenderGraphDebugParams.Strings.NativeFieldInfoPtr_LogFrameInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr, "LogFrameInformation");
				RenderGraphDebugParams.Strings.NativeFieldInfoPtr_LogResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDebugParams.Strings>.NativeClassPtr, "LogResources");
			}

			// Token: 0x0600037E RID: 894 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Strings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x0600037F RID: 895 RVA: 0x00010630 File Offset: 0x0000E830
			// (set) Token: 0x06000380 RID: 896 RVA: 0x00010673 File Offset: 0x0000E873
			public unsafe static DebugUI.Widget.NameAndTooltip ClearRenderTargetsAtCreation
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_ClearRenderTargetsAtCreation, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_ClearRenderTargetsAtCreation, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x06000381 RID: 897 RVA: 0x00010690 File Offset: 0x0000E890
			// (set) Token: 0x06000382 RID: 898 RVA: 0x000106D3 File Offset: 0x0000E8D3
			public unsafe static DebugUI.Widget.NameAndTooltip DisablePassCulling
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_DisablePassCulling, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_DisablePassCulling, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x06000383 RID: 899 RVA: 0x000106F0 File Offset: 0x0000E8F0
			// (set) Token: 0x06000384 RID: 900 RVA: 0x00010733 File Offset: 0x0000E933
			public unsafe static DebugUI.Widget.NameAndTooltip ImmediateMode
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_ImmediateMode, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_ImmediateMode, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06000385 RID: 901 RVA: 0x00010750 File Offset: 0x0000E950
			// (set) Token: 0x06000386 RID: 902 RVA: 0x00010793 File Offset: 0x0000E993
			public unsafe static DebugUI.Widget.NameAndTooltip EnableLogging
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_EnableLogging, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_EnableLogging, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000387 RID: 903 RVA: 0x000107B0 File Offset: 0x0000E9B0
			// (set) Token: 0x06000388 RID: 904 RVA: 0x000107F3 File Offset: 0x0000E9F3
			public unsafe static DebugUI.Widget.NameAndTooltip LogFrameInformation
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_LogFrameInformation, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_LogFrameInformation, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000389 RID: 905 RVA: 0x00010810 File Offset: 0x0000EA10
			// (set) Token: 0x0600038A RID: 906 RVA: 0x00010853 File Offset: 0x0000EA53
			public unsafe static DebugUI.Widget.NameAndTooltip LogResources
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_LogResources, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphDebugParams.Strings.NativeFieldInfoPtr_LogResources, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeFieldInfoPtr_ClearRenderTargetsAtCreation;

			// Token: 0x04000286 RID: 646
			private static readonly IntPtr NativeFieldInfoPtr_DisablePassCulling;

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeFieldInfoPtr_ImmediateMode;

			// Token: 0x04000288 RID: 648
			private static readonly IntPtr NativeFieldInfoPtr_EnableLogging;

			// Token: 0x04000289 RID: 649
			private static readonly IntPtr NativeFieldInfoPtr_LogFrameInformation;

			// Token: 0x0400028A RID: 650
			private static readonly IntPtr NativeFieldInfoPtr_LogResources;
		}
	}
}
