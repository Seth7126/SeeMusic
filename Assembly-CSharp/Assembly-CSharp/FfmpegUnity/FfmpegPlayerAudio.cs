using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace FfmpegUnity
{
	// Token: 0x020000F6 RID: 246
	public class FfmpegPlayerAudio : MonoBehaviour
	{
		// Token: 0x06002CC4 RID: 11460 RVA: 0x000EFC98 File Offset: 0x000EDE98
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000EFCEC File Offset: 0x000EDEEC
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000EFD40 File Offset: 0x000EDF40
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerCommand Method_Public_FfmpegPlayerCommand_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr3) : null;
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000EFD98 File Offset: 0x000EDF98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113272, XrefRangeEnd = 113273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000EFE04 File Offset: 0x000EE004
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000EFE54 File Offset: 0x000EE054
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000EFEA8 File Offset: 0x000EE0A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113273, XrefRangeEnd = 113274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000EFF14 File Offset: 0x000EE114
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerCommand Method_Public_FfmpegPlayerCommand_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr3) : null;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000EFF6C File Offset: 0x000EE16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113274, XrefRangeEnd = 113275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000EFFD8 File Offset: 0x000EE1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113275, XrefRangeEnd = 113276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_0(Il2CppStructArray<float> param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x000F0044 File Offset: 0x000EE244
		// (set) Token: 0x06002CE1 RID: 11489 RVA: 0x000F06E4 File Offset: 0x000EE8E4
		public unsafe FfmpegPlayerCommand prop_FfmpegPlayerCommand_0
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_get_Player_Public_get_FfmpegPlayerCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_set_Player_Public_set_Void_FfmpegPlayerCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000F009C File Offset: 0x000EE29C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_0(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000F00F8 File Offset: 0x000EE2F8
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000F014C File Offset: 0x000EE34C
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000F01A0 File Offset: 0x000EE3A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_1(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000F01FC File Offset: 0x000EE3FC
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000F024C File Offset: 0x000EE44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000F02B8 File Offset: 0x000EE4B8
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000F030C File Offset: 0x000EE50C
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000F0360 File Offset: 0x000EE560
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000F03B0 File Offset: 0x000EE5B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113276, XrefRangeEnd = 113277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000F041C File Offset: 0x000EE61C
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000F0470 File Offset: 0x000EE670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000F04DC File Offset: 0x000EE6DC
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000F052C File Offset: 0x000EE72C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_2(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000F0588 File Offset: 0x000EE788
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000F05D8 File Offset: 0x000EE7D8
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000F0628 File Offset: 0x000EE828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000F0694 File Offset: 0x000EE894
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000F0740 File Offset: 0x000EE940
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerCommand Method_Public_FfmpegPlayerCommand_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr3) : null;
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000F0798 File Offset: 0x000EE998
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerAudio()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000F07E4 File Offset: 0x000EE9E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerCommand Method_Public_FfmpegPlayerCommand_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr3) : null;
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000F083C File Offset: 0x000EEA3C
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000F0890 File Offset: 0x000EEA90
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000F08E4 File Offset: 0x000EEAE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_3(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002CE8 RID: 11496 RVA: 0x000F0940 File Offset: 0x000EEB40
		// (set) Token: 0x06002CF2 RID: 11506 RVA: 0x000F0CE8 File Offset: 0x000EEEE8
		public unsafe int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_get_StreamId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_set_StreamId_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000F0990 File Offset: 0x000EEB90
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerCommand Method_Public_FfmpegPlayerCommand_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr3) : null;
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000F09E8 File Offset: 0x000EEBE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113277, XrefRangeEnd = 113278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000F0A54 File Offset: 0x000EEC54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000F0AC0 File Offset: 0x000EECC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113278, XrefRangeEnd = 113279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000F0B2C File Offset: 0x000EED2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Il2CppStructArray_1_Single_Int32_1(Il2CppStructArray<float> param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x000F0B98 File Offset: 0x000EED98
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000F0BE8 File Offset: 0x000EEDE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_4(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000F0C44 File Offset: 0x000EEE44
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000F0C94 File Offset: 0x000EEE94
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000F0D3C File Offset: 0x000EEF3C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000F0D8C File Offset: 0x000EEF8C
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000F0DDC File Offset: 0x000EEFDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_5(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000F0E38 File Offset: 0x000EF038
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_FfmpegPlayerCommand_6(FfmpegPlayerCommand param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000F0E94 File Offset: 0x000EF094
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000F0EE4 File Offset: 0x000EF0E4
		// Note: this type is marked as 'beforefieldinit'.
		static FfmpegPlayerAudio()
		{
			Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "FfmpegUnity", "FfmpegPlayerAudio");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr);
			FfmpegPlayerAudio.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, "<MDFCLIBCPEO>k__BackingField");
			FfmpegPlayerAudio.NativeFieldInfoPtr_field_Private_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, "<JCICKJOLACB>k__BackingField");
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670250);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670251);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670252);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670253);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670254);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670255);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670256);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670257);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670258);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670259);
			FfmpegPlayerAudio.NativeMethodInfoPtr_get_Player_Public_get_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670260);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670261);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670262);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670263);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670264);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670265);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670266);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670267);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670268);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670269);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670270);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670271);
			FfmpegPlayerAudio.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670272);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670273);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670274);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670275);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670276);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670277);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670278);
			FfmpegPlayerAudio.NativeMethodInfoPtr_set_Player_Public_set_Void_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670279);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670280);
			FfmpegPlayerAudio.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670281);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670282);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670283);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670284);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670285);
			FfmpegPlayerAudio.NativeMethodInfoPtr_get_StreamId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670286);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670287);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670288);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670289);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670290);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670291);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670292);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670293);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670294);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_Int32_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670295);
			FfmpegPlayerAudio.NativeMethodInfoPtr_set_StreamId_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670296);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670297);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670298);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670299);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670300);
			FfmpegPlayerAudio.NativeMethodInfoPtr_Method_Public_Int32_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerAudio>.NativeClassPtr, 100670301);
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000057FC File Offset: 0x000039FC
		public FfmpegPlayerAudio(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06002CFA RID: 11514 RVA: 0x000F134C File Offset: 0x000EF54C
		// (set) Token: 0x06002CFB RID: 11515 RVA: 0x000F1374 File Offset: 0x000EF574
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerAudio.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerAudio.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06002CFC RID: 11516 RVA: 0x000F1398 File Offset: 0x000EF598
		// (set) Token: 0x06002CFD RID: 11517 RVA: 0x000F13CC File Offset: 0x000EF5CC
		public unsafe FfmpegPlayerCommand field_Private_FfmpegPlayerCommand_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerAudio.NativeFieldInfoPtr_field_Private_FfmpegPlayerCommand_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerAudio.NativeFieldInfoPtr_field_Private_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040023D4 RID: 9172
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040023D5 RID: 9173
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FfmpegPlayerCommand_0;

		// Token: 0x040023D6 RID: 9174
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_0;

		// Token: 0x040023D7 RID: 9175
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_1;

		// Token: 0x040023D8 RID: 9176
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_0;

		// Token: 0x040023D9 RID: 9177
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_0;

		// Token: 0x040023DA RID: 9178
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

		// Token: 0x040023DB RID: 9179
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_2;

		// Token: 0x040023DC RID: 9180
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_1;

		// Token: 0x040023DD RID: 9181
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_1;

		// Token: 0x040023DE RID: 9182
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_2;

		// Token: 0x040023DF RID: 9183
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x040023E0 RID: 9184
		private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_get_FfmpegPlayerCommand_0;

		// Token: 0x040023E1 RID: 9185
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_0;

		// Token: 0x040023E2 RID: 9186
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_3;

		// Token: 0x040023E3 RID: 9187
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_4;

		// Token: 0x040023E4 RID: 9188
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_1;

		// Token: 0x040023E5 RID: 9189
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_1;

		// Token: 0x040023E6 RID: 9190
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_3;

		// Token: 0x040023E7 RID: 9191
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_5;

		// Token: 0x040023E8 RID: 9192
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_6;

		// Token: 0x040023E9 RID: 9193
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_2;

		// Token: 0x040023EA RID: 9194
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_4;

		// Token: 0x040023EB RID: 9195
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_7;

		// Token: 0x040023EC RID: 9196
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_2;

		// Token: 0x040023ED RID: 9197
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_3;

		// Token: 0x040023EE RID: 9198
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_2;

		// Token: 0x040023EF RID: 9199
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_4;

		// Token: 0x040023F0 RID: 9200
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_5;

		// Token: 0x040023F1 RID: 9201
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_5;

		// Token: 0x040023F2 RID: 9202
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_6;

		// Token: 0x040023F3 RID: 9203
		private static readonly IntPtr NativeMethodInfoPtr_set_Player_Public_set_Void_FfmpegPlayerCommand_0;

		// Token: 0x040023F4 RID: 9204
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_2;

		// Token: 0x040023F5 RID: 9205
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040023F6 RID: 9206
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_3;

		// Token: 0x040023F7 RID: 9207
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_8;

		// Token: 0x040023F8 RID: 9208
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_9;

		// Token: 0x040023F9 RID: 9209
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_3;

		// Token: 0x040023FA RID: 9210
		private static readonly IntPtr NativeMethodInfoPtr_get_StreamId_Public_get_Int32_0;

		// Token: 0x040023FB RID: 9211
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_FfmpegPlayerCommand_4;

		// Token: 0x040023FC RID: 9212
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_6;

		// Token: 0x040023FD RID: 9213
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_7;

		// Token: 0x040023FE RID: 9214
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_PDM_8;

		// Token: 0x040023FF RID: 9215
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Il2CppStructArray_1_Single_Int32_1;

		// Token: 0x04002400 RID: 9216
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_7;

		// Token: 0x04002401 RID: 9217
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_4;

		// Token: 0x04002402 RID: 9218
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_8;

		// Token: 0x04002403 RID: 9219
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_10;

		// Token: 0x04002404 RID: 9220
		private static readonly IntPtr NativeMethodInfoPtr_set_StreamId_Public_set_Void_Int32_0;

		// Token: 0x04002405 RID: 9221
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_9;

		// Token: 0x04002406 RID: 9222
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_10;

		// Token: 0x04002407 RID: 9223
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_5;

		// Token: 0x04002408 RID: 9224
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FfmpegPlayerCommand_6;

		// Token: 0x04002409 RID: 9225
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_11;
	}
}
