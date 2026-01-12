using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public sealed class GUIStyleState : Object
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00012E40 File Offset: 0x00011040
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x000128A0 File Offset: 0x00010AA0
		public unsafe Texture2D background
		{
			get
			{
				IntPtr intPtr = GUIStyleState.get_backgroundDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 1087939, RefRangeEnd = 1087969, XrefRangeStart = 1087937, XrefRangeEnd = 1087939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_set_background_Public_set_Void_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000128FC File Offset: 0x00010AFC
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0001294C File Offset: 0x00010B4C
		public unsafe Color textColor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1087971, RefRangeEnd = 1087973, XrefRangeStart = 1087969, XrefRangeEnd = 1087971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_get_textColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(39)]
			[CachedScanResults(RefRangeStart = 1087975, RefRangeEnd = 1088014, XrefRangeStart = 1087973, XrefRangeEnd = 1087975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_set_textColor_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000129A0 File Offset: 0x00010BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088014, XrefRangeEnd = 1088016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_Init_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x000129E4 File Offset: 0x00010BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088016, XrefRangeEnd = 1088018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_Cleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012A28 File Offset: 0x00010C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088018, XrefRangeEnd = 1088021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIStyleState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00012A74 File Offset: 0x00010C74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 760639, RefRangeEnd = 760642, XrefRangeStart = 760639, XrefRangeEnd = 760642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIStyleState(GUIStyle sourceStyle, IntPtr source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceStyle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr__ctor_Private_Void_GUIStyle_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00012AEC File Offset: 0x00010CEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1088026, RefRangeEnd = 1088029, XrefRangeStart = 1088021, XrefRangeEnd = 1088026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceStyle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_GetGUIStyleState_Internal_Static_GUIStyleState_GUIStyle_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr3) : null;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012B60 File Offset: 0x00010D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088029, XrefRangeEnd = 1088036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00012BA4 File Offset: 0x00010DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088036, XrefRangeEnd = 1088038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_textColor_Injected(out Color ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_get_textColor_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00012BFC File Offset: 0x00010DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088038, XrefRangeEnd = 1088040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_textColor_Injected(ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyleState.NativeMethodInfoPtr_set_textColor_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012C54 File Offset: 0x00010E54
		// Note: this type is marked as 'beforefieldinit'.
		static GUIStyleState()
		{
			Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIStyleState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr);
			GUIStyleState.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, "m_Ptr");
			GUIStyleState.NativeFieldInfoPtr_m_SourceStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, "m_SourceStyle");
			GUIStyleState.NativeMethodInfoPtr_set_background_Public_set_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663671);
			GUIStyleState.NativeMethodInfoPtr_get_textColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663672);
			GUIStyleState.NativeMethodInfoPtr_set_textColor_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663673);
			GUIStyleState.NativeMethodInfoPtr_Init_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663674);
			GUIStyleState.NativeMethodInfoPtr_Cleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663675);
			GUIStyleState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663676);
			GUIStyleState.NativeMethodInfoPtr__ctor_Private_Void_GUIStyle_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663677);
			GUIStyleState.NativeMethodInfoPtr_GetGUIStyleState_Internal_Static_GUIStyleState_GUIStyle_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663678);
			GUIStyleState.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663679);
			GUIStyleState.NativeMethodInfoPtr_get_textColor_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663680);
			GUIStyleState.NativeMethodInfoPtr_set_textColor_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyleState>.NativeClassPtr, 100663681);
			GUIStyleState.get_backgroundDelegateField = IL2CPP.ResolveICall<GUIStyleState.get_backgroundDelegate>("UnityEngine.GUIStyleState::get_background");
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000036CA File Offset: 0x000018CA
		public GUIStyleState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00012D98 File Offset: 0x00010F98
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00012DC0 File Offset: 0x00010FC0
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyleState.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyleState.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00012DE4 File Offset: 0x00010FE4
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00012E18 File Offset: 0x00011018
		public unsafe GUIStyle m_SourceStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyleState.NativeFieldInfoPtr_m_SourceStyle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyleState.NativeFieldInfoPtr_m_SourceStyle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00012E78 File Offset: 0x00011078
		public static GUIStyleState ProduceGUIStyleStateFromDeserialization(GUIStyle sourceStyle, IntPtr source)
		{
			return new GUIStyleState(sourceStyle, source);
		}

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeFieldInfoPtr_m_SourceStyle;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_set_background_Public_set_Void_Texture2D_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr_get_textColor_Public_get_Color_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeMethodInfoPtr_set_textColor_Public_set_Void_Color_0;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_IntPtr_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Private_Void_0;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_GUIStyle_IntPtr_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_GetGUIStyleState_Internal_Static_GUIStyleState_GUIStyle_IntPtr_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_get_textColor_Injected_Private_Void_byref_Color_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_set_textColor_Injected_Private_Void_byref_Color_0;

		// Token: 0x04000249 RID: 585
		private static readonly GUIStyleState.get_backgroundDelegate get_backgroundDelegateField;

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600040F RID: 1039
		private delegate IntPtr get_backgroundDelegate(IntPtr @this);
	}
}
