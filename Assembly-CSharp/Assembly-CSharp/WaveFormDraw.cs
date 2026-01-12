using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000292 RID: 658
public class WaveFormDraw : MonoBehaviour
{
	// Token: 0x060076A5 RID: 30373 RVA: 0x00275CFC File Offset: 0x00273EFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270338, XrefRangeEnd = 270373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_0(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076A6 RID: 30374 RVA: 0x00275D6C File Offset: 0x00273F6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270373, XrefRangeEnd = 270414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_0(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076A7 RID: 30375 RVA: 0x00275DC8 File Offset: 0x00273FC8
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 270425, RefRangeEnd = 270437, XrefRangeStart = 270414, XrefRangeEnd = 270425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_0(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076A8 RID: 30376 RVA: 0x00275E80 File Offset: 0x00274080
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 270448, RefRangeEnd = 270460, XrefRangeStart = 270437, XrefRangeEnd = 270448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_1(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076A9 RID: 30377 RVA: 0x00275F38 File Offset: 0x00274138
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270460, XrefRangeEnd = 270471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076AA RID: 30378 RVA: 0x00275F7C File Offset: 0x0027417C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 270523, RefRangeEnd = 270525, XrefRangeStart = 270471, XrefRangeEnd = 270523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076AB RID: 30379 RVA: 0x00275FC0 File Offset: 0x002741C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270525, XrefRangeEnd = 270577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076AC RID: 30380 RVA: 0x00276004 File Offset: 0x00274204
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270577, XrefRangeEnd = 270588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076AD RID: 30381 RVA: 0x00276048 File Offset: 0x00274248
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 270599, RefRangeEnd = 270606, XrefRangeStart = 270588, XrefRangeEnd = 270599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_2(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076AE RID: 30382 RVA: 0x00276100 File Offset: 0x00274300
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 270662, RefRangeEnd = 270663, XrefRangeStart = 270606, XrefRangeEnd = 270662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Denerate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Denerate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076AF RID: 30383 RVA: 0x00276144 File Offset: 0x00274344
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270663, XrefRangeEnd = 270704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_1(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076B0 RID: 30384 RVA: 0x002761A0 File Offset: 0x002743A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270704, XrefRangeEnd = 270745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_2(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076B1 RID: 30385 RVA: 0x002761FC File Offset: 0x002743FC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 270802, RefRangeEnd = 270804, XrefRangeStart = 270745, XrefRangeEnd = 270802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B2 RID: 30386 RVA: 0x00276240 File Offset: 0x00274440
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 270815, RefRangeEnd = 270822, XrefRangeStart = 270804, XrefRangeEnd = 270815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_3(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B3 RID: 30387 RVA: 0x002762F8 File Offset: 0x002744F8
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 270833, RefRangeEnd = 270839, XrefRangeStart = 270822, XrefRangeEnd = 270833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_4(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B4 RID: 30388 RVA: 0x002763B0 File Offset: 0x002745B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270839, XrefRangeEnd = 270850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B5 RID: 30389 RVA: 0x002763F4 File Offset: 0x002745F4
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 270861, RefRangeEnd = 270870, XrefRangeStart = 270850, XrefRangeEnd = 270861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_5(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B6 RID: 30390 RVA: 0x002764AC File Offset: 0x002746AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270870, XrefRangeEnd = 270881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B7 RID: 30391 RVA: 0x002764F0 File Offset: 0x002746F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270881, XrefRangeEnd = 270892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B8 RID: 30392 RVA: 0x00276534 File Offset: 0x00274734
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 270903, RefRangeEnd = 270915, XrefRangeStart = 270892, XrefRangeEnd = 270903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_6(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076B9 RID: 30393 RVA: 0x002765EC File Offset: 0x002747EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270915, XrefRangeEnd = 270967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076BA RID: 30394 RVA: 0x00276630 File Offset: 0x00274830
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 270978, RefRangeEnd = 270988, XrefRangeStart = 270967, XrefRangeEnd = 270978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_7(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076BB RID: 30395 RVA: 0x002766E8 File Offset: 0x002748E8
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 270999, RefRangeEnd = 271009, XrefRangeStart = 270988, XrefRangeEnd = 270999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_8(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076BC RID: 30396 RVA: 0x002767A0 File Offset: 0x002749A0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 271061, RefRangeEnd = 271063, XrefRangeStart = 271009, XrefRangeEnd = 271061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076BD RID: 30397 RVA: 0x002767E4 File Offset: 0x002749E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271063, XrefRangeEnd = 271098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_1(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076BE RID: 30398 RVA: 0x00276854 File Offset: 0x00274A54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271098, XrefRangeEnd = 271155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076BF RID: 30399 RVA: 0x00276898 File Offset: 0x00274A98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271155, XrefRangeEnd = 271207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C0 RID: 30400 RVA: 0x002768DC File Offset: 0x00274ADC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271207, XrefRangeEnd = 271218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C1 RID: 30401 RVA: 0x00276920 File Offset: 0x00274B20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271218, XrefRangeEnd = 271219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WaveFormDraw()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C2 RID: 30402 RVA: 0x0027696C File Offset: 0x00274B6C
	[CallerCount(26)]
	[CachedScanResults(RefRangeStart = 271230, RefRangeEnd = 271256, XrefRangeStart = 271219, XrefRangeEnd = 271230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_0(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C3 RID: 30403 RVA: 0x00276A24 File Offset: 0x00274C24
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 271267, RefRangeEnd = 271273, XrefRangeStart = 271256, XrefRangeEnd = 271267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_9(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C4 RID: 30404 RVA: 0x00276ADC File Offset: 0x00274CDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271273, XrefRangeEnd = 271313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_2(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076C5 RID: 30405 RVA: 0x00276B4C File Offset: 0x00274D4C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 271365, RefRangeEnd = 271366, XrefRangeStart = 271313, XrefRangeEnd = 271365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C6 RID: 30406 RVA: 0x00276B90 File Offset: 0x00274D90
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 271377, RefRangeEnd = 271383, XrefRangeStart = 271366, XrefRangeEnd = 271377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_10(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C7 RID: 30407 RVA: 0x00276C48 File Offset: 0x00274E48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271383, XrefRangeEnd = 271418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_3(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076C8 RID: 30408 RVA: 0x00276CB8 File Offset: 0x00274EB8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 271470, RefRangeEnd = 271471, XrefRangeStart = 271418, XrefRangeEnd = 271470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076C9 RID: 30409 RVA: 0x00276CFC File Offset: 0x00274EFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271471, XrefRangeEnd = 271482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076CA RID: 30410 RVA: 0x00276D40 File Offset: 0x00274F40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271482, XrefRangeEnd = 271523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_3(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076CB RID: 30411 RVA: 0x00276D9C File Offset: 0x00274F9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271523, XrefRangeEnd = 271558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_4(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076CC RID: 30412 RVA: 0x00276E0C File Offset: 0x0027500C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271558, XrefRangeEnd = 271598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_5(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076CD RID: 30413 RVA: 0x00276E7C File Offset: 0x0027507C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271598, XrefRangeEnd = 271633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_6(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076CE RID: 30414 RVA: 0x00276EEC File Offset: 0x002750EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271633, XrefRangeEnd = 271644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076CF RID: 30415 RVA: 0x00276F30 File Offset: 0x00275130
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271644, XrefRangeEnd = 271683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D GetWaveformTex(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_GetWaveformTex_Public_Texture2D_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076D0 RID: 30416 RVA: 0x00276FA0 File Offset: 0x002751A0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 271724, RefRangeEnd = 271725, XrefRangeStart = 271683, XrefRangeEnd = 271724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_4(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076D1 RID: 30417 RVA: 0x00276FFC File Offset: 0x002751FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271725, XrefRangeEnd = 271766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_5(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076D2 RID: 30418 RVA: 0x00277058 File Offset: 0x00275258
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 271777, RefRangeEnd = 271784, XrefRangeStart = 271766, XrefRangeEnd = 271777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_11(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076D3 RID: 30419 RVA: 0x00277110 File Offset: 0x00275310
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271784, XrefRangeEnd = 271819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_7(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076D4 RID: 30420 RVA: 0x00277180 File Offset: 0x00275380
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 271830, RefRangeEnd = 271836, XrefRangeStart = 271819, XrefRangeEnd = 271830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_12(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076D5 RID: 30421 RVA: 0x00277238 File Offset: 0x00275438
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 271888, RefRangeEnd = 271889, XrefRangeStart = 271836, XrefRangeEnd = 271888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076D6 RID: 30422 RVA: 0x0027727C File Offset: 0x0027547C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271889, XrefRangeEnd = 271930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_6(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076D7 RID: 30423 RVA: 0x002772D8 File Offset: 0x002754D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271930, XrefRangeEnd = 271971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_7(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076D8 RID: 30424 RVA: 0x00277334 File Offset: 0x00275534
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271971, XrefRangeEnd = 271982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076D9 RID: 30425 RVA: 0x00277378 File Offset: 0x00275578
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 272023, RefRangeEnd = 272025, XrefRangeStart = 271982, XrefRangeEnd = 272023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartWaveFormGeneration(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_StartWaveFormGeneration_Public_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076DA RID: 30426 RVA: 0x002773D4 File Offset: 0x002755D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 272025, XrefRangeEnd = 272066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_8(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076DB RID: 30427 RVA: 0x00277430 File Offset: 0x00275630
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 272066, XrefRangeEnd = 272101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_8(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076DC RID: 30428 RVA: 0x002774A0 File Offset: 0x002756A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 272101, XrefRangeEnd = 272112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076DD RID: 30429 RVA: 0x002774E4 File Offset: 0x002756E4
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 272123, RefRangeEnd = 272130, XrefRangeStart = 272112, XrefRangeEnd = 272123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_13(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076DE RID: 30430 RVA: 0x0027759C File Offset: 0x0027579C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 272130, XrefRangeEnd = 272165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_AudioClip_PDM_9(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x060076DF RID: 30431 RVA: 0x0027760C File Offset: 0x0027580C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 272165, XrefRangeEnd = 272217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076E0 RID: 30432 RVA: 0x00277650 File Offset: 0x00275850
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 272228, RefRangeEnd = 272234, XrefRangeStart = 272217, XrefRangeEnd = 272228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_14(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076E1 RID: 30433 RVA: 0x00277708 File Offset: 0x00275908
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 272234, XrefRangeEnd = 272275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_AudioClip_PDM_9(AudioClip param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060076E2 RID: 30434 RVA: 0x00277764 File Offset: 0x00275964
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 272286, RefRangeEnd = 272295, XrefRangeStart = 272275, XrefRangeEnd = 272286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_15(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076E3 RID: 30435 RVA: 0x0027781C File Offset: 0x00275A1C
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 272306, RefRangeEnd = 272314, XrefRangeStart = 272295, XrefRangeEnd = 272306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_16(Texture2D param_1, int param_2, int param_3, int param_4, int param_5, Color param_6)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076E4 RID: 30436 RVA: 0x002778D4 File Offset: 0x00275AD4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 272366, RefRangeEnd = 272367, XrefRangeStart = 272314, XrefRangeEnd = 272366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060076E5 RID: 30437 RVA: 0x00277918 File Offset: 0x00275B18
	// Note: this type is marked as 'beforefieldinit'.
	static WaveFormDraw()
	{
		Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WaveFormDraw");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr);
		WaveFormDraw.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "MPMIGMCLNOA");
		WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "HMGAGJJPNFL");
		WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "ADFNIGHPEPI");
		WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "CEEANOFIEKP");
		WaveFormDraw.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "texture");
		WaveFormDraw.NativeFieldInfoPtr_playbackSli = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "playbackSli");
		WaveFormDraw.NativeFieldInfoPtr_rightcropSli = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "rightcropSli");
		WaveFormDraw.NativeFieldInfoPtr_leftcropSli = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "leftcropSli");
		WaveFormDraw.NativeFieldInfoPtr_referenceAsrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, "referenceAsrc");
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681948);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681949);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681950);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681951);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681952);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681953);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681954);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681955);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681956);
		WaveFormDraw.NativeMethodInfoPtr_Denerate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681957);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681958);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681959);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681960);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681961);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681962);
		WaveFormDraw.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681963);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681964);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681965);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681966);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681967);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681968);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681969);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681970);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681971);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681972);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681973);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681974);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681975);
		WaveFormDraw.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681976);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681977);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681978);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681979);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681980);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681981);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681982);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681983);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681984);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681985);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681986);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681987);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681988);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681989);
		WaveFormDraw.NativeMethodInfoPtr_GetWaveformTex_Public_Texture2D_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681990);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681991);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681992);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681993);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681994);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681995);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681996);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681997);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681998);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100681999);
		WaveFormDraw.NativeMethodInfoPtr_StartWaveFormGeneration_Public_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682000);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682001);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682002);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682003);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682004);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682005);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682006);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682007);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682008);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682009);
		WaveFormDraw.NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682010);
		WaveFormDraw.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveFormDraw>.NativeClassPtr, 100682011);
	}

	// Token: 0x060076E6 RID: 30438 RVA: 0x000057FC File Offset: 0x000039FC
	public WaveFormDraw(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700178E RID: 6030
	// (get) Token: 0x060076E7 RID: 30439 RVA: 0x00277EFC File Offset: 0x002760FC
	// (set) Token: 0x060076E8 RID: 30440 RVA: 0x00277F24 File Offset: 0x00276124
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x1700178F RID: 6031
	// (get) Token: 0x060076E9 RID: 30441 RVA: 0x00277F48 File Offset: 0x00276148
	// (set) Token: 0x060076EA RID: 30442 RVA: 0x00277F7C File Offset: 0x0027617C
	public unsafe Il2CppStructArray<Color> field_Private_Il2CppStructArray_1_Color_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001790 RID: 6032
	// (get) Token: 0x060076EB RID: 30443 RVA: 0x00277FA4 File Offset: 0x002761A4
	// (set) Token: 0x060076EC RID: 30444 RVA: 0x00277FD8 File Offset: 0x002761D8
	public unsafe Il2CppStructArray<float> field_Private_Il2CppStructArray_1_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001791 RID: 6033
	// (get) Token: 0x060076ED RID: 30445 RVA: 0x00278000 File Offset: 0x00276200
	// (set) Token: 0x060076EE RID: 30446 RVA: 0x00278034 File Offset: 0x00276234
	public unsafe Il2CppStructArray<float> field_Private_Il2CppStructArray_1_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001792 RID: 6034
	// (get) Token: 0x060076EF RID: 30447 RVA: 0x0027805C File Offset: 0x0027625C
	// (set) Token: 0x060076F0 RID: 30448 RVA: 0x00278090 File Offset: 0x00276290
	public unsafe Texture2D texture
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_texture);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001793 RID: 6035
	// (get) Token: 0x060076F1 RID: 30449 RVA: 0x002780B8 File Offset: 0x002762B8
	// (set) Token: 0x060076F2 RID: 30450 RVA: 0x002780EC File Offset: 0x002762EC
	public unsafe Slider playbackSli
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_playbackSli);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_playbackSli), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001794 RID: 6036
	// (get) Token: 0x060076F3 RID: 30451 RVA: 0x00278114 File Offset: 0x00276314
	// (set) Token: 0x060076F4 RID: 30452 RVA: 0x00278148 File Offset: 0x00276348
	public unsafe Slider rightcropSli
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_rightcropSli);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_rightcropSli), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001795 RID: 6037
	// (get) Token: 0x060076F5 RID: 30453 RVA: 0x00278170 File Offset: 0x00276370
	// (set) Token: 0x060076F6 RID: 30454 RVA: 0x002781A4 File Offset: 0x002763A4
	public unsafe Slider leftcropSli
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_leftcropSli);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_leftcropSli), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001796 RID: 6038
	// (get) Token: 0x060076F7 RID: 30455 RVA: 0x002781CC File Offset: 0x002763CC
	// (set) Token: 0x060076F8 RID: 30456 RVA: 0x00278200 File Offset: 0x00276400
	public unsafe AudioSource referenceAsrc
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_referenceAsrc);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaveFormDraw.NativeFieldInfoPtr_referenceAsrc), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04005FCF RID: 24527
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x04005FD0 RID: 24528
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0;

	// Token: 0x04005FD1 RID: 24529
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0;

	// Token: 0x04005FD2 RID: 24530
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_1;

	// Token: 0x04005FD3 RID: 24531
	private static readonly IntPtr NativeFieldInfoPtr_texture;

	// Token: 0x04005FD4 RID: 24532
	private static readonly IntPtr NativeFieldInfoPtr_playbackSli;

	// Token: 0x04005FD5 RID: 24533
	private static readonly IntPtr NativeFieldInfoPtr_rightcropSli;

	// Token: 0x04005FD6 RID: 24534
	private static readonly IntPtr NativeFieldInfoPtr_leftcropSli;

	// Token: 0x04005FD7 RID: 24535
	private static readonly IntPtr NativeFieldInfoPtr_referenceAsrc;

	// Token: 0x04005FD8 RID: 24536
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_0;

	// Token: 0x04005FD9 RID: 24537
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_0;

	// Token: 0x04005FDA RID: 24538
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_0;

	// Token: 0x04005FDB RID: 24539
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_1;

	// Token: 0x04005FDC RID: 24540
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04005FDD RID: 24541
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04005FDE RID: 24542
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04005FDF RID: 24543
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04005FE0 RID: 24544
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_2;

	// Token: 0x04005FE1 RID: 24545
	private static readonly IntPtr NativeMethodInfoPtr_Denerate_Public_Void_0;

	// Token: 0x04005FE2 RID: 24546
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_1;

	// Token: 0x04005FE3 RID: 24547
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_2;

	// Token: 0x04005FE4 RID: 24548
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04005FE5 RID: 24549
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_3;

	// Token: 0x04005FE6 RID: 24550
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_4;

	// Token: 0x04005FE7 RID: 24551
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04005FE8 RID: 24552
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_5;

	// Token: 0x04005FE9 RID: 24553
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04005FEA RID: 24554
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04005FEB RID: 24555
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_6;

	// Token: 0x04005FEC RID: 24556
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04005FED RID: 24557
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_7;

	// Token: 0x04005FEE RID: 24558
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_8;

	// Token: 0x04005FEF RID: 24559
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04005FF0 RID: 24560
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_1;

	// Token: 0x04005FF1 RID: 24561
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04005FF2 RID: 24562
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x04005FF3 RID: 24563
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x04005FF4 RID: 24564
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04005FF5 RID: 24565
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_0;

	// Token: 0x04005FF6 RID: 24566
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_9;

	// Token: 0x04005FF7 RID: 24567
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_2;

	// Token: 0x04005FF8 RID: 24568
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x04005FF9 RID: 24569
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_10;

	// Token: 0x04005FFA RID: 24570
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_3;

	// Token: 0x04005FFB RID: 24571
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x04005FFC RID: 24572
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04005FFD RID: 24573
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_3;

	// Token: 0x04005FFE RID: 24574
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_4;

	// Token: 0x04005FFF RID: 24575
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_5;

	// Token: 0x04006000 RID: 24576
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_6;

	// Token: 0x04006001 RID: 24577
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04006002 RID: 24578
	private static readonly IntPtr NativeMethodInfoPtr_GetWaveformTex_Public_Texture2D_AudioClip_0;

	// Token: 0x04006003 RID: 24579
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_4;

	// Token: 0x04006004 RID: 24580
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_5;

	// Token: 0x04006005 RID: 24581
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_11;

	// Token: 0x04006006 RID: 24582
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_7;

	// Token: 0x04006007 RID: 24583
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_12;

	// Token: 0x04006008 RID: 24584
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x04006009 RID: 24585
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_6;

	// Token: 0x0400600A RID: 24586
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_7;

	// Token: 0x0400600B RID: 24587
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x0400600C RID: 24588
	private static readonly IntPtr NativeMethodInfoPtr_StartWaveFormGeneration_Public_Void_AudioClip_0;

	// Token: 0x0400600D RID: 24589
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_8;

	// Token: 0x0400600E RID: 24590
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_8;

	// Token: 0x0400600F RID: 24591
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04006010 RID: 24592
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_13;

	// Token: 0x04006011 RID: 24593
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_AudioClip_PDM_9;

	// Token: 0x04006012 RID: 24594
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x04006013 RID: 24595
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_14;

	// Token: 0x04006014 RID: 24596
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_9;

	// Token: 0x04006015 RID: 24597
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_15;

	// Token: 0x04006016 RID: 24598
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture2D_Int32_Int32_Int32_Int32_Color_PDM_16;

	// Token: 0x04006017 RID: 24599
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;
}
