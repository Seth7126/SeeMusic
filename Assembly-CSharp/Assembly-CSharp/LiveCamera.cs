using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using RenderHeads.Media.AVProLiveCamera;
using UnityEngine;
using UnityEngine.UI;
using VideoKit;
using VideoKit.Devices;
using VideoKit.UI;

// Token: 0x020001E6 RID: 486
public class LiveCamera : MonoBehaviour
{
	// Token: 0x0600574F RID: 22351 RVA: 0x001DA484 File Offset: 0x001D8684
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209659, XrefRangeEnd = 209663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_0(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005750 RID: 22352 RVA: 0x001DA4D0 File Offset: 0x001D86D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_0(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005751 RID: 22353 RVA: 0x001DA52C File Offset: 0x001D872C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209663, XrefRangeEnd = 209665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005752 RID: 22354 RVA: 0x001DA574 File Offset: 0x001D8774
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_1(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005753 RID: 22355 RVA: 0x001DA5D0 File Offset: 0x001D87D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209665, XrefRangeEnd = 209667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_1()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005754 RID: 22356 RVA: 0x001DA618 File Offset: 0x001D8818
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209667, XrefRangeEnd = 209673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005755 RID: 22357 RVA: 0x001DA65C File Offset: 0x001D885C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209673, XrefRangeEnd = 209679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005756 RID: 22358 RVA: 0x001DA6A0 File Offset: 0x001D88A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209679, XrefRangeEnd = 209680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LiveCamera()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005757 RID: 22359 RVA: 0x001DA6EC File Offset: 0x001D88EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209680, XrefRangeEnd = 209698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005758 RID: 22360 RVA: 0x001DA730 File Offset: 0x001D8930
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209698, XrefRangeEnd = 209702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_1(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x1700107F RID: 4223
	// (get) Token: 0x06005780 RID: 22400 RVA: 0x001DB364 File Offset: 0x001D9564
	// (set) Token: 0x06005759 RID: 22361 RVA: 0x001DA77C File Offset: 0x001D897C
	public unsafe static LiveCamera prop_LiveCamera_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209974, XrefRangeEnd = 209976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_get_Instance_Public_Static_get_LiveCamera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209702, XrefRangeEnd = 209706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_set_Void_LiveCamera_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600575A RID: 22362 RVA: 0x001DA7C8 File Offset: 0x001D89C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_2(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600575B RID: 22363 RVA: 0x001DA824 File Offset: 0x001D8A24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_3(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600575C RID: 22364 RVA: 0x001DA880 File Offset: 0x001D8A80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209706, XrefRangeEnd = 209727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600575D RID: 22365 RVA: 0x001DA8C4 File Offset: 0x001D8AC4
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x0600575E RID: 22366 RVA: 0x001DA91C File Offset: 0x001D8B1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209727, XrefRangeEnd = 209731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_2(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600575F RID: 22367 RVA: 0x001DA968 File Offset: 0x001D8B68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209731, XrefRangeEnd = 209737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005760 RID: 22368 RVA: 0x001DA9AC File Offset: 0x001D8BAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_4(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005761 RID: 22369 RVA: 0x001DAA08 File Offset: 0x001D8C08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_5(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005762 RID: 22370 RVA: 0x001DAA64 File Offset: 0x001D8C64
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209737, XrefRangeEnd = 209739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_2()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005763 RID: 22371 RVA: 0x001DAAAC File Offset: 0x001D8CAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209739, XrefRangeEnd = 209757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005764 RID: 22372 RVA: 0x001DAAF0 File Offset: 0x001D8CF0
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x06005765 RID: 22373 RVA: 0x001DAB48 File Offset: 0x001D8D48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209757, XrefRangeEnd = 209759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_3()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005766 RID: 22374 RVA: 0x001DAB90 File Offset: 0x001D8D90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209759, XrefRangeEnd = 209761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_4()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005767 RID: 22375 RVA: 0x001DABD8 File Offset: 0x001D8DD8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209761, XrefRangeEnd = 209782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005768 RID: 22376 RVA: 0x001DAC1C File Offset: 0x001D8E1C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 209787, RefRangeEnd = 209788, XrefRangeStart = 209782, XrefRangeEnd = 209787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_0(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06005769 RID: 22377 RVA: 0x001DAC84 File Offset: 0x001D8E84
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x0600576A RID: 22378 RVA: 0x001DACDC File Offset: 0x001D8EDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209788, XrefRangeEnd = 209790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_5()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x0600576B RID: 22379 RVA: 0x001DAD24 File Offset: 0x001D8F24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209790, XrefRangeEnd = 209794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_3(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600576C RID: 22380 RVA: 0x001DAD70 File Offset: 0x001D8F70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209794, XrefRangeEnd = 209812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600576D RID: 22381 RVA: 0x001DADB4 File Offset: 0x001D8FB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209812, XrefRangeEnd = 209833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600576E RID: 22382 RVA: 0x001DADF8 File Offset: 0x001D8FF8
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x0600576F RID: 22383 RVA: 0x001DAE50 File Offset: 0x001D9050
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_6(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005770 RID: 22384 RVA: 0x001DAEAC File Offset: 0x001D90AC
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x06005771 RID: 22385 RVA: 0x001DAF04 File Offset: 0x001D9104
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 209838, RefRangeEnd = 209839, XrefRangeStart = 209833, XrefRangeEnd = 209838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_1(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06005772 RID: 22386 RVA: 0x001DAF6C File Offset: 0x001D916C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 209845, RefRangeEnd = 209846, XrefRangeStart = 209839, XrefRangeEnd = 209845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FindInputAndStartCamera()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_FindInputAndStartCamera_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005773 RID: 22387 RVA: 0x001DAFB0 File Offset: 0x001D91B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_7(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005774 RID: 22388 RVA: 0x001DB00C File Offset: 0x001D920C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209846, XrefRangeEnd = 209848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_6()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_6, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005775 RID: 22389 RVA: 0x001DB054 File Offset: 0x001D9254
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_8(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005776 RID: 22390 RVA: 0x001DB0B0 File Offset: 0x001D92B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209848, XrefRangeEnd = 209869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005777 RID: 22391 RVA: 0x001DB0F4 File Offset: 0x001D92F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209869, XrefRangeEnd = 209875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005778 RID: 22392 RVA: 0x001DB138 File Offset: 0x001D9338
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209875, XrefRangeEnd = 209879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_4(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005779 RID: 22393 RVA: 0x001DB184 File Offset: 0x001D9384
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209879, XrefRangeEnd = 209900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600577A RID: 22394 RVA: 0x001DB1C8 File Offset: 0x001D93C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209900, XrefRangeEnd = 209902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_7()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_7, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x0600577B RID: 22395 RVA: 0x001DB210 File Offset: 0x001D9410
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 209923, RefRangeEnd = 209926, XrefRangeStart = 209902, XrefRangeEnd = 209923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopCamera()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_StopCamera_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600577C RID: 22396 RVA: 0x001DB254 File Offset: 0x001D9454
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209926, XrefRangeEnd = 209944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600577D RID: 22397 RVA: 0x001DB298 File Offset: 0x001D9498
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209944, XrefRangeEnd = 209950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600577E RID: 22398 RVA: 0x001DB2DC File Offset: 0x001D94DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209950, XrefRangeEnd = 209956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600577F RID: 22399 RVA: 0x001DB320 File Offset: 0x001D9520
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209956, XrefRangeEnd = 209974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005781 RID: 22401 RVA: 0x001DB3AC File Offset: 0x001D95AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209976, XrefRangeEnd = 209982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005782 RID: 22402 RVA: 0x001DB3F0 File Offset: 0x001D95F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209982, XrefRangeEnd = 210003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005783 RID: 22403 RVA: 0x001DB434 File Offset: 0x001D9634
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210003, XrefRangeEnd = 210009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005784 RID: 22404 RVA: 0x001DB478 File Offset: 0x001D9678
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210009, XrefRangeEnd = 210015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005785 RID: 22405 RVA: 0x001DB4BC File Offset: 0x001D96BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210015, XrefRangeEnd = 210020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_2(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06005786 RID: 22406 RVA: 0x001DB524 File Offset: 0x001D9724
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_9(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06005787 RID: 22407 RVA: 0x001DB580 File Offset: 0x001D9780
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210020, XrefRangeEnd = 210038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005788 RID: 22408 RVA: 0x001DB5C4 File Offset: 0x001D97C4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 210043, RefRangeEnd = 210044, XrefRangeStart = 210038, XrefRangeEnd = 210043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_3(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06005789 RID: 22409 RVA: 0x001DB62C File Offset: 0x001D982C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210044, XrefRangeEnd = 210046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_8()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_8, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x0600578A RID: 22410 RVA: 0x001DB674 File Offset: 0x001D9874
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210046, XrefRangeEnd = 210064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600578B RID: 22411 RVA: 0x001DB6B8 File Offset: 0x001D98B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210064, XrefRangeEnd = 210069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_4(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600578C RID: 22412 RVA: 0x001DB720 File Offset: 0x001D9920
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210069, XrefRangeEnd = 210087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600578D RID: 22413 RVA: 0x001DB764 File Offset: 0x001D9964
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210087, XrefRangeEnd = 210092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_5(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600578E RID: 22414 RVA: 0x001DB7CC File Offset: 0x001D99CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210092, XrefRangeEnd = 210110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600578F RID: 22415 RVA: 0x001DB810 File Offset: 0x001D9A10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210110, XrefRangeEnd = 210114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_5(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17001080 RID: 4224
	// (get) Token: 0x0600579F RID: 22431 RVA: 0x001DBD30 File Offset: 0x001D9F30
	// (set) Token: 0x06005790 RID: 22416 RVA: 0x001DB85C File Offset: 0x001D9A5C
	public unsafe WebCamTexture prop_WebCamTexture_0
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_get_webCamTexture_Public_get_WebCamTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_set_Void_WebCamTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06005791 RID: 22417 RVA: 0x001DB8B8 File Offset: 0x001D9AB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210114, XrefRangeEnd = 210135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005792 RID: 22418 RVA: 0x001DB8FC File Offset: 0x001D9AFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210135, XrefRangeEnd = 210141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005793 RID: 22419 RVA: 0x001DB940 File Offset: 0x001D9B40
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 210146, RefRangeEnd = 210147, XrefRangeStart = 210141, XrefRangeEnd = 210146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_6(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06005794 RID: 22420 RVA: 0x001DB9A8 File Offset: 0x001D9BA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210147, XrefRangeEnd = 210149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_9()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_9, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x06005795 RID: 22421 RVA: 0x001DB9F0 File Offset: 0x001D9BF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210149, XrefRangeEnd = 210170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005796 RID: 22422 RVA: 0x001DBA34 File Offset: 0x001D9C34
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x06005797 RID: 22423 RVA: 0x001DBA8C File Offset: 0x001D9C8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210170, XrefRangeEnd = 210191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_18()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005798 RID: 22424 RVA: 0x001DBAD0 File Offset: 0x001D9CD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210191, XrefRangeEnd = 210209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06005799 RID: 22425 RVA: 0x001DBB14 File Offset: 0x001D9D14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210209, XrefRangeEnd = 210227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600579A RID: 22426 RVA: 0x001DBB58 File Offset: 0x001D9D58
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 210232, RefRangeEnd = 210234, XrefRangeStart = 210227, XrefRangeEnd = 210232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_7(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600579B RID: 22427 RVA: 0x001DBBC0 File Offset: 0x001D9DC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210234, XrefRangeEnd = 210255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_19()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600579C RID: 22428 RVA: 0x001DBC04 File Offset: 0x001D9E04
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 210260, RefRangeEnd = 210262, XrefRangeStart = 210255, XrefRangeEnd = 210260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_8(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600579D RID: 22429 RVA: 0x001DBC6C File Offset: 0x001D9E6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_10(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600579E RID: 22430 RVA: 0x001DBCC8 File Offset: 0x001D9EC8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 210267, RefRangeEnd = 210270, XrefRangeStart = 210262, XrefRangeEnd = 210267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_9(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060057A0 RID: 22432 RVA: 0x001DBD88 File Offset: 0x001D9F88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210270, XrefRangeEnd = 210276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_20()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057A1 RID: 22433 RVA: 0x001DBDCC File Offset: 0x001D9FCC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210276, XrefRangeEnd = 210282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_21()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057A2 RID: 22434 RVA: 0x001DBE10 File Offset: 0x001DA010
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210282, XrefRangeEnd = 210288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_22()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057A3 RID: 22435 RVA: 0x001DBE54 File Offset: 0x001DA054
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 210293, RefRangeEnd = 210294, XrefRangeStart = 210288, XrefRangeEnd = 210293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_10(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060057A4 RID: 22436 RVA: 0x001DBEBC File Offset: 0x001DA0BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210294, XrefRangeEnd = 210300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_23()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057A5 RID: 22437 RVA: 0x001DBF00 File Offset: 0x001DA100
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x060057A6 RID: 22438 RVA: 0x001DBF58 File Offset: 0x001DA158
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210300, XrefRangeEnd = 210306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_24()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057A7 RID: 22439 RVA: 0x001DBF9C File Offset: 0x001DA19C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_11(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057A8 RID: 22440 RVA: 0x001DBFF8 File Offset: 0x001DA1F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210306, XrefRangeEnd = 210324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057A9 RID: 22441 RVA: 0x001DC03C File Offset: 0x001DA23C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210324, XrefRangeEnd = 210345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_25()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057AA RID: 22442 RVA: 0x001DC080 File Offset: 0x001DA280
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210345, XrefRangeEnd = 210363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057AB RID: 22443 RVA: 0x001DC0C4 File Offset: 0x001DA2C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210363, XrefRangeEnd = 210381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057AC RID: 22444 RVA: 0x001DC108 File Offset: 0x001DA308
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_12(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057AD RID: 22445 RVA: 0x001DC164 File Offset: 0x001DA364
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210381, XrefRangeEnd = 210387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_26()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057AE RID: 22446 RVA: 0x001DC1A8 File Offset: 0x001DA3A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210387, XrefRangeEnd = 210405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057AF RID: 22447 RVA: 0x001DC1EC File Offset: 0x001DA3EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210405, XrefRangeEnd = 210407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_10()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_10, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x060057B0 RID: 22448 RVA: 0x001DC234 File Offset: 0x001DA434
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210407, XrefRangeEnd = 210425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057B1 RID: 22449 RVA: 0x001DC278 File Offset: 0x001DA478
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210425, XrefRangeEnd = 210429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_6(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057B2 RID: 22450 RVA: 0x001DC2C4 File Offset: 0x001DA4C4
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 210434, RefRangeEnd = 210444, XrefRangeStart = 210429, XrefRangeEnd = 210434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator StartCamera(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_StartCamera_Public_IEnumerator_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060057B3 RID: 22451 RVA: 0x001DC32C File Offset: 0x001DA52C
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x060057B4 RID: 22452 RVA: 0x001DC384 File Offset: 0x001DA584
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210444, XrefRangeEnd = 210448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_7(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057B5 RID: 22453 RVA: 0x001DC3D0 File Offset: 0x001DA5D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210448, XrefRangeEnd = 210466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057B6 RID: 22454 RVA: 0x001DC414 File Offset: 0x001DA614
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210466, XrefRangeEnd = 210468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static LiveCamera Method_Public_Static_LiveCamera_PDM_11()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_11, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr3) : null;
	}

	// Token: 0x060057B7 RID: 22455 RVA: 0x001DC45C File Offset: 0x001DA65C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210468, XrefRangeEnd = 210489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_27()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057B8 RID: 22456 RVA: 0x001DC4A0 File Offset: 0x001DA6A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210489, XrefRangeEnd = 210495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_28()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057B9 RID: 22457 RVA: 0x001DC4E4 File Offset: 0x001DA6E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210495, XrefRangeEnd = 210501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_29()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_29, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057BA RID: 22458 RVA: 0x001DC528 File Offset: 0x001DA728
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 210506, RefRangeEnd = 210509, XrefRangeStart = 210501, XrefRangeEnd = 210506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_11(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060057BB RID: 22459 RVA: 0x001DC590 File Offset: 0x001DA790
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 210514, RefRangeEnd = 210515, XrefRangeStart = 210509, XrefRangeEnd = 210514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_12(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060057BC RID: 22460 RVA: 0x001DC5F8 File Offset: 0x001DA7F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210515, XrefRangeEnd = 210520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_PDM_13(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060057BD RID: 22461 RVA: 0x001DC660 File Offset: 0x001DA860
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210520, XrefRangeEnd = 210524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_8(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057BE RID: 22462 RVA: 0x001DC6AC File Offset: 0x001DA8AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_13(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057BF RID: 22463 RVA: 0x001DC708 File Offset: 0x001DA908
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210524, XrefRangeEnd = 210545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_30()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_30, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057C0 RID: 22464 RVA: 0x001DC74C File Offset: 0x001DA94C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210545, XrefRangeEnd = 210551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartCameraAsync()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_StartCameraAsync_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057C1 RID: 22465 RVA: 0x001DC790 File Offset: 0x001DA990
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x060057C2 RID: 22466 RVA: 0x001DC7E8 File Offset: 0x001DA9E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210551, XrefRangeEnd = 210569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057C3 RID: 22467 RVA: 0x001DC82C File Offset: 0x001DAA2C
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WebCamTexture Method_Public_WebCamTexture_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr3) : null;
	}

	// Token: 0x060057C4 RID: 22468 RVA: 0x001DC884 File Offset: 0x001DAA84
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 210590, RefRangeEnd = 210591, XrefRangeStart = 210569, XrefRangeEnd = 210590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_31()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_31, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057C5 RID: 22469 RVA: 0x001DC8C8 File Offset: 0x001DAAC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_WebCamTexture_14(WebCamTexture param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057C6 RID: 22470 RVA: 0x001DC924 File Offset: 0x001DAB24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210591, XrefRangeEnd = 210597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_32()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_32, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060057C7 RID: 22471 RVA: 0x001DC968 File Offset: 0x001DAB68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210597, XrefRangeEnd = 210601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_LiveCamera_PDM_9(LiveCamera param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060057C8 RID: 22472 RVA: 0x001DC9B4 File Offset: 0x001DABB4
	// Note: this type is marked as 'beforefieldinit'.
	static LiveCamera()
	{
		Il2CppClassPointerStore<LiveCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LiveCamera");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr);
		LiveCamera.NativeFieldInfoPtr_field_Private_Static_LiveCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "JOHCOGCAEAK");
		LiveCamera.NativeFieldInfoPtr_field_Private_Static_LiveCamera_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		LiveCamera.NativeFieldInfoPtr_field_Private_WebCamTexture_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "<ILCKACLEPPD>k__BackingField");
		LiveCamera.NativeFieldInfoPtr_CameraManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "CameraManager");
		LiveCamera.NativeFieldInfoPtr_CameraView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "CameraView");
		LiveCamera.NativeFieldInfoPtr_rawImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "rawImage");
		LiveCamera.NativeFieldInfoPtr_field_Private_AspectRatioFitter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "FAEOBMLIIDL");
		LiveCamera.NativeFieldInfoPtr_AVProCameraManagerComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "AVProCameraManagerComponent");
		LiveCamera.NativeFieldInfoPtr_AVProLiveCameraComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "AVProLiveCameraComponent");
		LiveCamera.NativeFieldInfoPtr_AVProCameraMaterialComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "AVProCameraMaterialComponent");
		LiveCamera.NativeFieldInfoPtr_AVProLiveCameraMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "AVProLiveCameraMaterial");
		LiveCamera.NativeFieldInfoPtr_CameraViewCanvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "CameraViewCanvas");
		LiveCamera.NativeFieldInfoPtr_CameraAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "CameraAspect");
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677545);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677546);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677547);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677548);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677549);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677550);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677551);
		LiveCamera.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677552);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677553);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677554);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_set_Void_LiveCamera_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677555);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677556);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677557);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677558);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677559);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677560);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677561);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677562);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677563);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677564);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677565);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677566);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677567);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677568);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677569);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677570);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677571);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677572);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677573);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677574);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677575);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677576);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677577);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677578);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677579);
		LiveCamera.NativeMethodInfoPtr_FindInputAndStartCamera_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677580);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677581);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677582);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677583);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677584);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677585);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677586);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677587);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677588);
		LiveCamera.NativeMethodInfoPtr_StopCamera_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677589);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677590);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677591);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677592);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677593);
		LiveCamera.NativeMethodInfoPtr_get_Instance_Public_Static_get_LiveCamera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677594);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677595);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677596);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677597);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677598);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677599);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677600);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677601);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677602);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677603);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677604);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677605);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677606);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677607);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677608);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677609);
		LiveCamera.NativeMethodInfoPtr_Method_Private_set_Void_WebCamTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677610);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677611);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677612);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677613);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677614);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677615);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677616);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677617);
		LiveCamera.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677618);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677619);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677620);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677621);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677622);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677623);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677624);
		LiveCamera.NativeMethodInfoPtr_get_webCamTexture_Public_get_WebCamTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677625);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677626);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677627);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677628);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677629);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677630);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677631);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677632);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677633);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677634);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677635);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677636);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677637);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677638);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677639);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677640);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677641);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677642);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677643);
		LiveCamera.NativeMethodInfoPtr_StartCamera_Public_IEnumerator_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677644);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677645);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677646);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677647);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677648);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677649);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677650);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677651);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677652);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677653);
		LiveCamera.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677654);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677655);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677656);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677657);
		LiveCamera.NativeMethodInfoPtr_StartCameraAsync_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677658);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677659);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677660);
		LiveCamera.NativeMethodInfoPtr_Method_Public_WebCamTexture_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677661);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677662);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677663);
		LiveCamera.NativeMethodInfoPtr_Method_Public_Void_PDM_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677664);
		LiveCamera.NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, 100677665);
	}

	// Token: 0x060057C9 RID: 22473 RVA: 0x000057FC File Offset: 0x000039FC
	public LiveCamera(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17001072 RID: 4210
	// (get) Token: 0x060057CA RID: 22474 RVA: 0x001DD45C File Offset: 0x001DB65C
	// (set) Token: 0x060057CB RID: 22475 RVA: 0x001DD487 File Offset: 0x001DB687
	public unsafe static LiveCamera field_Private_Static_LiveCamera_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(LiveCamera.NativeFieldInfoPtr_field_Private_Static_LiveCamera_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(LiveCamera.NativeFieldInfoPtr_field_Private_Static_LiveCamera_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001073 RID: 4211
	// (get) Token: 0x060057CC RID: 22476 RVA: 0x001DD49C File Offset: 0x001DB69C
	// (set) Token: 0x060057CD RID: 22477 RVA: 0x001DD4C7 File Offset: 0x001DB6C7
	public unsafe static LiveCamera field_Private_Static_LiveCamera_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(LiveCamera.NativeFieldInfoPtr_field_Private_Static_LiveCamera_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(LiveCamera.NativeFieldInfoPtr_field_Private_Static_LiveCamera_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001074 RID: 4212
	// (get) Token: 0x060057CE RID: 22478 RVA: 0x001DD4DC File Offset: 0x001DB6DC
	// (set) Token: 0x060057CF RID: 22479 RVA: 0x001DD510 File Offset: 0x001DB710
	public unsafe WebCamTexture field_Private_WebCamTexture_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_field_Private_WebCamTexture_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCamTexture>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_field_Private_WebCamTexture_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001075 RID: 4213
	// (get) Token: 0x060057D0 RID: 22480 RVA: 0x001DD538 File Offset: 0x001DB738
	// (set) Token: 0x060057D1 RID: 22481 RVA: 0x001DD56C File Offset: 0x001DB76C
	public unsafe VideoKitCameraManager CameraManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001076 RID: 4214
	// (get) Token: 0x060057D2 RID: 22482 RVA: 0x001DD594 File Offset: 0x001DB794
	// (set) Token: 0x060057D3 RID: 22483 RVA: 0x001DD5C8 File Offset: 0x001DB7C8
	public unsafe VideoKitCameraView CameraView
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraView);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraView>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraView), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001077 RID: 4215
	// (get) Token: 0x060057D4 RID: 22484 RVA: 0x001DD5F0 File Offset: 0x001DB7F0
	// (set) Token: 0x060057D5 RID: 22485 RVA: 0x001DD624 File Offset: 0x001DB824
	public unsafe RawImage rawImage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_rawImage);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RawImage>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_rawImage), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001078 RID: 4216
	// (get) Token: 0x060057D6 RID: 22486 RVA: 0x001DD64C File Offset: 0x001DB84C
	// (set) Token: 0x060057D7 RID: 22487 RVA: 0x001DD680 File Offset: 0x001DB880
	public unsafe AspectRatioFitter field_Private_AspectRatioFitter_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_field_Private_AspectRatioFitter_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AspectRatioFitter>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_field_Private_AspectRatioFitter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001079 RID: 4217
	// (get) Token: 0x060057D8 RID: 22488 RVA: 0x001DD6A8 File Offset: 0x001DB8A8
	// (set) Token: 0x060057D9 RID: 22489 RVA: 0x001DD6DC File Offset: 0x001DB8DC
	public unsafe AVProLiveCameraManager AVProCameraManagerComponent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProCameraManagerComponent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AVProLiveCameraManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProCameraManagerComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700107A RID: 4218
	// (get) Token: 0x060057DA RID: 22490 RVA: 0x001DD704 File Offset: 0x001DB904
	// (set) Token: 0x060057DB RID: 22491 RVA: 0x001DD738 File Offset: 0x001DB938
	public unsafe AVProLiveCamera AVProLiveCameraComponent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProLiveCameraComponent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AVProLiveCamera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProLiveCameraComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700107B RID: 4219
	// (get) Token: 0x060057DC RID: 22492 RVA: 0x001DD760 File Offset: 0x001DB960
	// (set) Token: 0x060057DD RID: 22493 RVA: 0x001DD794 File Offset: 0x001DB994
	public unsafe AVProLiveCameraMaterialApply AVProCameraMaterialComponent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProCameraMaterialComponent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AVProLiveCameraMaterialApply>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProCameraMaterialComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700107C RID: 4220
	// (get) Token: 0x060057DE RID: 22494 RVA: 0x001DD7BC File Offset: 0x001DB9BC
	// (set) Token: 0x060057DF RID: 22495 RVA: 0x001DD7F0 File Offset: 0x001DB9F0
	public unsafe Material AVProLiveCameraMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProLiveCameraMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_AVProLiveCameraMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700107D RID: 4221
	// (get) Token: 0x060057E0 RID: 22496 RVA: 0x001DD818 File Offset: 0x001DBA18
	// (set) Token: 0x060057E1 RID: 22497 RVA: 0x001DD84C File Offset: 0x001DBA4C
	public unsafe GameObject CameraViewCanvas
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraViewCanvas);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraViewCanvas), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700107E RID: 4222
	// (get) Token: 0x060057E2 RID: 22498 RVA: 0x001DD874 File Offset: 0x001DBA74
	// (set) Token: 0x060057E3 RID: 22499 RVA: 0x001DD89C File Offset: 0x001DBA9C
	public unsafe float CameraAspect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraAspect);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.NativeFieldInfoPtr_CameraAspect)) = value;
		}
	}

	// Token: 0x040047EC RID: 18412
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_LiveCamera_0;

	// Token: 0x040047ED RID: 18413
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_LiveCamera_1;

	// Token: 0x040047EE RID: 18414
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_WebCamTexture_0;

	// Token: 0x040047EF RID: 18415
	private static readonly IntPtr NativeFieldInfoPtr_CameraManager;

	// Token: 0x040047F0 RID: 18416
	private static readonly IntPtr NativeFieldInfoPtr_CameraView;

	// Token: 0x040047F1 RID: 18417
	private static readonly IntPtr NativeFieldInfoPtr_rawImage;

	// Token: 0x040047F2 RID: 18418
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AspectRatioFitter_0;

	// Token: 0x040047F3 RID: 18419
	private static readonly IntPtr NativeFieldInfoPtr_AVProCameraManagerComponent;

	// Token: 0x040047F4 RID: 18420
	private static readonly IntPtr NativeFieldInfoPtr_AVProLiveCameraComponent;

	// Token: 0x040047F5 RID: 18421
	private static readonly IntPtr NativeFieldInfoPtr_AVProCameraMaterialComponent;

	// Token: 0x040047F6 RID: 18422
	private static readonly IntPtr NativeFieldInfoPtr_AVProLiveCameraMaterial;

	// Token: 0x040047F7 RID: 18423
	private static readonly IntPtr NativeFieldInfoPtr_CameraViewCanvas;

	// Token: 0x040047F8 RID: 18424
	private static readonly IntPtr NativeFieldInfoPtr_CameraAspect;

	// Token: 0x040047F9 RID: 18425
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_0;

	// Token: 0x040047FA RID: 18426
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_0;

	// Token: 0x040047FB RID: 18427
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_0;

	// Token: 0x040047FC RID: 18428
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_1;

	// Token: 0x040047FD RID: 18429
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_1;

	// Token: 0x040047FE RID: 18430
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040047FF RID: 18431
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04004800 RID: 18432
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04004801 RID: 18433
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04004802 RID: 18434
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_1;

	// Token: 0x04004803 RID: 18435
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_LiveCamera_PDM_0;

	// Token: 0x04004804 RID: 18436
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_2;

	// Token: 0x04004805 RID: 18437
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_3;

	// Token: 0x04004806 RID: 18438
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04004807 RID: 18439
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_0;

	// Token: 0x04004808 RID: 18440
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_2;

	// Token: 0x04004809 RID: 18441
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x0400480A RID: 18442
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_4;

	// Token: 0x0400480B RID: 18443
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_5;

	// Token: 0x0400480C RID: 18444
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_2;

	// Token: 0x0400480D RID: 18445
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x0400480E RID: 18446
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_1;

	// Token: 0x0400480F RID: 18447
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_3;

	// Token: 0x04004810 RID: 18448
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_4;

	// Token: 0x04004811 RID: 18449
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04004812 RID: 18450
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_0;

	// Token: 0x04004813 RID: 18451
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_2;

	// Token: 0x04004814 RID: 18452
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_5;

	// Token: 0x04004815 RID: 18453
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_3;

	// Token: 0x04004816 RID: 18454
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04004817 RID: 18455
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04004818 RID: 18456
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_3;

	// Token: 0x04004819 RID: 18457
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_6;

	// Token: 0x0400481A RID: 18458
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_4;

	// Token: 0x0400481B RID: 18459
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_1;

	// Token: 0x0400481C RID: 18460
	private static readonly IntPtr NativeMethodInfoPtr_FindInputAndStartCamera_Public_Void_0;

	// Token: 0x0400481D RID: 18461
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_7;

	// Token: 0x0400481E RID: 18462
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_6;

	// Token: 0x0400481F RID: 18463
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_8;

	// Token: 0x04004820 RID: 18464
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x04004821 RID: 18465
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x04004822 RID: 18466
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_4;

	// Token: 0x04004823 RID: 18467
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x04004824 RID: 18468
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_7;

	// Token: 0x04004825 RID: 18469
	private static readonly IntPtr NativeMethodInfoPtr_StopCamera_Public_Void_0;

	// Token: 0x04004826 RID: 18470
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04004827 RID: 18471
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x04004828 RID: 18472
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x04004829 RID: 18473
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x0400482A RID: 18474
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_LiveCamera_0;

	// Token: 0x0400482B RID: 18475
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x0400482C RID: 18476
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x0400482D RID: 18477
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x0400482E RID: 18478
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

	// Token: 0x0400482F RID: 18479
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_2;

	// Token: 0x04004830 RID: 18480
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_9;

	// Token: 0x04004831 RID: 18481
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04004832 RID: 18482
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_3;

	// Token: 0x04004833 RID: 18483
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_8;

	// Token: 0x04004834 RID: 18484
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04004835 RID: 18485
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_4;

	// Token: 0x04004836 RID: 18486
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04004837 RID: 18487
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_5;

	// Token: 0x04004838 RID: 18488
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04004839 RID: 18489
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_5;

	// Token: 0x0400483A RID: 18490
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_WebCamTexture_0;

	// Token: 0x0400483B RID: 18491
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

	// Token: 0x0400483C RID: 18492
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

	// Token: 0x0400483D RID: 18493
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_6;

	// Token: 0x0400483E RID: 18494
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_9;

	// Token: 0x0400483F RID: 18495
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

	// Token: 0x04004840 RID: 18496
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_5;

	// Token: 0x04004841 RID: 18497
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

	// Token: 0x04004842 RID: 18498
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04004843 RID: 18499
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04004844 RID: 18500
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_7;

	// Token: 0x04004845 RID: 18501
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

	// Token: 0x04004846 RID: 18502
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_8;

	// Token: 0x04004847 RID: 18503
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_10;

	// Token: 0x04004848 RID: 18504
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_9;

	// Token: 0x04004849 RID: 18505
	private static readonly IntPtr NativeMethodInfoPtr_get_webCamTexture_Public_get_WebCamTexture_0;

	// Token: 0x0400484A RID: 18506
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

	// Token: 0x0400484B RID: 18507
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_21;

	// Token: 0x0400484C RID: 18508
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_22;

	// Token: 0x0400484D RID: 18509
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_10;

	// Token: 0x0400484E RID: 18510
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_23;

	// Token: 0x0400484F RID: 18511
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_6;

	// Token: 0x04004850 RID: 18512
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_24;

	// Token: 0x04004851 RID: 18513
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_11;

	// Token: 0x04004852 RID: 18514
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x04004853 RID: 18515
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_25;

	// Token: 0x04004854 RID: 18516
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_11;

	// Token: 0x04004855 RID: 18517
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_12;

	// Token: 0x04004856 RID: 18518
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_12;

	// Token: 0x04004857 RID: 18519
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_26;

	// Token: 0x04004858 RID: 18520
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_13;

	// Token: 0x04004859 RID: 18521
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_10;

	// Token: 0x0400485A RID: 18522
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_14;

	// Token: 0x0400485B RID: 18523
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_6;

	// Token: 0x0400485C RID: 18524
	private static readonly IntPtr NativeMethodInfoPtr_StartCamera_Public_IEnumerator_Boolean_0;

	// Token: 0x0400485D RID: 18525
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_7;

	// Token: 0x0400485E RID: 18526
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_7;

	// Token: 0x0400485F RID: 18527
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_15;

	// Token: 0x04004860 RID: 18528
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_LiveCamera_PDM_11;

	// Token: 0x04004861 RID: 18529
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_27;

	// Token: 0x04004862 RID: 18530
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_28;

	// Token: 0x04004863 RID: 18531
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_29;

	// Token: 0x04004864 RID: 18532
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_11;

	// Token: 0x04004865 RID: 18533
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_12;

	// Token: 0x04004866 RID: 18534
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_PDM_13;

	// Token: 0x04004867 RID: 18535
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_8;

	// Token: 0x04004868 RID: 18536
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_13;

	// Token: 0x04004869 RID: 18537
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_30;

	// Token: 0x0400486A RID: 18538
	private static readonly IntPtr NativeMethodInfoPtr_StartCameraAsync_Public_Void_0;

	// Token: 0x0400486B RID: 18539
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_8;

	// Token: 0x0400486C RID: 18540
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_16;

	// Token: 0x0400486D RID: 18541
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_WebCamTexture_9;

	// Token: 0x0400486E RID: 18542
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_31;

	// Token: 0x0400486F RID: 18543
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_WebCamTexture_14;

	// Token: 0x04004870 RID: 18544
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_32;

	// Token: 0x04004871 RID: 18545
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_LiveCamera_PDM_9;

	// Token: 0x020001E7 RID: 487
	[ObfuscatedName("LiveCamera/HIMKDLPCCMK")]
	public sealed class ObjectNPrivateSealedSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060057E4 RID: 22500 RVA: 0x001DD8C0 File Offset: 0x001DBAC0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060057E5 RID: 22501 RVA: 0x001DD90C File Offset: 0x001DBB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209330, XrefRangeEnd = 209333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060057E6 RID: 22502 RVA: 0x001DD95C File Offset: 0x001DBB5C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiUnique()
		{
			Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "HIMKDLPCCMK");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedSitiUnique>.NativeClassPtr);
			LiveCamera.ObjectNPrivateSealedSitiUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedSitiUnique>.NativeClassPtr, "timeWaitStarted");
			LiveCamera.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedSitiUnique>.NativeClassPtr, 100677666);
			LiveCamera.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedSitiUnique>.NativeClassPtr, 100677667);
		}

		// Token: 0x060057E7 RID: 22503 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x060057E8 RID: 22504 RVA: 0x001DD9C4 File Offset: 0x001DBBC4
		// (set) Token: 0x060057E9 RID: 22505 RVA: 0x001DD9EC File Offset: 0x001DBBEC
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedSitiUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedSitiUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x04004872 RID: 18546
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04004873 RID: 18547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004874 RID: 18548
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x020001E8 RID: 488
	[ObfuscatedName("LiveCamera/KBNICFDMBDF")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060057EA RID: 22506 RVA: 0x001DDA10 File Offset: 0x001DBC10
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060057EB RID: 22507 RVA: 0x001DDA70 File Offset: 0x001DBC70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060057EC RID: 22508 RVA: 0x001DDAB4 File Offset: 0x001DBCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209333, XrefRangeEnd = 209346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x060057ED RID: 22509 RVA: 0x001DDB04 File Offset: 0x001DBD04
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060057EE RID: 22510 RVA: 0x001DDB5C File Offset: 0x001DBD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209346, XrefRangeEnd = 209352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x060057EF RID: 22511 RVA: 0x001DDBA0 File Offset: 0x001DBDA0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x001DDBF8 File Offset: 0x001DBDF8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique()
		{
			Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "KBNICFDMBDF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr);
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, "<>1__state");
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, "<>2__current");
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, "<>4__this");
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_WithDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, "WithDelay");
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, 100677668);
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, 100677669);
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, 100677670);
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, 100677671);
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, 100677672);
			LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique>.NativeClassPtr, 100677673);
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x060057F2 RID: 22514 RVA: 0x001DDCEC File Offset: 0x001DBEEC
		// (set) Token: 0x060057F3 RID: 22515 RVA: 0x001DDD14 File Offset: 0x001DBF14
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x060057F4 RID: 22516 RVA: 0x001DDD38 File Offset: 0x001DBF38
		// (set) Token: 0x060057F5 RID: 22517 RVA: 0x001DDD6C File Offset: 0x001DBF6C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x060057F6 RID: 22518 RVA: 0x001DDD94 File Offset: 0x001DBF94
		// (set) Token: 0x060057F7 RID: 22519 RVA: 0x001DDDC8 File Offset: 0x001DBFC8
		public unsafe LiveCamera field_Public_LiveCamera_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x060057F8 RID: 22520 RVA: 0x001DDDF0 File Offset: 0x001DBFF0
		// (set) Token: 0x060057F9 RID: 22521 RVA: 0x001DDE18 File Offset: 0x001DC018
		public unsafe bool WithDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_WithDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObLiBoWiObObUnique.NativeFieldInfoPtr_WithDelay)) = value;
			}
		}

		// Token: 0x04004875 RID: 18549
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04004876 RID: 18550
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04004877 RID: 18551
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_LiveCamera_0;

		// Token: 0x04004878 RID: 18552
		private static readonly IntPtr NativeFieldInfoPtr_WithDelay;

		// Token: 0x04004879 RID: 18553
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400487A RID: 18554
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400487B RID: 18555
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400487C RID: 18556
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400487D RID: 18557
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400487E RID: 18558
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020001E9 RID: 489
	[ObfuscatedName("LiveCamera/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060057FA RID: 22522 RVA: 0x001DDE3C File Offset: 0x001DC03C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060057FB RID: 22523 RVA: 0x001DDE88 File Offset: 0x001DC088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209368, XrefRangeEnd = 209377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Method_Internal_Task_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeMethodInfoPtr_Method_Internal_Task_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060057FC RID: 22524 RVA: 0x001DDEE0 File Offset: 0x001DC0E0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique()
		{
			Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr);
			LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr, "<>9");
			LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr, "<>9__20_0");
			LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr, 100677675);
			LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeMethodInfoPtr_Method_Internal_Task_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr, 100677676);
		}

		// Token: 0x060057FD RID: 22525 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x060057FE RID: 22526 RVA: 0x001DDF5C File Offset: 0x001DC15C
		// (set) Token: 0x060057FF RID: 22527 RVA: 0x001DDF87 File Offset: 0x001DC187
		public unsafe static LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06005800 RID: 22528 RVA: 0x001DDF9C File Offset: 0x001DC19C
		// (set) Token: 0x06005801 RID: 22529 RVA: 0x001DDFC7 File Offset: 0x001DC1C7
		public unsafe static Func<Task> __9__20_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400487F RID: 18559
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04004880 RID: 18560
		private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

		// Token: 0x04004881 RID: 18561
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004882 RID: 18562
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Task_PDM_0;

		// Token: 0x020001EA RID: 490
		[ObfuscatedName("LiveCamera/<>c/<<FindInputAndStartCamera>b__20_0>d")]
		public sealed class __FindInputAndStartCamera_b__20_0_d : ValueType
		{
			// Token: 0x06005802 RID: 22530 RVA: 0x001DDFDC File Offset: 0x001DC1DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209352, XrefRangeEnd = 209364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005803 RID: 22531 RVA: 0x001DE024 File Offset: 0x001DC224
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209364, XrefRangeEnd = 209368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005804 RID: 22532 RVA: 0x001DE084 File Offset: 0x001DC284
			// Note: this type is marked as 'beforefieldinit'.
			static __FindInputAndStartCamera_b__20_0_d()
			{
				Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique>.NativeClassPtr, "<<FindInputAndStartCamera>b__20_0>d");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr);
				LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr, "<>1__state");
				LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr, "<>t__builder");
				LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr, "<>u__1");
				LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr, 100677677);
				LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr, 100677678);
			}

			// Token: 0x06005805 RID: 22533 RVA: 0x0000BB3E File Offset: 0x00009D3E
			public __FindInputAndStartCamera_b__20_0_d(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005806 RID: 22534 RVA: 0x001DE113 File Offset: 0x001DC313
			public __FindInputAndStartCamera_b__20_0_d()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d>.NativeClassPtr))
			{
			}

			// Token: 0x1700108A RID: 4234
			// (get) Token: 0x06005807 RID: 22535 RVA: 0x001DE128 File Offset: 0x001DC328
			// (set) Token: 0x06005808 RID: 22536 RVA: 0x001DE150 File Offset: 0x001DC350
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700108B RID: 4235
			// (get) Token: 0x06005809 RID: 22537 RVA: 0x001DE174 File Offset: 0x001DC374
			// (set) Token: 0x0600580A RID: 22538 RVA: 0x001DE1A6 File Offset: 0x001DC3A6
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700108C RID: 4236
			// (get) Token: 0x0600580B RID: 22539 RVA: 0x001DE1DC File Offset: 0x001DC3DC
			// (set) Token: 0x0600580C RID: 22540 RVA: 0x001DE20E File Offset: 0x001DC40E
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ObjectCompilerGeneratedNPrivateSealedObFu1TaUnique.__FindInputAndStartCamera_b__20_0_d.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004883 RID: 18563
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004884 RID: 18564
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004885 RID: 18565
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004886 RID: 18566
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004887 RID: 18567
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}

	// Token: 0x020001EB RID: 491
	[ObfuscatedName("LiveCamera/EKCLIIGDLIL")]
	public sealed class ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique : ValueType
	{
		// Token: 0x0600580D RID: 22541 RVA: 0x001DE244 File Offset: 0x001DC444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209377, XrefRangeEnd = 209427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x001DE28C File Offset: 0x001DC48C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209427, XrefRangeEnd = 209428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600580F RID: 22543 RVA: 0x001DE2EC File Offset: 0x001DC4EC
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique()
		{
			Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "EKCLIIGDLIL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr);
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, "<>1__state");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, "<>t__builder");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, "<>4__this");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, "<>u__1");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, "<>u__2");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, 100677679);
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr, 100677680);
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005811 RID: 22545 RVA: 0x001DE3A3 File Offset: 0x001DC5A3
		public ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique>.NativeClassPtr))
		{
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06005812 RID: 22546 RVA: 0x001DE3B8 File Offset: 0x001DC5B8
		// (set) Token: 0x06005813 RID: 22547 RVA: 0x001DE3E0 File Offset: 0x001DC5E0
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06005814 RID: 22548 RVA: 0x001DE404 File Offset: 0x001DC604
		// (set) Token: 0x06005815 RID: 22549 RVA: 0x001DE436 File Offset: 0x001DC636
		public AsyncVoidMethodBuilder __t__builder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___t__builder);
				return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06005816 RID: 22550 RVA: 0x001DE46C File Offset: 0x001DC66C
		// (set) Token: 0x06005817 RID: 22551 RVA: 0x001DE4A0 File Offset: 0x001DC6A0
		public unsafe LiveCamera field_Public_LiveCamera_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06005818 RID: 22552 RVA: 0x001DE4C8 File Offset: 0x001DC6C8
		// (set) Token: 0x06005819 RID: 22553 RVA: 0x001DE4FA File Offset: 0x001DC6FA
		public TaskAwaiter __u__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___u__1);
				return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x0600581A RID: 22554 RVA: 0x001DE530 File Offset: 0x001DC730
		// (set) Token: 0x0600581B RID: 22555 RVA: 0x001DE564 File Offset: 0x001DC764
		public unsafe TaskAwaiter<Il2CppReferenceArray<CameraDevice>> __u__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___u__2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<CameraDevice>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiTa1TaCaUnique.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004888 RID: 18568
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x04004889 RID: 18569
		private static readonly IntPtr NativeFieldInfoPtr___t__builder;

		// Token: 0x0400488A RID: 18570
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_LiveCamera_0;

		// Token: 0x0400488B RID: 18571
		private static readonly IntPtr NativeFieldInfoPtr___u__1;

		// Token: 0x0400488C RID: 18572
		private static readonly IntPtr NativeFieldInfoPtr___u__2;

		// Token: 0x0400488D RID: 18573
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400488E RID: 18574
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
	}

	// Token: 0x020001EC RID: 492
	[ObfuscatedName("LiveCamera/CPIAANOODBL")]
	public sealed class ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique : ValueType
	{
		// Token: 0x0600581C RID: 22556 RVA: 0x001DE58C File Offset: 0x001DC78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 209428, XrefRangeEnd = 209659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600581D RID: 22557 RVA: 0x001DE5D4 File Offset: 0x001DC7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x001DE634 File Offset: 0x001DC834
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique()
		{
			Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LiveCamera>.NativeClassPtr, "CPIAANOODBL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr);
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<>1__state");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<>t__builder");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<>4__this");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr__NoInput_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<NoInput>5__2");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<>u__1");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<>u__2");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr__timeWaitStarted2_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, "<timeWaitStarted2>5__3");
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, 100677681);
			LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr, 100677682);
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005820 RID: 22560 RVA: 0x001DE713 File Offset: 0x001DC913
		public ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique>.NativeClassPtr))
		{
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06005821 RID: 22561 RVA: 0x001DE728 File Offset: 0x001DC928
		// (set) Token: 0x06005822 RID: 22562 RVA: 0x001DE750 File Offset: 0x001DC950
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06005823 RID: 22563 RVA: 0x001DE774 File Offset: 0x001DC974
		// (set) Token: 0x06005824 RID: 22564 RVA: 0x001DE7A6 File Offset: 0x001DC9A6
		public AsyncVoidMethodBuilder __t__builder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___t__builder);
				return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06005825 RID: 22565 RVA: 0x001DE7DC File Offset: 0x001DC9DC
		// (set) Token: 0x06005826 RID: 22566 RVA: 0x001DE810 File Offset: 0x001DCA10
		public unsafe LiveCamera field_Public_LiveCamera_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiveCamera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr_field_Public_LiveCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06005827 RID: 22567 RVA: 0x001DE838 File Offset: 0x001DCA38
		// (set) Token: 0x06005828 RID: 22568 RVA: 0x001DE860 File Offset: 0x001DCA60
		public unsafe bool _NoInput_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr__NoInput_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr__NoInput_5__2)) = value;
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06005829 RID: 22569 RVA: 0x001DE884 File Offset: 0x001DCA84
		// (set) Token: 0x0600582A RID: 22570 RVA: 0x001DE8B8 File Offset: 0x001DCAB8
		public unsafe TaskAwaiter<Il2CppReferenceArray<CameraDevice>> __u__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___u__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<CameraDevice>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x0600582B RID: 22571 RVA: 0x001DE8E0 File Offset: 0x001DCAE0
		// (set) Token: 0x0600582C RID: 22572 RVA: 0x001DE912 File Offset: 0x001DCB12
		public TaskAwaiter __u__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___u__2);
				return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x0600582D RID: 22573 RVA: 0x001DE948 File Offset: 0x001DCB48
		// (set) Token: 0x0600582E RID: 22574 RVA: 0x001DE970 File Offset: 0x001DCB70
		public unsafe float _timeWaitStarted2_5__3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr__timeWaitStarted2_5__3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LiveCamera.ValueTypeNPrivateSealedIAsyncStateMachineInAsLiBoTa1CaSiTaUnique.NativeFieldInfoPtr__timeWaitStarted2_5__3)) = value;
			}
		}

		// Token: 0x0400488F RID: 18575
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x04004890 RID: 18576
		private static readonly IntPtr NativeFieldInfoPtr___t__builder;

		// Token: 0x04004891 RID: 18577
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_LiveCamera_0;

		// Token: 0x04004892 RID: 18578
		private static readonly IntPtr NativeFieldInfoPtr__NoInput_5__2;

		// Token: 0x04004893 RID: 18579
		private static readonly IntPtr NativeFieldInfoPtr___u__1;

		// Token: 0x04004894 RID: 18580
		private static readonly IntPtr NativeFieldInfoPtr___u__2;

		// Token: 0x04004895 RID: 18581
		private static readonly IntPtr NativeFieldInfoPtr__timeWaitStarted2_5__3;

		// Token: 0x04004896 RID: 18582
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

		// Token: 0x04004897 RID: 18583
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
	}
}
