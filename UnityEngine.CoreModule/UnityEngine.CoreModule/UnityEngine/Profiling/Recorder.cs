using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;

namespace UnityEngine.Profiling
{
	// Token: 0x020006B5 RID: 1717
	public sealed class Recorder : Object
	{
		// Token: 0x060023A7 RID: 9127 RVA: 0x000718F4 File Offset: 0x0006FAF4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Recorder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Recorder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x00071940 File Offset: 0x0006FB40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836672, XrefRangeEnd = 836677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Recorder(Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Recorder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr__ctor_Internal_Void_ProfilerRecorderHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x000719A0 File Offset: 0x0006FBA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836677, XrefRangeEnd = 836682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x000719E4 File Offset: 0x0006FBE4
		// (set) Token: 0x060023AB RID: 9131 RVA: 0x00071A34 File Offset: 0x0006FC34
		public unsafe bool enabled
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 836683, RefRangeEnd = 836689, XrefRangeStart = 836682, XrefRangeEnd = 836683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 836695, RefRangeEnd = 836701, XrefRangeStart = 836689, XrefRangeEnd = 836695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x00071A88 File Offset: 0x0006FC88
		public unsafe long elapsedNanoseconds
		{
			[CallerCount(93)]
			[CachedScanResults(RefRangeStart = 836703, RefRangeEnd = 836796, XrefRangeStart = 836701, XrefRangeEnd = 836703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_get_elapsedNanoseconds_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x00071AD8 File Offset: 0x0006FCD8
		public unsafe long gpuElapsedNanoseconds
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 836798, RefRangeEnd = 836799, XrefRangeStart = 836796, XrefRangeEnd = 836798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_get_gpuElapsedNanoseconds_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060023AE RID: 9134 RVA: 0x00071B28 File Offset: 0x0006FD28
		public unsafe int sampleBlockCount
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 836802, RefRangeEnd = 836804, XrefRangeStart = 836799, XrefRangeEnd = 836802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_get_sampleBlockCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x00071B78 File Offset: 0x0006FD78
		public unsafe int gpuSampleBlockCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 836807, RefRangeEnd = 836808, XrefRangeStart = 836804, XrefRangeEnd = 836807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_get_gpuSampleBlockCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x00071BC8 File Offset: 0x0006FDC8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 836695, RefRangeEnd = 836701, XrefRangeStart = 836695, XrefRangeEnd = 836701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEnabled(bool state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Recorder.NativeMethodInfoPtr_SetEnabled_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x00071C1C File Offset: 0x0006FE1C
		// Note: this type is marked as 'beforefieldinit'.
		static Recorder()
		{
			Il2CppClassPointerStore<Recorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Profiling", "Recorder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Recorder>.NativeClassPtr);
			Recorder.NativeFieldInfoPtr_s_RecorderDefaultOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorder>.NativeClassPtr, "s_RecorderDefaultOptions");
			Recorder.NativeFieldInfoPtr_s_InvalidRecorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorder>.NativeClassPtr, "s_InvalidRecorder");
			Recorder.NativeFieldInfoPtr_m_RecorderCPU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorder>.NativeClassPtr, "m_RecorderCPU");
			Recorder.NativeFieldInfoPtr_m_RecorderGPU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Recorder>.NativeClassPtr, "m_RecorderGPU");
			Recorder.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665958);
			Recorder.NativeMethodInfoPtr__ctor_Internal_Void_ProfilerRecorderHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665959);
			Recorder.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665960);
			Recorder.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665961);
			Recorder.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665962);
			Recorder.NativeMethodInfoPtr_get_elapsedNanoseconds_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665963);
			Recorder.NativeMethodInfoPtr_get_gpuElapsedNanoseconds_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665964);
			Recorder.NativeMethodInfoPtr_get_sampleBlockCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665965);
			Recorder.NativeMethodInfoPtr_get_gpuSampleBlockCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665966);
			Recorder.NativeMethodInfoPtr_SetEnabled_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Recorder>.NativeClassPtr, 100665967);
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Recorder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x00071D64 File Offset: 0x0006FF64
		// (set) Token: 0x060023B4 RID: 9140 RVA: 0x00071D82 File Offset: 0x0006FF82
		public unsafe static Unity.Profiling.ProfilerRecorderOptions s_RecorderDefaultOptions
		{
			get
			{
				Unity.Profiling.ProfilerRecorderOptions profilerRecorderOptions;
				IL2CPP.il2cpp_field_static_get_value(Recorder.NativeFieldInfoPtr_s_RecorderDefaultOptions, (void*)(&profilerRecorderOptions));
				return profilerRecorderOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Recorder.NativeFieldInfoPtr_s_RecorderDefaultOptions, (void*)(&value));
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x00071D94 File Offset: 0x0006FF94
		// (set) Token: 0x060023B6 RID: 9142 RVA: 0x00071DBF File Offset: 0x0006FFBF
		public unsafe static Recorder s_InvalidRecorder
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Recorder.NativeFieldInfoPtr_s_InvalidRecorder, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Recorder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Recorder.NativeFieldInfoPtr_s_InvalidRecorder, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060023B7 RID: 9143 RVA: 0x00071DD4 File Offset: 0x0006FFD4
		// (set) Token: 0x060023B8 RID: 9144 RVA: 0x00071DFC File Offset: 0x0006FFFC
		public unsafe Unity.Profiling.ProfilerRecorder m_RecorderCPU
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorder.NativeFieldInfoPtr_m_RecorderCPU);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorder.NativeFieldInfoPtr_m_RecorderCPU)) = value;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x00071E20 File Offset: 0x00070020
		// (set) Token: 0x060023BA RID: 9146 RVA: 0x00071E48 File Offset: 0x00070048
		public unsafe Unity.Profiling.ProfilerRecorder m_RecorderGPU
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorder.NativeFieldInfoPtr_m_RecorderGPU);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Recorder.NativeFieldInfoPtr_m_RecorderGPU)) = value;
			}
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x00071E6C File Offset: 0x0007006C
		public static Recorder Get(string samplerName)
		{
			Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle profilerRecorderHandle = Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.Get(Unity.Profiling.ProfilerCategory.Any, samplerName);
			bool flag = !profilerRecorderHandle.Valid;
			Recorder recorder;
			if (flag)
			{
				recorder = Recorder.s_InvalidRecorder;
			}
			else
			{
				recorder = new Recorder(profilerRecorderHandle);
			}
			return recorder;
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool isValid
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x0000386C File Offset: 0x00001A6C
		public void FilterToCurrentThread()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x0000386C File Offset: 0x00001A6C
		public void CollectFromAllThreads()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040015ED RID: 5613
		private static readonly IntPtr NativeFieldInfoPtr_s_RecorderDefaultOptions;

		// Token: 0x040015EE RID: 5614
		private static readonly IntPtr NativeFieldInfoPtr_s_InvalidRecorder;

		// Token: 0x040015EF RID: 5615
		private static readonly IntPtr NativeFieldInfoPtr_m_RecorderCPU;

		// Token: 0x040015F0 RID: 5616
		private static readonly IntPtr NativeFieldInfoPtr_m_RecorderGPU;

		// Token: 0x040015F1 RID: 5617
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040015F2 RID: 5618
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ProfilerRecorderHandle_0;

		// Token: 0x040015F3 RID: 5619
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040015F4 RID: 5620
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0;

		// Token: 0x040015F5 RID: 5621
		private static readonly IntPtr NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0;

		// Token: 0x040015F6 RID: 5622
		private static readonly IntPtr NativeMethodInfoPtr_get_elapsedNanoseconds_Public_get_Int64_0;

		// Token: 0x040015F7 RID: 5623
		private static readonly IntPtr NativeMethodInfoPtr_get_gpuElapsedNanoseconds_Public_get_Int64_0;

		// Token: 0x040015F8 RID: 5624
		private static readonly IntPtr NativeMethodInfoPtr_get_sampleBlockCount_Public_get_Int32_0;

		// Token: 0x040015F9 RID: 5625
		private static readonly IntPtr NativeMethodInfoPtr_get_gpuSampleBlockCount_Public_get_Int32_0;

		// Token: 0x040015FA RID: 5626
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabled_Private_Void_Boolean_0;
	}
}
