using System;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

// Token: 0x02000040 RID: 64
public class ForieroDebug : Settings<ForieroDebug>
{
	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x0600029C RID: 668 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
	// (set) Token: 0x0600029D RID: 669 RVA: 0x0000C708 File Offset: 0x0000A908
	public unsafe static bool Debug
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115700, XrefRangeEnd = 1115703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Debug_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115703, XrefRangeEnd = 1115712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Debug_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x0600029E RID: 670 RVA: 0x0000C750 File Offset: 0x0000A950
	// (set) Token: 0x0600029F RID: 671 RVA: 0x0000C794 File Offset: 0x0000A994
	public unsafe static bool General
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115712, XrefRangeEnd = 1115715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_General_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115715, XrefRangeEnd = 1115718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_General_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000C7DC File Offset: 0x0000A9DC
	// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000C820 File Offset: 0x0000AA20
	public unsafe static bool Player
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115718, XrefRangeEnd = 1115721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Player_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115721, XrefRangeEnd = 1115724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Player_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000C868 File Offset: 0x0000AA68
	// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000C8AC File Offset: 0x0000AAAC
	public unsafe static bool Languages
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115724, XrefRangeEnd = 1115727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Languages_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115727, XrefRangeEnd = 1115730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Languages_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000C8F4 File Offset: 0x0000AAF4
	// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000C938 File Offset: 0x0000AB38
	public unsafe static bool InAppPurchases
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115730, XrefRangeEnd = 1115733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_InAppPurchases_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115733, XrefRangeEnd = 1115736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_InAppPurchases_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000C980 File Offset: 0x0000AB80
	// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
	public unsafe static bool UI
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115736, XrefRangeEnd = 1115739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_UI_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115739, XrefRangeEnd = 1115742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_UI_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000CA0C File Offset: 0x0000AC0C
	// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000CA50 File Offset: 0x0000AC50
	public unsafe static bool Camera
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115742, XrefRangeEnd = 1115745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Camera_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115745, XrefRangeEnd = 1115748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Camera_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x060002AA RID: 682 RVA: 0x0000CA98 File Offset: 0x0000AC98
	// (set) Token: 0x060002AB RID: 683 RVA: 0x0000CADC File Offset: 0x0000ACDC
	public unsafe static bool GameViewColliders2D
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115748, XrefRangeEnd = 1115751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_GameViewColliders2D_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115751, XrefRangeEnd = 1115754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_GameViewColliders2D_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x060002AC RID: 684 RVA: 0x0000CB24 File Offset: 0x0000AD24
	// (set) Token: 0x060002AD RID: 685 RVA: 0x0000CB68 File Offset: 0x0000AD68
	public unsafe static bool Interactive
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115754, XrefRangeEnd = 1115757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Interactive_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115757, XrefRangeEnd = 1115760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Interactive_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x060002AE RID: 686 RVA: 0x0000CBB0 File Offset: 0x0000ADB0
	// (set) Token: 0x060002AF RID: 687 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
	public unsafe static bool Environment
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115760, XrefRangeEnd = 1115763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Environment_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115763, XrefRangeEnd = 1115766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Environment_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000CC3C File Offset: 0x0000AE3C
	// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000CC80 File Offset: 0x0000AE80
	public unsafe static bool CodePerformance
	{
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1115769, RefRangeEnd = 1115779, XrefRangeStart = 1115766, XrefRangeEnd = 1115769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_CodePerformance_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115779, XrefRangeEnd = 1115782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_CodePerformance_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
	// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000CD0C File Offset: 0x0000AF0C
	public unsafe static bool Rendering
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115782, XrefRangeEnd = 1115785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Rendering_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115785, XrefRangeEnd = 1115788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Rendering_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000CD54 File Offset: 0x0000AF54
	// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000CD98 File Offset: 0x0000AF98
	public unsafe static bool prop_Boolean_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115788, XrefRangeEnd = 1115791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_VFX_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115791, XrefRangeEnd = 1115794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_VFX_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
	// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000CE24 File Offset: 0x0000B024
	public unsafe static bool Audio
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115794, XrefRangeEnd = 1115797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_Audio_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115797, XrefRangeEnd = 1115800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_Audio_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000CE6C File Offset: 0x0000B06C
	// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
	public unsafe static bool prop_Boolean_1
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115800, XrefRangeEnd = 1115803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_FMOD_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115803, XrefRangeEnd = 1115806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_FMOD_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x060002BA RID: 698 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
	// (set) Token: 0x060002BB RID: 699 RVA: 0x0000CF3C File Offset: 0x0000B13C
	public unsafe static bool WWise
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115806, XrefRangeEnd = 1115809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_WWise_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115809, XrefRangeEnd = 1115812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_WWise_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x060002BC RID: 700 RVA: 0x0000CF84 File Offset: 0x0000B184
	// (set) Token: 0x060002BD RID: 701 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
	public unsafe static bool prop_Boolean_2
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115812, XrefRangeEnd = 1115815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_STEAM_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115815, XrefRangeEnd = 1115818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_STEAM_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060002BE RID: 702 RVA: 0x0000D010 File Offset: 0x0000B210
	// (set) Token: 0x060002BF RID: 703 RVA: 0x0000D054 File Offset: 0x0000B254
	public unsafe static bool AppleAppStore
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115818, XrefRangeEnd = 1115821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_get_AppleAppStore_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115821, XrefRangeEnd = 1115824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_set_AppleAppStore_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0000D09C File Offset: 0x0000B29C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115824, XrefRangeEnd = 1115834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitBefore()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_InitBefore_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115834, XrefRangeEnd = 1115849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitAfter()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr_InitAfter_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0000D104 File Offset: 0x0000B304
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115849, XrefRangeEnd = 1115852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ForieroDebug()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroDebug.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0000D150 File Offset: 0x0000B350
	// Note: this type is marked as 'beforefieldinit'.
	static ForieroDebug()
	{
		Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ForieroDebug");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr);
		ForieroDebug.NativeFieldInfoPtr_debug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "debug");
		ForieroDebug.NativeFieldInfoPtr_general = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "general");
		ForieroDebug.NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "player");
		ForieroDebug.NativeFieldInfoPtr_languages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "languages");
		ForieroDebug.NativeFieldInfoPtr_inAppPurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "inAppPurchases");
		ForieroDebug.NativeFieldInfoPtr_ui = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "ui");
		ForieroDebug.NativeFieldInfoPtr_camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "camera");
		ForieroDebug.NativeFieldInfoPtr_gameViewColliders2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "gameViewColliders2D");
		ForieroDebug.NativeFieldInfoPtr_interactive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "interactive");
		ForieroDebug.NativeFieldInfoPtr_environment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "environment");
		ForieroDebug.NativeFieldInfoPtr_codePerformance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "codePerformance");
		ForieroDebug.NativeFieldInfoPtr_rendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "rendering");
		ForieroDebug.NativeFieldInfoPtr_vfx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "vfx");
		ForieroDebug.NativeFieldInfoPtr_audio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "audio");
		ForieroDebug.NativeFieldInfoPtr_fmod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "fmod");
		ForieroDebug.NativeFieldInfoPtr_wwise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "wwise");
		ForieroDebug.NativeFieldInfoPtr_steam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "steam");
		ForieroDebug.NativeFieldInfoPtr_appleAppStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, "appleAppStore");
		ForieroDebug.NativeMethodInfoPtr_get_Debug_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663526);
		ForieroDebug.NativeMethodInfoPtr_set_Debug_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663527);
		ForieroDebug.NativeMethodInfoPtr_get_General_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663528);
		ForieroDebug.NativeMethodInfoPtr_set_General_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663529);
		ForieroDebug.NativeMethodInfoPtr_get_Player_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663530);
		ForieroDebug.NativeMethodInfoPtr_set_Player_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663531);
		ForieroDebug.NativeMethodInfoPtr_get_Languages_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663532);
		ForieroDebug.NativeMethodInfoPtr_set_Languages_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663533);
		ForieroDebug.NativeMethodInfoPtr_get_InAppPurchases_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663534);
		ForieroDebug.NativeMethodInfoPtr_set_InAppPurchases_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663535);
		ForieroDebug.NativeMethodInfoPtr_get_UI_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663536);
		ForieroDebug.NativeMethodInfoPtr_set_UI_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663537);
		ForieroDebug.NativeMethodInfoPtr_get_Camera_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663538);
		ForieroDebug.NativeMethodInfoPtr_set_Camera_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663539);
		ForieroDebug.NativeMethodInfoPtr_get_GameViewColliders2D_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663540);
		ForieroDebug.NativeMethodInfoPtr_set_GameViewColliders2D_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663541);
		ForieroDebug.NativeMethodInfoPtr_get_Interactive_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663542);
		ForieroDebug.NativeMethodInfoPtr_set_Interactive_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663543);
		ForieroDebug.NativeMethodInfoPtr_get_Environment_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663544);
		ForieroDebug.NativeMethodInfoPtr_set_Environment_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663545);
		ForieroDebug.NativeMethodInfoPtr_get_CodePerformance_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663546);
		ForieroDebug.NativeMethodInfoPtr_set_CodePerformance_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663547);
		ForieroDebug.NativeMethodInfoPtr_get_Rendering_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663548);
		ForieroDebug.NativeMethodInfoPtr_set_Rendering_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663549);
		ForieroDebug.NativeMethodInfoPtr_get_VFX_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663550);
		ForieroDebug.NativeMethodInfoPtr_set_VFX_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663551);
		ForieroDebug.NativeMethodInfoPtr_get_Audio_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663552);
		ForieroDebug.NativeMethodInfoPtr_set_Audio_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663553);
		ForieroDebug.NativeMethodInfoPtr_get_FMOD_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663554);
		ForieroDebug.NativeMethodInfoPtr_set_FMOD_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663555);
		ForieroDebug.NativeMethodInfoPtr_get_WWise_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663556);
		ForieroDebug.NativeMethodInfoPtr_set_WWise_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663557);
		ForieroDebug.NativeMethodInfoPtr_get_STEAM_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663558);
		ForieroDebug.NativeMethodInfoPtr_set_STEAM_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663559);
		ForieroDebug.NativeMethodInfoPtr_get_AppleAppStore_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663560);
		ForieroDebug.NativeMethodInfoPtr_set_AppleAppStore_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663561);
		ForieroDebug.NativeMethodInfoPtr_InitBefore_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663562);
		ForieroDebug.NativeMethodInfoPtr_InitAfter_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663563);
		ForieroDebug.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroDebug>.NativeClassPtr, 100663564);
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0000D5F4 File Offset: 0x0000B7F4
	public ForieroDebug(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000D600 File Offset: 0x0000B800
	// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000D628 File Offset: 0x0000B828
	public unsafe bool debug
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_debug);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_debug)) = value;
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000D64C File Offset: 0x0000B84C
	// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000D674 File Offset: 0x0000B874
	public unsafe bool general
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_general);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_general)) = value;
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000D698 File Offset: 0x0000B898
	// (set) Token: 0x060002CA RID: 714 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
	public unsafe bool player
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_player);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_player)) = value;
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060002CB RID: 715 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
	// (set) Token: 0x060002CC RID: 716 RVA: 0x0000D70C File Offset: 0x0000B90C
	public unsafe bool languages
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_languages);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_languages)) = value;
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060002CD RID: 717 RVA: 0x0000D730 File Offset: 0x0000B930
	// (set) Token: 0x060002CE RID: 718 RVA: 0x0000D758 File Offset: 0x0000B958
	public unsafe bool inAppPurchases
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_inAppPurchases);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_inAppPurchases)) = value;
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060002CF RID: 719 RVA: 0x0000D77C File Offset: 0x0000B97C
	// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000D7A4 File Offset: 0x0000B9A4
	public unsafe bool ui
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_ui);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_ui)) = value;
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000D7C8 File Offset: 0x0000B9C8
	// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
	public unsafe bool camera
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_camera);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_camera)) = value;
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000D814 File Offset: 0x0000BA14
	// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000D83C File Offset: 0x0000BA3C
	public unsafe bool gameViewColliders2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_gameViewColliders2D);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_gameViewColliders2D)) = value;
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000D860 File Offset: 0x0000BA60
	// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000D888 File Offset: 0x0000BA88
	public unsafe bool interactive
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_interactive);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_interactive)) = value;
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000D8AC File Offset: 0x0000BAAC
	// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000D8D4 File Offset: 0x0000BAD4
	public unsafe bool environment
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_environment);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_environment)) = value;
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000D8F8 File Offset: 0x0000BAF8
	// (set) Token: 0x060002DA RID: 730 RVA: 0x0000D920 File Offset: 0x0000BB20
	public unsafe bool codePerformance
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_codePerformance);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_codePerformance)) = value;
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060002DB RID: 731 RVA: 0x0000D944 File Offset: 0x0000BB44
	// (set) Token: 0x060002DC RID: 732 RVA: 0x0000D96C File Offset: 0x0000BB6C
	public unsafe bool rendering
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_rendering);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_rendering)) = value;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x060002DD RID: 733 RVA: 0x0000D990 File Offset: 0x0000BB90
	// (set) Token: 0x060002DE RID: 734 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
	public unsafe bool vfx
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_vfx);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_vfx)) = value;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x060002DF RID: 735 RVA: 0x0000D9DC File Offset: 0x0000BBDC
	// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000DA04 File Offset: 0x0000BC04
	public unsafe bool audio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_audio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_audio)) = value;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000DA28 File Offset: 0x0000BC28
	// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000DA50 File Offset: 0x0000BC50
	public unsafe bool fmod
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_fmod);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_fmod)) = value;
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000DA74 File Offset: 0x0000BC74
	// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000DA9C File Offset: 0x0000BC9C
	public unsafe bool wwise
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_wwise);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_wwise)) = value;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000DAC0 File Offset: 0x0000BCC0
	// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000DAE8 File Offset: 0x0000BCE8
	public unsafe bool steam
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_steam);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_steam)) = value;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000DB0C File Offset: 0x0000BD0C
	// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000DB34 File Offset: 0x0000BD34
	public unsafe bool appleAppStore
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_appleAppStore);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroDebug.NativeFieldInfoPtr_appleAppStore)) = value;
		}
	}

	// Token: 0x040001B1 RID: 433
	private static readonly IntPtr NativeFieldInfoPtr_debug;

	// Token: 0x040001B2 RID: 434
	private static readonly IntPtr NativeFieldInfoPtr_general;

	// Token: 0x040001B3 RID: 435
	private static readonly IntPtr NativeFieldInfoPtr_player;

	// Token: 0x040001B4 RID: 436
	private static readonly IntPtr NativeFieldInfoPtr_languages;

	// Token: 0x040001B5 RID: 437
	private static readonly IntPtr NativeFieldInfoPtr_inAppPurchases;

	// Token: 0x040001B6 RID: 438
	private static readonly IntPtr NativeFieldInfoPtr_ui;

	// Token: 0x040001B7 RID: 439
	private static readonly IntPtr NativeFieldInfoPtr_camera;

	// Token: 0x040001B8 RID: 440
	private static readonly IntPtr NativeFieldInfoPtr_gameViewColliders2D;

	// Token: 0x040001B9 RID: 441
	private static readonly IntPtr NativeFieldInfoPtr_interactive;

	// Token: 0x040001BA RID: 442
	private static readonly IntPtr NativeFieldInfoPtr_environment;

	// Token: 0x040001BB RID: 443
	private static readonly IntPtr NativeFieldInfoPtr_codePerformance;

	// Token: 0x040001BC RID: 444
	private static readonly IntPtr NativeFieldInfoPtr_rendering;

	// Token: 0x040001BD RID: 445
	private static readonly IntPtr NativeFieldInfoPtr_vfx;

	// Token: 0x040001BE RID: 446
	private static readonly IntPtr NativeFieldInfoPtr_audio;

	// Token: 0x040001BF RID: 447
	private static readonly IntPtr NativeFieldInfoPtr_fmod;

	// Token: 0x040001C0 RID: 448
	private static readonly IntPtr NativeFieldInfoPtr_wwise;

	// Token: 0x040001C1 RID: 449
	private static readonly IntPtr NativeFieldInfoPtr_steam;

	// Token: 0x040001C2 RID: 450
	private static readonly IntPtr NativeFieldInfoPtr_appleAppStore;

	// Token: 0x040001C3 RID: 451
	private static readonly IntPtr NativeMethodInfoPtr_get_Debug_Public_Static_get_Boolean_0;

	// Token: 0x040001C4 RID: 452
	private static readonly IntPtr NativeMethodInfoPtr_set_Debug_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001C5 RID: 453
	private static readonly IntPtr NativeMethodInfoPtr_get_General_Public_Static_get_Boolean_0;

	// Token: 0x040001C6 RID: 454
	private static readonly IntPtr NativeMethodInfoPtr_set_General_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001C7 RID: 455
	private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_Static_get_Boolean_0;

	// Token: 0x040001C8 RID: 456
	private static readonly IntPtr NativeMethodInfoPtr_set_Player_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001C9 RID: 457
	private static readonly IntPtr NativeMethodInfoPtr_get_Languages_Public_Static_get_Boolean_0;

	// Token: 0x040001CA RID: 458
	private static readonly IntPtr NativeMethodInfoPtr_set_Languages_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001CB RID: 459
	private static readonly IntPtr NativeMethodInfoPtr_get_InAppPurchases_Public_Static_get_Boolean_0;

	// Token: 0x040001CC RID: 460
	private static readonly IntPtr NativeMethodInfoPtr_set_InAppPurchases_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001CD RID: 461
	private static readonly IntPtr NativeMethodInfoPtr_get_UI_Public_Static_get_Boolean_0;

	// Token: 0x040001CE RID: 462
	private static readonly IntPtr NativeMethodInfoPtr_set_UI_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001CF RID: 463
	private static readonly IntPtr NativeMethodInfoPtr_get_Camera_Public_Static_get_Boolean_0;

	// Token: 0x040001D0 RID: 464
	private static readonly IntPtr NativeMethodInfoPtr_set_Camera_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001D1 RID: 465
	private static readonly IntPtr NativeMethodInfoPtr_get_GameViewColliders2D_Public_Static_get_Boolean_0;

	// Token: 0x040001D2 RID: 466
	private static readonly IntPtr NativeMethodInfoPtr_set_GameViewColliders2D_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001D3 RID: 467
	private static readonly IntPtr NativeMethodInfoPtr_get_Interactive_Public_Static_get_Boolean_0;

	// Token: 0x040001D4 RID: 468
	private static readonly IntPtr NativeMethodInfoPtr_set_Interactive_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001D5 RID: 469
	private static readonly IntPtr NativeMethodInfoPtr_get_Environment_Public_Static_get_Boolean_0;

	// Token: 0x040001D6 RID: 470
	private static readonly IntPtr NativeMethodInfoPtr_set_Environment_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001D7 RID: 471
	private static readonly IntPtr NativeMethodInfoPtr_get_CodePerformance_Public_Static_get_Boolean_0;

	// Token: 0x040001D8 RID: 472
	private static readonly IntPtr NativeMethodInfoPtr_set_CodePerformance_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001D9 RID: 473
	private static readonly IntPtr NativeMethodInfoPtr_get_Rendering_Public_Static_get_Boolean_0;

	// Token: 0x040001DA RID: 474
	private static readonly IntPtr NativeMethodInfoPtr_set_Rendering_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001DB RID: 475
	private static readonly IntPtr NativeMethodInfoPtr_get_VFX_Public_Static_get_Boolean_0;

	// Token: 0x040001DC RID: 476
	private static readonly IntPtr NativeMethodInfoPtr_set_VFX_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001DD RID: 477
	private static readonly IntPtr NativeMethodInfoPtr_get_Audio_Public_Static_get_Boolean_0;

	// Token: 0x040001DE RID: 478
	private static readonly IntPtr NativeMethodInfoPtr_set_Audio_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001DF RID: 479
	private static readonly IntPtr NativeMethodInfoPtr_get_FMOD_Public_Static_get_Boolean_0;

	// Token: 0x040001E0 RID: 480
	private static readonly IntPtr NativeMethodInfoPtr_set_FMOD_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001E1 RID: 481
	private static readonly IntPtr NativeMethodInfoPtr_get_WWise_Public_Static_get_Boolean_0;

	// Token: 0x040001E2 RID: 482
	private static readonly IntPtr NativeMethodInfoPtr_set_WWise_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001E3 RID: 483
	private static readonly IntPtr NativeMethodInfoPtr_get_STEAM_Public_Static_get_Boolean_0;

	// Token: 0x040001E4 RID: 484
	private static readonly IntPtr NativeMethodInfoPtr_set_STEAM_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001E5 RID: 485
	private static readonly IntPtr NativeMethodInfoPtr_get_AppleAppStore_Public_Static_get_Boolean_0;

	// Token: 0x040001E6 RID: 486
	private static readonly IntPtr NativeMethodInfoPtr_set_AppleAppStore_Public_Static_set_Void_Boolean_0;

	// Token: 0x040001E7 RID: 487
	private static readonly IntPtr NativeMethodInfoPtr_InitBefore_Public_Static_Void_0;

	// Token: 0x040001E8 RID: 488
	private static readonly IntPtr NativeMethodInfoPtr_InitAfter_Public_Static_Void_0;

	// Token: 0x040001E9 RID: 489
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
