using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000002 RID: 2
	public class AmbisonicSource : MonoBehaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047748, XrefRangeEnd = 1047772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047772, XrefRangeEnd = 1047789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D8 File Offset: 0x000002D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1047812, RefRangeEnd = 1047814, XrefRangeStart = 1047789, XrefRangeEnd = 1047812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(AmbisonicOrder order, AmbisonicChannelOrder channelOrder, AmbisonicNormalisation normalisation, int bufferCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref order;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelOrder;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normalisation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_Setup_Internal_Void_AmbisonicOrder_AmbisonicChannelOrder_AmbisonicNormalisation_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002168 File Offset: 0x00000368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047814, XrefRangeEnd = 1047824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDrawGizmos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021AC File Offset: 0x000003AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047824, XrefRangeEnd = 1047832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021F0 File Offset: 0x000003F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047832, XrefRangeEnd = 1047833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetListenerRelativePosition(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_SetListenerRelativePosition_Private_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002244 File Offset: 0x00000444
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1047846, RefRangeEnd = 1047850, XrefRangeStart = 1047833, XrefRangeEnd = 1047846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCoefficients()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_UpdateCoefficients_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002288 File Offset: 0x00000488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047850, XrefRangeEnd = 1047923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioFilterRead(Il2CppStructArray<float> samples, int channelCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022F4 File Offset: 0x000004F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1047949, RefRangeEnd = 1047951, XrefRangeStart = 1047923, XrefRangeEnd = 1047949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_FlushBuffers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002338 File Offset: 0x00000538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047951, XrefRangeEnd = 1047952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetFullBufferCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_GetFullBufferCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002388 File Offset: 0x00000588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047967, RefRangeEnd = 1047968, XrefRangeStart = 1047952, XrefRangeEnd = 1047967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSamplesToSink(bool isAdditive, bool isDraining)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isAdditive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDraining;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr_SendSamplesToSink_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023F0 File Offset: 0x000005F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1047968, XrefRangeEnd = 1047986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmbisonicSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbisonicSource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000243C File Offset: 0x0000063C
		// Note: this type is marked as 'beforefieldinit'.
		static AmbisonicSource()
		{
			Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "AmbisonicSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr);
			AmbisonicSource.NativeFieldInfoPtr__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_sink");
			AmbisonicSource.NativeFieldInfoPtr__listener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_listener");
			AmbisonicSource.NativeFieldInfoPtr__position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_position");
			AmbisonicSource.NativeFieldInfoPtr__order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_order");
			AmbisonicSource.NativeFieldInfoPtr__channelOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_channelOrder");
			AmbisonicSource.NativeFieldInfoPtr__normalisation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_normalisation");
			AmbisonicSource.NativeFieldInfoPtr__sourceInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_sourceInstance");
			AmbisonicSource.NativeFieldInfoPtr__activeSampleIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_activeSampleIndex");
			AmbisonicSource.NativeFieldInfoPtr__activeSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_activeSamples");
			AmbisonicSource.NativeFieldInfoPtr__fullBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_fullBuffers");
			AmbisonicSource.NativeFieldInfoPtr__emptyBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, "_emptyBuffers");
			AmbisonicSource.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663297);
			AmbisonicSource.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663298);
			AmbisonicSource.NativeMethodInfoPtr_Setup_Internal_Void_AmbisonicOrder_AmbisonicChannelOrder_AmbisonicNormalisation_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663299);
			AmbisonicSource.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663300);
			AmbisonicSource.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663301);
			AmbisonicSource.NativeMethodInfoPtr_SetListenerRelativePosition_Private_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663302);
			AmbisonicSource.NativeMethodInfoPtr_UpdateCoefficients_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663303);
			AmbisonicSource.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663304);
			AmbisonicSource.NativeMethodInfoPtr_FlushBuffers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663305);
			AmbisonicSource.NativeMethodInfoPtr_GetFullBufferCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663306);
			AmbisonicSource.NativeMethodInfoPtr_SendSamplesToSink_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663307);
			AmbisonicSource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbisonicSource>.NativeClassPtr, 100663308);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002638 File Offset: 0x00000838
		public AmbisonicSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002644 File Offset: 0x00000844
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002678 File Offset: 0x00000878
		public unsafe AmbisonicWavWriter _sink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__sink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmbisonicWavWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000026A0 File Offset: 0x000008A0
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000026D4 File Offset: 0x000008D4
		public unsafe Transform _listener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__listener);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__listener), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000026FC File Offset: 0x000008FC
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002724 File Offset: 0x00000924
		public unsafe Vector3 _position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__position)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002770 File Offset: 0x00000970
		public unsafe AmbisonicOrder _order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__order);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__order)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002794 File Offset: 0x00000994
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000027BC File Offset: 0x000009BC
		public unsafe AmbisonicChannelOrder _channelOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__channelOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__channelOrder)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000027E0 File Offset: 0x000009E0
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002808 File Offset: 0x00000A08
		public unsafe AmbisonicNormalisation _normalisation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__normalisation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__normalisation)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000282C File Offset: 0x00000A2C
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002854 File Offset: 0x00000A54
		public unsafe IntPtr _sourceInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__sourceInstance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__sourceInstance)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002878 File Offset: 0x00000A78
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000028A0 File Offset: 0x00000AA0
		public unsafe int _activeSampleIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__activeSampleIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__activeSampleIndex)) = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000028C4 File Offset: 0x00000AC4
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000028F8 File Offset: 0x00000AF8
		public unsafe Il2CppStructArray<float> _activeSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__activeSamples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__activeSamples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002920 File Offset: 0x00000B20
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002954 File Offset: 0x00000B54
		public unsafe Queue<Il2CppStructArray<float>> _fullBuffers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__fullBuffers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<Il2CppStructArray<float>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__fullBuffers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000297C File Offset: 0x00000B7C
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000029B0 File Offset: 0x00000BB0
		public unsafe Queue<Il2CppStructArray<float>> _emptyBuffers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__emptyBuffers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<Il2CppStructArray<float>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbisonicSource.NativeFieldInfoPtr__emptyBuffers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr__sink;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr__listener;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr__position;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr__order;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr__channelOrder;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr__normalisation;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr__sourceInstance;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr__activeSampleIndex;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr__activeSamples;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr__fullBuffers;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr__emptyBuffers;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Void_AmbisonicOrder_AmbisonicChannelOrder_AmbisonicNormalisation_Int32_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_SetListenerRelativePosition_Private_Void_Vector3_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCoefficients_Private_Void_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_FlushBuffers_Internal_Void_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_GetFullBufferCount_Internal_Int32_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_SendSamplesToSink_Internal_Void_Boolean_Boolean_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
