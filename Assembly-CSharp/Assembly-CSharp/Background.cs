using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using RenderHeads.Media.AVProVideo;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x020001A4 RID: 420
public class Background : MonoBehaviour
{
	// Token: 0x06004B6B RID: 19307 RVA: 0x00199188 File Offset: 0x00197388
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176457, XrefRangeEnd = 176479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B6C RID: 19308 RVA: 0x001991E4 File Offset: 0x001973E4
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 176552, RefRangeEnd = 176557, XrefRangeStart = 176479, XrefRangeEnd = 176552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SetBackgroundFrame_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B6D RID: 19309 RVA: 0x00199228 File Offset: 0x00197428
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176557, XrefRangeEnd = 176563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator LoadBackgroundImage(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_LoadBackgroundImage_Public_IEnumerator_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B6E RID: 19310 RVA: 0x00199298 File Offset: 0x00197498
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176563, XrefRangeEnd = 176586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B6F RID: 19311 RVA: 0x001992DC File Offset: 0x001974DC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 176591, RefRangeEnd = 176593, XrefRangeStart = 176586, XrefRangeEnd = 176591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator LoadBackgroundVideoUnity()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_LoadBackgroundVideoUnity_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004B70 RID: 19312 RVA: 0x00199334 File Offset: 0x00197534
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176593, XrefRangeEnd = 176615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B71 RID: 19313 RVA: 0x00199390 File Offset: 0x00197590
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176615, XrefRangeEnd = 176621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B72 RID: 19314 RVA: 0x00199400 File Offset: 0x00197600
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176621, XrefRangeEnd = 176628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B73 RID: 19315 RVA: 0x00199454 File Offset: 0x00197654
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176628, XrefRangeEnd = 176635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000E5F RID: 3679
	// (get) Token: 0x06004BA8 RID: 19368 RVA: 0x0019A570 File Offset: 0x00198770
	// (set) Token: 0x06004B74 RID: 19316 RVA: 0x00199498 File Offset: 0x00197698
	public unsafe static Background prop_Background_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177479, XrefRangeEnd = 177481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_get_Instance_Public_Static_get_Background_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Background>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176635, XrefRangeEnd = 176639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Private_Static_set_Void_Background_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06004B75 RID: 19317 RVA: 0x001994E4 File Offset: 0x001976E4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 176644, RefRangeEnd = 176647, XrefRangeStart = 176639, XrefRangeEnd = 176644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004B76 RID: 19318 RVA: 0x0019953C File Offset: 0x0019773C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176647, XrefRangeEnd = 176653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B77 RID: 19319 RVA: 0x001995AC File Offset: 0x001977AC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 176658, RefRangeEnd = 176659, XrefRangeStart = 176653, XrefRangeEnd = 176658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator SeekBackgroundVideoTime(int param_1 = 0, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SeekBackgroundVideoTime_Public_IEnumerator_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004B78 RID: 19320 RVA: 0x00199628 File Offset: 0x00197828
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176659, XrefRangeEnd = 176668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B79 RID: 19321 RVA: 0x0019966C File Offset: 0x0019786C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 176679, RefRangeEnd = 176683, XrefRangeStart = 176668, XrefRangeEnd = 176679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundRendererOpacity(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SetBackgroundRendererOpacity_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B7A RID: 19322 RVA: 0x001996C0 File Offset: 0x001978C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176683, XrefRangeEnd = 176692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B7B RID: 19323 RVA: 0x00199704 File Offset: 0x00197904
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176692, XrefRangeEnd = 176701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004B7C RID: 19324 RVA: 0x00199754 File Offset: 0x00197954
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176701, XrefRangeEnd = 176707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_2(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B7D RID: 19325 RVA: 0x001997C4 File Offset: 0x001979C4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 176729, RefRangeEnd = 176730, XrefRangeStart = 176707, XrefRangeEnd = 176729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_2(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B7E RID: 19326 RVA: 0x00199820 File Offset: 0x00197A20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176730, XrefRangeEnd = 176736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_3(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B7F RID: 19327 RVA: 0x00199890 File Offset: 0x00197A90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176736, XrefRangeEnd = 176741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004B80 RID: 19328 RVA: 0x001998E8 File Offset: 0x00197AE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176741, XrefRangeEnd = 176759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B81 RID: 19329 RVA: 0x0019992C File Offset: 0x00197B2C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 176781, RefRangeEnd = 176783, XrefRangeStart = 176759, XrefRangeEnd = 176781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeTrackBackgroundImageTo(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_ChangeTrackBackgroundImageTo_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B82 RID: 19330 RVA: 0x00199988 File Offset: 0x00197B88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176783, XrefRangeEnd = 176790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B83 RID: 19331 RVA: 0x001999DC File Offset: 0x00197BDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176790, XrefRangeEnd = 176796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator LoadBackgroundVideo(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_LoadBackgroundVideo_Public_IEnumerator_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B84 RID: 19332 RVA: 0x00199A4C File Offset: 0x00197C4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176796, XrefRangeEnd = 176802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_4(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B85 RID: 19333 RVA: 0x00199ABC File Offset: 0x00197CBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176802, XrefRangeEnd = 176814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_2(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B86 RID: 19334 RVA: 0x00199B10 File Offset: 0x00197D10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176814, XrefRangeEnd = 176832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B87 RID: 19335 RVA: 0x00199B54 File Offset: 0x00197D54
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 176854, RefRangeEnd = 176857, XrefRangeStart = 176832, XrefRangeEnd = 176854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004B88 RID: 19336 RVA: 0x00199BA4 File Offset: 0x00197DA4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 176900, RefRangeEnd = 176903, XrefRangeStart = 176857, XrefRangeEnd = 176900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundVideoFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SetBackgroundVideoFrame_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B89 RID: 19337 RVA: 0x00199BE8 File Offset: 0x00197DE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176903, XrefRangeEnd = 176925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004B8A RID: 19338 RVA: 0x00199C38 File Offset: 0x00197E38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176925, XrefRangeEnd = 176932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B8B RID: 19339 RVA: 0x00199C8C File Offset: 0x00197E8C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 176941, RefRangeEnd = 176943, XrefRangeStart = 176932, XrefRangeEnd = 176941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B8C RID: 19340 RVA: 0x00199CD0 File Offset: 0x00197ED0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176943, XrefRangeEnd = 176949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004B8D RID: 19341 RVA: 0x00199D1C File Offset: 0x00197F1C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 176956, RefRangeEnd = 176958, XrefRangeStart = 176949, XrefRangeEnd = 176956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundImageActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SetBackgroundImageActive_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B8E RID: 19342 RVA: 0x00199D60 File Offset: 0x00197F60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176958, XrefRangeEnd = 176964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetBackgroundVideoTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_GetBackgroundVideoTime_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004B8F RID: 19343 RVA: 0x00199DB0 File Offset: 0x00197FB0
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 176969, RefRangeEnd = 176973, XrefRangeStart = 176964, XrefRangeEnd = 176969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B90 RID: 19344 RVA: 0x00199DF4 File Offset: 0x00197FF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176973, XrefRangeEnd = 176982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004B91 RID: 19345 RVA: 0x00199E44 File Offset: 0x00198044
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176982, XrefRangeEnd = 176988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_5(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B92 RID: 19346 RVA: 0x00199EB4 File Offset: 0x001980B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176988, XrefRangeEnd = 176997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004B93 RID: 19347 RVA: 0x00199F04 File Offset: 0x00198104
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 177020, RefRangeEnd = 177022, XrefRangeStart = 176997, XrefRangeEnd = 177020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B94 RID: 19348 RVA: 0x00199F48 File Offset: 0x00198148
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177022, XrefRangeEnd = 177026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Background_PDM_0(Background param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Private_Static_Void_Background_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B95 RID: 19349 RVA: 0x00199F94 File Offset: 0x00198194
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 177031, RefRangeEnd = 177037, XrefRangeStart = 177026, XrefRangeEnd = 177031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004B96 RID: 19350 RVA: 0x00199FEC File Offset: 0x001981EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177037, XrefRangeEnd = 177043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_6(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004B97 RID: 19351 RVA: 0x0019A05C File Offset: 0x0019825C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177043, XrefRangeEnd = 177044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Background()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr__ctor_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B98 RID: 19352 RVA: 0x0019A0A8 File Offset: 0x001982A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177044, XrefRangeEnd = 177049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Int32_Boolean_PDM_0(int param_1 = 0, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004B99 RID: 19353 RVA: 0x0019A124 File Offset: 0x00198324
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177094, RefRangeEnd = 177095, XrefRangeStart = 177049, XrefRangeEnd = 177094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B9A RID: 19354 RVA: 0x0019A168 File Offset: 0x00198368
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177140, RefRangeEnd = 177141, XrefRangeStart = 177095, XrefRangeEnd = 177140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B9B RID: 19355 RVA: 0x0019A1AC File Offset: 0x001983AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177141, XrefRangeEnd = 177197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B9C RID: 19356 RVA: 0x0019A1F0 File Offset: 0x001983F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177197, XrefRangeEnd = 177204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_4(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004B9D RID: 19357 RVA: 0x0019A244 File Offset: 0x00198444
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 177286, RefRangeEnd = 177288, XrefRangeStart = 177204, XrefRangeEnd = 177286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B9E RID: 19358 RVA: 0x0019A288 File Offset: 0x00198488
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177288, XrefRangeEnd = 177317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004B9F RID: 19359 RVA: 0x0019A2CC File Offset: 0x001984CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177317, XrefRangeEnd = 177323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004BA0 RID: 19360 RVA: 0x0019A318 File Offset: 0x00198518
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 177366, RefRangeEnd = 177368, XrefRangeStart = 177323, XrefRangeEnd = 177366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundImageFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SetBackgroundImageFrame_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BA1 RID: 19361 RVA: 0x0019A35C File Offset: 0x0019855C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177377, RefRangeEnd = 177378, XrefRangeStart = 177368, XrefRangeEnd = 177377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetBackgroundVideoLength()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_GetBackgroundVideoLength_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BA2 RID: 19362 RVA: 0x0019A3AC File Offset: 0x001985AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177378, XrefRangeEnd = 177421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BA3 RID: 19363 RVA: 0x0019A3F0 File Offset: 0x001985F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177421, XrefRangeEnd = 177430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BA4 RID: 19364 RVA: 0x0019A440 File Offset: 0x00198640
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177430, XrefRangeEnd = 177439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BA5 RID: 19365 RVA: 0x0019A490 File Offset: 0x00198690
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177439, XrefRangeEnd = 177445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004BA6 RID: 19366 RVA: 0x0019A4DC File Offset: 0x001986DC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177454, RefRangeEnd = 177455, XrefRangeStart = 177445, XrefRangeEnd = 177454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetBackgroundVideoFramerate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_GetBackgroundVideoFramerate_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BA7 RID: 19367 RVA: 0x0019A52C File Offset: 0x0019872C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177478, RefRangeEnd = 177479, XrefRangeStart = 177455, XrefRangeEnd = 177478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BA9 RID: 19369 RVA: 0x0019A5B8 File Offset: 0x001987B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177481, XrefRangeEnd = 177490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BAA RID: 19370 RVA: 0x0019A608 File Offset: 0x00198808
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177490, XrefRangeEnd = 177513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BAB RID: 19371 RVA: 0x0019A64C File Offset: 0x0019884C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177595, RefRangeEnd = 177596, XrefRangeStart = 177513, XrefRangeEnd = 177595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BAC RID: 19372 RVA: 0x0019A690 File Offset: 0x00198890
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177596, XrefRangeEnd = 177602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_7(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004BAD RID: 19373 RVA: 0x0019A700 File Offset: 0x00198900
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177602, XrefRangeEnd = 177614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_5(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BAE RID: 19374 RVA: 0x0019A754 File Offset: 0x00198954
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177614, XrefRangeEnd = 177623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BAF RID: 19375 RVA: 0x0019A7A4 File Offset: 0x001989A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177623, XrefRangeEnd = 177632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BB0 RID: 19376 RVA: 0x0019A7F4 File Offset: 0x001989F4
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 177654, RefRangeEnd = 177662, XrefRangeStart = 177632, XrefRangeEnd = 177654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool BackgroundIsVideo()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_BackgroundIsVideo_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BB1 RID: 19377 RVA: 0x0019A844 File Offset: 0x00198A44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177662, XrefRangeEnd = 177671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BB2 RID: 19378 RVA: 0x0019A894 File Offset: 0x00198A94
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 177676, RefRangeEnd = 177680, XrefRangeStart = 177671, XrefRangeEnd = 177676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004BB3 RID: 19379 RVA: 0x0019A8EC File Offset: 0x00198AEC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177703, RefRangeEnd = 177704, XrefRangeStart = 177680, XrefRangeEnd = 177703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BB4 RID: 19380 RVA: 0x0019A930 File Offset: 0x00198B30
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 177726, RefRangeEnd = 177728, XrefRangeStart = 177704, XrefRangeEnd = 177726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BB5 RID: 19381 RVA: 0x0019A980 File Offset: 0x00198B80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177728, XrefRangeEnd = 177733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004BB6 RID: 19382 RVA: 0x0019A9D8 File Offset: 0x00198BD8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177755, RefRangeEnd = 177756, XrefRangeStart = 177733, XrefRangeEnd = 177755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_3(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BB7 RID: 19383 RVA: 0x0019AA34 File Offset: 0x00198C34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177756, XrefRangeEnd = 177762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_8(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004BB8 RID: 19384 RVA: 0x0019AAA4 File Offset: 0x00198CA4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177762, XrefRangeEnd = 177805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BB9 RID: 19385 RVA: 0x0019AAE8 File Offset: 0x00198CE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177805, XrefRangeEnd = 177811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004BBA RID: 19386 RVA: 0x0019AB34 File Offset: 0x00198D34
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177833, RefRangeEnd = 177834, XrefRangeStart = 177811, XrefRangeEnd = 177833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_4(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BBB RID: 19387 RVA: 0x0019AB90 File Offset: 0x00198D90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177834, XrefRangeEnd = 177843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BBC RID: 19388 RVA: 0x0019ABE0 File Offset: 0x00198DE0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177843, XrefRangeEnd = 177847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_Background_PDM_1(Background param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Private_Static_Void_Background_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BBD RID: 19389 RVA: 0x0019AC2C File Offset: 0x00198E2C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 177869, RefRangeEnd = 177870, XrefRangeStart = 177847, XrefRangeEnd = 177869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_5(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BBE RID: 19390 RVA: 0x0019AC88 File Offset: 0x00198E88
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 176969, RefRangeEnd = 176973, XrefRangeStart = 176969, XrefRangeEnd = 176973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ToggleBackground()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_ToggleBackground_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BBF RID: 19391 RVA: 0x0019ACCC File Offset: 0x00198ECC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177870, XrefRangeEnd = 177877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BC0 RID: 19392 RVA: 0x0019AD10 File Offset: 0x00198F10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177877, XrefRangeEnd = 177882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Int32_Boolean_PDM_1(int param_1 = 0, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004BC1 RID: 19393 RVA: 0x0019AD8C File Offset: 0x00198F8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177882, XrefRangeEnd = 177904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BC2 RID: 19394 RVA: 0x0019ADDC File Offset: 0x00198FDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177904, XrefRangeEnd = 177909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Int32_Boolean_PDM_2(int param_1 = 0, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004BC3 RID: 19395 RVA: 0x0019AE58 File Offset: 0x00199058
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177909, XrefRangeEnd = 177927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BC4 RID: 19396 RVA: 0x0019AE9C File Offset: 0x0019909C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177927, XrefRangeEnd = 177949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BC5 RID: 19397 RVA: 0x0019AEEC File Offset: 0x001990EC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 177972, RefRangeEnd = 177976, XrefRangeStart = 177949, XrefRangeEnd = 177972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UnassignBackgroundImage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_UnassignBackgroundImage_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BC6 RID: 19398 RVA: 0x0019AF30 File Offset: 0x00199130
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177976, XrefRangeEnd = 177978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Background Method_Public_Static_Background_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Static_Background_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Background>(intPtr3) : null;
	}

	// Token: 0x06004BC7 RID: 19399 RVA: 0x0019AF78 File Offset: 0x00199178
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 177990, RefRangeEnd = 177994, XrefRangeStart = 177978, XrefRangeEnd = 177990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_6(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BC8 RID: 19400 RVA: 0x0019AFCC File Offset: 0x001991CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177994, XrefRangeEnd = 178012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BC9 RID: 19401 RVA: 0x0019B010 File Offset: 0x00199210
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178012, XrefRangeEnd = 178024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_7(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BCA RID: 19402 RVA: 0x0019B064 File Offset: 0x00199264
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 178031, RefRangeEnd = 178035, XrefRangeStart = 178024, XrefRangeEnd = 178031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundVideoOpacity(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_SetBackgroundVideoOpacity_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BCB RID: 19403 RVA: 0x0019B0B8 File Offset: 0x001992B8
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 178040, RefRangeEnd = 178049, XrefRangeStart = 178035, XrefRangeEnd = 178040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator LoadBackground()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_LoadBackground_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004BCC RID: 19404 RVA: 0x0019B110 File Offset: 0x00199310
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178049, XrefRangeEnd = 178055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_9(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004BCD RID: 19405 RVA: 0x0019B180 File Offset: 0x00199380
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178055, XrefRangeEnd = 178064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BCE RID: 19406 RVA: 0x0019B1D0 File Offset: 0x001993D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178064, XrefRangeEnd = 178118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_18()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BCF RID: 19407 RVA: 0x0019B214 File Offset: 0x00199414
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 178161, RefRangeEnd = 178162, XrefRangeStart = 178118, XrefRangeEnd = 178161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_19()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BD0 RID: 19408 RVA: 0x0019B258 File Offset: 0x00199458
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178162, XrefRangeEnd = 178174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_8(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BD1 RID: 19409 RVA: 0x0019B2AC File Offset: 0x001994AC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 178196, RefRangeEnd = 178197, XrefRangeStart = 178174, XrefRangeEnd = 178196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_6(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BD2 RID: 19410 RVA: 0x0019B308 File Offset: 0x00199508
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178197, XrefRangeEnd = 178206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BD3 RID: 19411 RVA: 0x0019B358 File Offset: 0x00199558
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 178212, RefRangeEnd = 178215, XrefRangeStart = 178206, XrefRangeEnd = 178212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetBackgroundPath()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_GetBackgroundPath_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004BD4 RID: 19412 RVA: 0x0019B3A4 File Offset: 0x001995A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178215, XrefRangeEnd = 178237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BD5 RID: 19413 RVA: 0x0019B3F4 File Offset: 0x001995F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178237, XrefRangeEnd = 178249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_9(float param_1 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004BD6 RID: 19414 RVA: 0x0019B448 File Offset: 0x00199648
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 178258, RefRangeEnd = 178261, XrefRangeStart = 178249, XrefRangeEnd = 178258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetBackgroundVideoFrameLength()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_GetBackgroundVideoFrameLength_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BD7 RID: 19415 RVA: 0x0019B498 File Offset: 0x00199698
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178261, XrefRangeEnd = 178267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Single_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004BD8 RID: 19416 RVA: 0x0019B4E8 File Offset: 0x001996E8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 178370, RefRangeEnd = 178371, XrefRangeStart = 178267, XrefRangeEnd = 178370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_20()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004BD9 RID: 19417 RVA: 0x0019B52C File Offset: 0x0019972C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178371, XrefRangeEnd = 178377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_String_PDM_10(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004BDA RID: 19418 RVA: 0x0019B59C File Offset: 0x0019979C
	// Note: this type is marked as 'beforefieldinit'.
	static Background()
	{
		Il2CppClassPointerStore<Background>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Background");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background>.NativeClassPtr);
		Background.NativeFieldInfoPtr_field_Private_Static_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "JOHCOGCAEAK");
		Background.NativeFieldInfoPtr_field_Private_Static_Background_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		Background.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "SceneSingleton");
		Background.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "MIDIControl");
		Background.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "NoteAnimation");
		Background.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "KeyboardAnimation");
		Background.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "ParticleAnimation");
		Background.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "UIManager");
		Background.NativeFieldInfoPtr_SettingsCanvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "SettingsCanvas");
		Background.NativeFieldInfoPtr_BackgroundObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundObject");
		Background.NativeFieldInfoPtr_BackgroundMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundMaterial");
		Background.NativeFieldInfoPtr_BackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundImage");
		Background.NativeFieldInfoPtr_BackgroundImageMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundImageMaterial");
		Background.NativeFieldInfoPtr_BackgroundImageRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundImageRenderer");
		Background.NativeFieldInfoPtr_loadingBackgroundVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "loadingBackgroundVideo");
		Background.NativeFieldInfoPtr_BackgroundLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundLoaded");
		Background.NativeFieldInfoPtr_videoLoadFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "videoLoadFailed");
		Background.NativeFieldInfoPtr_BackgroundVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundVideo");
		Background.NativeFieldInfoPtr_BackgroundPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundPlayer");
		Background.NativeFieldInfoPtr_BackgroundVideoRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundVideoRenderer");
		Background.NativeFieldInfoPtr_BackgroundMediaPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundMediaPlayer");
		Background.NativeFieldInfoPtr_backgroundVideoFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "backgroundVideoFrame");
		Background.NativeFieldInfoPtr_backgroundVideoSeekFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "backgroundVideoSeekFrame");
		Background.NativeFieldInfoPtr_videoPreparedForStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "videoPreparedForStart");
		Background.NativeFieldInfoPtr_BackgroundVideoOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundVideoOpacity");
		Background.NativeFieldInfoPtr_actualBackgroundVideoSeekCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "actualBackgroundVideoSeekCompleted");
		Background.NativeFieldInfoPtr_SeekingUnityBackgroundVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "SeekingUnityBackgroundVideo");
		Background.NativeFieldInfoPtr_BackgroundApplyToMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundApplyToMesh");
		Background.NativeFieldInfoPtr_BackgroundImageAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundImageAsset");
		Background.NativeFieldInfoPtr_BackgroundVideoPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundVideoPath");
		Background.NativeFieldInfoPtr_imageAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "imageAsset");
		Background.NativeFieldInfoPtr_BackgroundWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundWidth");
		Background.NativeFieldInfoPtr_BackgroundHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundHeight");
		Background.NativeFieldInfoPtr_BackgroundSceneWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundSceneWidth");
		Background.NativeFieldInfoPtr_BackgroundSceneHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundSceneHeight");
		Background.NativeFieldInfoPtr_BackgroundMediaAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "BackgroundMediaAspect");
		Background.NativeFieldInfoPtr_animationAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background>.NativeClassPtr, "animationAspect");
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675576);
		Background.NativeMethodInfoPtr_SetBackgroundFrame_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675577);
		Background.NativeMethodInfoPtr_LoadBackgroundImage_Public_IEnumerator_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675578);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675579);
		Background.NativeMethodInfoPtr_LoadBackgroundVideoUnity_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675580);
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675581);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675582);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675583);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675584);
		Background.NativeMethodInfoPtr_Method_Private_Static_set_Void_Background_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675585);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675586);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675587);
		Background.NativeMethodInfoPtr_SeekBackgroundVideoTime_Public_IEnumerator_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675588);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675589);
		Background.NativeMethodInfoPtr_SetBackgroundRendererOpacity_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675590);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675591);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675592);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675593);
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675594);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675595);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675596);
		Background.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675597);
		Background.NativeMethodInfoPtr_ChangeTrackBackgroundImageTo_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675598);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675599);
		Background.NativeMethodInfoPtr_LoadBackgroundVideo_Public_IEnumerator_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675600);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675601);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675602);
		Background.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675603);
		Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675604);
		Background.NativeMethodInfoPtr_SetBackgroundVideoFrame_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675605);
		Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675606);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675607);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675608);
		Background.NativeMethodInfoPtr_Method_Public_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675609);
		Background.NativeMethodInfoPtr_SetBackgroundImageActive_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675610);
		Background.NativeMethodInfoPtr_GetBackgroundVideoTime_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675611);
		Background.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675612);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675613);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675614);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675615);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675616);
		Background.NativeMethodInfoPtr_Method_Private_Static_Void_Background_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675617);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675618);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675619);
		Background.NativeMethodInfoPtr__ctor_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675620);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675621);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675622);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675623);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675624);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675625);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675626);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675627);
		Background.NativeMethodInfoPtr_Method_Public_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675628);
		Background.NativeMethodInfoPtr_SetBackgroundImageFrame_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675629);
		Background.NativeMethodInfoPtr_GetBackgroundVideoLength_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675630);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675631);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675632);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675633);
		Background.NativeMethodInfoPtr_Method_Public_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675634);
		Background.NativeMethodInfoPtr_GetBackgroundVideoFramerate_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675635);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675636);
		Background.NativeMethodInfoPtr_get_Instance_Public_Static_get_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675637);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675638);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675639);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675640);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675641);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675642);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675643);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675644);
		Background.NativeMethodInfoPtr_BackgroundIsVideo_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675645);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675646);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675647);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675648);
		Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675649);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675650);
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675651);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675652);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675653);
		Background.NativeMethodInfoPtr_Method_Public_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675654);
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675655);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675656);
		Background.NativeMethodInfoPtr_Method_Private_Static_Void_Background_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675657);
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675658);
		Background.NativeMethodInfoPtr_ToggleBackground_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675659);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675660);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675661);
		Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675662);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675663);
		Background.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675664);
		Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675665);
		Background.NativeMethodInfoPtr_UnassignBackgroundImage_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675666);
		Background.NativeMethodInfoPtr_Method_Public_Static_Background_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675667);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675668);
		Background.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675669);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675670);
		Background.NativeMethodInfoPtr_SetBackgroundVideoOpacity_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675671);
		Background.NativeMethodInfoPtr_LoadBackground_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675672);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675673);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675674);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675675);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675676);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675677);
		Background.NativeMethodInfoPtr_Method_Public_Void_String_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675678);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675679);
		Background.NativeMethodInfoPtr_GetBackgroundPath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675680);
		Background.NativeMethodInfoPtr_Method_Public_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675681);
		Background.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675682);
		Background.NativeMethodInfoPtr_GetBackgroundVideoFrameLength_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675683);
		Background.NativeMethodInfoPtr_Method_Public_Single_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675684);
		Background.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675685);
		Background.NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background>.NativeClassPtr, 100675686);
	}

	// Token: 0x06004BDB RID: 19419 RVA: 0x000057FC File Offset: 0x000039FC
	public Background(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000E3A RID: 3642
	// (get) Token: 0x06004BDC RID: 19420 RVA: 0x0019C15C File Offset: 0x0019A35C
	// (set) Token: 0x06004BDD RID: 19421 RVA: 0x0019C187 File Offset: 0x0019A387
	public unsafe static Background field_Private_Static_Background_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(Background.NativeFieldInfoPtr_field_Private_Static_Background_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(Background.NativeFieldInfoPtr_field_Private_Static_Background_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E3B RID: 3643
	// (get) Token: 0x06004BDE RID: 19422 RVA: 0x0019C19C File Offset: 0x0019A39C
	// (set) Token: 0x06004BDF RID: 19423 RVA: 0x0019C1C7 File Offset: 0x0019A3C7
	public unsafe static Background field_Private_Static_Background_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(Background.NativeFieldInfoPtr_field_Private_Static_Background_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(Background.NativeFieldInfoPtr_field_Private_Static_Background_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E3C RID: 3644
	// (get) Token: 0x06004BE0 RID: 19424 RVA: 0x0019C1DC File Offset: 0x0019A3DC
	// (set) Token: 0x06004BE1 RID: 19425 RVA: 0x0019C210 File Offset: 0x0019A410
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E3D RID: 3645
	// (get) Token: 0x06004BE2 RID: 19426 RVA: 0x0019C238 File Offset: 0x0019A438
	// (set) Token: 0x06004BE3 RID: 19427 RVA: 0x0019C26C File Offset: 0x0019A46C
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E3E RID: 3646
	// (get) Token: 0x06004BE4 RID: 19428 RVA: 0x0019C294 File Offset: 0x0019A494
	// (set) Token: 0x06004BE5 RID: 19429 RVA: 0x0019C2C8 File Offset: 0x0019A4C8
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E3F RID: 3647
	// (get) Token: 0x06004BE6 RID: 19430 RVA: 0x0019C2F0 File Offset: 0x0019A4F0
	// (set) Token: 0x06004BE7 RID: 19431 RVA: 0x0019C324 File Offset: 0x0019A524
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E40 RID: 3648
	// (get) Token: 0x06004BE8 RID: 19432 RVA: 0x0019C34C File Offset: 0x0019A54C
	// (set) Token: 0x06004BE9 RID: 19433 RVA: 0x0019C380 File Offset: 0x0019A580
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E41 RID: 3649
	// (get) Token: 0x06004BEA RID: 19434 RVA: 0x0019C3A8 File Offset: 0x0019A5A8
	// (set) Token: 0x06004BEB RID: 19435 RVA: 0x0019C3DC File Offset: 0x0019A5DC
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E42 RID: 3650
	// (get) Token: 0x06004BEC RID: 19436 RVA: 0x0019C404 File Offset: 0x0019A604
	// (set) Token: 0x06004BED RID: 19437 RVA: 0x0019C438 File Offset: 0x0019A638
	public unsafe GameObject SettingsCanvas
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_SettingsCanvas);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_SettingsCanvas), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E43 RID: 3651
	// (get) Token: 0x06004BEE RID: 19438 RVA: 0x0019C460 File Offset: 0x0019A660
	// (set) Token: 0x06004BEF RID: 19439 RVA: 0x0019C494 File Offset: 0x0019A694
	public unsafe GameObject BackgroundObject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundObject);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundObject), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E44 RID: 3652
	// (get) Token: 0x06004BF0 RID: 19440 RVA: 0x0019C4BC File Offset: 0x0019A6BC
	// (set) Token: 0x06004BF1 RID: 19441 RVA: 0x0019C4F0 File Offset: 0x0019A6F0
	public unsafe Material BackgroundMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E45 RID: 3653
	// (get) Token: 0x06004BF2 RID: 19442 RVA: 0x0019C518 File Offset: 0x0019A718
	// (set) Token: 0x06004BF3 RID: 19443 RVA: 0x0019C54C File Offset: 0x0019A74C
	public unsafe GameObject BackgroundImage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImage);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImage), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E46 RID: 3654
	// (get) Token: 0x06004BF4 RID: 19444 RVA: 0x0019C574 File Offset: 0x0019A774
	// (set) Token: 0x06004BF5 RID: 19445 RVA: 0x0019C5A8 File Offset: 0x0019A7A8
	public unsafe Material BackgroundImageMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImageMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImageMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E47 RID: 3655
	// (get) Token: 0x06004BF6 RID: 19446 RVA: 0x0019C5D0 File Offset: 0x0019A7D0
	// (set) Token: 0x06004BF7 RID: 19447 RVA: 0x0019C604 File Offset: 0x0019A804
	public unsafe MeshRenderer BackgroundImageRenderer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImageRenderer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImageRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E48 RID: 3656
	// (get) Token: 0x06004BF8 RID: 19448 RVA: 0x0019C62C File Offset: 0x0019A82C
	// (set) Token: 0x06004BF9 RID: 19449 RVA: 0x0019C654 File Offset: 0x0019A854
	public unsafe bool loadingBackgroundVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_loadingBackgroundVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_loadingBackgroundVideo)) = value;
		}
	}

	// Token: 0x17000E49 RID: 3657
	// (get) Token: 0x06004BFA RID: 19450 RVA: 0x0019C678 File Offset: 0x0019A878
	// (set) Token: 0x06004BFB RID: 19451 RVA: 0x0019C6A0 File Offset: 0x0019A8A0
	public unsafe bool BackgroundLoaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundLoaded);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundLoaded)) = value;
		}
	}

	// Token: 0x17000E4A RID: 3658
	// (get) Token: 0x06004BFC RID: 19452 RVA: 0x0019C6C4 File Offset: 0x0019A8C4
	// (set) Token: 0x06004BFD RID: 19453 RVA: 0x0019C6EC File Offset: 0x0019A8EC
	public unsafe bool videoLoadFailed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_videoLoadFailed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_videoLoadFailed)) = value;
		}
	}

	// Token: 0x17000E4B RID: 3659
	// (get) Token: 0x06004BFE RID: 19454 RVA: 0x0019C710 File Offset: 0x0019A910
	// (set) Token: 0x06004BFF RID: 19455 RVA: 0x0019C744 File Offset: 0x0019A944
	public unsafe GameObject BackgroundVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideo);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideo), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E4C RID: 3660
	// (get) Token: 0x06004C00 RID: 19456 RVA: 0x0019C76C File Offset: 0x0019A96C
	// (set) Token: 0x06004C01 RID: 19457 RVA: 0x0019C7A0 File Offset: 0x0019A9A0
	public unsafe VideoPlayer BackgroundPlayer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundPlayer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E4D RID: 3661
	// (get) Token: 0x06004C02 RID: 19458 RVA: 0x0019C7C8 File Offset: 0x0019A9C8
	// (set) Token: 0x06004C03 RID: 19459 RVA: 0x0019C7FC File Offset: 0x0019A9FC
	public unsafe MeshRenderer BackgroundVideoRenderer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideoRenderer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideoRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E4E RID: 3662
	// (get) Token: 0x06004C04 RID: 19460 RVA: 0x0019C824 File Offset: 0x0019AA24
	// (set) Token: 0x06004C05 RID: 19461 RVA: 0x0019C858 File Offset: 0x0019AA58
	public unsafe MediaPlayer BackgroundMediaPlayer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundMediaPlayer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundMediaPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E4F RID: 3663
	// (get) Token: 0x06004C06 RID: 19462 RVA: 0x0019C880 File Offset: 0x0019AA80
	// (set) Token: 0x06004C07 RID: 19463 RVA: 0x0019C8A8 File Offset: 0x0019AAA8
	public unsafe int backgroundVideoFrame
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_backgroundVideoFrame);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_backgroundVideoFrame)) = value;
		}
	}

	// Token: 0x17000E50 RID: 3664
	// (get) Token: 0x06004C08 RID: 19464 RVA: 0x0019C8CC File Offset: 0x0019AACC
	// (set) Token: 0x06004C09 RID: 19465 RVA: 0x0019C8F4 File Offset: 0x0019AAF4
	public unsafe int backgroundVideoSeekFrame
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_backgroundVideoSeekFrame);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_backgroundVideoSeekFrame)) = value;
		}
	}

	// Token: 0x17000E51 RID: 3665
	// (get) Token: 0x06004C0A RID: 19466 RVA: 0x0019C918 File Offset: 0x0019AB18
	// (set) Token: 0x06004C0B RID: 19467 RVA: 0x0019C940 File Offset: 0x0019AB40
	public unsafe bool videoPreparedForStart
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_videoPreparedForStart);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_videoPreparedForStart)) = value;
		}
	}

	// Token: 0x17000E52 RID: 3666
	// (get) Token: 0x06004C0C RID: 19468 RVA: 0x0019C964 File Offset: 0x0019AB64
	// (set) Token: 0x06004C0D RID: 19469 RVA: 0x0019C98C File Offset: 0x0019AB8C
	public unsafe float BackgroundVideoOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideoOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideoOpacity)) = value;
		}
	}

	// Token: 0x17000E53 RID: 3667
	// (get) Token: 0x06004C0E RID: 19470 RVA: 0x0019C9B0 File Offset: 0x0019ABB0
	// (set) Token: 0x06004C0F RID: 19471 RVA: 0x0019C9D8 File Offset: 0x0019ABD8
	public unsafe bool actualBackgroundVideoSeekCompleted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_actualBackgroundVideoSeekCompleted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_actualBackgroundVideoSeekCompleted)) = value;
		}
	}

	// Token: 0x17000E54 RID: 3668
	// (get) Token: 0x06004C10 RID: 19472 RVA: 0x0019C9FC File Offset: 0x0019ABFC
	// (set) Token: 0x06004C11 RID: 19473 RVA: 0x0019CA24 File Offset: 0x0019AC24
	public unsafe bool SeekingUnityBackgroundVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_SeekingUnityBackgroundVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_SeekingUnityBackgroundVideo)) = value;
		}
	}

	// Token: 0x17000E55 RID: 3669
	// (get) Token: 0x06004C12 RID: 19474 RVA: 0x0019CA48 File Offset: 0x0019AC48
	// (set) Token: 0x06004C13 RID: 19475 RVA: 0x0019CA7C File Offset: 0x0019AC7C
	public unsafe ApplyToMesh BackgroundApplyToMesh
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundApplyToMesh);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ApplyToMesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundApplyToMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E56 RID: 3670
	// (get) Token: 0x06004C14 RID: 19476 RVA: 0x0019CAA4 File Offset: 0x0019ACA4
	// (set) Token: 0x06004C15 RID: 19477 RVA: 0x0019CAD8 File Offset: 0x0019ACD8
	public unsafe TextAsset BackgroundImageAsset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImageAsset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundImageAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E57 RID: 3671
	// (get) Token: 0x06004C16 RID: 19478 RVA: 0x0019CB00 File Offset: 0x0019AD00
	// (set) Token: 0x06004C17 RID: 19479 RVA: 0x0019CB29 File Offset: 0x0019AD29
	public unsafe string BackgroundVideoPath
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideoPath);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundVideoPath), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000E58 RID: 3672
	// (get) Token: 0x06004C18 RID: 19480 RVA: 0x0019CB50 File Offset: 0x0019AD50
	// (set) Token: 0x06004C19 RID: 19481 RVA: 0x0019CB84 File Offset: 0x0019AD84
	public unsafe TextAsset imageAsset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_imageAsset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_imageAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E59 RID: 3673
	// (get) Token: 0x06004C1A RID: 19482 RVA: 0x0019CBAC File Offset: 0x0019ADAC
	// (set) Token: 0x06004C1B RID: 19483 RVA: 0x0019CBD4 File Offset: 0x0019ADD4
	public unsafe float BackgroundWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundWidth)) = value;
		}
	}

	// Token: 0x17000E5A RID: 3674
	// (get) Token: 0x06004C1C RID: 19484 RVA: 0x0019CBF8 File Offset: 0x0019ADF8
	// (set) Token: 0x06004C1D RID: 19485 RVA: 0x0019CC20 File Offset: 0x0019AE20
	public unsafe float BackgroundHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundHeight)) = value;
		}
	}

	// Token: 0x17000E5B RID: 3675
	// (get) Token: 0x06004C1E RID: 19486 RVA: 0x0019CC44 File Offset: 0x0019AE44
	// (set) Token: 0x06004C1F RID: 19487 RVA: 0x0019CC6C File Offset: 0x0019AE6C
	public unsafe float BackgroundSceneWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundSceneWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundSceneWidth)) = value;
		}
	}

	// Token: 0x17000E5C RID: 3676
	// (get) Token: 0x06004C20 RID: 19488 RVA: 0x0019CC90 File Offset: 0x0019AE90
	// (set) Token: 0x06004C21 RID: 19489 RVA: 0x0019CCB8 File Offset: 0x0019AEB8
	public unsafe float BackgroundSceneHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundSceneHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundSceneHeight)) = value;
		}
	}

	// Token: 0x17000E5D RID: 3677
	// (get) Token: 0x06004C22 RID: 19490 RVA: 0x0019CCDC File Offset: 0x0019AEDC
	// (set) Token: 0x06004C23 RID: 19491 RVA: 0x0019CD04 File Offset: 0x0019AF04
	public unsafe float BackgroundMediaAspect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundMediaAspect);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_BackgroundMediaAspect)) = value;
		}
	}

	// Token: 0x17000E5E RID: 3678
	// (get) Token: 0x06004C24 RID: 19492 RVA: 0x0019CD28 File Offset: 0x0019AF28
	// (set) Token: 0x06004C25 RID: 19493 RVA: 0x0019CD50 File Offset: 0x0019AF50
	public unsafe float animationAspect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_animationAspect);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.NativeFieldInfoPtr_animationAspect)) = value;
		}
	}

	// Token: 0x04003DE7 RID: 15847
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Background_0;

	// Token: 0x04003DE8 RID: 15848
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Background_1;

	// Token: 0x04003DE9 RID: 15849
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x04003DEA RID: 15850
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04003DEB RID: 15851
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x04003DEC RID: 15852
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x04003DED RID: 15853
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x04003DEE RID: 15854
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x04003DEF RID: 15855
	private static readonly IntPtr NativeFieldInfoPtr_SettingsCanvas;

	// Token: 0x04003DF0 RID: 15856
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundObject;

	// Token: 0x04003DF1 RID: 15857
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundMaterial;

	// Token: 0x04003DF2 RID: 15858
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImage;

	// Token: 0x04003DF3 RID: 15859
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageMaterial;

	// Token: 0x04003DF4 RID: 15860
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageRenderer;

	// Token: 0x04003DF5 RID: 15861
	private static readonly IntPtr NativeFieldInfoPtr_loadingBackgroundVideo;

	// Token: 0x04003DF6 RID: 15862
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundLoaded;

	// Token: 0x04003DF7 RID: 15863
	private static readonly IntPtr NativeFieldInfoPtr_videoLoadFailed;

	// Token: 0x04003DF8 RID: 15864
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundVideo;

	// Token: 0x04003DF9 RID: 15865
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundPlayer;

	// Token: 0x04003DFA RID: 15866
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundVideoRenderer;

	// Token: 0x04003DFB RID: 15867
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundMediaPlayer;

	// Token: 0x04003DFC RID: 15868
	private static readonly IntPtr NativeFieldInfoPtr_backgroundVideoFrame;

	// Token: 0x04003DFD RID: 15869
	private static readonly IntPtr NativeFieldInfoPtr_backgroundVideoSeekFrame;

	// Token: 0x04003DFE RID: 15870
	private static readonly IntPtr NativeFieldInfoPtr_videoPreparedForStart;

	// Token: 0x04003DFF RID: 15871
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundVideoOpacity;

	// Token: 0x04003E00 RID: 15872
	private static readonly IntPtr NativeFieldInfoPtr_actualBackgroundVideoSeekCompleted;

	// Token: 0x04003E01 RID: 15873
	private static readonly IntPtr NativeFieldInfoPtr_SeekingUnityBackgroundVideo;

	// Token: 0x04003E02 RID: 15874
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundApplyToMesh;

	// Token: 0x04003E03 RID: 15875
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageAsset;

	// Token: 0x04003E04 RID: 15876
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundVideoPath;

	// Token: 0x04003E05 RID: 15877
	private static readonly IntPtr NativeFieldInfoPtr_imageAsset;

	// Token: 0x04003E06 RID: 15878
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundWidth;

	// Token: 0x04003E07 RID: 15879
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundHeight;

	// Token: 0x04003E08 RID: 15880
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundSceneWidth;

	// Token: 0x04003E09 RID: 15881
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundSceneHeight;

	// Token: 0x04003E0A RID: 15882
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundMediaAspect;

	// Token: 0x04003E0B RID: 15883
	private static readonly IntPtr NativeFieldInfoPtr_animationAspect;

	// Token: 0x04003E0C RID: 15884
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

	// Token: 0x04003E0D RID: 15885
	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundFrame_Public_Void_1;

	// Token: 0x04003E0E RID: 15886
	private static readonly IntPtr NativeMethodInfoPtr_LoadBackgroundImage_Public_IEnumerator_String_0;

	// Token: 0x04003E0F RID: 15887
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04003E10 RID: 15888
	private static readonly IntPtr NativeMethodInfoPtr_LoadBackgroundVideoUnity_Public_IEnumerator_0;

	// Token: 0x04003E11 RID: 15889
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_1;

	// Token: 0x04003E12 RID: 15890
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_0;

	// Token: 0x04003E13 RID: 15891
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

	// Token: 0x04003E14 RID: 15892
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04003E15 RID: 15893
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_Background_PDM_0;

	// Token: 0x04003E16 RID: 15894
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x04003E17 RID: 15895
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_1;

	// Token: 0x04003E18 RID: 15896
	private static readonly IntPtr NativeMethodInfoPtr_SeekBackgroundVideoTime_Public_IEnumerator_Int32_Boolean_0;

	// Token: 0x04003E19 RID: 15897
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04003E1A RID: 15898
	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundRendererOpacity_Public_Void_Single_0;

	// Token: 0x04003E1B RID: 15899
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04003E1C RID: 15900
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

	// Token: 0x04003E1D RID: 15901
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_2;

	// Token: 0x04003E1E RID: 15902
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_2;

	// Token: 0x04003E1F RID: 15903
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_3;

	// Token: 0x04003E20 RID: 15904
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x04003E21 RID: 15905
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04003E22 RID: 15906
	private static readonly IntPtr NativeMethodInfoPtr_ChangeTrackBackgroundImageTo_Public_Void_String_0;

	// Token: 0x04003E23 RID: 15907
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

	// Token: 0x04003E24 RID: 15908
	private static readonly IntPtr NativeMethodInfoPtr_LoadBackgroundVideo_Public_IEnumerator_String_0;

	// Token: 0x04003E25 RID: 15909
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_4;

	// Token: 0x04003E26 RID: 15910
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

	// Token: 0x04003E27 RID: 15911
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04003E28 RID: 15912
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_0;

	// Token: 0x04003E29 RID: 15913
	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundVideoFrame_Public_Void_1;

	// Token: 0x04003E2A RID: 15914
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_1;

	// Token: 0x04003E2B RID: 15915
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

	// Token: 0x04003E2C RID: 15916
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04003E2D RID: 15917
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_0;

	// Token: 0x04003E2E RID: 15918
	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundImageActive_Public_Void_1;

	// Token: 0x04003E2F RID: 15919
	private static readonly IntPtr NativeMethodInfoPtr_GetBackgroundVideoTime_Public_Single_0;

	// Token: 0x04003E30 RID: 15920
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x04003E31 RID: 15921
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

	// Token: 0x04003E32 RID: 15922
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_5;

	// Token: 0x04003E33 RID: 15923
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

	// Token: 0x04003E34 RID: 15924
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04003E35 RID: 15925
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Background_PDM_0;

	// Token: 0x04003E36 RID: 15926
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2;

	// Token: 0x04003E37 RID: 15927
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_6;

	// Token: 0x04003E38 RID: 15928
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_1;

	// Token: 0x04003E39 RID: 15929
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_0;

	// Token: 0x04003E3A RID: 15930
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x04003E3B RID: 15931
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x04003E3C RID: 15932
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x04003E3D RID: 15933
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4;

	// Token: 0x04003E3E RID: 15934
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x04003E3F RID: 15935
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x04003E40 RID: 15936
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_1;

	// Token: 0x04003E41 RID: 15937
	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundImageFrame_Public_Void_1;

	// Token: 0x04003E42 RID: 15938
	private static readonly IntPtr NativeMethodInfoPtr_GetBackgroundVideoLength_Public_Single_0;

	// Token: 0x04003E43 RID: 15939
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x04003E44 RID: 15940
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

	// Token: 0x04003E45 RID: 15941
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

	// Token: 0x04003E46 RID: 15942
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_2;

	// Token: 0x04003E47 RID: 15943
	private static readonly IntPtr NativeMethodInfoPtr_GetBackgroundVideoFramerate_Public_Single_0;

	// Token: 0x04003E48 RID: 15944
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x04003E49 RID: 15945
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_Background_0;

	// Token: 0x04003E4A RID: 15946
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

	// Token: 0x04003E4B RID: 15947
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x04003E4C RID: 15948
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

	// Token: 0x04003E4D RID: 15949
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_7;

	// Token: 0x04003E4E RID: 15950
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5;

	// Token: 0x04003E4F RID: 15951
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_6;

	// Token: 0x04003E50 RID: 15952
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_7;

	// Token: 0x04003E51 RID: 15953
	private static readonly IntPtr NativeMethodInfoPtr_BackgroundIsVideo_Public_Boolean_0;

	// Token: 0x04003E52 RID: 15954
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_8;

	// Token: 0x04003E53 RID: 15955
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3;

	// Token: 0x04003E54 RID: 15956
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

	// Token: 0x04003E55 RID: 15957
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_2;

	// Token: 0x04003E56 RID: 15958
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4;

	// Token: 0x04003E57 RID: 15959
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_3;

	// Token: 0x04003E58 RID: 15960
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_8;

	// Token: 0x04003E59 RID: 15961
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

	// Token: 0x04003E5A RID: 15962
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_3;

	// Token: 0x04003E5B RID: 15963
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_4;

	// Token: 0x04003E5C RID: 15964
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_9;

	// Token: 0x04003E5D RID: 15965
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_Background_PDM_1;

	// Token: 0x04003E5E RID: 15966
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_5;

	// Token: 0x04003E5F RID: 15967
	private static readonly IntPtr NativeMethodInfoPtr_ToggleBackground_Public_Void_1;

	// Token: 0x04003E60 RID: 15968
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

	// Token: 0x04003E61 RID: 15969
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_1;

	// Token: 0x04003E62 RID: 15970
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_3;

	// Token: 0x04003E63 RID: 15971
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Int32_Boolean_PDM_2;

	// Token: 0x04003E64 RID: 15972
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04003E65 RID: 15973
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_4;

	// Token: 0x04003E66 RID: 15974
	private static readonly IntPtr NativeMethodInfoPtr_UnassignBackgroundImage_Public_Void_1;

	// Token: 0x04003E67 RID: 15975
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Background_PDM_0;

	// Token: 0x04003E68 RID: 15976
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6;

	// Token: 0x04003E69 RID: 15977
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04003E6A RID: 15978
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_7;

	// Token: 0x04003E6B RID: 15979
	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundVideoOpacity_Public_Void_Single_0;

	// Token: 0x04003E6C RID: 15980
	private static readonly IntPtr NativeMethodInfoPtr_LoadBackground_Public_IEnumerator_0;

	// Token: 0x04003E6D RID: 15981
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_9;

	// Token: 0x04003E6E RID: 15982
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_10;

	// Token: 0x04003E6F RID: 15983
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

	// Token: 0x04003E70 RID: 15984
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

	// Token: 0x04003E71 RID: 15985
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_8;

	// Token: 0x04003E72 RID: 15986
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_6;

	// Token: 0x04003E73 RID: 15987
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_11;

	// Token: 0x04003E74 RID: 15988
	private static readonly IntPtr NativeMethodInfoPtr_GetBackgroundPath_Public_String_0;

	// Token: 0x04003E75 RID: 15989
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_5;

	// Token: 0x04003E76 RID: 15990
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_9;

	// Token: 0x04003E77 RID: 15991
	private static readonly IntPtr NativeMethodInfoPtr_GetBackgroundVideoFrameLength_Public_Single_0;

	// Token: 0x04003E78 RID: 15992
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_12;

	// Token: 0x04003E79 RID: 15993
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

	// Token: 0x04003E7A RID: 15994
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_String_PDM_10;

	// Token: 0x020001A5 RID: 421
	[ObfuscatedName("Background/HCIKDGGIKMA")]
	public sealed class ObjectNPrivateSealedBaInloUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C26 RID: 19494 RVA: 0x0019CD74 File Offset: 0x0019AF74
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C27 RID: 19495 RVA: 0x0019CDC4 File Offset: 0x0019AFC4
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C28 RID: 19496 RVA: 0x0019CE14 File Offset: 0x0019B014
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C29 RID: 19497 RVA: 0x0019CE64 File Offset: 0x0019B064
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedBaInloUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C2A RID: 19498 RVA: 0x0019CEB0 File Offset: 0x0019B0B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176078, XrefRangeEnd = 176079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C2B RID: 19499 RVA: 0x0019CF00 File Offset: 0x0019B100
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C2C RID: 19500 RVA: 0x0019CF50 File Offset: 0x0019B150
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C2D RID: 19501 RVA: 0x0019CFA0 File Offset: 0x0019B1A0
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C2E RID: 19502 RVA: 0x0019CFF0 File Offset: 0x0019B1F0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedBaInloUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "HCIKDGGIKMA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedBaInloUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedBaInloUnique.NativeFieldInfoPtr_localSeekRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, "localSeekRequest");
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675687);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675688);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675689);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675690);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675691);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675692);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675693);
			Background.ObjectNPrivateSealedBaInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaInloUnique>.NativeClassPtr, 100675694);
		}

		// Token: 0x06004C2F RID: 19503 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedBaInloUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06004C30 RID: 19504 RVA: 0x0019D0E4 File Offset: 0x0019B2E4
		// (set) Token: 0x06004C31 RID: 19505 RVA: 0x0019D118 File Offset: 0x0019B318
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaInloUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaInloUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06004C32 RID: 19506 RVA: 0x0019D140 File Offset: 0x0019B340
		// (set) Token: 0x06004C33 RID: 19507 RVA: 0x0019D168 File Offset: 0x0019B368
		public unsafe int localSeekRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaInloUnique.NativeFieldInfoPtr_localSeekRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaInloUnique.NativeFieldInfoPtr_localSeekRequest)) = value;
			}
		}

		// Token: 0x04003E7B RID: 15995
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003E7C RID: 15996
		private static readonly IntPtr NativeFieldInfoPtr_localSeekRequest;

		// Token: 0x04003E7D RID: 15997
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04003E7E RID: 15998
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;

		// Token: 0x04003E7F RID: 15999
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_2;

		// Token: 0x04003E80 RID: 16000
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003E81 RID: 16001
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_3;

		// Token: 0x04003E82 RID: 16002
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_4;

		// Token: 0x04003E83 RID: 16003
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_5;

		// Token: 0x04003E84 RID: 16004
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_6;
	}

	// Token: 0x020001A6 RID: 422
	[ObfuscatedName("Background/GBOEGNFEHNE")]
	public sealed class ObjectNPrivateSealedSitiObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C34 RID: 19508 RVA: 0x0019D18C File Offset: 0x0019B38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176079, XrefRangeEnd = 176080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedSitiObUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C35 RID: 19509 RVA: 0x0019D1DC File Offset: 0x0019B3DC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedSitiObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C36 RID: 19510 RVA: 0x0019D228 File Offset: 0x0019B428
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "GBOEGNFEHNE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedSitiObUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr, "timeWaitStarted");
			Background.ObjectNPrivateSealedSitiObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr, "CS$<>8__locals1");
			Background.ObjectNPrivateSealedSitiObUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr, 100675695);
			Background.ObjectNPrivateSealedSitiObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedSitiObUnique>.NativeClassPtr, 100675696);
		}

		// Token: 0x06004C37 RID: 19511 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06004C38 RID: 19512 RVA: 0x0019D2A4 File Offset: 0x0019B4A4
		// (set) Token: 0x06004C39 RID: 19513 RVA: 0x0019D2CC File Offset: 0x0019B4CC
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedSitiObUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedSitiObUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06004C3A RID: 19514 RVA: 0x0019D2F0 File Offset: 0x0019B4F0
		// (set) Token: 0x06004C3B RID: 19515 RVA: 0x0019D324 File Offset: 0x0019B524
		public unsafe Background.ObjectNPrivateSealedBaInloUnique field_Public_ObjectNPrivateSealedBaInloUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedSitiObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background.ObjectNPrivateSealedBaInloUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedSitiObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E85 RID: 16005
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04003E86 RID: 16006
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0;

		// Token: 0x04003E87 RID: 16007
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04003E88 RID: 16008
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x020001A7 RID: 423
	[ObfuscatedName("Background/HGICIEBMJOB")]
	public sealed class ObjectNPrivateSealedInAVBaInObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C3C RID: 19516 RVA: 0x0019D34C File Offset: 0x0019B54C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176080, XrefRangeEnd = 176083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C3D RID: 19517 RVA: 0x0019D39C File Offset: 0x0019B59C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedInAVBaInObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C3E RID: 19518 RVA: 0x0019D3E8 File Offset: 0x0019B5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176083, XrefRangeEnd = 176084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x0019D438 File Offset: 0x0019B638
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedInAVBaInObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "HGICIEBMJOB");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_AVProBackgroundFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr, "AVProBackgroundFrameCount");
			Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_BackgroundPreviousTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr, "BackgroundPreviousTexture");
			Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr, "CS$<>8__locals2");
			Background.ObjectNPrivateSealedInAVBaInObUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr, 100675697);
			Background.ObjectNPrivateSealedInAVBaInObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr, 100675698);
			Background.ObjectNPrivateSealedInAVBaInObUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedInAVBaInObUnique>.NativeClassPtr, 100675699);
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedInAVBaInObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06004C41 RID: 19521 RVA: 0x0019D4DC File Offset: 0x0019B6DC
		// (set) Token: 0x06004C42 RID: 19522 RVA: 0x0019D504 File Offset: 0x0019B704
		public unsafe int AVProBackgroundFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_AVProBackgroundFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_AVProBackgroundFrameCount)) = value;
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06004C43 RID: 19523 RVA: 0x0019D528 File Offset: 0x0019B728
		// (set) Token: 0x06004C44 RID: 19524 RVA: 0x0019D550 File Offset: 0x0019B750
		public unsafe IntPtr BackgroundPreviousTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_BackgroundPreviousTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_BackgroundPreviousTexture)) = value;
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06004C45 RID: 19525 RVA: 0x0019D574 File Offset: 0x0019B774
		// (set) Token: 0x06004C46 RID: 19526 RVA: 0x0019D5A8 File Offset: 0x0019B7A8
		public unsafe Background.ObjectNPrivateSealedBaInloUnique field_Public_ObjectNPrivateSealedBaInloUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background.ObjectNPrivateSealedBaInloUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedInAVBaInObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E89 RID: 16009
		private static readonly IntPtr NativeFieldInfoPtr_AVProBackgroundFrameCount;

		// Token: 0x04003E8A RID: 16010
		private static readonly IntPtr NativeFieldInfoPtr_BackgroundPreviousTexture;

		// Token: 0x04003E8B RID: 16011
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedBaInloUnique_0;

		// Token: 0x04003E8C RID: 16012
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04003E8D RID: 16013
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003E8E RID: 16014
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;
	}

	// Token: 0x020001A8 RID: 424
	[ObfuscatedName("Background/OOAHEOMIIMB")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C47 RID: 19527 RVA: 0x0019D5D0 File Offset: 0x0019B7D0
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C48 RID: 19528 RVA: 0x0019D630 File Offset: 0x0019B830
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C49 RID: 19529 RVA: 0x0019D674 File Offset: 0x0019B874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176084, XrefRangeEnd = 176285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06004C4A RID: 19530 RVA: 0x0019D6C4 File Offset: 0x0019B8C4
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x0019D71C File Offset: 0x0019B91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176285, XrefRangeEnd = 176296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06004C4C RID: 19532 RVA: 0x0019D760 File Offset: 0x0019B960
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C4D RID: 19533 RVA: 0x0019D7B8 File Offset: 0x0019B9B8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "OOAHEOMIIMB");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<>1__state");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<>2__current");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<>8__1");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_videoSeekFrameBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "videoSeekFrameBuffer");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<>8__2");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_forcePlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "forcePlay");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<>8__3");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__SkipToEnd_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<SkipToEnd>5__2");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__frame_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<frame>5__3");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__BackgroundPlayerTimeSet_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<BackgroundPlayerTimeSet>5__4");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__playVideo_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, "<playVideo>5__5");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, 100675700);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, 100675701);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, 100675702);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, 100675703);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, 100675704);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique>.NativeClassPtr, 100675705);
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06004C4F RID: 19535 RVA: 0x0019D94C File Offset: 0x0019BB4C
		// (set) Token: 0x06004C50 RID: 19536 RVA: 0x0019D974 File Offset: 0x0019BB74
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06004C51 RID: 19537 RVA: 0x0019D998 File Offset: 0x0019BB98
		// (set) Token: 0x06004C52 RID: 19538 RVA: 0x0019D9CC File Offset: 0x0019BBCC
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06004C53 RID: 19539 RVA: 0x0019D9F4 File Offset: 0x0019BBF4
		// (set) Token: 0x06004C54 RID: 19540 RVA: 0x0019DA28 File Offset: 0x0019BC28
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06004C55 RID: 19541 RVA: 0x0019DA50 File Offset: 0x0019BC50
		// (set) Token: 0x06004C56 RID: 19542 RVA: 0x0019DA84 File Offset: 0x0019BC84
		public unsafe Background.ObjectNPrivateSealedSitiObUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background.ObjectNPrivateSealedSitiObUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06004C57 RID: 19543 RVA: 0x0019DAAC File Offset: 0x0019BCAC
		// (set) Token: 0x06004C58 RID: 19544 RVA: 0x0019DAD4 File Offset: 0x0019BCD4
		public unsafe int videoSeekFrameBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_videoSeekFrameBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_videoSeekFrameBuffer)) = value;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06004C59 RID: 19545 RVA: 0x0019DAF8 File Offset: 0x0019BCF8
		// (set) Token: 0x06004C5A RID: 19546 RVA: 0x0019DB2C File Offset: 0x0019BD2C
		public unsafe Background.ObjectNPrivateSealedBaInloUnique __8__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background.ObjectNPrivateSealedBaInloUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06004C5B RID: 19547 RVA: 0x0019DB54 File Offset: 0x0019BD54
		// (set) Token: 0x06004C5C RID: 19548 RVA: 0x0019DB7C File Offset: 0x0019BD7C
		public unsafe bool forcePlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_forcePlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr_forcePlay)) = value;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06004C5D RID: 19549 RVA: 0x0019DBA0 File Offset: 0x0019BDA0
		// (set) Token: 0x06004C5E RID: 19550 RVA: 0x0019DBD4 File Offset: 0x0019BDD4
		public unsafe Background.ObjectNPrivateSealedInAVBaInObUnique __8__3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background.ObjectNPrivateSealedInAVBaInObUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr___8__3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06004C5F RID: 19551 RVA: 0x0019DBFC File Offset: 0x0019BDFC
		// (set) Token: 0x06004C60 RID: 19552 RVA: 0x0019DC24 File Offset: 0x0019BE24
		public unsafe bool _SkipToEnd_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__SkipToEnd_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__SkipToEnd_5__2)) = value;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x0019DC48 File Offset: 0x0019BE48
		// (set) Token: 0x06004C62 RID: 19554 RVA: 0x0019DC70 File Offset: 0x0019BE70
		public unsafe int _frame_5__3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__frame_5__3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__frame_5__3)) = value;
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06004C63 RID: 19555 RVA: 0x0019DC94 File Offset: 0x0019BE94
		// (set) Token: 0x06004C64 RID: 19556 RVA: 0x0019DCBC File Offset: 0x0019BEBC
		public unsafe double _BackgroundPlayerTimeSet_5__4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__BackgroundPlayerTimeSet_5__4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__BackgroundPlayerTimeSet_5__4)) = value;
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06004C65 RID: 19557 RVA: 0x0019DCE0 File Offset: 0x0019BEE0
		// (set) Token: 0x06004C66 RID: 19558 RVA: 0x0019DD08 File Offset: 0x0019BF08
		public unsafe bool _playVideo_5__5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__playVideo_5__5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaviObInBofoDoObUnique.NativeFieldInfoPtr__playVideo_5__5)) = value;
			}
		}

		// Token: 0x04003E8F RID: 16015
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003E90 RID: 16016
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003E91 RID: 16017
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003E92 RID: 16018
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04003E93 RID: 16019
		private static readonly IntPtr NativeFieldInfoPtr_videoSeekFrameBuffer;

		// Token: 0x04003E94 RID: 16020
		private static readonly IntPtr NativeFieldInfoPtr___8__2;

		// Token: 0x04003E95 RID: 16021
		private static readonly IntPtr NativeFieldInfoPtr_forcePlay;

		// Token: 0x04003E96 RID: 16022
		private static readonly IntPtr NativeFieldInfoPtr___8__3;

		// Token: 0x04003E97 RID: 16023
		private static readonly IntPtr NativeFieldInfoPtr__SkipToEnd_5__2;

		// Token: 0x04003E98 RID: 16024
		private static readonly IntPtr NativeFieldInfoPtr__frame_5__3;

		// Token: 0x04003E99 RID: 16025
		private static readonly IntPtr NativeFieldInfoPtr__BackgroundPlayerTimeSet_5__4;

		// Token: 0x04003E9A RID: 16026
		private static readonly IntPtr NativeFieldInfoPtr__playVideo_5__5;

		// Token: 0x04003E9B RID: 16027
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04003E9C RID: 16028
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003E9D RID: 16029
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003E9E RID: 16030
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003E9F RID: 16031
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EA0 RID: 16032
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020001A9 RID: 425
	[ObfuscatedName("Background/NNBFILIAOGE")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C67 RID: 19559 RVA: 0x0019DD2C File Offset: 0x0019BF2C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C68 RID: 19560 RVA: 0x0019DD8C File Offset: 0x0019BF8C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C69 RID: 19561 RVA: 0x0019DDD0 File Offset: 0x0019BFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176296, XrefRangeEnd = 176337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06004C6A RID: 19562 RVA: 0x0019DE20 File Offset: 0x0019C020
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C6B RID: 19563 RVA: 0x0019DE78 File Offset: 0x0019C078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176337, XrefRangeEnd = 176343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06004C6C RID: 19564 RVA: 0x0019DEBC File Offset: 0x0019C0BC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C6D RID: 19565 RVA: 0x0019DF14 File Offset: 0x0019C114
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "NNBFILIAOGE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, "<>1__state");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, "<>2__current");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, 100675706);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, 100675707);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, 100675708);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, 100675709);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, 100675710);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique>.NativeClassPtr, 100675711);
		}

		// Token: 0x06004C6E RID: 19566 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06004C6F RID: 19567 RVA: 0x0019DFF4 File Offset: 0x0019C1F4
		// (set) Token: 0x06004C70 RID: 19568 RVA: 0x0019E01C File Offset: 0x0019C21C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06004C71 RID: 19569 RVA: 0x0019E040 File Offset: 0x0019C240
		// (set) Token: 0x06004C72 RID: 19570 RVA: 0x0019E074 File Offset: 0x0019C274
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06004C73 RID: 19571 RVA: 0x0019E09C File Offset: 0x0019C29C
		// (set) Token: 0x06004C74 RID: 19572 RVA: 0x0019E0D0 File Offset: 0x0019C2D0
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003EA1 RID: 16033
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003EA2 RID: 16034
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003EA3 RID: 16035
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003EA4 RID: 16036
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04003EA5 RID: 16037
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EA6 RID: 16038
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003EA7 RID: 16039
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003EA8 RID: 16040
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EA9 RID: 16041
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020001AA RID: 426
	[ObfuscatedName("Background/BMMGDFBIDOC")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C75 RID: 19573 RVA: 0x0019E0F8 File Offset: 0x0019C2F8
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x0019E158 File Offset: 0x0019C358
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C77 RID: 19575 RVA: 0x0019E19C File Offset: 0x0019C39C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176343, XrefRangeEnd = 176350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06004C78 RID: 19576 RVA: 0x0019E1EC File Offset: 0x0019C3EC
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C79 RID: 19577 RVA: 0x0019E244 File Offset: 0x0019C444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176350, XrefRangeEnd = 176356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06004C7A RID: 19578 RVA: 0x0019E288 File Offset: 0x0019C488
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x0019E2E0 File Offset: 0x0019C4E0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "BMMGDFBIDOC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, "<>1__state");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, "<>2__current");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_BackgroundPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, "BackgroundPath");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, 100675712);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, 100675713);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, 100675714);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, 100675715);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, 100675716);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique>.NativeClassPtr, 100675717);
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06004C7D RID: 19581 RVA: 0x0019E3D4 File Offset: 0x0019C5D4
		// (set) Token: 0x06004C7E RID: 19582 RVA: 0x0019E3FC File Offset: 0x0019C5FC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06004C7F RID: 19583 RVA: 0x0019E420 File Offset: 0x0019C620
		// (set) Token: 0x06004C80 RID: 19584 RVA: 0x0019E454 File Offset: 0x0019C654
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06004C81 RID: 19585 RVA: 0x0019E47C File Offset: 0x0019C67C
		// (set) Token: 0x06004C82 RID: 19586 RVA: 0x0019E4B0 File Offset: 0x0019C6B0
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06004C83 RID: 19587 RVA: 0x0019E4D8 File Offset: 0x0019C6D8
		// (set) Token: 0x06004C84 RID: 19588 RVA: 0x0019E501 File Offset: 0x0019C701
		public unsafe string BackgroundPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_BackgroundPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaStBaObObUnique.NativeFieldInfoPtr_BackgroundPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003EAA RID: 16042
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003EAB RID: 16043
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003EAC RID: 16044
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003EAD RID: 16045
		private static readonly IntPtr NativeFieldInfoPtr_BackgroundPath;

		// Token: 0x04003EAE RID: 16046
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04003EAF RID: 16047
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EB0 RID: 16048
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003EB1 RID: 16049
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003EB2 RID: 16050
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EB3 RID: 16051
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020001AB RID: 427
	[ObfuscatedName("Background/OBHLPFEIJLP")]
	public sealed class ObjectNPrivateSealedBaSiLoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C85 RID: 19589 RVA: 0x0019E528 File Offset: 0x0019C728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176356, XrefRangeEnd = 176357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaSiLoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C86 RID: 19590 RVA: 0x0019E578 File Offset: 0x0019C778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176357, XrefRangeEnd = 176362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaSiLoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C87 RID: 19591 RVA: 0x0019E5C8 File Offset: 0x0019C7C8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedBaSiLoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedBaSiLoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C88 RID: 19592 RVA: 0x0019E614 File Offset: 0x0019C814
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedBaSiLoUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "OBHLPFEIJLP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedBaSiLoUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedBaSiLoUnique.NativeFieldInfoPtr_LocalBackgroundLoadRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr, "LocalBackgroundLoadRequest");
			Background.ObjectNPrivateSealedBaSiLoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr, 100675718);
			Background.ObjectNPrivateSealedBaSiLoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr, 100675719);
			Background.ObjectNPrivateSealedBaSiLoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedBaSiLoUnique>.NativeClassPtr, 100675720);
		}

		// Token: 0x06004C89 RID: 19593 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedBaSiLoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06004C8A RID: 19594 RVA: 0x0019E6A4 File Offset: 0x0019C8A4
		// (set) Token: 0x06004C8B RID: 19595 RVA: 0x0019E6D8 File Offset: 0x0019C8D8
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaSiLoUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaSiLoUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06004C8C RID: 19596 RVA: 0x0019E700 File Offset: 0x0019C900
		// (set) Token: 0x06004C8D RID: 19597 RVA: 0x0019E728 File Offset: 0x0019C928
		public unsafe float LocalBackgroundLoadRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaSiLoUnique.NativeFieldInfoPtr_LocalBackgroundLoadRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedBaSiLoUnique.NativeFieldInfoPtr_LocalBackgroundLoadRequest)) = value;
			}
		}

		// Token: 0x04003EB4 RID: 16052
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003EB5 RID: 16053
		private static readonly IntPtr NativeFieldInfoPtr_LocalBackgroundLoadRequest;

		// Token: 0x04003EB6 RID: 16054
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04003EB7 RID: 16055
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;

		// Token: 0x04003EB8 RID: 16056
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x020001AC RID: 428
	[ObfuscatedName("Background/JOEAPDBOFFE")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C8E RID: 19598 RVA: 0x0019E74C File Offset: 0x0019C94C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C8F RID: 19599 RVA: 0x0019E7AC File Offset: 0x0019C9AC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C90 RID: 19600 RVA: 0x0019E7F0 File Offset: 0x0019C9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176362, XrefRangeEnd = 176400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06004C91 RID: 19601 RVA: 0x0019E840 File Offset: 0x0019CA40
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C92 RID: 19602 RVA: 0x0019E898 File Offset: 0x0019CA98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176400, XrefRangeEnd = 176406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06004C93 RID: 19603 RVA: 0x0019E8DC File Offset: 0x0019CADC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004C94 RID: 19604 RVA: 0x0019E934 File Offset: 0x0019CB34
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "JOEAPDBOFFE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, "<>1__state");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, "<>2__current");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, "<>8__1");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, 100675721);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, 100675722);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, 100675723);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, 100675724);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, 100675725);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique>.NativeClassPtr, 100675726);
		}

		// Token: 0x06004C95 RID: 19605 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06004C96 RID: 19606 RVA: 0x0019EA28 File Offset: 0x0019CC28
		// (set) Token: 0x06004C97 RID: 19607 RVA: 0x0019EA50 File Offset: 0x0019CC50
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06004C98 RID: 19608 RVA: 0x0019EA74 File Offset: 0x0019CC74
		// (set) Token: 0x06004C99 RID: 19609 RVA: 0x0019EAA8 File Offset: 0x0019CCA8
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06004C9A RID: 19610 RVA: 0x0019EAD0 File Offset: 0x0019CCD0
		// (set) Token: 0x06004C9B RID: 19611 RVA: 0x0019EB04 File Offset: 0x0019CD04
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06004C9C RID: 19612 RVA: 0x0019EB2C File Offset: 0x0019CD2C
		// (set) Token: 0x06004C9D RID: 19613 RVA: 0x0019EB60 File Offset: 0x0019CD60
		public unsafe Background.ObjectNPrivateSealedBaSiLoUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background.ObjectNPrivateSealedBaSiLoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObBaObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003EB9 RID: 16057
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003EBA RID: 16058
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003EBB RID: 16059
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003EBC RID: 16060
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04003EBD RID: 16061
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04003EBE RID: 16062
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EBF RID: 16063
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003EC0 RID: 16064
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003EC1 RID: 16065
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EC2 RID: 16066
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020001AD RID: 429
	[ObfuscatedName("Background/EMCPDMHCNPC")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004C9E RID: 19614 RVA: 0x0019EB88 File Offset: 0x0019CD88
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C9F RID: 19615 RVA: 0x0019EBE8 File Offset: 0x0019CDE8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CA0 RID: 19616 RVA: 0x0019EC2C File Offset: 0x0019CE2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176406, XrefRangeEnd = 176451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06004CA1 RID: 19617 RVA: 0x0019EC7C File Offset: 0x0019CE7C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004CA2 RID: 19618 RVA: 0x0019ECD4 File Offset: 0x0019CED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 176451, XrefRangeEnd = 176457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06004CA3 RID: 19619 RVA: 0x0019ED18 File Offset: 0x0019CF18
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004CA4 RID: 19620 RVA: 0x0019ED70 File Offset: 0x0019CF70
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique()
		{
			Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Background>.NativeClassPtr, "EMCPDMHCNPC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, "<>1__state");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, "<>2__current");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_BackgroundPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, "BackgroundPath");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, "<>4__this");
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, 100675727);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, 100675728);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, 100675729);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, 100675730);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, 100675731);
			Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique>.NativeClassPtr, 100675732);
		}

		// Token: 0x06004CA5 RID: 19621 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06004CA6 RID: 19622 RVA: 0x0019EE64 File Offset: 0x0019D064
		// (set) Token: 0x06004CA7 RID: 19623 RVA: 0x0019EE8C File Offset: 0x0019D08C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06004CA8 RID: 19624 RVA: 0x0019EEB0 File Offset: 0x0019D0B0
		// (set) Token: 0x06004CA9 RID: 19625 RVA: 0x0019EEE4 File Offset: 0x0019D0E4
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06004CAA RID: 19626 RVA: 0x0019EF0C File Offset: 0x0019D10C
		// (set) Token: 0x06004CAB RID: 19627 RVA: 0x0019EF35 File Offset: 0x0019D135
		public unsafe string BackgroundPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_BackgroundPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_BackgroundPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06004CAC RID: 19628 RVA: 0x0019EF5C File Offset: 0x0019D15C
		// (set) Token: 0x06004CAD RID: 19629 RVA: 0x0019EF90 File Offset: 0x0019D190
		public unsafe Background field_Public_Background_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Background.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStBaBaObObUnique.NativeFieldInfoPtr_field_Public_Background_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003EC3 RID: 16067
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003EC4 RID: 16068
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003EC5 RID: 16069
		private static readonly IntPtr NativeFieldInfoPtr_BackgroundPath;

		// Token: 0x04003EC6 RID: 16070
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Background_0;

		// Token: 0x04003EC7 RID: 16071
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04003EC8 RID: 16072
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003EC9 RID: 16073
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003ECA RID: 16074
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003ECB RID: 16075
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003ECC RID: 16076
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
