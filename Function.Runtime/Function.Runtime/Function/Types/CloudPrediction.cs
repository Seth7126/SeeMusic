using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class CloudPrediction : Prediction
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00004A1C File Offset: 0x00002C1C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CloudPrediction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CloudPrediction.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004A68 File Offset: 0x00002C68
		// Note: this type is marked as 'beforefieldinit'.
		static CloudPrediction()
		{
			Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "CloudPrediction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr);
			CloudPrediction.NativeFieldInfoPtr_results = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr, "results");
			CloudPrediction.NativeFieldInfoPtr_latency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr, "latency");
			CloudPrediction.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr, "error");
			CloudPrediction.NativeFieldInfoPtr_logs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr, "logs");
			CloudPrediction.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CloudPrediction>.NativeClassPtr, 100663333);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004AFC File Offset: 0x00002CFC
		public CloudPrediction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00004B08 File Offset: 0x00002D08
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00004B3C File Offset: 0x00002D3C
		public unsafe Il2CppReferenceArray<Object> results
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_results);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_results), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004B64 File Offset: 0x00002D64
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00004B98 File Offset: 0x00002D98
		public unsafe Nullable<float> latency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_latency);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_latency), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004BC0 File Offset: 0x00002DC0
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00004BE9 File Offset: 0x00002DE9
		public unsafe string error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_error);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_error), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004C10 File Offset: 0x00002E10
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00004C39 File Offset: 0x00002E39
		public unsafe string logs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_logs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CloudPrediction.NativeFieldInfoPtr_logs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_results;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_latency;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_error;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_logs;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
