using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using RenderHeads.Media.AVProMovieCapture;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x0200027F RID: 639
public class VideoRenderer : MonoBehaviour
{
	// Token: 0x0600714B RID: 29003 RVA: 0x0025E010 File Offset: 0x0025C210
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264876, XrefRangeEnd = 264882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600714C RID: 29004 RVA: 0x0025E080 File Offset: 0x0025C280
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600714D RID: 29005 RVA: 0x0025E0D0 File Offset: 0x0025C2D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264882, XrefRangeEnd = 264887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600714E RID: 29006 RVA: 0x0025E128 File Offset: 0x0025C328
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600714F RID: 29007 RVA: 0x0025E178 File Offset: 0x0025C378
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 264924, RefRangeEnd = 264925, XrefRangeStart = 264887, XrefRangeEnd = 264924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSaveFilenameAndPath()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_SetSaveFilenameAndPath_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007150 RID: 29008 RVA: 0x0025E1BC File Offset: 0x0025C3BC
	[CallerCount(0)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007151 RID: 29009 RVA: 0x0025E200 File Offset: 0x0025C400
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007152 RID: 29010 RVA: 0x0025E250 File Offset: 0x0025C450
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007153 RID: 29011 RVA: 0x0025E2A0 File Offset: 0x0025C4A0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007154 RID: 29012 RVA: 0x0025E2F0 File Offset: 0x0025C4F0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 264930, RefRangeEnd = 264931, XrefRangeStart = 264925, XrefRangeEnd = 264930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007155 RID: 29013 RVA: 0x0025E348 File Offset: 0x0025C548
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264931, XrefRangeEnd = 264958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> GetAudioSamplesForFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_GetAudioSamplesForFrame_Public_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06007156 RID: 29014 RVA: 0x0025E3A0 File Offset: 0x0025C5A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264958, XrefRangeEnd = 264964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_PDM_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06007157 RID: 29015 RVA: 0x0025E410 File Offset: 0x0025C610
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007158 RID: 29016 RVA: 0x0025E460 File Offset: 0x0025C660
	[CallerCount(0)]
	public unsafe void Method_Public_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007159 RID: 29017 RVA: 0x0025E4A4 File Offset: 0x0025C6A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264964, XrefRangeEnd = 264967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600715A RID: 29018 RVA: 0x0025E4E8 File Offset: 0x0025C6E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264967, XrefRangeEnd = 264972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600715B RID: 29019 RVA: 0x0025E540 File Offset: 0x0025C740
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264972, XrefRangeEnd = 265023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600715C RID: 29020 RVA: 0x0025E584 File Offset: 0x0025C784
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265023, XrefRangeEnd = 265026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600715D RID: 29021 RVA: 0x0025E5C8 File Offset: 0x0025C7C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265026, XrefRangeEnd = 265105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600715E RID: 29022 RVA: 0x0025E62C File Offset: 0x0025C82C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265105, XrefRangeEnd = 265110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600715F RID: 29023 RVA: 0x0025E684 File Offset: 0x0025C884
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265110, XrefRangeEnd = 265147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007160 RID: 29024 RVA: 0x0025E6C8 File Offset: 0x0025C8C8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007161 RID: 29025 RVA: 0x0025E718 File Offset: 0x0025C918
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265147, XrefRangeEnd = 265175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VideoRenderer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr__ctor_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007162 RID: 29026 RVA: 0x0025E764 File Offset: 0x0025C964
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265175, XrefRangeEnd = 265178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007163 RID: 29027 RVA: 0x0025E7A8 File Offset: 0x0025C9A8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007164 RID: 29028 RVA: 0x0025E7F8 File Offset: 0x0025C9F8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007165 RID: 29029 RVA: 0x0025E848 File Offset: 0x0025CA48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265178, XrefRangeEnd = 265183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007166 RID: 29030 RVA: 0x0025E8A0 File Offset: 0x0025CAA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265183, XrefRangeEnd = 265263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_String_PDM_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06007167 RID: 29031 RVA: 0x0025E904 File Offset: 0x0025CB04
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007168 RID: 29032 RVA: 0x0025E954 File Offset: 0x0025CB54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265263, XrefRangeEnd = 265268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator RenderFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_RenderFrame_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007169 RID: 29033 RVA: 0x0025E9AC File Offset: 0x0025CBAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265268, XrefRangeEnd = 265319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600716A RID: 29034 RVA: 0x0025E9F0 File Offset: 0x0025CBF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265319, XrefRangeEnd = 265322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600716B RID: 29035 RVA: 0x0025EA34 File Offset: 0x0025CC34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265322, XrefRangeEnd = 265349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x0600716C RID: 29036 RVA: 0x0025EA8C File Offset: 0x0025CC8C
	[CallerCount(0)]
	public unsafe void OnCompleteFileWriting(FileWritingHandler param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_OnCompleteFileWriting_Public_Void_FileWritingHandler_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600716D RID: 29037 RVA: 0x0025EAE8 File Offset: 0x0025CCE8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600716E RID: 29038 RVA: 0x0025EB38 File Offset: 0x0025CD38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265349, XrefRangeEnd = 265354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600716F RID: 29039 RVA: 0x0025EB90 File Offset: 0x0025CD90
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007170 RID: 29040 RVA: 0x0025EBE0 File Offset: 0x0025CDE0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007171 RID: 29041 RVA: 0x0025EC30 File Offset: 0x0025CE30
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007172 RID: 29042 RVA: 0x0025EC80 File Offset: 0x0025CE80
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007173 RID: 29043 RVA: 0x0025ECD0 File Offset: 0x0025CED0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007174 RID: 29044 RVA: 0x0025ED20 File Offset: 0x0025CF20
	[CallerCount(0)]
	public unsafe void Method_Public_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007175 RID: 29045 RVA: 0x0025ED64 File Offset: 0x0025CF64
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007176 RID: 29046 RVA: 0x0025EDB4 File Offset: 0x0025CFB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265354, XrefRangeEnd = 265366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Start_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007177 RID: 29047 RVA: 0x0025EDF8 File Offset: 0x0025CFF8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007178 RID: 29048 RVA: 0x0025EE48 File Offset: 0x0025D048
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265366, XrefRangeEnd = 265393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06007179 RID: 29049 RVA: 0x0025EEA0 File Offset: 0x0025D0A0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600717A RID: 29050 RVA: 0x0025EEF0 File Offset: 0x0025D0F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265393, XrefRangeEnd = 265396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600717B RID: 29051 RVA: 0x0025EF34 File Offset: 0x0025D134
	[CallerCount(0)]
	public unsafe void Method_Public_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600717C RID: 29052 RVA: 0x0025EF78 File Offset: 0x0025D178
	[CallerCount(0)]
	public unsafe void Method_Public_Void_FileWritingHandler_PDM_0(FileWritingHandler param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_FileWritingHandler_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600717D RID: 29053 RVA: 0x0025EFD4 File Offset: 0x0025D1D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265396, XrefRangeEnd = 265398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600717E RID: 29054 RVA: 0x0025F018 File Offset: 0x0025D218
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_0(Il2CppStructArray<float> param_1, int param_2, int param_3, long param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600717F RID: 29055 RVA: 0x0025F0AC File Offset: 0x0025D2AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007180 RID: 29056 RVA: 0x0025F0F0 File Offset: 0x0025D2F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265398, XrefRangeEnd = 265410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007181 RID: 29057 RVA: 0x0025F134 File Offset: 0x0025D334
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007182 RID: 29058 RVA: 0x0025F178 File Offset: 0x0025D378
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265410, XrefRangeEnd = 265415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator CommitSamplesFromAudioSource()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_CommitSamplesFromAudioSource_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007183 RID: 29059 RVA: 0x0025F1D0 File Offset: 0x0025D3D0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007184 RID: 29060 RVA: 0x0025F220 File Offset: 0x0025D420
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265415, XrefRangeEnd = 265420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007185 RID: 29061 RVA: 0x0025F278 File Offset: 0x0025D478
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265420, XrefRangeEnd = 265425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007186 RID: 29062 RVA: 0x0025F2D0 File Offset: 0x0025D4D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007187 RID: 29063 RVA: 0x0025F314 File Offset: 0x0025D514
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265425, XrefRangeEnd = 265430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007188 RID: 29064 RVA: 0x0025F36C File Offset: 0x0025D56C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 265507, RefRangeEnd = 265509, XrefRangeStart = 265430, XrefRangeEnd = 265507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_String_PDM_2(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06007189 RID: 29065 RVA: 0x0025F3D0 File Offset: 0x0025D5D0
	[CallerCount(0)]
	public unsafe void Method_Public_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600718A RID: 29066 RVA: 0x0025F414 File Offset: 0x0025D614
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265509, XrefRangeEnd = 265551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopRecording(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_StopRecording_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600718B RID: 29067 RVA: 0x0025F468 File Offset: 0x0025D668
	[CallerCount(0)]
	public unsafe void Method_Public_Void_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600718C RID: 29068 RVA: 0x0025F4AC File Offset: 0x0025D6AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600718D RID: 29069 RVA: 0x0025F4F0 File Offset: 0x0025D6F0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnSampleBuffer(Il2CppStructArray<float> param_1, int param_2, int param_3, long param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_OnSampleBuffer_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600718E RID: 29070 RVA: 0x0025F584 File Offset: 0x0025D784
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265551, XrefRangeEnd = 265597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600718F RID: 29071 RVA: 0x0025F5E0 File Offset: 0x0025D7E0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 265602, RefRangeEnd = 265603, XrefRangeStart = 265597, XrefRangeEnd = 265602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator StartRecording()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_StartRecording_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007190 RID: 29072 RVA: 0x0025F638 File Offset: 0x0025D838
	[CallerCount(0)]
	public unsafe void UpdateRenderPreview()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_UpdateRenderPreview_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007191 RID: 29073 RVA: 0x0025F67C File Offset: 0x0025D87C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265603, XrefRangeEnd = 265649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSaveFilenameAfterOpen(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_SetSaveFilenameAfterOpen_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06007192 RID: 29074 RVA: 0x0025F6D8 File Offset: 0x0025D8D8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007193 RID: 29075 RVA: 0x0025F728 File Offset: 0x0025D928
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265649, XrefRangeEnd = 265654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007194 RID: 29076 RVA: 0x0025F780 File Offset: 0x0025D980
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265654, XrefRangeEnd = 265734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_String_PDM_3(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06007195 RID: 29077 RVA: 0x0025F7E4 File Offset: 0x0025D9E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265734, XrefRangeEnd = 265739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007196 RID: 29078 RVA: 0x0025F83C File Offset: 0x0025DA3C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 265744, RefRangeEnd = 265745, XrefRangeStart = 265739, XrefRangeEnd = 265744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator RenderVideo()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_RenderVideo_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06007197 RID: 29079 RVA: 0x0025F894 File Offset: 0x0025DA94
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 265796, RefRangeEnd = 265797, XrefRangeStart = 265745, XrefRangeEnd = 265796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FreezeAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_FreezeAnimation_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007198 RID: 29080 RVA: 0x0025F8D8 File Offset: 0x0025DAD8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06007199 RID: 29081 RVA: 0x0025F928 File Offset: 0x0025DB28
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_18()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600719A RID: 29082 RVA: 0x0025F978 File Offset: 0x0025DB78
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 265802, RefRangeEnd = 265803, XrefRangeStart = 265797, XrefRangeEnd = 265802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator RenderAudio()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_RenderAudio_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600719B RID: 29083 RVA: 0x0025F9D0 File Offset: 0x0025DBD0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 265873, RefRangeEnd = 265874, XrefRangeStart = 265803, XrefRangeEnd = 265873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string ReplaceIllegalCharacters(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_ReplaceIllegalCharacters_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600719C RID: 29084 RVA: 0x0025FA34 File Offset: 0x0025DC34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265874, XrefRangeEnd = 265948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_String_PDM_4(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600719D RID: 29085 RVA: 0x0025FA98 File Offset: 0x0025DC98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265948, XrefRangeEnd = 265970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportAudioWAV(AudioClip param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_ExportAudioWAV_Public_Void_AudioClip_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600719E RID: 29086 RVA: 0x0025FB0C File Offset: 0x0025DD0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 265970, XrefRangeEnd = 266050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_String_PDM_5(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600719F RID: 29087 RVA: 0x0025FB70 File Offset: 0x0025DD70
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_19()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060071A0 RID: 29088 RVA: 0x0025FBC0 File Offset: 0x0025DDC0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_20()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060071A1 RID: 29089 RVA: 0x0025FC10 File Offset: 0x0025DE10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266050, XrefRangeEnd = 266087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060071A2 RID: 29090 RVA: 0x0025FC54 File Offset: 0x0025DE54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266087, XrefRangeEnd = 266092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060071A3 RID: 29091 RVA: 0x0025FCAC File Offset: 0x0025DEAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266092, XrefRangeEnd = 266097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060071A4 RID: 29092 RVA: 0x0025FD04 File Offset: 0x0025DF04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060071A5 RID: 29093 RVA: 0x0025FD48 File Offset: 0x0025DF48
	[CallerCount(0)]
	public unsafe void Method_Public_Void_FileWritingHandler_0(FileWritingHandler param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060071A6 RID: 29094 RVA: 0x0025FDA4 File Offset: 0x0025DFA4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 266097, XrefRangeEnd = 266103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_PDM_2(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060071A7 RID: 29095 RVA: 0x0025FE14 File Offset: 0x0025E014
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_21()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060071A8 RID: 29096 RVA: 0x0025FE64 File Offset: 0x0025E064
	// Note: this type is marked as 'beforefieldinit'.
	static VideoRenderer()
	{
		Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "VideoRenderer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr);
		VideoRenderer.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "SceneSingleton");
		VideoRenderer.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "UIManager");
		VideoRenderer.NativeFieldInfoPtr_Account = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "Account");
		VideoRenderer.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "MIDIControl");
		VideoRenderer.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "NoteAnimation");
		VideoRenderer.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "KeyboardAnimation");
		VideoRenderer.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "ParticleAnimation");
		VideoRenderer.NativeFieldInfoPtr_Background = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "Background");
		VideoRenderer.NativeFieldInfoPtr_videoWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoWidth");
		VideoRenderer.NativeFieldInfoPtr_videoHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoHeight");
		VideoRenderer.NativeFieldInfoPtr_recordMicrophone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "recordMicrophone");
		VideoRenderer.NativeFieldInfoPtr_microphoneSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "microphoneSource");
		VideoRenderer.NativeFieldInfoPtr_captureFromCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "captureFromCamera");
		VideoRenderer.NativeFieldInfoPtr_captureAudioFromAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "captureAudioFromAudioClip");
		VideoRenderer.NativeFieldInfoPtr_inGameAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "inGameAudioClip");
		VideoRenderer.NativeFieldInfoPtr_audioEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "audioEnabled");
		VideoRenderer.NativeFieldInfoPtr_renderAudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "renderAudioSource");
		VideoRenderer.NativeFieldInfoPtr_DirectAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DirectAudioClip");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Camera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "INLMNIPLLNH");
		VideoRenderer.NativeFieldInfoPtr_videoRenderPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoRenderPath");
		VideoRenderer.NativeFieldInfoPtr_videoSavePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoSavePath");
		VideoRenderer.NativeFieldInfoPtr_DummyObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DummyObject");
		VideoRenderer.NativeFieldInfoPtr_DummyPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DummyPlayer");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "HKLDMCLLNCC");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Double_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "ENAMEELJDCC");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Double_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "MBFDANGMPAO");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Double_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "HEDLODDCJHI");
		VideoRenderer.NativeFieldInfoPtr_DirectCopyAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DirectCopyAudioClip");
		VideoRenderer.NativeFieldInfoPtr_DirectCopyVideoClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DirectCopyVideoClip");
		VideoRenderer.NativeFieldInfoPtr_frameRendered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "frameRendered");
		VideoRenderer.NativeFieldInfoPtr_committedFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "committedFrames");
		VideoRenderer.NativeFieldInfoPtr_outputSampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "outputSampleRate");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "IBLCMBNPEFH");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "ILOFLMMNOFL");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "JPDLGFKLDBN");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DJAPPHPDEMA");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "AEIDLNJIPDH");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "IBPFOHAEPHO");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "GDEFLLFEKEL");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "PDAFPPJHCCG");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Double_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "MHGABGLGCFB");
		VideoRenderer.NativeFieldInfoPtr_videoFramesCommitted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoFramesCommitted");
		VideoRenderer.NativeFieldInfoPtr_saberProFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "saberProFrame");
		VideoRenderer.NativeFieldInfoPtr_lightProFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "lightProFrame");
		VideoRenderer.NativeFieldInfoPtr_videoProFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoProFrame");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "MLBFFGMGLMM");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "GHNNJPGDFOC");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Double_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "KEMNJEPBKNG");
		VideoRenderer.NativeFieldInfoPtr_SeekWaitMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "SeekWaitMax");
		VideoRenderer.NativeFieldInfoPtr_frameRenderTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "frameRenderTimes");
		VideoRenderer.NativeFieldInfoPtr_renderSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "renderSpeed");
		VideoRenderer.NativeFieldInfoPtr_finishedCommittingAudioSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "finishedCommittingAudioSamples");
		VideoRenderer.NativeFieldInfoPtr_lastCommittedSample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "lastCommittedSample");
		VideoRenderer.NativeFieldInfoPtr_committedSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "committedSamples");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "EMNEGGHOIPM");
		VideoRenderer.NativeFieldInfoPtr_audioRenderStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "audioRenderStarted");
		VideoRenderer.NativeFieldInfoPtr_audioRenderStartedAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "audioRenderStartedAt");
		VideoRenderer.NativeFieldInfoPtr_videoAudioRenderedOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoAudioRenderedOffset");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "PPGKGGMFMGG");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Action_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "JBNGNLPGLLG");
		VideoRenderer.NativeFieldInfoPtr_videoRenderFilename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "videoRenderFilename");
		VideoRenderer.NativeFieldInfoPtr_SavePathSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "SavePathSet");
		VideoRenderer.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "PPGGCCDENGP");
		VideoRenderer.NativeFieldInfoPtr_FileWritingCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "FileWritingCompleted");
		VideoRenderer.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "LGLAMEDDMJO");
		VideoRenderer.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "EDPFGMLFELL");
		VideoRenderer.NativeFieldInfoPtr_field_Private_Static_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "FGKHEBMBBKG");
		VideoRenderer.NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681590);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681591);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681592);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681593);
		VideoRenderer.NativeMethodInfoPtr_SetSaveFilenameAndPath_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681594);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681595);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681596);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681597);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681598);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681599);
		VideoRenderer.NativeMethodInfoPtr_GetAudioSamplesForFrame_Public_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681600);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681601);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681602);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681603);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681604);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681605);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681606);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681607);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681608);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681609);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681610);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681611);
		VideoRenderer.NativeMethodInfoPtr__ctor_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681612);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681613);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681614);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681615);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681616);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681617);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681618);
		VideoRenderer.NativeMethodInfoPtr_RenderFrame_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681619);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681620);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681621);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681622);
		VideoRenderer.NativeMethodInfoPtr_OnCompleteFileWriting_Public_Void_FileWritingHandler_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681623);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681624);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681625);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681626);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681627);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681628);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681629);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681630);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681631);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681632);
		VideoRenderer.NativeMethodInfoPtr_Start_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681633);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681634);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681635);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681636);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681637);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681638);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_FileWritingHandler_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681639);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681640);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681641);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681642);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681643);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681644);
		VideoRenderer.NativeMethodInfoPtr_CommitSamplesFromAudioSource_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681645);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681646);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681647);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681648);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681649);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681650);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681651);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681652);
		VideoRenderer.NativeMethodInfoPtr_StopRecording_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681653);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681654);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681655);
		VideoRenderer.NativeMethodInfoPtr_OnSampleBuffer_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681656);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681657);
		VideoRenderer.NativeMethodInfoPtr_StartRecording_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681658);
		VideoRenderer.NativeMethodInfoPtr_UpdateRenderPreview_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681659);
		VideoRenderer.NativeMethodInfoPtr_SetSaveFilenameAfterOpen_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681660);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681661);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681662);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681663);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681664);
		VideoRenderer.NativeMethodInfoPtr_RenderVideo_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681665);
		VideoRenderer.NativeMethodInfoPtr_FreezeAnimation_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681666);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681667);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681668);
		VideoRenderer.NativeMethodInfoPtr_RenderAudio_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681669);
		VideoRenderer.NativeMethodInfoPtr_ReplaceIllegalCharacters_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681670);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681671);
		VideoRenderer.NativeMethodInfoPtr_ExportAudioWAV_Public_Void_AudioClip_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681672);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_String_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681673);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681674);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681675);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681676);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681677);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681678);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681679);
		VideoRenderer.NativeMethodInfoPtr_Method_Public_Void_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681680);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681681);
		VideoRenderer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, 100681682);
	}

	// Token: 0x060071A9 RID: 29097 RVA: 0x000057FC File Offset: 0x000039FC
	public VideoRenderer(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17001599 RID: 5529
	// (get) Token: 0x060071AA RID: 29098 RVA: 0x00260B14 File Offset: 0x0025ED14
	// (set) Token: 0x060071AB RID: 29099 RVA: 0x00260B48 File Offset: 0x0025ED48
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700159A RID: 5530
	// (get) Token: 0x060071AC RID: 29100 RVA: 0x00260B70 File Offset: 0x0025ED70
	// (set) Token: 0x060071AD RID: 29101 RVA: 0x00260BA4 File Offset: 0x0025EDA4
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700159B RID: 5531
	// (get) Token: 0x060071AE RID: 29102 RVA: 0x00260BCC File Offset: 0x0025EDCC
	// (set) Token: 0x060071AF RID: 29103 RVA: 0x00260C00 File Offset: 0x0025EE00
	public unsafe Account Account
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_Account);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_Account), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700159C RID: 5532
	// (get) Token: 0x060071B0 RID: 29104 RVA: 0x00260C28 File Offset: 0x0025EE28
	// (set) Token: 0x060071B1 RID: 29105 RVA: 0x00260C5C File Offset: 0x0025EE5C
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700159D RID: 5533
	// (get) Token: 0x060071B2 RID: 29106 RVA: 0x00260C84 File Offset: 0x0025EE84
	// (set) Token: 0x060071B3 RID: 29107 RVA: 0x00260CB8 File Offset: 0x0025EEB8
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700159E RID: 5534
	// (get) Token: 0x060071B4 RID: 29108 RVA: 0x00260CE0 File Offset: 0x0025EEE0
	// (set) Token: 0x060071B5 RID: 29109 RVA: 0x00260D14 File Offset: 0x0025EF14
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700159F RID: 5535
	// (get) Token: 0x060071B6 RID: 29110 RVA: 0x00260D3C File Offset: 0x0025EF3C
	// (set) Token: 0x060071B7 RID: 29111 RVA: 0x00260D70 File Offset: 0x0025EF70
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015A0 RID: 5536
	// (get) Token: 0x060071B8 RID: 29112 RVA: 0x00260D98 File Offset: 0x0025EF98
	// (set) Token: 0x060071B9 RID: 29113 RVA: 0x00260DCC File Offset: 0x0025EFCC
	public unsafe Background Background
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_Background);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_Background), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015A1 RID: 5537
	// (get) Token: 0x060071BA RID: 29114 RVA: 0x00260DF4 File Offset: 0x0025EFF4
	// (set) Token: 0x060071BB RID: 29115 RVA: 0x00260E1C File Offset: 0x0025F01C
	public unsafe int videoWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoWidth)) = value;
		}
	}

	// Token: 0x170015A2 RID: 5538
	// (get) Token: 0x060071BC RID: 29116 RVA: 0x00260E40 File Offset: 0x0025F040
	// (set) Token: 0x060071BD RID: 29117 RVA: 0x00260E68 File Offset: 0x0025F068
	public unsafe int videoHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoHeight)) = value;
		}
	}

	// Token: 0x170015A3 RID: 5539
	// (get) Token: 0x060071BE RID: 29118 RVA: 0x00260E8C File Offset: 0x0025F08C
	// (set) Token: 0x060071BF RID: 29119 RVA: 0x00260EB4 File Offset: 0x0025F0B4
	public unsafe bool recordMicrophone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_recordMicrophone);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_recordMicrophone)) = value;
		}
	}

	// Token: 0x170015A4 RID: 5540
	// (get) Token: 0x060071C0 RID: 29120 RVA: 0x00260ED8 File Offset: 0x0025F0D8
	// (set) Token: 0x060071C1 RID: 29121 RVA: 0x00260F0C File Offset: 0x0025F10C
	public unsafe AudioSource microphoneSource
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_microphoneSource);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_microphoneSource), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015A5 RID: 5541
	// (get) Token: 0x060071C2 RID: 29122 RVA: 0x00260F34 File Offset: 0x0025F134
	// (set) Token: 0x060071C3 RID: 29123 RVA: 0x00260F68 File Offset: 0x0025F168
	public unsafe CaptureFromCamera captureFromCamera
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_captureFromCamera);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_captureFromCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015A6 RID: 5542
	// (get) Token: 0x060071C4 RID: 29124 RVA: 0x00260F90 File Offset: 0x0025F190
	// (set) Token: 0x060071C5 RID: 29125 RVA: 0x00260FC4 File Offset: 0x0025F1C4
	public unsafe CaptureAudioFromAudioClip captureAudioFromAudioClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_captureAudioFromAudioClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureAudioFromAudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_captureAudioFromAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015A7 RID: 5543
	// (get) Token: 0x060071C6 RID: 29126 RVA: 0x00260FEC File Offset: 0x0025F1EC
	// (set) Token: 0x060071C7 RID: 29127 RVA: 0x00261020 File Offset: 0x0025F220
	public unsafe AudioClip inGameAudioClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_inGameAudioClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_inGameAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015A8 RID: 5544
	// (get) Token: 0x060071C8 RID: 29128 RVA: 0x00261048 File Offset: 0x0025F248
	// (set) Token: 0x060071C9 RID: 29129 RVA: 0x00261070 File Offset: 0x0025F270
	public unsafe bool audioEnabled
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_audioEnabled);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_audioEnabled)) = value;
		}
	}

	// Token: 0x170015A9 RID: 5545
	// (get) Token: 0x060071CA RID: 29130 RVA: 0x00261094 File Offset: 0x0025F294
	// (set) Token: 0x060071CB RID: 29131 RVA: 0x002610C8 File Offset: 0x0025F2C8
	public unsafe AudioSource renderAudioSource
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_renderAudioSource);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_renderAudioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015AA RID: 5546
	// (get) Token: 0x060071CC RID: 29132 RVA: 0x002610F0 File Offset: 0x0025F2F0
	// (set) Token: 0x060071CD RID: 29133 RVA: 0x00261124 File Offset: 0x0025F324
	public unsafe AudioClip DirectAudioClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DirectAudioClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DirectAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015AB RID: 5547
	// (get) Token: 0x060071CE RID: 29134 RVA: 0x0026114C File Offset: 0x0025F34C
	// (set) Token: 0x060071CF RID: 29135 RVA: 0x00261180 File Offset: 0x0025F380
	public unsafe Camera field_Private_Camera_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Camera_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Camera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015AC RID: 5548
	// (get) Token: 0x060071D0 RID: 29136 RVA: 0x002611A8 File Offset: 0x0025F3A8
	// (set) Token: 0x060071D1 RID: 29137 RVA: 0x002611D1 File Offset: 0x0025F3D1
	public unsafe string videoRenderPath
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoRenderPath);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoRenderPath), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170015AD RID: 5549
	// (get) Token: 0x060071D2 RID: 29138 RVA: 0x002611F8 File Offset: 0x0025F3F8
	// (set) Token: 0x060071D3 RID: 29139 RVA: 0x00261221 File Offset: 0x0025F421
	public unsafe string videoSavePath
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoSavePath);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoSavePath), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170015AE RID: 5550
	// (get) Token: 0x060071D4 RID: 29140 RVA: 0x00261248 File Offset: 0x0025F448
	// (set) Token: 0x060071D5 RID: 29141 RVA: 0x0026127C File Offset: 0x0025F47C
	public unsafe GameObject DummyObject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DummyObject);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DummyObject), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015AF RID: 5551
	// (get) Token: 0x060071D6 RID: 29142 RVA: 0x002612A4 File Offset: 0x0025F4A4
	// (set) Token: 0x060071D7 RID: 29143 RVA: 0x002612D8 File Offset: 0x0025F4D8
	public unsafe VideoPlayer DummyPlayer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DummyPlayer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DummyPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015B0 RID: 5552
	// (get) Token: 0x060071D8 RID: 29144 RVA: 0x00261300 File Offset: 0x0025F500
	// (set) Token: 0x060071D9 RID: 29145 RVA: 0x00261328 File Offset: 0x0025F528
	public unsafe double field_Private_Double_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_0)) = value;
		}
	}

	// Token: 0x170015B1 RID: 5553
	// (get) Token: 0x060071DA RID: 29146 RVA: 0x0026134C File Offset: 0x0025F54C
	// (set) Token: 0x060071DB RID: 29147 RVA: 0x00261374 File Offset: 0x0025F574
	public unsafe double field_Private_Double_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_1)) = value;
		}
	}

	// Token: 0x170015B2 RID: 5554
	// (get) Token: 0x060071DC RID: 29148 RVA: 0x00261398 File Offset: 0x0025F598
	// (set) Token: 0x060071DD RID: 29149 RVA: 0x002613C0 File Offset: 0x0025F5C0
	public unsafe double field_Private_Double_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_2)) = value;
		}
	}

	// Token: 0x170015B3 RID: 5555
	// (get) Token: 0x060071DE RID: 29150 RVA: 0x002613E4 File Offset: 0x0025F5E4
	// (set) Token: 0x060071DF RID: 29151 RVA: 0x0026140C File Offset: 0x0025F60C
	public unsafe double field_Private_Double_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_3)) = value;
		}
	}

	// Token: 0x170015B4 RID: 5556
	// (get) Token: 0x060071E0 RID: 29152 RVA: 0x00261430 File Offset: 0x0025F630
	// (set) Token: 0x060071E1 RID: 29153 RVA: 0x00261458 File Offset: 0x0025F658
	public unsafe bool DirectCopyAudioClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DirectCopyAudioClip);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DirectCopyAudioClip)) = value;
		}
	}

	// Token: 0x170015B5 RID: 5557
	// (get) Token: 0x060071E2 RID: 29154 RVA: 0x0026147C File Offset: 0x0025F67C
	// (set) Token: 0x060071E3 RID: 29155 RVA: 0x002614A4 File Offset: 0x0025F6A4
	public unsafe bool DirectCopyVideoClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DirectCopyVideoClip);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_DirectCopyVideoClip)) = value;
		}
	}

	// Token: 0x170015B6 RID: 5558
	// (get) Token: 0x060071E4 RID: 29156 RVA: 0x002614C8 File Offset: 0x0025F6C8
	// (set) Token: 0x060071E5 RID: 29157 RVA: 0x002614F0 File Offset: 0x0025F6F0
	public unsafe bool frameRendered
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_frameRendered);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_frameRendered)) = value;
		}
	}

	// Token: 0x170015B7 RID: 5559
	// (get) Token: 0x060071E6 RID: 29158 RVA: 0x00261514 File Offset: 0x0025F714
	// (set) Token: 0x060071E7 RID: 29159 RVA: 0x0026153C File Offset: 0x0025F73C
	public unsafe int committedFrames
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_committedFrames);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_committedFrames)) = value;
		}
	}

	// Token: 0x170015B8 RID: 5560
	// (get) Token: 0x060071E8 RID: 29160 RVA: 0x00261560 File Offset: 0x0025F760
	// (set) Token: 0x060071E9 RID: 29161 RVA: 0x00261588 File Offset: 0x0025F788
	public unsafe int outputSampleRate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_outputSampleRate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_outputSampleRate)) = value;
		}
	}

	// Token: 0x170015B9 RID: 5561
	// (get) Token: 0x060071EA RID: 29162 RVA: 0x002615AC File Offset: 0x0025F7AC
	// (set) Token: 0x060071EB RID: 29163 RVA: 0x002615D4 File Offset: 0x0025F7D4
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x170015BA RID: 5562
	// (get) Token: 0x060071EC RID: 29164 RVA: 0x002615F8 File Offset: 0x0025F7F8
	// (set) Token: 0x060071ED RID: 29165 RVA: 0x00261620 File Offset: 0x0025F820
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x170015BB RID: 5563
	// (get) Token: 0x060071EE RID: 29166 RVA: 0x00261644 File Offset: 0x0025F844
	// (set) Token: 0x060071EF RID: 29167 RVA: 0x0026166C File Offset: 0x0025F86C
	public unsafe int field_Private_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
		}
	}

	// Token: 0x170015BC RID: 5564
	// (get) Token: 0x060071F0 RID: 29168 RVA: 0x00261690 File Offset: 0x0025F890
	// (set) Token: 0x060071F1 RID: 29169 RVA: 0x002616B8 File Offset: 0x0025F8B8
	public unsafe int field_Private_Int32_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
		}
	}

	// Token: 0x170015BD RID: 5565
	// (get) Token: 0x060071F2 RID: 29170 RVA: 0x002616DC File Offset: 0x0025F8DC
	// (set) Token: 0x060071F3 RID: 29171 RVA: 0x00261704 File Offset: 0x0025F904
	public unsafe int field_Private_Int32_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
		}
	}

	// Token: 0x170015BE RID: 5566
	// (get) Token: 0x060071F4 RID: 29172 RVA: 0x00261728 File Offset: 0x0025F928
	// (set) Token: 0x060071F5 RID: 29173 RVA: 0x00261750 File Offset: 0x0025F950
	public unsafe int field_Private_Int32_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
		}
	}

	// Token: 0x170015BF RID: 5567
	// (get) Token: 0x060071F6 RID: 29174 RVA: 0x00261774 File Offset: 0x0025F974
	// (set) Token: 0x060071F7 RID: 29175 RVA: 0x0026179C File Offset: 0x0025F99C
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x170015C0 RID: 5568
	// (get) Token: 0x060071F8 RID: 29176 RVA: 0x002617C0 File Offset: 0x0025F9C0
	// (set) Token: 0x060071F9 RID: 29177 RVA: 0x002617E8 File Offset: 0x0025F9E8
	public unsafe int field_Private_Int32_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
		}
	}

	// Token: 0x170015C1 RID: 5569
	// (get) Token: 0x060071FA RID: 29178 RVA: 0x0026180C File Offset: 0x0025FA0C
	// (set) Token: 0x060071FB RID: 29179 RVA: 0x00261834 File Offset: 0x0025FA34
	public unsafe double field_Private_Double_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_4)) = value;
		}
	}

	// Token: 0x170015C2 RID: 5570
	// (get) Token: 0x060071FC RID: 29180 RVA: 0x00261858 File Offset: 0x0025FA58
	// (set) Token: 0x060071FD RID: 29181 RVA: 0x00261880 File Offset: 0x0025FA80
	public unsafe bool videoFramesCommitted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoFramesCommitted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoFramesCommitted)) = value;
		}
	}

	// Token: 0x170015C3 RID: 5571
	// (get) Token: 0x060071FE RID: 29182 RVA: 0x002618A4 File Offset: 0x0025FAA4
	// (set) Token: 0x060071FF RID: 29183 RVA: 0x002618CC File Offset: 0x0025FACC
	public unsafe int saberProFrame
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_saberProFrame);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_saberProFrame)) = value;
		}
	}

	// Token: 0x170015C4 RID: 5572
	// (get) Token: 0x06007200 RID: 29184 RVA: 0x002618F0 File Offset: 0x0025FAF0
	// (set) Token: 0x06007201 RID: 29185 RVA: 0x00261918 File Offset: 0x0025FB18
	public unsafe int lightProFrame
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_lightProFrame);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_lightProFrame)) = value;
		}
	}

	// Token: 0x170015C5 RID: 5573
	// (get) Token: 0x06007202 RID: 29186 RVA: 0x0026193C File Offset: 0x0025FB3C
	// (set) Token: 0x06007203 RID: 29187 RVA: 0x00261964 File Offset: 0x0025FB64
	public unsafe int videoProFrame
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoProFrame);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoProFrame)) = value;
		}
	}

	// Token: 0x170015C6 RID: 5574
	// (get) Token: 0x06007204 RID: 29188 RVA: 0x00261988 File Offset: 0x0025FB88
	// (set) Token: 0x06007205 RID: 29189 RVA: 0x002619B0 File Offset: 0x0025FBB0
	public unsafe int field_Private_Int32_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_7)) = value;
		}
	}

	// Token: 0x170015C7 RID: 5575
	// (get) Token: 0x06007206 RID: 29190 RVA: 0x002619D4 File Offset: 0x0025FBD4
	// (set) Token: 0x06007207 RID: 29191 RVA: 0x002619FC File Offset: 0x0025FBFC
	public unsafe int field_Private_Int32_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Int32_8)) = value;
		}
	}

	// Token: 0x170015C8 RID: 5576
	// (get) Token: 0x06007208 RID: 29192 RVA: 0x00261A20 File Offset: 0x0025FC20
	// (set) Token: 0x06007209 RID: 29193 RVA: 0x00261A48 File Offset: 0x0025FC48
	public unsafe double field_Private_Double_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Double_5)) = value;
		}
	}

	// Token: 0x170015C9 RID: 5577
	// (get) Token: 0x0600720A RID: 29194 RVA: 0x00261A6C File Offset: 0x0025FC6C
	// (set) Token: 0x0600720B RID: 29195 RVA: 0x00261A94 File Offset: 0x0025FC94
	public unsafe float SeekWaitMax
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_SeekWaitMax);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_SeekWaitMax)) = value;
		}
	}

	// Token: 0x170015CA RID: 5578
	// (get) Token: 0x0600720C RID: 29196 RVA: 0x00261AB8 File Offset: 0x0025FCB8
	// (set) Token: 0x0600720D RID: 29197 RVA: 0x00261AEC File Offset: 0x0025FCEC
	public unsafe List<Il2CppStructArray<float>> frameRenderTimes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_frameRenderTimes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Il2CppStructArray<float>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_frameRenderTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015CB RID: 5579
	// (get) Token: 0x0600720E RID: 29198 RVA: 0x00261B14 File Offset: 0x0025FD14
	// (set) Token: 0x0600720F RID: 29199 RVA: 0x00261B3C File Offset: 0x0025FD3C
	public unsafe float renderSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_renderSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_renderSpeed)) = value;
		}
	}

	// Token: 0x170015CC RID: 5580
	// (get) Token: 0x06007210 RID: 29200 RVA: 0x00261B60 File Offset: 0x0025FD60
	// (set) Token: 0x06007211 RID: 29201 RVA: 0x00261B88 File Offset: 0x0025FD88
	public unsafe bool finishedCommittingAudioSamples
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_finishedCommittingAudioSamples);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_finishedCommittingAudioSamples)) = value;
		}
	}

	// Token: 0x170015CD RID: 5581
	// (get) Token: 0x06007212 RID: 29202 RVA: 0x00261BAC File Offset: 0x0025FDAC
	// (set) Token: 0x06007213 RID: 29203 RVA: 0x00261BD4 File Offset: 0x0025FDD4
	public unsafe int lastCommittedSample
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_lastCommittedSample);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_lastCommittedSample)) = value;
		}
	}

	// Token: 0x170015CE RID: 5582
	// (get) Token: 0x06007214 RID: 29204 RVA: 0x00261BF8 File Offset: 0x0025FDF8
	// (set) Token: 0x06007215 RID: 29205 RVA: 0x00261C20 File Offset: 0x0025FE20
	public unsafe int committedSamples
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_committedSamples);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_committedSamples)) = value;
		}
	}

	// Token: 0x170015CF RID: 5583
	// (get) Token: 0x06007216 RID: 29206 RVA: 0x00261C44 File Offset: 0x0025FE44
	// (set) Token: 0x06007217 RID: 29207 RVA: 0x00261C62 File Offset: 0x0025FE62
	public unsafe static bool field_Private_Static_Boolean_0
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(VideoRenderer.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(VideoRenderer.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
		}
	}

	// Token: 0x170015D0 RID: 5584
	// (get) Token: 0x06007218 RID: 29208 RVA: 0x00261C74 File Offset: 0x0025FE74
	// (set) Token: 0x06007219 RID: 29209 RVA: 0x00261C9C File Offset: 0x0025FE9C
	public unsafe bool audioRenderStarted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_audioRenderStarted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_audioRenderStarted)) = value;
		}
	}

	// Token: 0x170015D1 RID: 5585
	// (get) Token: 0x0600721A RID: 29210 RVA: 0x00261CC0 File Offset: 0x0025FEC0
	// (set) Token: 0x0600721B RID: 29211 RVA: 0x00261CE8 File Offset: 0x0025FEE8
	public unsafe float audioRenderStartedAt
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_audioRenderStartedAt);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_audioRenderStartedAt)) = value;
		}
	}

	// Token: 0x170015D2 RID: 5586
	// (get) Token: 0x0600721C RID: 29212 RVA: 0x00261D0C File Offset: 0x0025FF0C
	// (set) Token: 0x0600721D RID: 29213 RVA: 0x00261D34 File Offset: 0x0025FF34
	public unsafe double videoAudioRenderedOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoAudioRenderedOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoAudioRenderedOffset)) = value;
		}
	}

	// Token: 0x170015D3 RID: 5587
	// (get) Token: 0x0600721E RID: 29214 RVA: 0x00261D58 File Offset: 0x0025FF58
	// (set) Token: 0x0600721F RID: 29215 RVA: 0x00261D80 File Offset: 0x0025FF80
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x170015D4 RID: 5588
	// (get) Token: 0x06007220 RID: 29216 RVA: 0x00261DA4 File Offset: 0x0025FFA4
	// (set) Token: 0x06007221 RID: 29217 RVA: 0x00261DD8 File Offset: 0x0025FFD8
	public unsafe Action field_Private_Action_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Action_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_Action_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170015D5 RID: 5589
	// (get) Token: 0x06007222 RID: 29218 RVA: 0x00261E00 File Offset: 0x00260000
	// (set) Token: 0x06007223 RID: 29219 RVA: 0x00261E29 File Offset: 0x00260029
	public unsafe string videoRenderFilename
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoRenderFilename);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_videoRenderFilename), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170015D6 RID: 5590
	// (get) Token: 0x06007224 RID: 29220 RVA: 0x00261E50 File Offset: 0x00260050
	// (set) Token: 0x06007225 RID: 29221 RVA: 0x00261E78 File Offset: 0x00260078
	public unsafe bool SavePathSet
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_SavePathSet);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_SavePathSet)) = value;
		}
	}

	// Token: 0x170015D7 RID: 5591
	// (get) Token: 0x06007226 RID: 29222 RVA: 0x00261E9C File Offset: 0x0026009C
	// (set) Token: 0x06007227 RID: 29223 RVA: 0x00261EC5 File Offset: 0x002600C5
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170015D8 RID: 5592
	// (get) Token: 0x06007228 RID: 29224 RVA: 0x00261EEC File Offset: 0x002600EC
	// (set) Token: 0x06007229 RID: 29225 RVA: 0x00261F14 File Offset: 0x00260114
	public unsafe bool FileWritingCompleted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_FileWritingCompleted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_FileWritingCompleted)) = value;
		}
	}

	// Token: 0x170015D9 RID: 5593
	// (get) Token: 0x0600722A RID: 29226 RVA: 0x00261F38 File Offset: 0x00260138
	// (set) Token: 0x0600722B RID: 29227 RVA: 0x00261F61 File Offset: 0x00260161
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170015DA RID: 5594
	// (get) Token: 0x0600722C RID: 29228 RVA: 0x00261F88 File Offset: 0x00260188
	// (set) Token: 0x0600722D RID: 29229 RVA: 0x00261FB1 File Offset: 0x002601B1
	public unsafe string field_Private_String_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_String_2);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170015DB RID: 5595
	// (get) Token: 0x0600722E RID: 29230 RVA: 0x00261FD8 File Offset: 0x002601D8
	// (set) Token: 0x0600722F RID: 29231 RVA: 0x00262003 File Offset: 0x00260203
	public unsafe static Il2CppStructArray<float> field_Private_Static_Il2CppStructArray_1_Single_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(VideoRenderer.NativeFieldInfoPtr_field_Private_Static_Il2CppStructArray_1_Single_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(VideoRenderer.NativeFieldInfoPtr_field_Private_Static_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04005C77 RID: 23671
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x04005C78 RID: 23672
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x04005C79 RID: 23673
	private static readonly IntPtr NativeFieldInfoPtr_Account;

	// Token: 0x04005C7A RID: 23674
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04005C7B RID: 23675
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x04005C7C RID: 23676
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x04005C7D RID: 23677
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x04005C7E RID: 23678
	private static readonly IntPtr NativeFieldInfoPtr_Background;

	// Token: 0x04005C7F RID: 23679
	private static readonly IntPtr NativeFieldInfoPtr_videoWidth;

	// Token: 0x04005C80 RID: 23680
	private static readonly IntPtr NativeFieldInfoPtr_videoHeight;

	// Token: 0x04005C81 RID: 23681
	private static readonly IntPtr NativeFieldInfoPtr_recordMicrophone;

	// Token: 0x04005C82 RID: 23682
	private static readonly IntPtr NativeFieldInfoPtr_microphoneSource;

	// Token: 0x04005C83 RID: 23683
	private static readonly IntPtr NativeFieldInfoPtr_captureFromCamera;

	// Token: 0x04005C84 RID: 23684
	private static readonly IntPtr NativeFieldInfoPtr_captureAudioFromAudioClip;

	// Token: 0x04005C85 RID: 23685
	private static readonly IntPtr NativeFieldInfoPtr_inGameAudioClip;

	// Token: 0x04005C86 RID: 23686
	private static readonly IntPtr NativeFieldInfoPtr_audioEnabled;

	// Token: 0x04005C87 RID: 23687
	private static readonly IntPtr NativeFieldInfoPtr_renderAudioSource;

	// Token: 0x04005C88 RID: 23688
	private static readonly IntPtr NativeFieldInfoPtr_DirectAudioClip;

	// Token: 0x04005C89 RID: 23689
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Camera_0;

	// Token: 0x04005C8A RID: 23690
	private static readonly IntPtr NativeFieldInfoPtr_videoRenderPath;

	// Token: 0x04005C8B RID: 23691
	private static readonly IntPtr NativeFieldInfoPtr_videoSavePath;

	// Token: 0x04005C8C RID: 23692
	private static readonly IntPtr NativeFieldInfoPtr_DummyObject;

	// Token: 0x04005C8D RID: 23693
	private static readonly IntPtr NativeFieldInfoPtr_DummyPlayer;

	// Token: 0x04005C8E RID: 23694
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

	// Token: 0x04005C8F RID: 23695
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_1;

	// Token: 0x04005C90 RID: 23696
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_2;

	// Token: 0x04005C91 RID: 23697
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_3;

	// Token: 0x04005C92 RID: 23698
	private static readonly IntPtr NativeFieldInfoPtr_DirectCopyAudioClip;

	// Token: 0x04005C93 RID: 23699
	private static readonly IntPtr NativeFieldInfoPtr_DirectCopyVideoClip;

	// Token: 0x04005C94 RID: 23700
	private static readonly IntPtr NativeFieldInfoPtr_frameRendered;

	// Token: 0x04005C95 RID: 23701
	private static readonly IntPtr NativeFieldInfoPtr_committedFrames;

	// Token: 0x04005C96 RID: 23702
	private static readonly IntPtr NativeFieldInfoPtr_outputSampleRate;

	// Token: 0x04005C97 RID: 23703
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x04005C98 RID: 23704
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x04005C99 RID: 23705
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

	// Token: 0x04005C9A RID: 23706
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

	// Token: 0x04005C9B RID: 23707
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

	// Token: 0x04005C9C RID: 23708
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

	// Token: 0x04005C9D RID: 23709
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x04005C9E RID: 23710
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

	// Token: 0x04005C9F RID: 23711
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_4;

	// Token: 0x04005CA0 RID: 23712
	private static readonly IntPtr NativeFieldInfoPtr_videoFramesCommitted;

	// Token: 0x04005CA1 RID: 23713
	private static readonly IntPtr NativeFieldInfoPtr_saberProFrame;

	// Token: 0x04005CA2 RID: 23714
	private static readonly IntPtr NativeFieldInfoPtr_lightProFrame;

	// Token: 0x04005CA3 RID: 23715
	private static readonly IntPtr NativeFieldInfoPtr_videoProFrame;

	// Token: 0x04005CA4 RID: 23716
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_7;

	// Token: 0x04005CA5 RID: 23717
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_8;

	// Token: 0x04005CA6 RID: 23718
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_5;

	// Token: 0x04005CA7 RID: 23719
	private static readonly IntPtr NativeFieldInfoPtr_SeekWaitMax;

	// Token: 0x04005CA8 RID: 23720
	private static readonly IntPtr NativeFieldInfoPtr_frameRenderTimes;

	// Token: 0x04005CA9 RID: 23721
	private static readonly IntPtr NativeFieldInfoPtr_renderSpeed;

	// Token: 0x04005CAA RID: 23722
	private static readonly IntPtr NativeFieldInfoPtr_finishedCommittingAudioSamples;

	// Token: 0x04005CAB RID: 23723
	private static readonly IntPtr NativeFieldInfoPtr_lastCommittedSample;

	// Token: 0x04005CAC RID: 23724
	private static readonly IntPtr NativeFieldInfoPtr_committedSamples;

	// Token: 0x04005CAD RID: 23725
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

	// Token: 0x04005CAE RID: 23726
	private static readonly IntPtr NativeFieldInfoPtr_audioRenderStarted;

	// Token: 0x04005CAF RID: 23727
	private static readonly IntPtr NativeFieldInfoPtr_audioRenderStartedAt;

	// Token: 0x04005CB0 RID: 23728
	private static readonly IntPtr NativeFieldInfoPtr_videoAudioRenderedOffset;

	// Token: 0x04005CB1 RID: 23729
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x04005CB2 RID: 23730
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_0;

	// Token: 0x04005CB3 RID: 23731
	private static readonly IntPtr NativeFieldInfoPtr_videoRenderFilename;

	// Token: 0x04005CB4 RID: 23732
	private static readonly IntPtr NativeFieldInfoPtr_SavePathSet;

	// Token: 0x04005CB5 RID: 23733
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x04005CB6 RID: 23734
	private static readonly IntPtr NativeFieldInfoPtr_FileWritingCompleted;

	// Token: 0x04005CB7 RID: 23735
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x04005CB8 RID: 23736
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

	// Token: 0x04005CB9 RID: 23737
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Il2CppStructArray_1_Single_0;

	// Token: 0x04005CBA RID: 23738
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_0;

	// Token: 0x04005CBB RID: 23739
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_0;

	// Token: 0x04005CBC RID: 23740
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x04005CBD RID: 23741
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_1;

	// Token: 0x04005CBE RID: 23742
	private static readonly IntPtr NativeMethodInfoPtr_SetSaveFilenameAndPath_Public_Void_6;

	// Token: 0x04005CBF RID: 23743
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x04005CC0 RID: 23744
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_2;

	// Token: 0x04005CC1 RID: 23745
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_0;

	// Token: 0x04005CC2 RID: 23746
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_3;

	// Token: 0x04005CC3 RID: 23747
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x04005CC4 RID: 23748
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioSamplesForFrame_Public_Il2CppStructArray_1_Single_0;

	// Token: 0x04005CC5 RID: 23749
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_1;

	// Token: 0x04005CC6 RID: 23750
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_4;

	// Token: 0x04005CC7 RID: 23751
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_1;

	// Token: 0x04005CC8 RID: 23752
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04005CC9 RID: 23753
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2;

	// Token: 0x04005CCA RID: 23754
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04005CCB RID: 23755
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04005CCC RID: 23756
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_String_PDM_0;

	// Token: 0x04005CCD RID: 23757
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3;

	// Token: 0x04005CCE RID: 23758
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04005CCF RID: 23759
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_5;

	// Token: 0x04005CD0 RID: 23760
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_6;

	// Token: 0x04005CD1 RID: 23761
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04005CD2 RID: 23762
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_6;

	// Token: 0x04005CD3 RID: 23763
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_7;

	// Token: 0x04005CD4 RID: 23764
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4;

	// Token: 0x04005CD5 RID: 23765
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_String_PDM_1;

	// Token: 0x04005CD6 RID: 23766
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_8;

	// Token: 0x04005CD7 RID: 23767
	private static readonly IntPtr NativeMethodInfoPtr_RenderFrame_Public_IEnumerator_0;

	// Token: 0x04005CD8 RID: 23768
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04005CD9 RID: 23769
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04005CDA RID: 23770
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_PDM_0;

	// Token: 0x04005CDB RID: 23771
	private static readonly IntPtr NativeMethodInfoPtr_OnCompleteFileWriting_Public_Void_FileWritingHandler_1;

	// Token: 0x04005CDC RID: 23772
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_1;

	// Token: 0x04005CDD RID: 23773
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5;

	// Token: 0x04005CDE RID: 23774
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_2;

	// Token: 0x04005CDF RID: 23775
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_9;

	// Token: 0x04005CE0 RID: 23776
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_10;

	// Token: 0x04005CE1 RID: 23777
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_11;

	// Token: 0x04005CE2 RID: 23778
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_12;

	// Token: 0x04005CE3 RID: 23779
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_2;

	// Token: 0x04005CE4 RID: 23780
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_13;

	// Token: 0x04005CE5 RID: 23781
	private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_6;

	// Token: 0x04005CE6 RID: 23782
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_14;

	// Token: 0x04005CE7 RID: 23783
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_PDM_1;

	// Token: 0x04005CE8 RID: 23784
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_15;

	// Token: 0x04005CE9 RID: 23785
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x04005CEA RID: 23786
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_3;

	// Token: 0x04005CEB RID: 23787
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FileWritingHandler_PDM_0;

	// Token: 0x04005CEC RID: 23788
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04005CED RID: 23789
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_0;

	// Token: 0x04005CEE RID: 23790
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04005CEF RID: 23791
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04005CF0 RID: 23792
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04005CF1 RID: 23793
	private static readonly IntPtr NativeMethodInfoPtr_CommitSamplesFromAudioSource_Public_IEnumerator_0;

	// Token: 0x04005CF2 RID: 23794
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_16;

	// Token: 0x04005CF3 RID: 23795
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_6;

	// Token: 0x04005CF4 RID: 23796
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_7;

	// Token: 0x04005CF5 RID: 23797
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04005CF6 RID: 23798
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_8;

	// Token: 0x04005CF7 RID: 23799
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_String_PDM_2;

	// Token: 0x04005CF8 RID: 23800
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_4;

	// Token: 0x04005CF9 RID: 23801
	private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Void_Boolean_0;

	// Token: 0x04005CFA RID: 23802
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_5;

	// Token: 0x04005CFB RID: 23803
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04005CFC RID: 23804
	private static readonly IntPtr NativeMethodInfoPtr_OnSampleBuffer_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_Int64_1;

	// Token: 0x04005CFD RID: 23805
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

	// Token: 0x04005CFE RID: 23806
	private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_IEnumerator_0;

	// Token: 0x04005CFF RID: 23807
	private static readonly IntPtr NativeMethodInfoPtr_UpdateRenderPreview_Public_Void_6;

	// Token: 0x04005D00 RID: 23808
	private static readonly IntPtr NativeMethodInfoPtr_SetSaveFilenameAfterOpen_Public_Void_String_0;

	// Token: 0x04005D01 RID: 23809
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_3;

	// Token: 0x04005D02 RID: 23810
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_9;

	// Token: 0x04005D03 RID: 23811
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_String_PDM_3;

	// Token: 0x04005D04 RID: 23812
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_10;

	// Token: 0x04005D05 RID: 23813
	private static readonly IntPtr NativeMethodInfoPtr_RenderVideo_Public_IEnumerator_0;

	// Token: 0x04005D06 RID: 23814
	private static readonly IntPtr NativeMethodInfoPtr_FreezeAnimation_Public_Void_6;

	// Token: 0x04005D07 RID: 23815
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_17;

	// Token: 0x04005D08 RID: 23816
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_18;

	// Token: 0x04005D09 RID: 23817
	private static readonly IntPtr NativeMethodInfoPtr_RenderAudio_Public_IEnumerator_0;

	// Token: 0x04005D0A RID: 23818
	private static readonly IntPtr NativeMethodInfoPtr_ReplaceIllegalCharacters_Public_String_String_0;

	// Token: 0x04005D0B RID: 23819
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_String_PDM_4;

	// Token: 0x04005D0C RID: 23820
	private static readonly IntPtr NativeMethodInfoPtr_ExportAudioWAV_Public_Void_AudioClip_String_0;

	// Token: 0x04005D0D RID: 23821
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_String_PDM_5;

	// Token: 0x04005D0E RID: 23822
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_19;

	// Token: 0x04005D0F RID: 23823
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_20;

	// Token: 0x04005D10 RID: 23824
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04005D11 RID: 23825
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_11;

	// Token: 0x04005D12 RID: 23826
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_12;

	// Token: 0x04005D13 RID: 23827
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x04005D14 RID: 23828
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_FileWritingHandler_0;

	// Token: 0x04005D15 RID: 23829
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_PDM_2;

	// Token: 0x04005D16 RID: 23830
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_21;

	// Token: 0x02000280 RID: 640
	[ObfuscatedName("VideoRenderer/AAICJDODNAL")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0 : global::Il2CppSystem.Object
	{
		// Token: 0x06007230 RID: 29232 RVA: 0x00262018 File Offset: 0x00260218
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007231 RID: 29233 RVA: 0x00262078 File Offset: 0x00260278
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007232 RID: 29234 RVA: 0x002620BC File Offset: 0x002602BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263430, XrefRangeEnd = 263708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06007233 RID: 29235 RVA: 0x0026210C File Offset: 0x0026030C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06007234 RID: 29236 RVA: 0x00262164 File Offset: 0x00260364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263708, XrefRangeEnd = 263714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06007235 RID: 29237 RVA: 0x002621A8 File Offset: 0x002603A8
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06007236 RID: 29238 RVA: 0x00262200 File Offset: 0x00260400
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "AAICJDODNAL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, "<>1__state");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, "<>2__current");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, 100681683);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, 100681684);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, 100681685);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, 100681686);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, 100681687);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0>.NativeClassPtr, 100681688);
		}

		// Token: 0x06007237 RID: 29239 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06007238 RID: 29240 RVA: 0x002622E0 File Offset: 0x002604E0
		// (set) Token: 0x06007239 RID: 29241 RVA: 0x00262308 File Offset: 0x00260508
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x0600723A RID: 29242 RVA: 0x0026232C File Offset: 0x0026052C
		// (set) Token: 0x0600723B RID: 29243 RVA: 0x00262360 File Offset: 0x00260560
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x0600723C RID: 29244 RVA: 0x00262388 File Offset: 0x00260588
		// (set) Token: 0x0600723D RID: 29245 RVA: 0x002623BC File Offset: 0x002605BC
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D17 RID: 23831
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005D18 RID: 23832
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005D19 RID: 23833
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D1A RID: 23834
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005D1B RID: 23835
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D1C RID: 23836
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005D1D RID: 23837
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005D1E RID: 23838
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D1F RID: 23839
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000281 RID: 641
	[ObfuscatedName("VideoRenderer/PGHGJILIOIO")]
	public sealed class ObjectNPrivateSealedInSaSiInSatiViUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600723E RID: 29246 RVA: 0x002623E4 File Offset: 0x002605E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263714, XrefRangeEnd = 263717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600723F RID: 29247 RVA: 0x00262434 File Offset: 0x00260634
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedInSaSiInSatiViUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007240 RID: 29248 RVA: 0x00262480 File Offset: 0x00260680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263717, XrefRangeEnd = 263718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007241 RID: 29249 RVA: 0x002624D0 File Offset: 0x002606D0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedInSaSiInSatiViUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "PGHGJILIOIO");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_SaberPreviousFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, "SaberPreviousFrameCount");
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_SaberPreviousTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, "SaberPreviousTexture");
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, "timeWaitStarted");
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, 100681689);
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, 100681690);
			VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique>.NativeClassPtr, 100681691);
		}

		// Token: 0x06007242 RID: 29250 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedInSaSiInSatiViUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06007243 RID: 29251 RVA: 0x00262588 File Offset: 0x00260788
		// (set) Token: 0x06007244 RID: 29252 RVA: 0x002625B0 File Offset: 0x002607B0
		public unsafe int SaberPreviousFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_SaberPreviousFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_SaberPreviousFrameCount)) = value;
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06007245 RID: 29253 RVA: 0x002625D4 File Offset: 0x002607D4
		// (set) Token: 0x06007246 RID: 29254 RVA: 0x002625FC File Offset: 0x002607FC
		public unsafe IntPtr SaberPreviousTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_SaberPreviousTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_SaberPreviousTexture)) = value;
			}
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06007247 RID: 29255 RVA: 0x00262620 File Offset: 0x00260820
		// (set) Token: 0x06007248 RID: 29256 RVA: 0x00262648 File Offset: 0x00260848
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06007249 RID: 29257 RVA: 0x0026266C File Offset: 0x0026086C
		// (set) Token: 0x0600724A RID: 29258 RVA: 0x002626A0 File Offset: 0x002608A0
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInSaSiInSatiViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D20 RID: 23840
		private static readonly IntPtr NativeFieldInfoPtr_SaberPreviousFrameCount;

		// Token: 0x04005D21 RID: 23841
		private static readonly IntPtr NativeFieldInfoPtr_SaberPreviousTexture;

		// Token: 0x04005D22 RID: 23842
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04005D23 RID: 23843
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D24 RID: 23844
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04005D25 RID: 23845
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005D26 RID: 23846
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;
	}

	// Token: 0x02000282 RID: 642
	[ObfuscatedName("VideoRenderer/FBMFEADPEIG")]
	public sealed class ObjectNPrivateSealedSitiViVoFCBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600724B RID: 29259 RVA: 0x002626C8 File Offset: 0x002608C8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiViVoFCBoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600724C RID: 29260 RVA: 0x00262714 File Offset: 0x00260914
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600724D RID: 29261 RVA: 0x00262764 File Offset: 0x00260964
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiViVoFCBoUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "FBMFEADPEIG");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr, "timeWaitStarted");
			VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr, 100681692);
			VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique>.NativeClassPtr, 100681693);
		}

		// Token: 0x0600724E RID: 29262 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiViVoFCBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x0600724F RID: 29263 RVA: 0x002627E0 File Offset: 0x002609E0
		// (set) Token: 0x06007250 RID: 29264 RVA: 0x00262808 File Offset: 0x00260A08
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06007251 RID: 29265 RVA: 0x0026282C File Offset: 0x00260A2C
		// (set) Token: 0x06007252 RID: 29266 RVA: 0x00262860 File Offset: 0x00260A60
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoFCBoUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D27 RID: 23847
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04005D28 RID: 23848
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D29 RID: 23849
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005D2A RID: 23850
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x02000283 RID: 643
	[ObfuscatedName("VideoRenderer/DBFGDDJKFIF")]
	public sealed class ObjectNPrivateSealedInAVSitiTeInViUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06007253 RID: 29267 RVA: 0x00262888 File Offset: 0x00260A88
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedInAVSitiTeInViUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007254 RID: 29268 RVA: 0x002628D4 File Offset: 0x00260AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263718, XrefRangeEnd = 263719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007255 RID: 29269 RVA: 0x00262924 File Offset: 0x00260B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263719, XrefRangeEnd = 263722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007256 RID: 29270 RVA: 0x00262974 File Offset: 0x00260B74
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedInAVSitiTeInViUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "DBFGDDJKFIF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_AVProTextureFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, "AVProTextureFrameCount");
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, "timeWaitStarted");
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_TexturePreviousTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, "TexturePreviousTexture");
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, 100681694);
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, 100681695);
			VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique>.NativeClassPtr, 100681696);
		}

		// Token: 0x06007257 RID: 29271 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedInAVSitiTeInViUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06007258 RID: 29272 RVA: 0x00262A2C File Offset: 0x00260C2C
		// (set) Token: 0x06007259 RID: 29273 RVA: 0x00262A54 File Offset: 0x00260C54
		public unsafe int AVProTextureFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_AVProTextureFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_AVProTextureFrameCount)) = value;
			}
		}

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x0600725A RID: 29274 RVA: 0x00262A78 File Offset: 0x00260C78
		// (set) Token: 0x0600725B RID: 29275 RVA: 0x00262AA0 File Offset: 0x00260CA0
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x0600725C RID: 29276 RVA: 0x00262AC4 File Offset: 0x00260CC4
		// (set) Token: 0x0600725D RID: 29277 RVA: 0x00262AEC File Offset: 0x00260CEC
		public unsafe IntPtr TexturePreviousTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_TexturePreviousTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_TexturePreviousTexture)) = value;
			}
		}

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x0600725E RID: 29278 RVA: 0x00262B10 File Offset: 0x00260D10
		// (set) Token: 0x0600725F RID: 29279 RVA: 0x00262B44 File Offset: 0x00260D44
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInAVSitiTeInViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D2B RID: 23851
		private static readonly IntPtr NativeFieldInfoPtr_AVProTextureFrameCount;

		// Token: 0x04005D2C RID: 23852
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04005D2D RID: 23853
		private static readonly IntPtr NativeFieldInfoPtr_TexturePreviousTexture;

		// Token: 0x04005D2E RID: 23854
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D2F RID: 23855
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005D30 RID: 23856
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04005D31 RID: 23857
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;
	}

	// Token: 0x02000284 RID: 644
	[ObfuscatedName("VideoRenderer/CHJPONMLNAP")]
	public sealed class ObjectNPrivateSealedSitiViVoNFBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06007260 RID: 29280 RVA: 0x00262B6C File Offset: 0x00260D6C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiViVoNFBoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007261 RID: 29281 RVA: 0x00262BB8 File Offset: 0x00260DB8
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007262 RID: 29282 RVA: 0x00262C08 File Offset: 0x00260E08
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiViVoNFBoUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "CHJPONMLNAP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr, "timeWaitStarted");
			VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr, 100681697);
			VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique>.NativeClassPtr, 100681698);
		}

		// Token: 0x06007263 RID: 29283 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiViVoNFBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06007264 RID: 29284 RVA: 0x00262C84 File Offset: 0x00260E84
		// (set) Token: 0x06007265 RID: 29285 RVA: 0x00262CAC File Offset: 0x00260EAC
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06007266 RID: 29286 RVA: 0x00262CD0 File Offset: 0x00260ED0
		// (set) Token: 0x06007267 RID: 29287 RVA: 0x00262D04 File Offset: 0x00260F04
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedSitiViVoNFBoUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D32 RID: 23858
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04005D33 RID: 23859
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D34 RID: 23860
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005D35 RID: 23861
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x02000285 RID: 645
	[ObfuscatedName("VideoRenderer/LDCMCPCHLMO")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06007268 RID: 29288 RVA: 0x00262D2C File Offset: 0x00260F2C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007269 RID: 29289 RVA: 0x00262D8C File Offset: 0x00260F8C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600726A RID: 29290 RVA: 0x00262DD0 File Offset: 0x00260FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263722, XrefRangeEnd = 264000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x0600726B RID: 29291 RVA: 0x00262E20 File Offset: 0x00261020
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600726C RID: 29292 RVA: 0x00262E78 File Offset: 0x00261078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264000, XrefRangeEnd = 264006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x0600726D RID: 29293 RVA: 0x00262EBC File Offset: 0x002610BC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600726E RID: 29294 RVA: 0x00262F14 File Offset: 0x00261114
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "LDCMCPCHLMO");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, "<>1__state");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, "<>2__current");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, "<i>5__2");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, 100681699);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, 100681700);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, 100681701);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, 100681702);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, 100681703);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique>.NativeClassPtr, 100681704);
		}

		// Token: 0x0600726F RID: 29295 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06007270 RID: 29296 RVA: 0x00263008 File Offset: 0x00261208
		// (set) Token: 0x06007271 RID: 29297 RVA: 0x00263030 File Offset: 0x00261230
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06007272 RID: 29298 RVA: 0x00263054 File Offset: 0x00261254
		// (set) Token: 0x06007273 RID: 29299 RVA: 0x00263088 File Offset: 0x00261288
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06007274 RID: 29300 RVA: 0x002630B0 File Offset: 0x002612B0
		// (set) Token: 0x06007275 RID: 29301 RVA: 0x002630E4 File Offset: 0x002612E4
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06007276 RID: 29302 RVA: 0x0026310C File Offset: 0x0026130C
		// (set) Token: 0x06007277 RID: 29303 RVA: 0x00263134 File Offset: 0x00261334
		public unsafe int _i_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr__i_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViInObObUnique.NativeFieldInfoPtr__i_5__2)) = value;
			}
		}

		// Token: 0x04005D36 RID: 23862
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005D37 RID: 23863
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005D38 RID: 23864
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D39 RID: 23865
		private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

		// Token: 0x04005D3A RID: 23866
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005D3B RID: 23867
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D3C RID: 23868
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005D3D RID: 23869
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005D3E RID: 23870
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D3F RID: 23871
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000286 RID: 646
	[ObfuscatedName("VideoRenderer/GPIHIDOEDKP")]
	public sealed class ObjectNPrivateSealedInReViUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06007278 RID: 29304 RVA: 0x00263158 File Offset: 0x00261358
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedInReViUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007279 RID: 29305 RVA: 0x002631A4 File Offset: 0x002613A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264006, XrefRangeEnd = 264008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600727A RID: 29306 RVA: 0x002631F4 File Offset: 0x002613F4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedInReViUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "GPIHIDOEDKP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeFieldInfoPtr_RenderProbePass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr, "RenderProbePass");
			VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr, 100681705);
			VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedInReViUnique>.NativeClassPtr, 100681706);
		}

		// Token: 0x0600727B RID: 29307 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedInReViUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x0600727C RID: 29308 RVA: 0x00263270 File Offset: 0x00261470
		// (set) Token: 0x0600727D RID: 29309 RVA: 0x00263298 File Offset: 0x00261498
		public unsafe int RenderProbePass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeFieldInfoPtr_RenderProbePass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeFieldInfoPtr_RenderProbePass)) = value;
			}
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x0600727E RID: 29310 RVA: 0x002632BC File Offset: 0x002614BC
		// (set) Token: 0x0600727F RID: 29311 RVA: 0x002632F0 File Offset: 0x002614F0
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedInReViUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D40 RID: 23872
		private static readonly IntPtr NativeFieldInfoPtr_RenderProbePass;

		// Token: 0x04005D41 RID: 23873
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D42 RID: 23874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005D43 RID: 23875
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x02000287 RID: 647
	[ObfuscatedName("VideoRenderer/MIJPIIMPKJI")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06007280 RID: 29312 RVA: 0x00263318 File Offset: 0x00261518
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007281 RID: 29313 RVA: 0x00263378 File Offset: 0x00261578
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007282 RID: 29314 RVA: 0x002633BC File Offset: 0x002615BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264008, XrefRangeEnd = 264654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06007283 RID: 29315 RVA: 0x0026340C File Offset: 0x0026160C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06007284 RID: 29316 RVA: 0x00263464 File Offset: 0x00261664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264654, XrefRangeEnd = 264660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x06007285 RID: 29317 RVA: 0x002634A8 File Offset: 0x002616A8
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06007286 RID: 29318 RVA: 0x00263500 File Offset: 0x00261700
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "MIJPIIMPKJI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<>1__state");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<>2__current");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__time_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<time>5__2");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForVideo_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<waitForVideo>5__3");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__videoTime_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<videoTime>5__4");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__VideoPreviousTexture_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<VideoPreviousTexture>5__5");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProVideoFrameCount_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<AVProVideoFrameCount>5__6");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForSaber_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<waitForSaber>5__7");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__SaberPreviousTexture_5__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<SaberPreviousTexture>5__8");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProSaberFrameCount_5__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<AVProSaberFrameCount>5__9");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForTexture_5__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<waitForTexture>5__10");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__TexturePreviousTexture_5__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<TexturePreviousTexture>5__11");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProTextureFrameCount_5__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<AVProTextureFrameCount>5__12");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProTextureVideoTime_5__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<AVProTextureVideoTime>5__13");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForBackgroundVideo_5__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<waitForBackgroundVideo>5__14");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__BackgroundPreviousTexture_5__15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<BackgroundPreviousTexture>5__15");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProBackgroundFrameCount_5__16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<AVProBackgroundFrameCount>5__16");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProBackgroundVideoTime_5__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<AVProBackgroundVideoTime>5__17");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__timeWaitStarted_5__18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<timeWaitStarted>5__18");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__TimeToWait_5__19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<TimeToWait>5__19");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedPerformanceSeek_5__20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedPerformanceSeek>5__20");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondPerformanceSeek_5__21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedSecondPerformanceSeek>5__21");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSaberSeek_5__22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedSaberSeek>5__22");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondSaberSeek_5__23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedSecondSaberSeek>5__23");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedTextureSeek_5__24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedTextureSeek>5__24");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondTextureSeek_5__25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedSecondTextureSeek>5__25");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedBackgroundSeek_5__26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedBackgroundSeek>5__26");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondBackgroundSeek_5__27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<reattemptedSecondBackgroundSeek>5__27");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__videosReady_5__28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, "<videosReady>5__28");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, 100681707);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, 100681708);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, 100681709);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, 100681710);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, 100681711);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique>.NativeClassPtr, 100681712);
		}

		// Token: 0x06007287 RID: 29319 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06007288 RID: 29320 RVA: 0x002637FC File Offset: 0x002619FC
		// (set) Token: 0x06007289 RID: 29321 RVA: 0x00263824 File Offset: 0x00261A24
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x0600728A RID: 29322 RVA: 0x00263848 File Offset: 0x00261A48
		// (set) Token: 0x0600728B RID: 29323 RVA: 0x0026387C File Offset: 0x00261A7C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x0600728C RID: 29324 RVA: 0x002638A4 File Offset: 0x00261AA4
		// (set) Token: 0x0600728D RID: 29325 RVA: 0x002638D8 File Offset: 0x00261AD8
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x0600728E RID: 29326 RVA: 0x00263900 File Offset: 0x00261B00
		// (set) Token: 0x0600728F RID: 29327 RVA: 0x00263928 File Offset: 0x00261B28
		public unsafe double _time_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__time_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__time_5__2)) = value;
			}
		}

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06007290 RID: 29328 RVA: 0x0026394C File Offset: 0x00261B4C
		// (set) Token: 0x06007291 RID: 29329 RVA: 0x00263974 File Offset: 0x00261B74
		public unsafe bool _waitForVideo_5__3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForVideo_5__3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForVideo_5__3)) = value;
			}
		}

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06007292 RID: 29330 RVA: 0x00263998 File Offset: 0x00261B98
		// (set) Token: 0x06007293 RID: 29331 RVA: 0x002639C0 File Offset: 0x00261BC0
		public unsafe double _videoTime_5__4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__videoTime_5__4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__videoTime_5__4)) = value;
			}
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06007294 RID: 29332 RVA: 0x002639E4 File Offset: 0x00261BE4
		// (set) Token: 0x06007295 RID: 29333 RVA: 0x00263A0C File Offset: 0x00261C0C
		public unsafe IntPtr _VideoPreviousTexture_5__5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__VideoPreviousTexture_5__5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__VideoPreviousTexture_5__5)) = value;
			}
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06007296 RID: 29334 RVA: 0x00263A30 File Offset: 0x00261C30
		// (set) Token: 0x06007297 RID: 29335 RVA: 0x00263A58 File Offset: 0x00261C58
		public unsafe int _AVProVideoFrameCount_5__6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProVideoFrameCount_5__6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProVideoFrameCount_5__6)) = value;
			}
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06007298 RID: 29336 RVA: 0x00263A7C File Offset: 0x00261C7C
		// (set) Token: 0x06007299 RID: 29337 RVA: 0x00263AA4 File Offset: 0x00261CA4
		public unsafe bool _waitForSaber_5__7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForSaber_5__7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForSaber_5__7)) = value;
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x0600729A RID: 29338 RVA: 0x00263AC8 File Offset: 0x00261CC8
		// (set) Token: 0x0600729B RID: 29339 RVA: 0x00263AF0 File Offset: 0x00261CF0
		public unsafe IntPtr _SaberPreviousTexture_5__8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__SaberPreviousTexture_5__8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__SaberPreviousTexture_5__8)) = value;
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x0600729C RID: 29340 RVA: 0x00263B14 File Offset: 0x00261D14
		// (set) Token: 0x0600729D RID: 29341 RVA: 0x00263B3C File Offset: 0x00261D3C
		public unsafe int _AVProSaberFrameCount_5__9
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProSaberFrameCount_5__9);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProSaberFrameCount_5__9)) = value;
			}
		}

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x0600729E RID: 29342 RVA: 0x00263B60 File Offset: 0x00261D60
		// (set) Token: 0x0600729F RID: 29343 RVA: 0x00263B88 File Offset: 0x00261D88
		public unsafe bool _waitForTexture_5__10
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForTexture_5__10);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForTexture_5__10)) = value;
			}
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x060072A0 RID: 29344 RVA: 0x00263BAC File Offset: 0x00261DAC
		// (set) Token: 0x060072A1 RID: 29345 RVA: 0x00263BD4 File Offset: 0x00261DD4
		public unsafe IntPtr _TexturePreviousTexture_5__11
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__TexturePreviousTexture_5__11);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__TexturePreviousTexture_5__11)) = value;
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x060072A2 RID: 29346 RVA: 0x00263BF8 File Offset: 0x00261DF8
		// (set) Token: 0x060072A3 RID: 29347 RVA: 0x00263C20 File Offset: 0x00261E20
		public unsafe int _AVProTextureFrameCount_5__12
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProTextureFrameCount_5__12);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProTextureFrameCount_5__12)) = value;
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x060072A4 RID: 29348 RVA: 0x00263C44 File Offset: 0x00261E44
		// (set) Token: 0x060072A5 RID: 29349 RVA: 0x00263C6C File Offset: 0x00261E6C
		public unsafe double _AVProTextureVideoTime_5__13
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProTextureVideoTime_5__13);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProTextureVideoTime_5__13)) = value;
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x060072A6 RID: 29350 RVA: 0x00263C90 File Offset: 0x00261E90
		// (set) Token: 0x060072A7 RID: 29351 RVA: 0x00263CB8 File Offset: 0x00261EB8
		public unsafe bool _waitForBackgroundVideo_5__14
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForBackgroundVideo_5__14);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__waitForBackgroundVideo_5__14)) = value;
			}
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x060072A8 RID: 29352 RVA: 0x00263CDC File Offset: 0x00261EDC
		// (set) Token: 0x060072A9 RID: 29353 RVA: 0x00263D04 File Offset: 0x00261F04
		public unsafe IntPtr _BackgroundPreviousTexture_5__15
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__BackgroundPreviousTexture_5__15);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__BackgroundPreviousTexture_5__15)) = value;
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x060072AA RID: 29354 RVA: 0x00263D28 File Offset: 0x00261F28
		// (set) Token: 0x060072AB RID: 29355 RVA: 0x00263D50 File Offset: 0x00261F50
		public unsafe int _AVProBackgroundFrameCount_5__16
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProBackgroundFrameCount_5__16);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProBackgroundFrameCount_5__16)) = value;
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x060072AC RID: 29356 RVA: 0x00263D74 File Offset: 0x00261F74
		// (set) Token: 0x060072AD RID: 29357 RVA: 0x00263D9C File Offset: 0x00261F9C
		public unsafe double _AVProBackgroundVideoTime_5__17
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProBackgroundVideoTime_5__17);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__AVProBackgroundVideoTime_5__17)) = value;
			}
		}

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x060072AE RID: 29358 RVA: 0x00263DC0 File Offset: 0x00261FC0
		// (set) Token: 0x060072AF RID: 29359 RVA: 0x00263DE8 File Offset: 0x00261FE8
		public unsafe float _timeWaitStarted_5__18
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__timeWaitStarted_5__18);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__timeWaitStarted_5__18)) = value;
			}
		}

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x060072B0 RID: 29360 RVA: 0x00263E0C File Offset: 0x0026200C
		// (set) Token: 0x060072B1 RID: 29361 RVA: 0x00263E34 File Offset: 0x00262034
		public unsafe float _TimeToWait_5__19
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__TimeToWait_5__19);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__TimeToWait_5__19)) = value;
			}
		}

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x060072B2 RID: 29362 RVA: 0x00263E58 File Offset: 0x00262058
		// (set) Token: 0x060072B3 RID: 29363 RVA: 0x00263E80 File Offset: 0x00262080
		public unsafe bool _reattemptedPerformanceSeek_5__20
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedPerformanceSeek_5__20);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedPerformanceSeek_5__20)) = value;
			}
		}

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x060072B4 RID: 29364 RVA: 0x00263EA4 File Offset: 0x002620A4
		// (set) Token: 0x060072B5 RID: 29365 RVA: 0x00263ECC File Offset: 0x002620CC
		public unsafe bool _reattemptedSecondPerformanceSeek_5__21
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondPerformanceSeek_5__21);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondPerformanceSeek_5__21)) = value;
			}
		}

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x060072B6 RID: 29366 RVA: 0x00263EF0 File Offset: 0x002620F0
		// (set) Token: 0x060072B7 RID: 29367 RVA: 0x00263F18 File Offset: 0x00262118
		public unsafe bool _reattemptedSaberSeek_5__22
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSaberSeek_5__22);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSaberSeek_5__22)) = value;
			}
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x060072B8 RID: 29368 RVA: 0x00263F3C File Offset: 0x0026213C
		// (set) Token: 0x060072B9 RID: 29369 RVA: 0x00263F64 File Offset: 0x00262164
		public unsafe bool _reattemptedSecondSaberSeek_5__23
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondSaberSeek_5__23);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondSaberSeek_5__23)) = value;
			}
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x060072BA RID: 29370 RVA: 0x00263F88 File Offset: 0x00262188
		// (set) Token: 0x060072BB RID: 29371 RVA: 0x00263FB0 File Offset: 0x002621B0
		public unsafe bool _reattemptedTextureSeek_5__24
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedTextureSeek_5__24);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedTextureSeek_5__24)) = value;
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x060072BC RID: 29372 RVA: 0x00263FD4 File Offset: 0x002621D4
		// (set) Token: 0x060072BD RID: 29373 RVA: 0x00263FFC File Offset: 0x002621FC
		public unsafe bool _reattemptedSecondTextureSeek_5__25
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondTextureSeek_5__25);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondTextureSeek_5__25)) = value;
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x060072BE RID: 29374 RVA: 0x00264020 File Offset: 0x00262220
		// (set) Token: 0x060072BF RID: 29375 RVA: 0x00264048 File Offset: 0x00262248
		public unsafe bool _reattemptedBackgroundSeek_5__26
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedBackgroundSeek_5__26);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedBackgroundSeek_5__26)) = value;
			}
		}

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x060072C0 RID: 29376 RVA: 0x0026406C File Offset: 0x0026226C
		// (set) Token: 0x060072C1 RID: 29377 RVA: 0x00264094 File Offset: 0x00262294
		public unsafe bool _reattemptedSecondBackgroundSeek_5__27
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondBackgroundSeek_5__27);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__reattemptedSecondBackgroundSeek_5__27)) = value;
			}
		}

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x060072C2 RID: 29378 RVA: 0x002640B8 File Offset: 0x002622B8
		// (set) Token: 0x060072C3 RID: 29379 RVA: 0x002640E0 File Offset: 0x002622E0
		public unsafe bool _videosReady_5__28
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__videosReady_5__28);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViDoBoSiDoInBoSiUnique.NativeFieldInfoPtr__videosReady_5__28)) = value;
			}
		}

		// Token: 0x04005D44 RID: 23876
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005D45 RID: 23877
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005D46 RID: 23878
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D47 RID: 23879
		private static readonly IntPtr NativeFieldInfoPtr__time_5__2;

		// Token: 0x04005D48 RID: 23880
		private static readonly IntPtr NativeFieldInfoPtr__waitForVideo_5__3;

		// Token: 0x04005D49 RID: 23881
		private static readonly IntPtr NativeFieldInfoPtr__videoTime_5__4;

		// Token: 0x04005D4A RID: 23882
		private static readonly IntPtr NativeFieldInfoPtr__VideoPreviousTexture_5__5;

		// Token: 0x04005D4B RID: 23883
		private static readonly IntPtr NativeFieldInfoPtr__AVProVideoFrameCount_5__6;

		// Token: 0x04005D4C RID: 23884
		private static readonly IntPtr NativeFieldInfoPtr__waitForSaber_5__7;

		// Token: 0x04005D4D RID: 23885
		private static readonly IntPtr NativeFieldInfoPtr__SaberPreviousTexture_5__8;

		// Token: 0x04005D4E RID: 23886
		private static readonly IntPtr NativeFieldInfoPtr__AVProSaberFrameCount_5__9;

		// Token: 0x04005D4F RID: 23887
		private static readonly IntPtr NativeFieldInfoPtr__waitForTexture_5__10;

		// Token: 0x04005D50 RID: 23888
		private static readonly IntPtr NativeFieldInfoPtr__TexturePreviousTexture_5__11;

		// Token: 0x04005D51 RID: 23889
		private static readonly IntPtr NativeFieldInfoPtr__AVProTextureFrameCount_5__12;

		// Token: 0x04005D52 RID: 23890
		private static readonly IntPtr NativeFieldInfoPtr__AVProTextureVideoTime_5__13;

		// Token: 0x04005D53 RID: 23891
		private static readonly IntPtr NativeFieldInfoPtr__waitForBackgroundVideo_5__14;

		// Token: 0x04005D54 RID: 23892
		private static readonly IntPtr NativeFieldInfoPtr__BackgroundPreviousTexture_5__15;

		// Token: 0x04005D55 RID: 23893
		private static readonly IntPtr NativeFieldInfoPtr__AVProBackgroundFrameCount_5__16;

		// Token: 0x04005D56 RID: 23894
		private static readonly IntPtr NativeFieldInfoPtr__AVProBackgroundVideoTime_5__17;

		// Token: 0x04005D57 RID: 23895
		private static readonly IntPtr NativeFieldInfoPtr__timeWaitStarted_5__18;

		// Token: 0x04005D58 RID: 23896
		private static readonly IntPtr NativeFieldInfoPtr__TimeToWait_5__19;

		// Token: 0x04005D59 RID: 23897
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedPerformanceSeek_5__20;

		// Token: 0x04005D5A RID: 23898
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedSecondPerformanceSeek_5__21;

		// Token: 0x04005D5B RID: 23899
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedSaberSeek_5__22;

		// Token: 0x04005D5C RID: 23900
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedSecondSaberSeek_5__23;

		// Token: 0x04005D5D RID: 23901
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedTextureSeek_5__24;

		// Token: 0x04005D5E RID: 23902
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedSecondTextureSeek_5__25;

		// Token: 0x04005D5F RID: 23903
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedBackgroundSeek_5__26;

		// Token: 0x04005D60 RID: 23904
		private static readonly IntPtr NativeFieldInfoPtr__reattemptedSecondBackgroundSeek_5__27;

		// Token: 0x04005D61 RID: 23905
		private static readonly IntPtr NativeFieldInfoPtr__videosReady_5__28;

		// Token: 0x04005D62 RID: 23906
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005D63 RID: 23907
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D64 RID: 23908
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005D65 RID: 23909
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005D66 RID: 23910
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D67 RID: 23911
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000288 RID: 648
	[ObfuscatedName("VideoRenderer/JCLGHGHGCBP")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1 : global::Il2CppSystem.Object
	{
		// Token: 0x060072C4 RID: 29380 RVA: 0x00264104 File Offset: 0x00262304
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060072C5 RID: 29381 RVA: 0x00264164 File Offset: 0x00262364
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060072C6 RID: 29382 RVA: 0x002641A8 File Offset: 0x002623A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264660, XrefRangeEnd = 264697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x060072C7 RID: 29383 RVA: 0x002641F8 File Offset: 0x002623F8
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060072C8 RID: 29384 RVA: 0x00264250 File Offset: 0x00262450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264697, XrefRangeEnd = 264703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x060072C9 RID: 29385 RVA: 0x00264294 File Offset: 0x00262494
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060072CA RID: 29386 RVA: 0x002642EC File Offset: 0x002624EC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "JCLGHGHGCBP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, "<>1__state");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, "<>2__current");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, 100681713);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, 100681714);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, 100681715);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, 100681716);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, 100681717);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1>.NativeClassPtr, 100681718);
		}

		// Token: 0x060072CB RID: 29387 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x060072CC RID: 29388 RVA: 0x002643CC File Offset: 0x002625CC
		// (set) Token: 0x060072CD RID: 29389 RVA: 0x002643F4 File Offset: 0x002625F4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x060072CE RID: 29390 RVA: 0x00264418 File Offset: 0x00262618
		// (set) Token: 0x060072CF RID: 29391 RVA: 0x0026444C File Offset: 0x0026264C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x060072D0 RID: 29392 RVA: 0x00264474 File Offset: 0x00262674
		// (set) Token: 0x060072D1 RID: 29393 RVA: 0x002644A8 File Offset: 0x002626A8
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D68 RID: 23912
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005D69 RID: 23913
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005D6A RID: 23914
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D6B RID: 23915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005D6C RID: 23916
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D6D RID: 23917
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005D6E RID: 23918
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005D6F RID: 23919
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D70 RID: 23920
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000289 RID: 649
	[ObfuscatedName("VideoRenderer/OOFNPNMGOCN")]
	public sealed class ObjectNPrivateSealedViSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060072D2 RID: 29394 RVA: 0x002644D0 File Offset: 0x002626D0
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060072D3 RID: 29395 RVA: 0x00264520 File Offset: 0x00262720
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedViSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060072D4 RID: 29396 RVA: 0x0026456C File Offset: 0x0026276C
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060072D5 RID: 29397 RVA: 0x002645BC File Offset: 0x002627BC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedViSitiUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "OOFNPNMGOCN");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr, "timeWaitStarted");
			VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr, 100681719);
			VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr, 100681720);
			VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedViSitiUnique>.NativeClassPtr, 100681721);
		}

		// Token: 0x060072D6 RID: 29398 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedViSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x060072D7 RID: 29399 RVA: 0x0026464C File Offset: 0x0026284C
		// (set) Token: 0x060072D8 RID: 29400 RVA: 0x00264680 File Offset: 0x00262880
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x060072D9 RID: 29401 RVA: 0x002646A8 File Offset: 0x002628A8
		// (set) Token: 0x060072DA RID: 29402 RVA: 0x002646D0 File Offset: 0x002628D0
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedViSitiUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x04005D71 RID: 23921
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D72 RID: 23922
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04005D73 RID: 23923
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04005D74 RID: 23924
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005D75 RID: 23925
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;
	}

	// Token: 0x0200028A RID: 650
	[ObfuscatedName("VideoRenderer/CNCGKIOODLC")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060072DB RID: 29403 RVA: 0x002646F4 File Offset: 0x002628F4
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060072DC RID: 29404 RVA: 0x00264754 File Offset: 0x00262954
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060072DD RID: 29405 RVA: 0x00264798 File Offset: 0x00262998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264703, XrefRangeEnd = 264812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x060072DE RID: 29406 RVA: 0x002647E8 File Offset: 0x002629E8
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060072DF RID: 29407 RVA: 0x00264840 File Offset: 0x00262A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264812, XrefRangeEnd = 264818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x060072E0 RID: 29408 RVA: 0x00264884 File Offset: 0x00262A84
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060072E1 RID: 29409 RVA: 0x002648DC File Offset: 0x00262ADC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "CNCGKIOODLC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, "<>1__state");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, "<>2__current");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, "<>8__1");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, 100681722);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, 100681723);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, 100681724);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, 100681725);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, 100681726);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique>.NativeClassPtr, 100681727);
		}

		// Token: 0x060072E2 RID: 29410 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x060072E3 RID: 29411 RVA: 0x002649D0 File Offset: 0x00262BD0
		// (set) Token: 0x060072E4 RID: 29412 RVA: 0x002649F8 File Offset: 0x00262BF8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x060072E5 RID: 29413 RVA: 0x00264A1C File Offset: 0x00262C1C
		// (set) Token: 0x060072E6 RID: 29414 RVA: 0x00264A50 File Offset: 0x00262C50
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x060072E7 RID: 29415 RVA: 0x00264A78 File Offset: 0x00262C78
		// (set) Token: 0x060072E8 RID: 29416 RVA: 0x00264AAC File Offset: 0x00262CAC
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x060072E9 RID: 29417 RVA: 0x00264AD4 File Offset: 0x00262CD4
		// (set) Token: 0x060072EA RID: 29418 RVA: 0x00264B08 File Offset: 0x00262D08
		public unsafe VideoRenderer.ObjectNPrivateSealedViSitiUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer.ObjectNPrivateSealedViSitiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005D76 RID: 23926
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005D77 RID: 23927
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005D78 RID: 23928
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D79 RID: 23929
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04005D7A RID: 23930
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005D7B RID: 23931
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D7C RID: 23932
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005D7D RID: 23933
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005D7E RID: 23934
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D7F RID: 23935
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200028B RID: 651
	[ObfuscatedName("VideoRenderer/IIAHOLDCJJF")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060072EB RID: 29419 RVA: 0x00264B30 File Offset: 0x00262D30
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060072EC RID: 29420 RVA: 0x00264B90 File Offset: 0x00262D90
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060072ED RID: 29421 RVA: 0x00264BD4 File Offset: 0x00262DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264818, XrefRangeEnd = 264870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x060072EE RID: 29422 RVA: 0x00264C24 File Offset: 0x00262E24
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060072EF RID: 29423 RVA: 0x00264C7C File Offset: 0x00262E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 264870, XrefRangeEnd = 264876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x060072F0 RID: 29424 RVA: 0x00264CC0 File Offset: 0x00262EC0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060072F1 RID: 29425 RVA: 0x00264D18 File Offset: 0x00262F18
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique()
		{
			Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoRenderer>.NativeClassPtr, "IIAHOLDCJJF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, "<>1__state");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, "<>2__current");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, "<>4__this");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, "path");
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, 100681728);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, 100681729);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, 100681730);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, 100681731);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, 100681732);
			VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique>.NativeClassPtr, 100681733);
		}

		// Token: 0x060072F2 RID: 29426 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x060072F3 RID: 29427 RVA: 0x00264E0C File Offset: 0x0026300C
		// (set) Token: 0x060072F4 RID: 29428 RVA: 0x00264E34 File Offset: 0x00263034
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x060072F5 RID: 29429 RVA: 0x00264E58 File Offset: 0x00263058
		// (set) Token: 0x060072F6 RID: 29430 RVA: 0x00264E8C File Offset: 0x0026308C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x060072F7 RID: 29431 RVA: 0x00264EB4 File Offset: 0x002630B4
		// (set) Token: 0x060072F8 RID: 29432 RVA: 0x00264EE8 File Offset: 0x002630E8
		public unsafe VideoRenderer field_Public_VideoRenderer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_field_Public_VideoRenderer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x060072F9 RID: 29433 RVA: 0x00264F10 File Offset: 0x00263110
		// (set) Token: 0x060072FA RID: 29434 RVA: 0x00264F39 File Offset: 0x00263139
		public unsafe string path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoRenderer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObViStpaObObUnique.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04005D80 RID: 23936
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005D81 RID: 23937
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005D82 RID: 23938
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoRenderer_0;

		// Token: 0x04005D83 RID: 23939
		private static readonly IntPtr NativeFieldInfoPtr_path;

		// Token: 0x04005D84 RID: 23940
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005D85 RID: 23941
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D86 RID: 23942
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005D87 RID: 23943
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005D88 RID: 23944
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005D89 RID: 23945
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
