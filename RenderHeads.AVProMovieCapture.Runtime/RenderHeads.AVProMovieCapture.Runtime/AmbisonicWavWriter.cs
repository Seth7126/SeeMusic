using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000003 RID: 3
	public class AmbisonicWavWriter : MonoBehaviour
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000029D8 File Offset: 0x00000BD8
		public unsafe AmbisonicOrder Order
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_get_Order_Public_get_AmbisonicOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002A28 File Offset: 0x00000C28
		public unsafe AmbisonicFormat Format
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_get_Format_Public_get_AmbisonicFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002A78 File Offset: 0x00000C78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047995, RefRangeEnd = 1047996, XrefRangeStart = 1047986, XrefRangeEnd = 1047995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSource(AmbisonicSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_AddSource_Internal_Void_AmbisonicSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002AD4 File Offset: 0x00000CD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048003, RefRangeEnd = 1048004, XrefRangeStart = 1047996, XrefRangeEnd = 1048003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSource(AmbisonicSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_RemoveSource_Internal_Void_AmbisonicSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002B30 File Offset: 0x00000D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048004, XrefRangeEnd = 1048005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B74 File Offset: 0x00000D74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048013, RefRangeEnd = 1048014, XrefRangeStart = 1048005, XrefRangeEnd = 1048013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupSource(AmbisonicSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_SetupSource_Private_Void_AmbisonicSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002BD0 File Offset: 0x00000DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048014, XrefRangeEnd = 1048016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleCapturing(bool isCapturing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isCapturing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_ToggleCapturing_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002C24 File Offset: 0x00000E24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1048075, RefRangeEnd = 1048077, XrefRangeStart = 1048016, XrefRangeEnd = 1048075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_StartCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002C68 File Offset: 0x00000E68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1048085, RefRangeEnd = 1048088, XrefRangeStart = 1048077, XrefRangeEnd = 1048085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_StopCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002CAC File Offset: 0x00000EAC
		[CallerCount(0)]
		public unsafe bool IsCapturing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_IsCapturing_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002CFC File Offset: 0x00000EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048088, XrefRangeEnd = 1048097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002D40 File Offset: 0x00000F40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048113, RefRangeEnd = 1048114, XrefRangeStart = 1048097, XrefRangeEnd = 1048113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessSources(bool isDraining)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isDraining;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_ProcessSources_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002D94 File Offset: 0x00000F94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1048120, RefRangeEnd = 1048122, XrefRangeStart = 1048114, XrefRangeEnd = 1048120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MixSamples(Il2CppStructArray<float> samples, int sampleCount, bool addSamples)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addSamples;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_MixSamples_Internal_Void_Il2CppStructArray_1_Single_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002E14 File Offset: 0x00001014
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048123, RefRangeEnd = 1048124, XrefRangeStart = 1048122, XrefRangeEnd = 1048123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushWavWriter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr_FlushWavWriter_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002E58 File Offset: 0x00001058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048124, XrefRangeEnd = 1048137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmbisonicWavWriter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicWavWriter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002EA4 File Offset: 0x000010A4
		// Note: this type is marked as 'beforefieldinit'.
		static AmbisonicWavWriter()
		{
			Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "AmbisonicWavWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr);
			AmbisonicWavWriter.NativeFieldInfoPtr__capture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_capture");
			AmbisonicWavWriter.NativeFieldInfoPtr__order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_order");
			AmbisonicWavWriter.NativeFieldInfoPtr__format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_format");
			AmbisonicWavWriter.NativeFieldInfoPtr__filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_filename");
			AmbisonicWavWriter.NativeFieldInfoPtr__bufferCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_bufferCount");
			AmbisonicWavWriter.NativeFieldInfoPtr__outSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_outSamples");
			AmbisonicWavWriter.NativeFieldInfoPtr__wavWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_wavWriter");
			AmbisonicWavWriter.NativeFieldInfoPtr__sources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_sources");
			AmbisonicWavWriter.NativeFieldInfoPtr__pendingSampleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, "_pendingSampleCount");
			AmbisonicWavWriter.NativeMethodInfoPtr_get_Order_Public_get_AmbisonicOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663309);
			AmbisonicWavWriter.NativeMethodInfoPtr_get_Format_Public_get_AmbisonicFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663310);
			AmbisonicWavWriter.NativeMethodInfoPtr_AddSource_Internal_Void_AmbisonicSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663311);
			AmbisonicWavWriter.NativeMethodInfoPtr_RemoveSource_Internal_Void_AmbisonicSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663312);
			AmbisonicWavWriter.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663313);
			AmbisonicWavWriter.NativeMethodInfoPtr_SetupSource_Private_Void_AmbisonicSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663314);
			AmbisonicWavWriter.NativeMethodInfoPtr_ToggleCapturing_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663315);
			AmbisonicWavWriter.NativeMethodInfoPtr_StartCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663316);
			AmbisonicWavWriter.NativeMethodInfoPtr_StopCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663317);
			AmbisonicWavWriter.NativeMethodInfoPtr_IsCapturing_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663318);
			AmbisonicWavWriter.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663319);
			AmbisonicWavWriter.NativeMethodInfoPtr_ProcessSources_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663320);
			AmbisonicWavWriter.NativeMethodInfoPtr_MixSamples_Internal_Void_Il2CppStructArray_1_Single_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663321);
			AmbisonicWavWriter.NativeMethodInfoPtr_FlushWavWriter_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663322);
			AmbisonicWavWriter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicWavWriter>.NativeClassPtr, 100663323);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002638 File Offset: 0x00000838
		public AmbisonicWavWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000030B4 File Offset: 0x000012B4
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000030E8 File Offset: 0x000012E8
		public unsafe CaptureBase _capture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__capture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__capture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003110 File Offset: 0x00001310
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00003138 File Offset: 0x00001338
		public unsafe AmbisonicOrder _order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__order);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__order)) = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000315C File Offset: 0x0000135C
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00003184 File Offset: 0x00001384
		public unsafe AmbisonicFormat _format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__format)) = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000031A8 File Offset: 0x000013A8
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000031D1 File Offset: 0x000013D1
		public unsafe string _filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000031F8 File Offset: 0x000013F8
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003220 File Offset: 0x00001420
		public unsafe int _bufferCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__bufferCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__bufferCount)) = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003244 File Offset: 0x00001444
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003278 File Offset: 0x00001478
		public unsafe Il2CppStructArray<float> _outSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__outSamples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__outSamples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000032A0 File Offset: 0x000014A0
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000032D4 File Offset: 0x000014D4
		public unsafe WavWriter _wavWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__wavWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WavWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__wavWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000032FC File Offset: 0x000014FC
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003330 File Offset: 0x00001530
		public unsafe List<AmbisonicSource> _sources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__sources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmbisonicSource>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__sources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003358 File Offset: 0x00001558
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003380 File Offset: 0x00001580
		public unsafe int _pendingSampleCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__pendingSampleCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicWavWriter.NativeFieldInfoPtr__pendingSampleCount)) = value;
			}
		}

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr__capture;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr__order;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr__format;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr__filename;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr__bufferCount;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr__outSamples;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr__wavWriter;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr__sources;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr__pendingSampleCount;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_get_Order_Public_get_AmbisonicOrder_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_get_Format_Public_get_AmbisonicFormat_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_AddSource_Internal_Void_AmbisonicSource_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSource_Internal_Void_AmbisonicSource_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_SetupSource_Private_Void_AmbisonicSource_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_ToggleCapturing_Private_Void_Boolean_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Private_Void_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Private_Void_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_IsCapturing_Private_Boolean_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSources_Private_Void_Boolean_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_MixSamples_Internal_Void_Il2CppStructArray_1_Single_Int32_Boolean_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_FlushWavWriter_Private_Void_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
