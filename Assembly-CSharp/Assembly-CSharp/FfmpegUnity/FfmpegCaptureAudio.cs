using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace FfmpegUnity
{
	// Token: 0x02000026 RID: 38
	public class FfmpegCaptureAudio : MonoBehaviour
	{
		// Token: 0x060005E3 RID: 1507 RVA: 0x00022D14 File Offset: 0x00020F14
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00022D64 File Offset: 0x00020F64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_0(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00022DC0 File Offset: 0x00020FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29467, XrefRangeEnd = 29469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00022E2C File Offset: 0x0002102C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00022E80 File Offset: 0x00021080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29469, XrefRangeEnd = 29471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00022EEC File Offset: 0x000210EC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00022F44 File Offset: 0x00021144
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_1(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00022FA0 File Offset: 0x000211A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29471, XrefRangeEnd = 29473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0002300C File Offset: 0x0002120C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29473, XrefRangeEnd = 29475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00023078 File Offset: 0x00021278
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_1(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000230CC File Offset: 0x000212CC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00023124 File Offset: 0x00021324
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00023178 File Offset: 0x00021378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29475, XrefRangeEnd = 29477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000231E4 File Offset: 0x000213E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29477, XrefRangeEnd = 29479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00023250 File Offset: 0x00021450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_1(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000232A4 File Offset: 0x000214A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29479, XrefRangeEnd = 29481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00023310 File Offset: 0x00021510
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_2(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00023364 File Offset: 0x00021564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29481, XrefRangeEnd = 29483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000233D0 File Offset: 0x000215D0
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00025678 File Offset: 0x00023878
		public unsafe bool prop_Boolean_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_get_Mute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_set_Mute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00023420 File Offset: 0x00021620
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00023470 File Offset: 0x00021670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_2(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000234CC File Offset: 0x000216CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_2(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00023520 File Offset: 0x00021720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29483, XrefRangeEnd = 29485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0002358C File Offset: 0x0002178C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000235DC File Offset: 0x000217DC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0002362C File Offset: 0x0002182C
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0002367C File Offset: 0x0002187C
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x000236CC File Offset: 0x000218CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29485, XrefRangeEnd = 29487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_9(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00023738 File Offset: 0x00021938
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00023790 File Offset: 0x00021990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29487, XrefRangeEnd = 29489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_10(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x000237FC File Offset: 0x000219FC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00023854 File Offset: 0x00021A54
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureAudio()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000238A0 File Offset: 0x00021AA0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000238F8 File Offset: 0x00021AF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_3(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00023954 File Offset: 0x00021B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29489, XrefRangeEnd = 29491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_11(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000239C0 File Offset: 0x00021BC0
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00023A10 File Offset: 0x00021C10
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00023A60 File Offset: 0x00021C60
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00023AB0 File Offset: 0x00021CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29491, XrefRangeEnd = 29493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_12(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00023B1C File Offset: 0x00021D1C
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_3(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00023B70 File Offset: 0x00021D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_4(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00023BCC File Offset: 0x00021DCC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00023C1C File Offset: 0x00021E1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_3(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00023C70 File Offset: 0x00021E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29493, XrefRangeEnd = 29495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_13(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00023CDC File Offset: 0x00021EDC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_4(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00023D30 File Offset: 0x00021F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29495, XrefRangeEnd = 29497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_14(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00023D9C File Offset: 0x00021F9C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00023DEC File Offset: 0x00021FEC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00023E3C File Offset: 0x0002203C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00023E8C File Offset: 0x0002208C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_4(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00023EE0 File Offset: 0x000220E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29497, XrefRangeEnd = 29499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_15(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00023F4C File Offset: 0x0002214C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00023F9C File Offset: 0x0002219C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29499, XrefRangeEnd = 29501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_16(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00024008 File Offset: 0x00022208
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_5(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0002405C File Offset: 0x0002225C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_5(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000240B0 File Offset: 0x000222B0
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00024100 File Offset: 0x00022300
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_6(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00024154 File Offset: 0x00022354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29501, XrefRangeEnd = 29503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_17(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000241C0 File Offset: 0x000223C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_5(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0002421C File Offset: 0x0002241C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29503, XrefRangeEnd = 29505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_18(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00024288 File Offset: 0x00022488
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000242D8 File Offset: 0x000224D8
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_7(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0002432C File Offset: 0x0002252C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0002437C File Offset: 0x0002257C
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000243CC File Offset: 0x000225CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_6(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00024428 File Offset: 0x00022628
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00024480 File Offset: 0x00022680
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_8(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x000247FC File Offset: 0x000229FC
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x000244D4 File Offset: 0x000226D4
		public unsafe FfmpegCaptureCommand prop_FfmpegCaptureCommand_0
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_get_Capture_Public_get_FfmpegCaptureCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_set_Capture_Public_set_Void_FfmpegCaptureCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00024530 File Offset: 0x00022730
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00024588 File Offset: 0x00022788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29505, XrefRangeEnd = 29507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioFilterRead(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000245F4 File Offset: 0x000227F4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0002464C File Offset: 0x0002284C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_7(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000246A8 File Offset: 0x000228A8
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000246F8 File Offset: 0x000228F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_8(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00024754 File Offset: 0x00022954
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_9(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000247A8 File Offset: 0x000229A8
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_10(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00024854 File Offset: 0x00022A54
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000248A4 File Offset: 0x00022AA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_9(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00024900 File Offset: 0x00022B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_6(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00024954 File Offset: 0x00022B54
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_11(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000249A8 File Offset: 0x00022BA8
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000249F8 File Offset: 0x00022BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29507, XrefRangeEnd = 29509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_19(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00024A64 File Offset: 0x00022C64
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00024AB4 File Offset: 0x00022CB4
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00024B04 File Offset: 0x00022D04
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00024B54 File Offset: 0x00022D54
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00024BAC File Offset: 0x00022DAC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00024C04 File Offset: 0x00022E04
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00024C5C File Offset: 0x00022E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29509, XrefRangeEnd = 29511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_20(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00024CC8 File Offset: 0x00022EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_10(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00024D24 File Offset: 0x00022F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29511, XrefRangeEnd = 29513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_21(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00024D90 File Offset: 0x00022F90
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00024DE0 File Offset: 0x00022FE0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00024E38 File Offset: 0x00023038
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_7(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00024E8C File Offset: 0x0002308C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29513, XrefRangeEnd = 29515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_22(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00024EF8 File Offset: 0x000230F8
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00024F48 File Offset: 0x00023148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29515, XrefRangeEnd = 29517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_23(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00024FB4 File Offset: 0x000231B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29517, XrefRangeEnd = 29519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_24(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00025020 File Offset: 0x00023220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29519, XrefRangeEnd = 29521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_25(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0002508C File Offset: 0x0002328C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_11(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000250E8 File Offset: 0x000232E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_8(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0002513C File Offset: 0x0002333C
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0002518C File Offset: 0x0002338C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000251DC File Offset: 0x000233DC
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0002522C File Offset: 0x0002342C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0002527C File Offset: 0x0002347C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_9(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000252D0 File Offset: 0x000234D0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00025328 File Offset: 0x00023528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_12(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00025384 File Offset: 0x00023584
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_10(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x000253D8 File Offset: 0x000235D8
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00025428 File Offset: 0x00023628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegCaptureCommand_13(FfmpegCaptureCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00025484 File Offset: 0x00023684
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_12(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000254D8 File Offset: 0x000236D8
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00025528 File Offset: 0x00023728
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_11(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0002557C File Offset: 0x0002377C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_18()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000255CC File Offset: 0x000237CC
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_13(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00025620 File Offset: 0x00023820
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegCaptureCommand Method_Public_FfmpegCaptureCommand_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr3) : null;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000256CC File Offset: 0x000238CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_12(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00025720 File Offset: 0x00023920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29521, XrefRangeEnd = 29523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_26(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0002578C File Offset: 0x0002398C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000257DC File Offset: 0x000239DC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0002582C File Offset: 0x00023A2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_13(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00025880 File Offset: 0x00023A80
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_20()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00025974 File Offset: 0x00023B74
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x000258D0 File Offset: 0x00023AD0
		public unsafe int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_get_StreamId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_set_StreamId_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00025924 File Offset: 0x00023B24
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x000259C4 File Offset: 0x00023BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29523, XrefRangeEnd = 29525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_27(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00025A30 File Offset: 0x00023C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29525, XrefRangeEnd = 29527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_28(Il2CppStructArray<float> param_1, int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00025A9C File Offset: 0x00023C9C
		// Note: this type is marked as 'beforefieldinit'.
		static FfmpegCaptureAudio()
		{
			Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "FfmpegUnity", "FfmpegCaptureAudio");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr);
			FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, "<MDFCLIBCPEO>k__BackingField");
			FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_FfmpegCaptureCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, "<ELPBPMNNDDK>k__BackingField");
			FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, "<EKMBCPFAGFM>k__BackingField");
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664246);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664247);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664248);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664249);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664250);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664251);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664252);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664253);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664254);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664255);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664256);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664257);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664258);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664259);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664260);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664261);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664262);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664263);
			FfmpegCaptureAudio.NativeMethodInfoPtr_get_Mute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664264);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664265);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664266);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664267);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664268);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664269);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664270);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664271);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664272);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664273);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664274);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664275);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664276);
			FfmpegCaptureAudio.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664277);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664278);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664279);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664280);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664281);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664282);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664283);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664284);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664285);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664286);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664287);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664288);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664289);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664290);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664291);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664292);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664293);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664294);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664295);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664296);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664297);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664298);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664299);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664300);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664301);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664302);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664303);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664304);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664305);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664306);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664307);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664308);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664309);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664310);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664311);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664312);
			FfmpegCaptureAudio.NativeMethodInfoPtr_set_Capture_Public_set_Void_FfmpegCaptureCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664313);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664314);
			FfmpegCaptureAudio.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664315);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664316);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664317);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664318);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664319);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664320);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664321);
			FfmpegCaptureAudio.NativeMethodInfoPtr_get_Capture_Public_get_FfmpegCaptureCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664322);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664323);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664324);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664325);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664326);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664327);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664328);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664329);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664330);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664331);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664332);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664333);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664334);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664335);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664336);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664337);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664338);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664339);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664340);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664341);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664342);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664343);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664344);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664345);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664346);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664347);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664348);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664349);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664350);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664351);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664352);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664353);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664354);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664355);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664356);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664357);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664358);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664359);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664360);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664361);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Boolean_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664362);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664363);
			FfmpegCaptureAudio.NativeMethodInfoPtr_set_Mute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664364);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664365);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664366);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664367);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664368);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664369);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Int32_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664370);
			FfmpegCaptureAudio.NativeMethodInfoPtr_set_StreamId_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664371);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Public_Boolean_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664372);
			FfmpegCaptureAudio.NativeMethodInfoPtr_get_StreamId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664373);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664374);
			FfmpegCaptureAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegCaptureAudio>.NativeClassPtr, 100664375);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x000057FC File Offset: 0x000039FC
		public FfmpegCaptureAudio(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00026530 File Offset: 0x00024730
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00026558 File Offset: 0x00024758
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0002657C File Offset: 0x0002477C
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x000265B0 File Offset: 0x000247B0
		public unsafe FfmpegCaptureCommand field_Private_FfmpegCaptureCommand_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_FfmpegCaptureCommand_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegCaptureCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_FfmpegCaptureCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x000265D8 File Offset: 0x000247D8
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00026600 File Offset: 0x00024800
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegCaptureAudio.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FfmpegCaptureCommand_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_1;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_1;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_1;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_1;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_2;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeMethodInfoPtr_get_Mute_Public_get_Boolean_0;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_2;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_2;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_2;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_3;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_4;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_9;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_2;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_10;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_3;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_4;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_3;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_11;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_1;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_5;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_6;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_12;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_3;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_4;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_7;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_3;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_13;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_4;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_14;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_2;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_8;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_3;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_4;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_15;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_4;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_16;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_5;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_5;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_5;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_6;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_17;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_5;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_18;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_9;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_7;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_6;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_10;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_6;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_5;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_8;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_set_Capture_Public_set_Void_FfmpegCaptureCommand_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_6;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_7;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_7;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_7;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_8;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_9;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_10;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_get_Capture_Public_get_FfmpegCaptureCommand_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_8;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_9;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_6;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_11;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_11;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_19;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_9;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_12;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_10;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_8;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_9;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_10;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_20;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_10;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_21;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_11;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_11;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_7;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_22;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_12;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_23;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_24;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_25;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_11;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_8;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_13;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_13;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_14;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_15;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_9;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_12;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_12;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_10;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_16;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegCaptureCommand_13;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_12;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_17;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_11;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_18;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_13;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegCaptureCommand_13;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_set_Mute_Public_set_Void_Boolean_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_12;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_26;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_19;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_14;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_13;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_20;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_set_StreamId_Public_set_Void_Int32_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_15;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_get_StreamId_Public_get_Int32_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_27;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_28;
	}
}
