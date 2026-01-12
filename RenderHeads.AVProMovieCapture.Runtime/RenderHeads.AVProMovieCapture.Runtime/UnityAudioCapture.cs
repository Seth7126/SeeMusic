using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000021 RID: 33
	public class UnityAudioCapture : MonoBehaviour
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000E6A8 File Offset: 0x0000C8A8
		public unsafe virtual int OverflowCount
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_get_OverflowCount_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000E704 File Offset: 0x0000C904
		public unsafe virtual int SampleRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_get_SampleRate_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000E760 File Offset: 0x0000C960
		public unsafe virtual int ChannelCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_get_ChannelCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		[CallerCount(0)]
		public unsafe virtual void PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_PrepareCapture_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000E80C File Offset: 0x0000CA0C
		[CallerCount(0)]
		public unsafe virtual void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_StartCapture_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000E85C File Offset: 0x0000CA5C
		[CallerCount(0)]
		public unsafe virtual void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_StopCapture_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000E8AC File Offset: 0x0000CAAC
		[CallerCount(0)]
		public unsafe virtual void PauseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_PauseCapture_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000E8FC File Offset: 0x0000CAFC
		[CallerCount(0)]
		public unsafe virtual void ResumeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_ResumeCapture_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000E94C File Offset: 0x0000CB4C
		[CallerCount(0)]
		public unsafe virtual void FlushBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_FlushBuffer_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000E99C File Offset: 0x0000CB9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051311, XrefRangeEnd = 1051313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IntPtr ReadData(out int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityAudioCapture.NativeMethodInfoPtr_ReadData_Public_Virtual_New_IntPtr_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051328, RefRangeEnd = 1051331, XrefRangeStart = 1051313, XrefRangeEnd = 1051328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUnityAudioChannelCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAudioCapture.NativeMethodInfoPtr_GetUnityAudioChannelCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000EA50 File Offset: 0x0000CC50
		[CallerCount(0)]
		public unsafe static int GetChannelCount(AudioSpeakerMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAudioCapture.NativeMethodInfoPtr_GetChannelCount_Private_Static_Int32_AudioSpeakerMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityAudioCapture()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAudioCapture.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		// Note: this type is marked as 'beforefieldinit'.
		static UnityAudioCapture()
		{
			Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "UnityAudioCapture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr);
			UnityAudioCapture.NativeMethodInfoPtr_get_OverflowCount_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663593);
			UnityAudioCapture.NativeMethodInfoPtr_get_SampleRate_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663594);
			UnityAudioCapture.NativeMethodInfoPtr_get_ChannelCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663595);
			UnityAudioCapture.NativeMethodInfoPtr_PrepareCapture_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663596);
			UnityAudioCapture.NativeMethodInfoPtr_StartCapture_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663597);
			UnityAudioCapture.NativeMethodInfoPtr_StopCapture_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663598);
			UnityAudioCapture.NativeMethodInfoPtr_PauseCapture_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663599);
			UnityAudioCapture.NativeMethodInfoPtr_ResumeCapture_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663600);
			UnityAudioCapture.NativeMethodInfoPtr_FlushBuffer_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663601);
			UnityAudioCapture.NativeMethodInfoPtr_ReadData_Public_Virtual_New_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663602);
			UnityAudioCapture.NativeMethodInfoPtr_GetUnityAudioChannelCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663603);
			UnityAudioCapture.NativeMethodInfoPtr_GetChannelCount_Private_Static_Int32_AudioSpeakerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663604);
			UnityAudioCapture.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAudioCapture>.NativeClassPtr, 100663605);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002638 File Offset: 0x00000838
		public UnityAudioCapture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_get_OverflowCount_Public_Virtual_New_get_Int32_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleRate_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_PauseCapture_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_ResumeCapture_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_FlushBuffer_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeMethodInfoPtr_ReadData_Public_Virtual_New_IntPtr_byref_Int32_0;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityAudioChannelCount_Public_Static_Int32_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_GetChannelCount_Private_Static_Int32_AudioSpeakerMode_0;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
