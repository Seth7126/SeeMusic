using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x0200006F RID: 111
	public static class NativeLeakDetection : Object
	{
		// Token: 0x06000201 RID: 513 RVA: 0x000071B8 File Offset: 0x000053B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748787, XrefRangeEnd = 748789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeLeakDetection.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000072D0 File Offset: 0x000054D0
		// (set) Token: 0x06000202 RID: 514 RVA: 0x000071EC File Offset: 0x000053EC
		public unsafe static NativeLeakDetectionMode Mode
		{
			get
			{
				bool flag = NativeLeakDetection.s_NativeLeakDetectionMode == 0;
				if (flag)
				{
					NativeLeakDetection.Initialize();
				}
				return (NativeLeakDetectionMode)NativeLeakDetection.s_NativeLeakDetectionMode;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 748791, RefRangeEnd = 748794, XrefRangeStart = 748789, XrefRangeEnd = 748791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeLeakDetection.NativeMethodInfoPtr_set_Mode_Public_Static_set_Void_NativeLeakDetectionMode_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00007234 File Offset: 0x00005434
		// Note: this type is marked as 'beforefieldinit'.
		static NativeLeakDetection()
		{
			Il2CppClassPointerStore<NativeLeakDetection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeLeakDetection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeLeakDetection>.NativeClassPtr);
			NativeLeakDetection.NativeFieldInfoPtr_s_NativeLeakDetectionMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeLeakDetection>.NativeClassPtr, "s_NativeLeakDetectionMode");
			NativeLeakDetection.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeLeakDetection>.NativeClassPtr, 100663393);
			NativeLeakDetection.NativeMethodInfoPtr_set_Mode_Public_Static_set_Void_NativeLeakDetectionMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeLeakDetection>.NativeClassPtr, 100663394);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000039F2 File Offset: 0x00001BF2
		public NativeLeakDetection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000072A0 File Offset: 0x000054A0
		// (set) Token: 0x06000206 RID: 518 RVA: 0x000072BE File Offset: 0x000054BE
		public unsafe static int s_NativeLeakDetectionMode
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(NativeLeakDetection.NativeFieldInfoPtr_s_NativeLeakDetectionMode, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeLeakDetection.NativeFieldInfoPtr_s_NativeLeakDetectionMode, (void*)(&value));
			}
		}

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeFieldInfoPtr_s_NativeLeakDetectionMode;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_set_Mode_Public_Static_set_Void_NativeLeakDetectionMode_0;
	}
}
