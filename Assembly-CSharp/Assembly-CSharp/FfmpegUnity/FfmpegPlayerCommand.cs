using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;
using UnityEngine;

namespace FfmpegUnity
{
	// Token: 0x0200029D RID: 669
	public class FfmpegPlayerCommand : FfmpegCommand
	{
		// Token: 0x060078CD RID: 30925 RVA: 0x00281F80 File Offset: 0x00280180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279185, XrefRangeEnd = 279269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Protected_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078CE RID: 30926 RVA: 0x00281FD0 File Offset: 0x002801D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279269, XrefRangeEnd = 279274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078CF RID: 30927 RVA: 0x00282028 File Offset: 0x00280228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279274, XrefRangeEnd = 279279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x060078D0 RID: 30928 RVA: 0x00282080 File Offset: 0x00280280
		// (set) Token: 0x06007942 RID: 31042 RVA: 0x002847D4 File Offset: 0x002829D4
		public new unsafe bool prop_Boolean_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060078D1 RID: 30929 RVA: 0x002820D0 File Offset: 0x002802D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279279, XrefRangeEnd = 279286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_Il2CppStructArray_1_Byte_PDM_0(int param_1, Il2CppStructArray<byte> param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Byte_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060078D2 RID: 30930 RVA: 0x0028213C File Offset: 0x0028033C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279286, XrefRangeEnd = 279291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078D3 RID: 30931 RVA: 0x00282194 File Offset: 0x00280394
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078D4 RID: 30932 RVA: 0x002821E4 File Offset: 0x002803E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279291, XrefRangeEnd = 279296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078D5 RID: 30933 RVA: 0x00282238 File Offset: 0x00280438
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 279321, RefRangeEnd = 279324, XrefRangeStart = 279296, XrefRangeEnd = 279321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioFilterReadFromPlayerAudio(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_OnAudioFilterReadFromPlayerAudio_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060078D6 RID: 30934 RVA: 0x002822B8 File Offset: 0x002804B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 279346, RefRangeEnd = 279347, XrefRangeStart = 279324, XrefRangeEnd = 279346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060078D7 RID: 30935 RVA: 0x00282308 File Offset: 0x00280508
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 279354, RefRangeEnd = 279356, XrefRangeStart = 279347, XrefRangeEnd = 279354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078D8 RID: 30936 RVA: 0x0028235C File Offset: 0x0028055C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 279356, RefRangeEnd = 279359, XrefRangeStart = 279356, XrefRangeEnd = 279356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe float Method_Public_Single_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078D9 RID: 30937 RVA: 0x002823AC File Offset: 0x002805AC
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_0(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078DA RID: 30938 RVA: 0x00282400 File Offset: 0x00280600
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 279359, RefRangeEnd = 279383, XrefRangeStart = 279359, XrefRangeEnd = 279359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe bool Method_Public_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x060078DB RID: 30939 RVA: 0x00282450 File Offset: 0x00280650
		public new unsafe bool prop_Boolean_0
		{
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 279359, RefRangeEnd = 279383, XrefRangeStart = 279359, XrefRangeEnd = 279383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_get_IsPlaying_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060078DC RID: 30940 RVA: 0x002824A0 File Offset: 0x002806A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279383, XrefRangeEnd = 279388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_1(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078DD RID: 30941 RVA: 0x002824F4 File Offset: 0x002806F4
		[CallerCount(0)]
		public new unsafe void Method_Protected_Void_Boolean_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078DE RID: 30942 RVA: 0x00282548 File Offset: 0x00280748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279388, XrefRangeEnd = 279393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078DF RID: 30943 RVA: 0x002825A0 File Offset: 0x002807A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279393, XrefRangeEnd = 279398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078E0 RID: 30944 RVA: 0x002825F8 File Offset: 0x002807F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279398, XrefRangeEnd = 279403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078E1 RID: 30945 RVA: 0x00282650 File Offset: 0x00280850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279403, XrefRangeEnd = 279408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078E2 RID: 30946 RVA: 0x002826A8 File Offset: 0x002808A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279408, XrefRangeEnd = 279413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_2(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078E3 RID: 30947 RVA: 0x002826FC File Offset: 0x002808FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279413, XrefRangeEnd = 279418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x060078E4 RID: 30948 RVA: 0x00282764 File Offset: 0x00280964
		[CallerCount(0)]
		public new unsafe bool Method_Public_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078E5 RID: 30949 RVA: 0x002827B4 File Offset: 0x002809B4
		[CallerCount(0)]
		public new unsafe bool Method_Protected_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078E6 RID: 30950 RVA: 0x00282804 File Offset: 0x00280A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279418, XrefRangeEnd = 279423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078E7 RID: 30951 RVA: 0x0028285C File Offset: 0x00280A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279423, XrefRangeEnd = 279434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_PDM_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078E8 RID: 30952 RVA: 0x002828B0 File Offset: 0x00280AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279434, XrefRangeEnd = 279439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078E9 RID: 30953 RVA: 0x00282908 File Offset: 0x00280B08
		[CallerCount(0)]
		public new unsafe void Method_Private_Void_Single_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078EA RID: 30954 RVA: 0x0028295C File Offset: 0x00280B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279439, XrefRangeEnd = 279444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x060078EB RID: 30955 RVA: 0x002829C4 File Offset: 0x00280BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279444, XrefRangeEnd = 279449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078EC RID: 30956 RVA: 0x00282A1C File Offset: 0x00280C1C
		[CallerCount(0)]
		public new unsafe void Method_Protected_Void_Boolean_1(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078ED RID: 30957 RVA: 0x00282A70 File Offset: 0x00280C70
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x060078F2 RID: 30962 RVA: 0x00282C34 File Offset: 0x00280E34
		// (set) Token: 0x060078EE RID: 30958 RVA: 0x00282AC0 File Offset: 0x00280CC0
		public new unsafe float prop_Single_1
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 279561, RefRangeEnd = 279564, XrefRangeStart = 279561, XrefRangeEnd = 279561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_get_Duration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060078EF RID: 30959 RVA: 0x00282B14 File Offset: 0x00280D14
		[CallerCount(0)]
		public unsafe double Method_Public_Double_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078F0 RID: 30960 RVA: 0x00282B64 File Offset: 0x00280D64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 279535, RefRangeEnd = 279536, XrefRangeStart = 279449, XrefRangeEnd = 279535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe bool Method_Protected_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078F1 RID: 30961 RVA: 0x00282BB4 File Offset: 0x00280DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279536, XrefRangeEnd = 279561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_0(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060078F3 RID: 30963 RVA: 0x00282C84 File Offset: 0x00280E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279564, XrefRangeEnd = 279569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078F4 RID: 30964 RVA: 0x00282CDC File Offset: 0x00280EDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279569, XrefRangeEnd = 279574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078F5 RID: 30965 RVA: 0x00282D34 File Offset: 0x00280F34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 279574, RefRangeEnd = 279579, XrefRangeStart = 279574, XrefRangeEnd = 279574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe float Method_Public_Single_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078F6 RID: 30966 RVA: 0x00282D84 File Offset: 0x00280F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279579, XrefRangeEnd = 279584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x060078F7 RID: 30967 RVA: 0x00282DEC File Offset: 0x00280FEC
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060078F8 RID: 30968 RVA: 0x00282E3C File Offset: 0x0028103C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279584, XrefRangeEnd = 279589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_3(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x060078F9 RID: 30969 RVA: 0x00282E90 File Offset: 0x00281090
		// (set) Token: 0x06007916 RID: 30998 RVA: 0x0028383C File Offset: 0x00281A3C
		public unsafe int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_get_Frames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060078FA RID: 30970 RVA: 0x00282EE0 File Offset: 0x002810E0
		[CallerCount(0)]
		public new unsafe void Method_Protected_Void_Boolean_2(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060078FB RID: 30971 RVA: 0x00282F34 File Offset: 0x00281134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279589, XrefRangeEnd = 279594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078FC RID: 30972 RVA: 0x00282F8C File Offset: 0x0028118C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279594, XrefRangeEnd = 279599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060078FD RID: 30973 RVA: 0x00282FE4 File Offset: 0x002811E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279599, XrefRangeEnd = 279619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x060078FE RID: 30974 RVA: 0x00283034 File Offset: 0x00281234
		public new unsafe bool prop_Boolean_2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_get_IsEOF_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060078FF RID: 30975 RVA: 0x00283084 File Offset: 0x00281284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279619, XrefRangeEnd = 279624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06007900 RID: 30976 RVA: 0x002830DC File Offset: 0x002812DC
		[CallerCount(0)]
		public new unsafe bool Method_Protected_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007901 RID: 30977 RVA: 0x0028312C File Offset: 0x0028132C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 279629, RefRangeEnd = 279632, XrefRangeStart = 279624, XrefRangeEnd = 279629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06007902 RID: 30978 RVA: 0x00283184 File Offset: 0x00281384
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_1(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007903 RID: 30979 RVA: 0x002831D8 File Offset: 0x002813D8
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007904 RID: 30980 RVA: 0x00283228 File Offset: 0x00281428
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 279632, RefRangeEnd = 279634, XrefRangeStart = 279632, XrefRangeEnd = 279632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007905 RID: 30981 RVA: 0x00283278 File Offset: 0x00281478
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007906 RID: 30982 RVA: 0x002832CC File Offset: 0x002814CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279634, XrefRangeEnd = 279639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06007907 RID: 30983 RVA: 0x00283324 File Offset: 0x00281524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279639, XrefRangeEnd = 279725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Protected_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007908 RID: 30984 RVA: 0x00283374 File Offset: 0x00281574
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 279725, RefRangeEnd = 279728, XrefRangeStart = 279725, XrefRangeEnd = 279725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007909 RID: 30985 RVA: 0x002833C4 File Offset: 0x002815C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279728, XrefRangeEnd = 279734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_String_PDM_0(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x0600790A RID: 30986 RVA: 0x00283434 File Offset: 0x00281634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279734, XrefRangeEnd = 279739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06007953 RID: 31059 RVA: 0x00284DEC File Offset: 0x00282FEC
		// (set) Token: 0x0600790B RID: 30987 RVA: 0x0028348C File Offset: 0x0028168C
		public unsafe double prop_Double_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_get_TimeBase_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Double_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600790C RID: 30988 RVA: 0x002834E0 File Offset: 0x002816E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279739, XrefRangeEnd = 279744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600790D RID: 30989 RVA: 0x00283538 File Offset: 0x00281738
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600790E RID: 30990 RVA: 0x0028358C File Offset: 0x0028178C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 279751, RefRangeEnd = 279753, XrefRangeStart = 279744, XrefRangeEnd = 279751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600790F RID: 30991 RVA: 0x002835E0 File Offset: 0x002817E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279753, XrefRangeEnd = 279758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_4(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007910 RID: 30992 RVA: 0x00283634 File Offset: 0x00281834
		[CallerCount(0)]
		public new unsafe void Method_Private_Void_Single_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007911 RID: 30993 RVA: 0x00283688 File Offset: 0x00281888
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 279758, RefRangeEnd = 279763, XrefRangeStart = 279758, XrefRangeEnd = 279758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007912 RID: 30994 RVA: 0x002836D8 File Offset: 0x002818D8
		[CallerCount(0)]
		public new unsafe bool Method_Protected_Boolean_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007913 RID: 30995 RVA: 0x00283728 File Offset: 0x00281928
		[CallerCount(0)]
		public new unsafe void Method_Private_Void_Single_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007914 RID: 30996 RVA: 0x0028377C File Offset: 0x0028197C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279763, XrefRangeEnd = 279769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_String_PDM_1(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06007915 RID: 30997 RVA: 0x002837EC File Offset: 0x002819EC
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 279769, RefRangeEnd = 279803, XrefRangeStart = 279769, XrefRangeEnd = 279769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe bool Method_Public_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007917 RID: 30999 RVA: 0x00283890 File Offset: 0x00281A90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 279814, RefRangeEnd = 279816, XrefRangeStart = 279803, XrefRangeEnd = 279814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopPerFrameFunc(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_StopPerFrameFunc_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007918 RID: 31000 RVA: 0x002838E4 File Offset: 0x00281AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279816, XrefRangeEnd = 279827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_PDM_1(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007919 RID: 31001 RVA: 0x00283938 File Offset: 0x00281B38
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 279834, RefRangeEnd = 279839, XrefRangeStart = 279827, XrefRangeEnd = 279834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x0600791A RID: 31002 RVA: 0x0028398C File Offset: 0x00281B8C
		// (set) Token: 0x0600795B RID: 31067 RVA: 0x00285098 File Offset: 0x00283298
		public new unsafe float prop_Single_0
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 279839, RefRangeEnd = 279847, XrefRangeStart = 279839, XrefRangeEnd = 279839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_get_Time_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600791B RID: 31003 RVA: 0x002839DC File Offset: 0x00281BDC
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600791C RID: 31004 RVA: 0x00283A30 File Offset: 0x00281C30
		[CallerCount(0)]
		public new unsafe void Method_Protected_Void_Boolean_3(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600791D RID: 31005 RVA: 0x00283A84 File Offset: 0x00281C84
		[CallerCount(0)]
		public new unsafe bool Method_Protected_Boolean_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600791E RID: 31006 RVA: 0x00283AD4 File Offset: 0x00281CD4
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600791F RID: 31007 RVA: 0x00283B28 File Offset: 0x00281D28
		[CallerCount(0)]
		public new unsafe void Method_Private_Void_Single_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007920 RID: 31008 RVA: 0x00283B7C File Offset: 0x00281D7C
		[CallerCount(0)]
		public unsafe bool Method_Protected_Boolean_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007921 RID: 31009 RVA: 0x00283BCC File Offset: 0x00281DCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 279872, RefRangeEnd = 279873, XrefRangeStart = 279847, XrefRangeEnd = 279872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_1(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007922 RID: 31010 RVA: 0x00283C4C File Offset: 0x00281E4C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 279769, RefRangeEnd = 279803, XrefRangeStart = 279769, XrefRangeEnd = 279803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007923 RID: 31011 RVA: 0x00283C9C File Offset: 0x00281E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279873, XrefRangeEnd = 279878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06007924 RID: 31012 RVA: 0x00283CF4 File Offset: 0x00281EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279878, XrefRangeEnd = 279883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_5(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007925 RID: 31013 RVA: 0x00283D48 File Offset: 0x00281F48
		[CallerCount(0)]
		public unsafe void Method_Protected_Void_Boolean_4(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007926 RID: 31014 RVA: 0x00283D9C File Offset: 0x00281F9C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 279883, RefRangeEnd = 279888, XrefRangeStart = 279883, XrefRangeEnd = 279883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007927 RID: 31015 RVA: 0x00283DEC File Offset: 0x00281FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279888, XrefRangeEnd = 279893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06007928 RID: 31016 RVA: 0x00283E44 File Offset: 0x00282044
		[CallerCount(0)]
		public unsafe override void Method_Protected_Virtual_Void_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007929 RID: 31017 RVA: 0x00283E94 File Offset: 0x00282094
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 279893, RefRangeEnd = 279901, XrefRangeStart = 279893, XrefRangeEnd = 279893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600792A RID: 31018 RVA: 0x00283EE4 File Offset: 0x002820E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279901, XrefRangeEnd = 279985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Protected_Boolean_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600792B RID: 31019 RVA: 0x00283F34 File Offset: 0x00282134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279985, XrefRangeEnd = 279991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_String_PDM_2(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x0600792C RID: 31020 RVA: 0x00283FA4 File Offset: 0x002821A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279991, XrefRangeEnd = 279996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600792D RID: 31021 RVA: 0x00283FFC File Offset: 0x002821FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279996, XrefRangeEnd = 280001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600792E RID: 31022 RVA: 0x00284054 File Offset: 0x00282254
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600792F RID: 31023 RVA: 0x002840A4 File Offset: 0x002822A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280007, RefRangeEnd = 280008, XrefRangeStart = 280001, XrefRangeEnd = 280007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_String_0(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06007930 RID: 31024 RVA: 0x00284114 File Offset: 0x00282314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280033, RefRangeEnd = 280034, XrefRangeStart = 280008, XrefRangeEnd = 280033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_2(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007931 RID: 31025 RVA: 0x00284194 File Offset: 0x00282394
		[CallerCount(0)]
		public unsafe void Method_Protected_Void_Boolean_5(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007932 RID: 31026 RVA: 0x002841E8 File Offset: 0x002823E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280034, XrefRangeEnd = 280039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_6(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007933 RID: 31027 RVA: 0x0028423C File Offset: 0x0028243C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 280064, RefRangeEnd = 280066, XrefRangeStart = 280039, XrefRangeEnd = 280064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_3(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007934 RID: 31028 RVA: 0x002842BC File Offset: 0x002824BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280066, XrefRangeEnd = 280068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FfmpegPlayerCommand.NativeMethodInfoPtr_Update_Protected_Virtual_Void_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007935 RID: 31029 RVA: 0x0028430C File Offset: 0x0028250C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280068, XrefRangeEnd = 280080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_0(int param_1, Il2CppStructArray<float> param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007936 RID: 31030 RVA: 0x00284378 File Offset: 0x00282578
		[CallerCount(0)]
		public unsafe bool Method_Protected_Boolean_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007937 RID: 31031 RVA: 0x002843C8 File Offset: 0x002825C8
		[CallerCount(0)]
		public unsafe double Method_Public_Double_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007938 RID: 31032 RVA: 0x00284418 File Offset: 0x00282618
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 280105, RefRangeEnd = 280108, XrefRangeStart = 280080, XrefRangeEnd = 280105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_4(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007939 RID: 31033 RVA: 0x00284498 File Offset: 0x00282698
		[CallerCount(0)]
		public unsafe double Method_Public_Double_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600793A RID: 31034 RVA: 0x002844E8 File Offset: 0x002826E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 280108, RefRangeEnd = 280110, XrefRangeStart = 280108, XrefRangeEnd = 280108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600793B RID: 31035 RVA: 0x00284538 File Offset: 0x00282738
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600793C RID: 31036 RVA: 0x00284588 File Offset: 0x00282788
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 280122, RefRangeEnd = 280124, XrefRangeStart = 280110, XrefRangeEnd = 280122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAudioBuffer(int param_1, Il2CppStructArray<float> param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_AddAudioBuffer_Public_Void_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600793D RID: 31037 RVA: 0x002845F4 File Offset: 0x002827F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280124, XrefRangeEnd = 280129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x0600793E RID: 31038 RVA: 0x0028465C File Offset: 0x0028285C
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_2(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600793F RID: 31039 RVA: 0x002846B0 File Offset: 0x002828B0
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_4(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007940 RID: 31040 RVA: 0x00284704 File Offset: 0x00282904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280129, XrefRangeEnd = 280134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_4(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06007941 RID: 31041 RVA: 0x0028476C File Offset: 0x0028296C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280134, XrefRangeEnd = 280139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_5(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06007943 RID: 31043 RVA: 0x00284828 File Offset: 0x00282A28
		[CallerCount(0)]
		public unsafe bool Method_Protected_Boolean_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007944 RID: 31044 RVA: 0x00284878 File Offset: 0x00282A78
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_4(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007945 RID: 31045 RVA: 0x002848CC File Offset: 0x00282ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280139, XrefRangeEnd = 280145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_String_PDM_3(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06007946 RID: 31046 RVA: 0x0028493C File Offset: 0x00282B3C
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Int32_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007947 RID: 31047 RVA: 0x00284990 File Offset: 0x00282B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280145, XrefRangeEnd = 280150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_7(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007948 RID: 31048 RVA: 0x002849E4 File Offset: 0x00282BE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 280157, RefRangeEnd = 280159, XrefRangeStart = 280150, XrefRangeEnd = 280157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVideoBuffer(int param_1, Il2CppStructArray<byte> param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_SetVideoBuffer_Public_Void_Int32_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007949 RID: 31049 RVA: 0x00284A50 File Offset: 0x00282C50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280159, XrefRangeEnd = 280164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_6(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x0600794A RID: 31050 RVA: 0x00284AB8 File Offset: 0x00282CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280164, XrefRangeEnd = 280169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600794B RID: 31051 RVA: 0x00284B10 File Offset: 0x00282D10
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_5(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600794C RID: 31052 RVA: 0x00284B64 File Offset: 0x00282D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280169, XrefRangeEnd = 280181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_1(int param_1, Il2CppStructArray<float> param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600794D RID: 31053 RVA: 0x00284BD0 File Offset: 0x00282DD0
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_3(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600794E RID: 31054 RVA: 0x00284C24 File Offset: 0x00282E24
		[CallerCount(0)]
		public new unsafe bool Method_Public_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600794F RID: 31055 RVA: 0x00284C74 File Offset: 0x00282E74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280206, RefRangeEnd = 280207, XrefRangeStart = 280181, XrefRangeEnd = 280206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_5(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007950 RID: 31056 RVA: 0x00284CF4 File Offset: 0x00282EF4
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_4(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007951 RID: 31057 RVA: 0x00284D48 File Offset: 0x00282F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280207, XrefRangeEnd = 280212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_8(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007952 RID: 31058 RVA: 0x00284D9C File Offset: 0x00282F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280212, XrefRangeEnd = 280296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Protected_Boolean_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007954 RID: 31060 RVA: 0x00284E3C File Offset: 0x0028303C
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_5(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007955 RID: 31061 RVA: 0x00284E90 File Offset: 0x00283090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280296, XrefRangeEnd = 280301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_Single_PDM_7(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06007956 RID: 31062 RVA: 0x00284EF8 File Offset: 0x002830F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 280308, RefRangeEnd = 280311, XrefRangeStart = 280301, XrefRangeEnd = 280308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007957 RID: 31063 RVA: 0x00284F4C File Offset: 0x0028314C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280311, XrefRangeEnd = 280322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_PDM_2(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007958 RID: 31064 RVA: 0x00284FA0 File Offset: 0x002831A0
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 279769, RefRangeEnd = 279803, XrefRangeStart = 279769, XrefRangeEnd = 279803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007959 RID: 31065 RVA: 0x00284FF0 File Offset: 0x002831F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280322, XrefRangeEnd = 280327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_9(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600795A RID: 31066 RVA: 0x00285044 File Offset: 0x00283244
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Int32_1(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600795C RID: 31068 RVA: 0x002850EC File Offset: 0x002832EC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600795D RID: 31069 RVA: 0x0028513C File Offset: 0x0028333C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280327, XrefRangeEnd = 280332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe IEnumerator Method_Private_IEnumerator_PDM_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600795E RID: 31070 RVA: 0x00285194 File Offset: 0x00283394
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 280332, RefRangeEnd = 280335, XrefRangeStart = 280332, XrefRangeEnd = 280332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600795F RID: 31071 RVA: 0x002851E4 File Offset: 0x002833E4
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007960 RID: 31072 RVA: 0x00285234 File Offset: 0x00283434
		[CallerCount(0)]
		public unsafe double Method_Public_Double_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007961 RID: 31073 RVA: 0x00285284 File Offset: 0x00283484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280335, XrefRangeEnd = 280340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Protected_IEnumerator_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06007962 RID: 31074 RVA: 0x002852DC File Offset: 0x002834DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280365, RefRangeEnd = 280366, XrefRangeStart = 280340, XrefRangeEnd = 280365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_6(Il2CppStructArray<float> param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007963 RID: 31075 RVA: 0x0028535C File Offset: 0x0028355C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 280373, RefRangeEnd = 280379, XrefRangeStart = 280366, XrefRangeEnd = 280373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTime(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_SetTime_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007964 RID: 31076 RVA: 0x002853B0 File Offset: 0x002835B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 280379, RefRangeEnd = 280384, XrefRangeStart = 280379, XrefRangeEnd = 280379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007965 RID: 31077 RVA: 0x00285400 File Offset: 0x00283600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 280384, XrefRangeEnd = 280389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_PDM_10(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007966 RID: 31078 RVA: 0x00285454 File Offset: 0x00283654
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Int32_2(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007967 RID: 31079 RVA: 0x002854A8 File Offset: 0x002836A8
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Double_PDM_6(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007968 RID: 31080 RVA: 0x002854FC File Offset: 0x002836FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 280464, RefRangeEnd = 280466, XrefRangeStart = 280389, XrefRangeEnd = 280464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerCommand()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007969 RID: 31081 RVA: 0x00285548 File Offset: 0x00283748
		// Note: this type is marked as 'beforefieldinit'.
		static FfmpegPlayerCommand()
		{
			Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "FfmpegUnity", "FfmpegPlayerCommand");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr);
			FfmpegPlayerCommand.NativeFieldInfoPtr_InputOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "InputOptions");
			FfmpegPlayerCommand.NativeFieldInfoPtr_DefaultPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "DefaultPath");
			FfmpegPlayerCommand.NativeFieldInfoPtr_InputPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "InputPath");
			FfmpegPlayerCommand.NativeFieldInfoPtr_AutoStreamSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "AutoStreamSettings");
			FfmpegPlayerCommand.NativeFieldInfoPtr_Streams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "Streams");
			FfmpegPlayerCommand.NativeFieldInfoPtr_FrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "FrameRate");
			FfmpegPlayerCommand.NativeFieldInfoPtr_PlayerOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "PlayerOptions");
			FfmpegPlayerCommand.NativeFieldInfoPtr_VideoTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "VideoTextures");
			FfmpegPlayerCommand.NativeFieldInfoPtr_AudioSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "AudioSources");
			FfmpegPlayerCommand.NativeFieldInfoPtr_SyncFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "SyncFrameRate");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "CJGJHBEAIFG");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "JIMJDPKDJOO");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "BKKMAFIJILA");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "<KKCCNGPGGFH>k__BackingField");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "<KIEHKMNIOFF>k__BackingField");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "EMFIKHGAGAB");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_List_1_Thread_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "FDBFODGHFLF");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "ENIHJOAAGHE");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "FHJAGMBODIL");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "JPALBBBODPK");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_List_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "ENEFBGJILKF");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "OPANOGLKDGE");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "KMLMBHALNMP");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "<DONMFEFCKDG>k__BackingField");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "GLONGHBELBP");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "IFDAFOKCKCI");
			FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "MFBIBPEINAM");
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682359);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682360);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682361);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682362);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Byte_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682363);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682364);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682365);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682366);
			FfmpegPlayerCommand.NativeMethodInfoPtr_OnAudioFilterReadFromPlayerAudio_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682367);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682368);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682369);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682370);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682371);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682372);
			FfmpegPlayerCommand.NativeMethodInfoPtr_get_IsPlaying_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682373);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682374);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682375);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682376);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682377);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682378);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682379);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682380);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682381);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682382);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682383);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682384);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682385);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682386);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682387);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682388);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682389);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682390);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682391);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682392);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682393);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682394);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682395);
			FfmpegPlayerCommand.NativeMethodInfoPtr_get_Duration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682396);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682397);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682398);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682399);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682400);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682401);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682402);
			FfmpegPlayerCommand.NativeMethodInfoPtr_get_Frames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682403);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682404);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682405);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682406);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682407);
			FfmpegPlayerCommand.NativeMethodInfoPtr_get_IsEOF_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682408);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682409);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682410);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682411);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682412);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682413);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682414);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682415);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682416);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682417);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682418);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682419);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682420);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682421);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682422);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682423);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682424);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682425);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682426);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682427);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682428);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682429);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682430);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682431);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682432);
			FfmpegPlayerCommand.NativeMethodInfoPtr_StopPerFrameFunc_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682433);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682434);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682435);
			FfmpegPlayerCommand.NativeMethodInfoPtr_get_Time_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682436);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682437);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682438);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682439);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682440);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682441);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682442);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682443);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682444);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682445);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682446);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682447);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682448);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682449);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Virtual_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682450);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682451);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682452);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682453);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682454);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682455);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682456);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682457);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682458);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Void_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682459);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682460);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682461);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Update_Protected_Virtual_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682462);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682463);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682464);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682465);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682466);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682467);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682468);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682469);
			FfmpegPlayerCommand.NativeMethodInfoPtr_AddAudioBuffer_Public_Void_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682470);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682471);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682472);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682473);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682474);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682475);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682476);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682477);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682478);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682479);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682480);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682481);
			FfmpegPlayerCommand.NativeMethodInfoPtr_SetVideoBuffer_Public_Void_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682482);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682483);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682484);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682485);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682486);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682487);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682488);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682489);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682490);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682491);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682492);
			FfmpegPlayerCommand.NativeMethodInfoPtr_get_TimeBase_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682493);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682494);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682495);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682496);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682497);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682498);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682499);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682500);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_set_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682501);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682502);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682503);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682504);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682505);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Double_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682506);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682507);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682508);
			FfmpegPlayerCommand.NativeMethodInfoPtr_SetTime_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682509);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Public_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682510);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682511);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682512);
			FfmpegPlayerCommand.NativeMethodInfoPtr_Method_Private_Void_Double_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682513);
			FfmpegPlayerCommand.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, 100682514);
		}

		// Token: 0x0600796A RID: 31082 RVA: 0x00020928 File Offset: 0x0001EB28
		public FfmpegPlayerCommand(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x0600796B RID: 31083 RVA: 0x002863C4 File Offset: 0x002845C4
		// (set) Token: 0x0600796C RID: 31084 RVA: 0x002863ED File Offset: 0x002845ED
		public unsafe string InputOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_InputOptions);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_InputOptions), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x0600796D RID: 31085 RVA: 0x00286414 File Offset: 0x00284614
		// (set) Token: 0x0600796E RID: 31086 RVA: 0x0028643C File Offset: 0x0028463C
		public unsafe ObjectPublicAbstractSealedJEStPM64LNStUnique.EnumNPublicSealedvaNOSTPETE5vUnique DefaultPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_DefaultPath);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_DefaultPath)) = value;
			}
		}

		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x0600796F RID: 31087 RVA: 0x00286460 File Offset: 0x00284660
		// (set) Token: 0x06007970 RID: 31088 RVA: 0x00286489 File Offset: 0x00284689
		public unsafe string InputPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_InputPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_InputPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x06007971 RID: 31089 RVA: 0x002864B0 File Offset: 0x002846B0
		// (set) Token: 0x06007972 RID: 31090 RVA: 0x002864D8 File Offset: 0x002846D8
		public unsafe bool AutoStreamSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_AutoStreamSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_AutoStreamSettings)) = value;
			}
		}

		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x06007973 RID: 31091 RVA: 0x002864FC File Offset: 0x002846FC
		// (set) Token: 0x06007974 RID: 31092 RVA: 0x00286530 File Offset: 0x00284730
		public unsafe Il2CppReferenceArray<FfmpegPlayerCommand.FfmpegStream> Streams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_Streams);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FfmpegPlayerCommand.FfmpegStream>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_Streams), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x06007975 RID: 31093 RVA: 0x00286558 File Offset: 0x00284758
		// (set) Token: 0x06007976 RID: 31094 RVA: 0x00286580 File Offset: 0x00284780
		public unsafe float FrameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_FrameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_FrameRate)) = value;
			}
		}

		// Token: 0x170017E0 RID: 6112
		// (get) Token: 0x06007977 RID: 31095 RVA: 0x002865A4 File Offset: 0x002847A4
		// (set) Token: 0x06007978 RID: 31096 RVA: 0x002865CD File Offset: 0x002847CD
		public unsafe string PlayerOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_PlayerOptions);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_PlayerOptions), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170017E1 RID: 6113
		// (get) Token: 0x06007979 RID: 31097 RVA: 0x002865F4 File Offset: 0x002847F4
		// (set) Token: 0x0600797A RID: 31098 RVA: 0x00286628 File Offset: 0x00284828
		public unsafe Il2CppReferenceArray<FfmpegPlayerVideoTexture> VideoTextures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_VideoTextures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FfmpegPlayerVideoTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_VideoTextures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x0600797B RID: 31099 RVA: 0x00286650 File Offset: 0x00284850
		// (set) Token: 0x0600797C RID: 31100 RVA: 0x00286684 File Offset: 0x00284884
		public unsafe Il2CppReferenceArray<AudioSource> AudioSources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_AudioSources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioSource>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_AudioSources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x0600797D RID: 31101 RVA: 0x002866AC File Offset: 0x002848AC
		// (set) Token: 0x0600797E RID: 31102 RVA: 0x002866D4 File Offset: 0x002848D4
		public unsafe bool SyncFrameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_SyncFrameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_SyncFrameRate)) = value;
			}
		}

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x0600797F RID: 31103 RVA: 0x002866F8 File Offset: 0x002848F8
		// (set) Token: 0x06007980 RID: 31104 RVA: 0x00286720 File Offset: 0x00284920
		public new unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x06007981 RID: 31105 RVA: 0x00286744 File Offset: 0x00284944
		// (set) Token: 0x06007982 RID: 31106 RVA: 0x0028676C File Offset: 0x0028496C
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x06007983 RID: 31107 RVA: 0x00286790 File Offset: 0x00284990
		// (set) Token: 0x06007984 RID: 31108 RVA: 0x002867B8 File Offset: 0x002849B8
		public unsafe float field_Private_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Single_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Single_1)) = value;
			}
		}

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x06007985 RID: 31109 RVA: 0x002867DC File Offset: 0x002849DC
		// (set) Token: 0x06007986 RID: 31110 RVA: 0x00286804 File Offset: 0x00284A04
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x06007987 RID: 31111 RVA: 0x00286828 File Offset: 0x00284A28
		// (set) Token: 0x06007988 RID: 31112 RVA: 0x00286850 File Offset: 0x00284A50
		public new unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x06007989 RID: 31113 RVA: 0x00286874 File Offset: 0x00284A74
		// (set) Token: 0x0600798A RID: 31114 RVA: 0x0028689C File Offset: 0x00284A9C
		public new unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x0600798B RID: 31115 RVA: 0x002868C0 File Offset: 0x00284AC0
		// (set) Token: 0x0600798C RID: 31116 RVA: 0x002868F4 File Offset: 0x00284AF4
		public unsafe List<Thread> field_Private_List_1_Thread_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_List_1_Thread_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Thread>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_List_1_Thread_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x0600798D RID: 31117 RVA: 0x0028691C File Offset: 0x00284B1C
		// (set) Token: 0x0600798E RID: 31118 RVA: 0x00286950 File Offset: 0x00284B50
		public unsafe Dictionary<int, Il2CppStructArray<byte>> field_Private_Dictionary_2_Int32_Il2CppStructArray_1_Byte_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Il2CppStructArray_1_Byte_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Il2CppStructArray<byte>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x0600798F RID: 31119 RVA: 0x00286978 File Offset: 0x00284B78
		// (set) Token: 0x06007990 RID: 31120 RVA: 0x002869AC File Offset: 0x00284BAC
		public unsafe Dictionary<int, int> field_Private_Dictionary_2_Int32_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x06007991 RID: 31121 RVA: 0x002869D4 File Offset: 0x00284BD4
		// (set) Token: 0x06007992 RID: 31122 RVA: 0x00286A08 File Offset: 0x00284C08
		public unsafe Dictionary<int, int> field_Private_Dictionary_2_Int32_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x06007993 RID: 31123 RVA: 0x00286A30 File Offset: 0x00284C30
		// (set) Token: 0x06007994 RID: 31124 RVA: 0x00286A64 File Offset: 0x00284C64
		public unsafe Dictionary<int, List<float>> field_Private_Dictionary_2_Int32_List_1_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_List_1_Single_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, List<float>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_List_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x06007995 RID: 31125 RVA: 0x00286A8C File Offset: 0x00284C8C
		// (set) Token: 0x06007996 RID: 31126 RVA: 0x00286AC0 File Offset: 0x00284CC0
		public unsafe Dictionary<int, int> field_Private_Dictionary_2_Int32_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x06007997 RID: 31127 RVA: 0x00286AE8 File Offset: 0x00284CE8
		// (set) Token: 0x06007998 RID: 31128 RVA: 0x00286B1C File Offset: 0x00284D1C
		public unsafe Dictionary<int, int> field_Private_Dictionary_2_Int32_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x06007999 RID: 31129 RVA: 0x00286B44 File Offset: 0x00284D44
		// (set) Token: 0x0600799A RID: 31130 RVA: 0x00286B6C File Offset: 0x00284D6C
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x0600799B RID: 31131 RVA: 0x00286B90 File Offset: 0x00284D90
		// (set) Token: 0x0600799C RID: 31132 RVA: 0x00286BB8 File Offset: 0x00284DB8
		public new unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x0600799D RID: 31133 RVA: 0x00286BDC File Offset: 0x00284DDC
		// (set) Token: 0x0600799E RID: 31134 RVA: 0x00286C10 File Offset: 0x00284E10
		public unsafe ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique field_Private_ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x0600799F RID: 31135 RVA: 0x00286C38 File Offset: 0x00284E38
		// (set) Token: 0x060079A0 RID: 31136 RVA: 0x00286C61 File Offset: 0x00284E61
		public new unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040061AC RID: 25004
		private static readonly IntPtr NativeFieldInfoPtr_InputOptions;

		// Token: 0x040061AD RID: 25005
		private static readonly IntPtr NativeFieldInfoPtr_DefaultPath;

		// Token: 0x040061AE RID: 25006
		private static readonly IntPtr NativeFieldInfoPtr_InputPath;

		// Token: 0x040061AF RID: 25007
		private static readonly IntPtr NativeFieldInfoPtr_AutoStreamSettings;

		// Token: 0x040061B0 RID: 25008
		private static readonly IntPtr NativeFieldInfoPtr_Streams;

		// Token: 0x040061B1 RID: 25009
		private static readonly IntPtr NativeFieldInfoPtr_FrameRate;

		// Token: 0x040061B2 RID: 25010
		private static readonly IntPtr NativeFieldInfoPtr_PlayerOptions;

		// Token: 0x040061B3 RID: 25011
		private static readonly IntPtr NativeFieldInfoPtr_VideoTextures;

		// Token: 0x040061B4 RID: 25012
		private static readonly IntPtr NativeFieldInfoPtr_AudioSources;

		// Token: 0x040061B5 RID: 25013
		private static readonly IntPtr NativeFieldInfoPtr_SyncFrameRate;

		// Token: 0x040061B6 RID: 25014
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x040061B7 RID: 25015
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040061B8 RID: 25016
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

		// Token: 0x040061B9 RID: 25017
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040061BA RID: 25018
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040061BB RID: 25019
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x040061BC RID: 25020
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Thread_0;

		// Token: 0x040061BD RID: 25021
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x040061BE RID: 25022
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_0;

		// Token: 0x040061BF RID: 25023
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_1;

		// Token: 0x040061C0 RID: 25024
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_List_1_Single_0;

		// Token: 0x040061C1 RID: 25025
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_2;

		// Token: 0x040061C2 RID: 25026
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_Int32_3;

		// Token: 0x040061C3 RID: 25027
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x040061C4 RID: 25028
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x040061C5 RID: 25029
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique_0;

		// Token: 0x040061C6 RID: 25030
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040061C7 RID: 25031
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_PDM_0;

		// Token: 0x040061C8 RID: 25032
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_0;

		// Token: 0x040061C9 RID: 25033
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0;

		// Token: 0x040061CA RID: 25034
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_Boolean_0;

		// Token: 0x040061CB RID: 25035
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Byte_PDM_0;

		// Token: 0x040061CC RID: 25036
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_1;

		// Token: 0x040061CD RID: 25037
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

		// Token: 0x040061CE RID: 25038
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_0;

		// Token: 0x040061CF RID: 25039
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterReadFromPlayerAudio_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x040061D0 RID: 25040
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_0;

		// Token: 0x040061D1 RID: 25041
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x040061D2 RID: 25042
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

		// Token: 0x040061D3 RID: 25043
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_0;

		// Token: 0x040061D4 RID: 25044
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

		// Token: 0x040061D5 RID: 25045
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPlaying_Public_get_Boolean_0;

		// Token: 0x040061D6 RID: 25046
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_1;

		// Token: 0x040061D7 RID: 25047
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_Boolean_0;

		// Token: 0x040061D8 RID: 25048
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_2;

		// Token: 0x040061D9 RID: 25049
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_3;

		// Token: 0x040061DA RID: 25050
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_4;

		// Token: 0x040061DB RID: 25051
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1;

		// Token: 0x040061DC RID: 25052
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_2;

		// Token: 0x040061DD RID: 25053
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_0;

		// Token: 0x040061DE RID: 25054
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

		// Token: 0x040061DF RID: 25055
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_0;

		// Token: 0x040061E0 RID: 25056
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_2;

		// Token: 0x040061E1 RID: 25057
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

		// Token: 0x040061E2 RID: 25058
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_3;

		// Token: 0x040061E3 RID: 25059
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_0;

		// Token: 0x040061E4 RID: 25060
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_1;

		// Token: 0x040061E5 RID: 25061
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_4;

		// Token: 0x040061E6 RID: 25062
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_Boolean_1;

		// Token: 0x040061E7 RID: 25063
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_1;

		// Token: 0x040061E8 RID: 25064
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Single_0;

		// Token: 0x040061E9 RID: 25065
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_0;

		// Token: 0x040061EA RID: 25066
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_1;

		// Token: 0x040061EB RID: 25067
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_0;

		// Token: 0x040061EC RID: 25068
		private static readonly IntPtr NativeMethodInfoPtr_get_Duration_Public_get_Single_0;

		// Token: 0x040061ED RID: 25069
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_5;

		// Token: 0x040061EE RID: 25070
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_6;

		// Token: 0x040061EF RID: 25071
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

		// Token: 0x040061F0 RID: 25072
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_2;

		// Token: 0x040061F1 RID: 25073
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_2;

		// Token: 0x040061F2 RID: 25074
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_3;

		// Token: 0x040061F3 RID: 25075
		private static readonly IntPtr NativeMethodInfoPtr_get_Frames_Public_get_Int32_0;

		// Token: 0x040061F4 RID: 25076
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_Boolean_2;

		// Token: 0x040061F5 RID: 25077
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_5;

		// Token: 0x040061F6 RID: 25078
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_7;

		// Token: 0x040061F7 RID: 25079
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_1;

		// Token: 0x040061F8 RID: 25080
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEOF_Public_get_Boolean_0;

		// Token: 0x040061F9 RID: 25081
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_8;

		// Token: 0x040061FA RID: 25082
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_2;

		// Token: 0x040061FB RID: 25083
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_0;

		// Token: 0x040061FC RID: 25084
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_1;

		// Token: 0x040061FD RID: 25085
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_3;

		// Token: 0x040061FE RID: 25086
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

		// Token: 0x040061FF RID: 25087
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_0;

		// Token: 0x04006200 RID: 25088
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_9;

		// Token: 0x04006201 RID: 25089
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_PDM_1;

		// Token: 0x04006202 RID: 25090
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

		// Token: 0x04006203 RID: 25091
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_0;

		// Token: 0x04006204 RID: 25092
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_10;

		// Token: 0x04006205 RID: 25093
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Double_PDM_0;

		// Token: 0x04006206 RID: 25094
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_11;

		// Token: 0x04006207 RID: 25095
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_1;

		// Token: 0x04006208 RID: 25096
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

		// Token: 0x04006209 RID: 25097
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_4;

		// Token: 0x0400620A RID: 25098
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_1;

		// Token: 0x0400620B RID: 25099
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

		// Token: 0x0400620C RID: 25100
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_3;

		// Token: 0x0400620D RID: 25101
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_2;

		// Token: 0x0400620E RID: 25102
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_1;

		// Token: 0x0400620F RID: 25103
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_0;

		// Token: 0x04006210 RID: 25104
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_0;

		// Token: 0x04006211 RID: 25105
		private static readonly IntPtr NativeMethodInfoPtr_StopPerFrameFunc_Public_Void_Int32_0;

		// Token: 0x04006212 RID: 25106
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1;

		// Token: 0x04006213 RID: 25107
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

		// Token: 0x04006214 RID: 25108
		private static readonly IntPtr NativeMethodInfoPtr_get_Time_Public_get_Single_0;

		// Token: 0x04006215 RID: 25109
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_2;

		// Token: 0x04006216 RID: 25110
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_Boolean_3;

		// Token: 0x04006217 RID: 25111
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_4;

		// Token: 0x04006218 RID: 25112
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_3;

		// Token: 0x04006219 RID: 25113
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_3;

		// Token: 0x0400621A RID: 25114
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_5;

		// Token: 0x0400621B RID: 25115
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_1;

		// Token: 0x0400621C RID: 25116
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_1;

		// Token: 0x0400621D RID: 25117
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_12;

		// Token: 0x0400621E RID: 25118
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_5;

		// Token: 0x0400621F RID: 25119
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_Boolean_4;

		// Token: 0x04006220 RID: 25120
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

		// Token: 0x04006221 RID: 25121
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_13;

		// Token: 0x04006222 RID: 25122
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_2;

		// Token: 0x04006223 RID: 25123
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_6;

		// Token: 0x04006224 RID: 25124
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_PDM_2;

		// Token: 0x04006225 RID: 25125
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_2;

		// Token: 0x04006226 RID: 25126
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_6;

		// Token: 0x04006227 RID: 25127
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_14;

		// Token: 0x04006228 RID: 25128
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_2;

		// Token: 0x04006229 RID: 25129
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_String_0;

		// Token: 0x0400622A RID: 25130
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_2;

		// Token: 0x0400622B RID: 25131
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_Boolean_5;

		// Token: 0x0400622C RID: 25132
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_6;

		// Token: 0x0400622D RID: 25133
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_3;

		// Token: 0x0400622E RID: 25134
		private static readonly IntPtr NativeMethodInfoPtr_Update_Protected_Virtual_Void_3;

		// Token: 0x0400622F RID: 25135
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_0;

		// Token: 0x04006230 RID: 25136
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_6;

		// Token: 0x04006231 RID: 25137
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_1;

		// Token: 0x04006232 RID: 25138
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_4;

		// Token: 0x04006233 RID: 25139
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_2;

		// Token: 0x04006234 RID: 25140
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_7;

		// Token: 0x04006235 RID: 25141
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_4;

		// Token: 0x04006236 RID: 25142
		private static readonly IntPtr NativeMethodInfoPtr_AddAudioBuffer_Public_Void_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04006237 RID: 25143
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_3;

		// Token: 0x04006238 RID: 25144
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_2;

		// Token: 0x04006239 RID: 25145
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_4;

		// Token: 0x0400623A RID: 25146
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_4;

		// Token: 0x0400623B RID: 25147
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_5;

		// Token: 0x0400623C RID: 25148
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_set_Void_Boolean_0;

		// Token: 0x0400623D RID: 25149
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_7;

		// Token: 0x0400623E RID: 25150
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_4;

		// Token: 0x0400623F RID: 25151
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_String_PDM_3;

		// Token: 0x04006240 RID: 25152
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_0;

		// Token: 0x04006241 RID: 25153
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_7;

		// Token: 0x04006242 RID: 25154
		private static readonly IntPtr NativeMethodInfoPtr_SetVideoBuffer_Public_Void_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04006243 RID: 25155
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_6;

		// Token: 0x04006244 RID: 25156
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_15;

		// Token: 0x04006245 RID: 25157
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_5;

		// Token: 0x04006246 RID: 25158
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_Il2CppStructArray_1_Single_PDM_1;

		// Token: 0x04006247 RID: 25159
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_3;

		// Token: 0x04006248 RID: 25160
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_2;

		// Token: 0x04006249 RID: 25161
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_5;

		// Token: 0x0400624A RID: 25162
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_4;

		// Token: 0x0400624B RID: 25163
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_8;

		// Token: 0x0400624C RID: 25164
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Boolean_PDM_3;

		// Token: 0x0400624D RID: 25165
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeBase_Public_get_Double_0;

		// Token: 0x0400624E RID: 25166
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_5;

		// Token: 0x0400624F RID: 25167
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Single_PDM_7;

		// Token: 0x04006250 RID: 25168
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

		// Token: 0x04006251 RID: 25169
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2;

		// Token: 0x04006252 RID: 25170
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_3;

		// Token: 0x04006253 RID: 25171
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_9;

		// Token: 0x04006254 RID: 25172
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_1;

		// Token: 0x04006255 RID: 25173
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Single_PDM_0;

		// Token: 0x04006256 RID: 25174
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_4;

		// Token: 0x04006257 RID: 25175
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_16;

		// Token: 0x04006258 RID: 25176
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_8;

		// Token: 0x04006259 RID: 25177
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_5;

		// Token: 0x0400625A RID: 25178
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_3;

		// Token: 0x0400625B RID: 25179
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_IEnumerator_PDM_7;

		// Token: 0x0400625C RID: 25180
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_PDM_6;

		// Token: 0x0400625D RID: 25181
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Public_Void_Single_0;

		// Token: 0x0400625E RID: 25182
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_9;

		// Token: 0x0400625F RID: 25183
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_PDM_10;

		// Token: 0x04006260 RID: 25184
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_2;

		// Token: 0x04006261 RID: 25185
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_PDM_6;

		// Token: 0x04006262 RID: 25186
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200029E RID: 670
		[Serializable]
		public class FfmpegStream : global::Il2CppSystem.Object
		{
			// Token: 0x060079A1 RID: 31137 RVA: 0x00286C88 File Offset: 0x00284E88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FfmpegStream()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.FfmpegStream.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079A2 RID: 31138 RVA: 0x00286CD4 File Offset: 0x00284ED4
			// Note: this type is marked as 'beforefieldinit'.
			static FfmpegStream()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "FfmpegStream");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr);
				FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_CodecType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr, "CodecType");
				FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr, "Width");
				FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr, "Height");
				FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr, "Channels");
				FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_SampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr, "SampleRate");
				FfmpegPlayerCommand.FfmpegStream.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.FfmpegStream>.NativeClassPtr, 100682515);
			}

			// Token: 0x060079A3 RID: 31139 RVA: 0x00003C40 File Offset: 0x00001E40
			public FfmpegStream(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170017FC RID: 6140
			// (get) Token: 0x060079A4 RID: 31140 RVA: 0x00286D78 File Offset: 0x00284F78
			// (set) Token: 0x060079A5 RID: 31141 RVA: 0x00286DA0 File Offset: 0x00284FA0
			public unsafe FfmpegPlayerCommand.FfmpegStream.EnumNPublicSealedvaOTVIAUDA5vUnique CodecType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_CodecType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_CodecType)) = value;
				}
			}

			// Token: 0x170017FD RID: 6141
			// (get) Token: 0x060079A6 RID: 31142 RVA: 0x00286DC4 File Offset: 0x00284FC4
			// (set) Token: 0x060079A7 RID: 31143 RVA: 0x00286DEC File Offset: 0x00284FEC
			public unsafe int Width
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Width);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Width)) = value;
				}
			}

			// Token: 0x170017FE RID: 6142
			// (get) Token: 0x060079A8 RID: 31144 RVA: 0x00286E10 File Offset: 0x00285010
			// (set) Token: 0x060079A9 RID: 31145 RVA: 0x00286E38 File Offset: 0x00285038
			public unsafe int Height
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Height);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Height)) = value;
				}
			}

			// Token: 0x170017FF RID: 6143
			// (get) Token: 0x060079AA RID: 31146 RVA: 0x00286E5C File Offset: 0x0028505C
			// (set) Token: 0x060079AB RID: 31147 RVA: 0x00286E84 File Offset: 0x00285084
			public unsafe int Channels
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Channels);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_Channels)) = value;
				}
			}

			// Token: 0x17001800 RID: 6144
			// (get) Token: 0x060079AC RID: 31148 RVA: 0x00286EA8 File Offset: 0x002850A8
			// (set) Token: 0x060079AD RID: 31149 RVA: 0x00286ED0 File Offset: 0x002850D0
			public unsafe int SampleRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_SampleRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.FfmpegStream.NativeFieldInfoPtr_SampleRate)) = value;
				}
			}

			// Token: 0x04006263 RID: 25187
			private static readonly IntPtr NativeFieldInfoPtr_CodecType;

			// Token: 0x04006264 RID: 25188
			private static readonly IntPtr NativeFieldInfoPtr_Width;

			// Token: 0x04006265 RID: 25189
			private static readonly IntPtr NativeFieldInfoPtr_Height;

			// Token: 0x04006266 RID: 25190
			private static readonly IntPtr NativeFieldInfoPtr_Channels;

			// Token: 0x04006267 RID: 25191
			private static readonly IntPtr NativeFieldInfoPtr_SampleRate;

			// Token: 0x04006268 RID: 25192
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200029F RID: 671
			[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/FfmpegStream/IDMDNDJIECG")]
			public enum EnumNPublicSealedvaOTVIAUDA5vUnique
			{
				// Token: 0x0400626A RID: 25194
				EnumValue-1 = -1,
				// Token: 0x0400626B RID: 25195
				EnumValue0,
				// Token: 0x0400626C RID: 25196
				EnumValue1,
				// Token: 0x0400626D RID: 25197
				EnumValue2
			}
		}

		// Token: 0x020002A0 RID: 672
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/CDKLEKEECGN")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060079AE RID: 31150 RVA: 0x00286EF4 File Offset: 0x002850F4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060079AF RID: 31151 RVA: 0x00286F54 File Offset: 0x00285154
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079B0 RID: 31152 RVA: 0x00286F98 File Offset: 0x00285198
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278779, XrefRangeEnd = 278785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001805 RID: 6149
			// (get) Token: 0x060079B1 RID: 31153 RVA: 0x00286FE8 File Offset: 0x002851E8
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079B2 RID: 31154 RVA: 0x00287040 File Offset: 0x00285240
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278785, XrefRangeEnd = 278791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001806 RID: 6150
			// (get) Token: 0x060079B3 RID: 31155 RVA: 0x00287084 File Offset: 0x00285284
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079B4 RID: 31156 RVA: 0x002870DC File Offset: 0x002852DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "CDKLEKEECGN");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, "<>1__state");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, "<>2__current");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, "val");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, 100682516);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, 100682517);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, 100682518);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, 100682519);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, 100682520);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique>.NativeClassPtr, 100682521);
			}

			// Token: 0x060079B5 RID: 31157 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001801 RID: 6145
			// (get) Token: 0x060079B6 RID: 31158 RVA: 0x002871D0 File Offset: 0x002853D0
			// (set) Token: 0x060079B7 RID: 31159 RVA: 0x002871F8 File Offset: 0x002853F8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001802 RID: 6146
			// (get) Token: 0x060079B8 RID: 31160 RVA: 0x0028721C File Offset: 0x0028541C
			// (set) Token: 0x060079B9 RID: 31161 RVA: 0x00287250 File Offset: 0x00285450
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001803 RID: 6147
			// (get) Token: 0x060079BA RID: 31162 RVA: 0x00287278 File Offset: 0x00285478
			// (set) Token: 0x060079BB RID: 31163 RVA: 0x002872AC File Offset: 0x002854AC
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001804 RID: 6148
			// (get) Token: 0x060079BC RID: 31164 RVA: 0x002872D4 File Offset: 0x002854D4
			// (set) Token: 0x060079BD RID: 31165 RVA: 0x002872FC File Offset: 0x002854FC
			public unsafe float val
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_val);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfSivaObObUnique.NativeFieldInfoPtr_val)) = value;
				}
			}

			// Token: 0x0400626E RID: 25198
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400626F RID: 25199
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04006270 RID: 25200
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x04006271 RID: 25201
			private static readonly IntPtr NativeFieldInfoPtr_val;

			// Token: 0x04006272 RID: 25202
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04006273 RID: 25203
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04006274 RID: 25204
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04006275 RID: 25205
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04006276 RID: 25206
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04006277 RID: 25207
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020002A1 RID: 673
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/CAFBFJDLNDM")]
		public new sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0 : global::Il2CppSystem.Object
		{
			// Token: 0x060079BE RID: 31166 RVA: 0x00287320 File Offset: 0x00285520
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060079BF RID: 31167 RVA: 0x00287380 File Offset: 0x00285580
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079C0 RID: 31168 RVA: 0x002873C4 File Offset: 0x002855C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278791, XrefRangeEnd = 278794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700180A RID: 6154
			// (get) Token: 0x060079C1 RID: 31169 RVA: 0x00287414 File Offset: 0x00285614
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079C2 RID: 31170 RVA: 0x0028746C File Offset: 0x0028566C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278794, XrefRangeEnd = 278800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700180B RID: 6155
			// (get) Token: 0x060079C3 RID: 31171 RVA: 0x002874B0 File Offset: 0x002856B0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079C4 RID: 31172 RVA: 0x00287508 File Offset: 0x00285708
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "CAFBFJDLNDM");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, "<>1__state");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, "<>2__current");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, 100682522);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, 100682523);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, 100682524);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, 100682525);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, 100682526);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0>.NativeClassPtr, 100682527);
			}

			// Token: 0x060079C5 RID: 31173 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001807 RID: 6151
			// (get) Token: 0x060079C6 RID: 31174 RVA: 0x002875E8 File Offset: 0x002857E8
			// (set) Token: 0x060079C7 RID: 31175 RVA: 0x00287610 File Offset: 0x00285810
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001808 RID: 6152
			// (get) Token: 0x060079C8 RID: 31176 RVA: 0x00287634 File Offset: 0x00285834
			// (set) Token: 0x060079C9 RID: 31177 RVA: 0x00287668 File Offset: 0x00285868
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001809 RID: 6153
			// (get) Token: 0x060079CA RID: 31178 RVA: 0x00287690 File Offset: 0x00285890
			// (set) Token: 0x060079CB RID: 31179 RVA: 0x002876C4 File Offset: 0x002858C4
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006278 RID: 25208
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04006279 RID: 25209
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400627A RID: 25210
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x0400627B RID: 25211
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400627C RID: 25212
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400627D RID: 25213
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400627E RID: 25214
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400627F RID: 25215
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04006280 RID: 25216
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020002A2 RID: 674
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/GLKBGFBHPMM")]
		public sealed class ObjectNPrivateSealedTereFfLi1ffFfUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060079CC RID: 31180 RVA: 0x002876EC File Offset: 0x002858EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278800, XrefRangeEnd = 278943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Method_Internal_Void_PDM_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079CD RID: 31181 RVA: 0x00287730 File Offset: 0x00285930
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedTereFfLi1ffFfUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079CE RID: 31182 RVA: 0x0028777C File Offset: 0x0028597C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedTereFfLi1ffFfUnique()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "GLKBGFBHPMM");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr, "reader");
				FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_ffmpegStreams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr, "ffmpegStreams");
				FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr, 100682528);
				FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>.NativeClassPtr, 100682529);
			}

			// Token: 0x060079CF RID: 31183 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedTereFfLi1ffFfUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700180C RID: 6156
			// (get) Token: 0x060079D0 RID: 31184 RVA: 0x0028780C File Offset: 0x00285A0C
			// (set) Token: 0x060079D1 RID: 31185 RVA: 0x00287840 File Offset: 0x00285A40
			public unsafe TextReader reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700180D RID: 6157
			// (get) Token: 0x060079D2 RID: 31186 RVA: 0x00287868 File Offset: 0x00285A68
			// (set) Token: 0x060079D3 RID: 31187 RVA: 0x0028789C File Offset: 0x00285A9C
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700180E RID: 6158
			// (get) Token: 0x060079D4 RID: 31188 RVA: 0x002878C4 File Offset: 0x00285AC4
			// (set) Token: 0x060079D5 RID: 31189 RVA: 0x002878F8 File Offset: 0x00285AF8
			public unsafe List<FfmpegPlayerCommand.FfmpegStream> ffmpegStreams
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_ffmpegStreams);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FfmpegPlayerCommand.FfmpegStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique.NativeFieldInfoPtr_ffmpegStreams), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006281 RID: 25217
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x04006282 RID: 25218
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x04006283 RID: 25219
			private static readonly IntPtr NativeFieldInfoPtr_ffmpegStreams;

			// Token: 0x04006284 RID: 25220
			private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

			// Token: 0x04006285 RID: 25221
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A3 RID: 675
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/JJAEAOALDJK")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060079D6 RID: 31190 RVA: 0x00287920 File Offset: 0x00285B20
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060079D7 RID: 31191 RVA: 0x00287980 File Offset: 0x00285B80
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079D8 RID: 31192 RVA: 0x002879C4 File Offset: 0x00285BC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278943, XrefRangeEnd = 278964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001815 RID: 6165
			// (get) Token: 0x060079D9 RID: 31193 RVA: 0x00287A14 File Offset: 0x00285C14
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079DA RID: 31194 RVA: 0x00287A6C File Offset: 0x00285C6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278964, XrefRangeEnd = 278970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001816 RID: 6166
			// (get) Token: 0x060079DB RID: 31195 RVA: 0x00287AB0 File Offset: 0x00285CB0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079DC RID: 31196 RVA: 0x00287B08 File Offset: 0x00285D08
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "JJAEAOALDJK");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, "<>1__state");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, "<>2__current");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_inputPathAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, "inputPathAll");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, "<>8__1");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr__ffprobeThread_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, "<ffprobeThread>5__2");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, 100682530);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, 100682531);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, 100682532);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, 100682533);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, 100682534);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique>.NativeClassPtr, 100682535);
			}

			// Token: 0x060079DD RID: 31197 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700180F RID: 6159
			// (get) Token: 0x060079DE RID: 31198 RVA: 0x00287C24 File Offset: 0x00285E24
			// (set) Token: 0x060079DF RID: 31199 RVA: 0x00287C4C File Offset: 0x00285E4C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001810 RID: 6160
			// (get) Token: 0x060079E0 RID: 31200 RVA: 0x00287C70 File Offset: 0x00285E70
			// (set) Token: 0x060079E1 RID: 31201 RVA: 0x00287CA4 File Offset: 0x00285EA4
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001811 RID: 6161
			// (get) Token: 0x060079E2 RID: 31202 RVA: 0x00287CCC File Offset: 0x00285ECC
			// (set) Token: 0x060079E3 RID: 31203 RVA: 0x00287D00 File Offset: 0x00285F00
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001812 RID: 6162
			// (get) Token: 0x060079E4 RID: 31204 RVA: 0x00287D28 File Offset: 0x00285F28
			// (set) Token: 0x060079E5 RID: 31205 RVA: 0x00287D51 File Offset: 0x00285F51
			public unsafe string inputPathAll
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_inputPathAll);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr_inputPathAll), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001813 RID: 6163
			// (get) Token: 0x060079E6 RID: 31206 RVA: 0x00287D78 File Offset: 0x00285F78
			// (set) Token: 0x060079E7 RID: 31207 RVA: 0x00287DAC File Offset: 0x00285FAC
			public unsafe FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand.ObjectNPrivateSealedTereFfLi1ffFfUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001814 RID: 6164
			// (get) Token: 0x060079E8 RID: 31208 RVA: 0x00287DD4 File Offset: 0x00285FD4
			// (set) Token: 0x060079E9 RID: 31209 RVA: 0x00287E08 File Offset: 0x00286008
			public unsafe Thread _ffprobeThread_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr__ffprobeThread_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStinThObObObUnique.NativeFieldInfoPtr__ffprobeThread_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006286 RID: 25222
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04006287 RID: 25223
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04006288 RID: 25224
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x04006289 RID: 25225
			private static readonly IntPtr NativeFieldInfoPtr_inputPathAll;

			// Token: 0x0400628A RID: 25226
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x0400628B RID: 25227
			private static readonly IntPtr NativeFieldInfoPtr__ffprobeThread_5__2;

			// Token: 0x0400628C RID: 25228
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400628D RID: 25229
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400628E RID: 25230
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400628F RID: 25231
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04006290 RID: 25232
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04006291 RID: 25233
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020002A4 RID: 676
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/GHMMADEHLCO")]
		public sealed class ObjectNPrivateSealedInstFfVoDHVoUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060079EA RID: 31210 RVA: 0x00287E30 File Offset: 0x00286030
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedInstFfVoDHVoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079EB RID: 31211 RVA: 0x00287E7C File Offset: 0x0028607C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278970, XrefRangeEnd = 278975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Method_Internal_Void_PDM_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079EC RID: 31212 RVA: 0x00287EC0 File Offset: 0x002860C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedInstFfVoDHVoUnique()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "GHMMADEHLCO");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeFieldInfoPtr_streamId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr, "streamId");
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr, 100682536);
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique>.NativeClassPtr, 100682537);
			}

			// Token: 0x060079ED RID: 31213 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedInstFfVoDHVoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001817 RID: 6167
			// (get) Token: 0x060079EE RID: 31214 RVA: 0x00287F3C File Offset: 0x0028613C
			// (set) Token: 0x060079EF RID: 31215 RVA: 0x00287F64 File Offset: 0x00286164
			public unsafe int streamId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeFieldInfoPtr_streamId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeFieldInfoPtr_streamId)) = value;
				}
			}

			// Token: 0x17001818 RID: 6168
			// (get) Token: 0x060079F0 RID: 31216 RVA: 0x00287F88 File Offset: 0x00286188
			// (set) Token: 0x060079F1 RID: 31217 RVA: 0x00287FBC File Offset: 0x002861BC
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfVoDHVoUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006292 RID: 25234
			private static readonly IntPtr NativeFieldInfoPtr_streamId;

			// Token: 0x04006293 RID: 25235
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x04006294 RID: 25236
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04006295 RID: 25237
			private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
		}

		// Token: 0x020002A5 RID: 677
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/NMGLPGNDHPD")]
		public sealed class ObjectNPrivateSealedInstFfOCVoVoUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060079F2 RID: 31218 RVA: 0x00287FE4 File Offset: 0x002861E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278975, XrefRangeEnd = 278980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Method_Internal_Void_PDM_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079F3 RID: 31219 RVA: 0x00288028 File Offset: 0x00286228
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedInstFfOCVoVoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079F4 RID: 31220 RVA: 0x00288074 File Offset: 0x00286274
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedInstFfOCVoVoUnique()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "NMGLPGNDHPD");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeFieldInfoPtr_streamId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr, "streamId");
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr, 100682538);
				FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique>.NativeClassPtr, 100682539);
			}

			// Token: 0x060079F5 RID: 31221 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedInstFfOCVoVoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001819 RID: 6169
			// (get) Token: 0x060079F6 RID: 31222 RVA: 0x002880F0 File Offset: 0x002862F0
			// (set) Token: 0x060079F7 RID: 31223 RVA: 0x00288118 File Offset: 0x00286318
			public unsafe int streamId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeFieldInfoPtr_streamId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeFieldInfoPtr_streamId)) = value;
				}
			}

			// Token: 0x1700181A RID: 6170
			// (get) Token: 0x060079F8 RID: 31224 RVA: 0x0028813C File Offset: 0x0028633C
			// (set) Token: 0x060079F9 RID: 31225 RVA: 0x00288170 File Offset: 0x00286370
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedInstFfOCVoVoUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04006296 RID: 25238
			private static readonly IntPtr NativeFieldInfoPtr_streamId;

			// Token: 0x04006297 RID: 25239
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x04006298 RID: 25240
			private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

			// Token: 0x04006299 RID: 25241
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A6 RID: 678
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/ACBJNGCCMJC")]
		public new sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1 : global::Il2CppSystem.Object
		{
			// Token: 0x060079FA RID: 31226 RVA: 0x00288198 File Offset: 0x00286398
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060079FB RID: 31227 RVA: 0x002881F8 File Offset: 0x002863F8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060079FC RID: 31228 RVA: 0x0028823C File Offset: 0x0028643C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278980, XrefRangeEnd = 279142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700181E RID: 6174
			// (get) Token: 0x060079FD RID: 31229 RVA: 0x0028828C File Offset: 0x0028648C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060079FE RID: 31230 RVA: 0x002882E4 File Offset: 0x002864E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279142, XrefRangeEnd = 279148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700181F RID: 6175
			// (get) Token: 0x060079FF RID: 31231 RVA: 0x00288328 File Offset: 0x00286528
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06007A00 RID: 31232 RVA: 0x00288380 File Offset: 0x00286580
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "ACBJNGCCMJC");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, "<>1__state");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, "<>2__current");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, 100682540);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, 100682541);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, 100682542);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, 100682543);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, 100682544);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1>.NativeClassPtr, 100682545);
			}

			// Token: 0x06007A01 RID: 31233 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700181B RID: 6171
			// (get) Token: 0x06007A02 RID: 31234 RVA: 0x00288460 File Offset: 0x00286660
			// (set) Token: 0x06007A03 RID: 31235 RVA: 0x00288488 File Offset: 0x00286688
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700181C RID: 6172
			// (get) Token: 0x06007A04 RID: 31236 RVA: 0x002884AC File Offset: 0x002866AC
			// (set) Token: 0x06007A05 RID: 31237 RVA: 0x002884E0 File Offset: 0x002866E0
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700181D RID: 6173
			// (get) Token: 0x06007A06 RID: 31238 RVA: 0x00288508 File Offset: 0x00286708
			// (set) Token: 0x06007A07 RID: 31239 RVA: 0x0028853C File Offset: 0x0028673C
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400629A RID: 25242
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400629B RID: 25243
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400629C RID: 25244
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x0400629D RID: 25245
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400629E RID: 25246
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400629F RID: 25247
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040062A0 RID: 25248
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040062A1 RID: 25249
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040062A2 RID: 25250
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020002A7 RID: 679
		[ObfuscatedName("FfmpegUnity.FfmpegPlayerCommand/NCDJBPPDNKA")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06007A08 RID: 31240 RVA: 0x00288564 File Offset: 0x00286764
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06007A09 RID: 31241 RVA: 0x002885C4 File Offset: 0x002867C4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06007A0A RID: 31242 RVA: 0x00288608 File Offset: 0x00286808
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279148, XrefRangeEnd = 279179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001824 RID: 6180
			// (get) Token: 0x06007A0B RID: 31243 RVA: 0x00288658 File Offset: 0x00286858
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06007A0C RID: 31244 RVA: 0x002886B0 File Offset: 0x002868B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 279179, XrefRangeEnd = 279185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001825 RID: 6181
			// (get) Token: 0x06007A0D RID: 31245 RVA: 0x002886F4 File Offset: 0x002868F4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06007A0E RID: 31246 RVA: 0x0028874C File Offset: 0x0028694C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique()
			{
				Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FfmpegPlayerCommand>.NativeClassPtr, "NCDJBPPDNKA");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, "<>1__state");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, "<>2__current");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, "<>4__this");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr__readStr_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, "<readStr>5__2");
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, 100682546);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, 100682547);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, 100682548);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, 100682549);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, 100682550);
				FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique>.NativeClassPtr, 100682551);
			}

			// Token: 0x06007A0F RID: 31247 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001820 RID: 6176
			// (get) Token: 0x06007A10 RID: 31248 RVA: 0x00288840 File Offset: 0x00286A40
			// (set) Token: 0x06007A11 RID: 31249 RVA: 0x00288868 File Offset: 0x00286A68
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001821 RID: 6177
			// (get) Token: 0x06007A12 RID: 31250 RVA: 0x0028888C File Offset: 0x00286A8C
			// (set) Token: 0x06007A13 RID: 31251 RVA: 0x002888C0 File Offset: 0x00286AC0
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001822 RID: 6178
			// (get) Token: 0x06007A14 RID: 31252 RVA: 0x002888E8 File Offset: 0x00286AE8
			// (set) Token: 0x06007A15 RID: 31253 RVA: 0x0028891C File Offset: 0x00286B1C
			public unsafe FfmpegPlayerCommand field_Public_FfmpegPlayerCommand_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegPlayerCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001823 RID: 6179
			// (get) Token: 0x06007A16 RID: 31254 RVA: 0x00288944 File Offset: 0x00286B44
			// (set) Token: 0x06007A17 RID: 31255 RVA: 0x0028896D File Offset: 0x00286B6D
			public unsafe string _readStr_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr__readStr_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerCommand.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObFfStObObUnique.NativeFieldInfoPtr__readStr_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040062A3 RID: 25251
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040062A4 RID: 25252
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040062A5 RID: 25253
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FfmpegPlayerCommand_0;

			// Token: 0x040062A6 RID: 25254
			private static readonly IntPtr NativeFieldInfoPtr__readStr_5__2;

			// Token: 0x040062A7 RID: 25255
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040062A8 RID: 25256
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040062A9 RID: 25257
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040062AA RID: 25258
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040062AB RID: 25259
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040062AC RID: 25260
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
