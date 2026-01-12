using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public sealed class GUIStyle : Object
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00012E94 File Offset: 0x00011094
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00012EE0 File Offset: 0x000110E0
		public unsafe string rawName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088040, XrefRangeEnd = 1088042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_rawName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088042, XrefRangeEnd = 1088044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_rawName_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00012F3C File Offset: 0x0001113C
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x00012F94 File Offset: 0x00011194
		public unsafe Font font
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088044, XrefRangeEnd = 1088046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_font_Public_get_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088048, RefRangeEnd = 1088050, XrefRangeStart = 1088046, XrefRangeEnd = 1088048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_font_Public_set_Void_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00012FF0 File Offset: 0x000111F0
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00016630 File Offset: 0x00014830
		public unsafe ImagePosition imagePosition
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088050, XrefRangeEnd = 1088052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_imagePosition_Public_get_ImagePosition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				GUIStyle.set_imagePositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00016646 File Offset: 0x00014846
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x00013040 File Offset: 0x00011240
		public unsafe TextAnchor alignment
		{
			get
			{
				return GUIStyle.get_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 1088054, RefRangeEnd = 1088084, XrefRangeStart = 1088052, XrefRangeEnd = 1088054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_alignment_Public_set_Void_TextAnchor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00013094 File Offset: 0x00011294
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x000130E4 File Offset: 0x000112E4
		public unsafe bool wordWrap
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088084, XrefRangeEnd = 1088086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_wordWrap_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 1088088, RefRangeEnd = 1088113, XrefRangeStart = 1088086, XrefRangeEnd = 1088088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_wordWrap_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00016658 File Offset: 0x00014858
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00013138 File Offset: 0x00011338
		public unsafe TextClipping clipping
		{
			get
			{
				return GUIStyle.get_clippingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1088115, RefRangeEnd = 1088118, XrefRangeStart = 1088113, XrefRangeEnd = 1088115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_clipping_Public_set_Void_TextClipping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0001318C File Offset: 0x0001138C
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x000131DC File Offset: 0x000113DC
		public unsafe Vector2 contentOffset
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088120, RefRangeEnd = 1088122, XrefRangeStart = 1088118, XrefRangeEnd = 1088120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_contentOffset_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088124, RefRangeEnd = 1088126, XrefRangeStart = 1088122, XrefRangeEnd = 1088124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_contentOffset_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00013230 File Offset: 0x00011430
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0001666A File Offset: 0x0001486A
		public unsafe float fixedWidth
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1088128, RefRangeEnd = 1088138, XrefRangeStart = 1088126, XrefRangeEnd = 1088128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_fixedWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				GUIStyle.set_fixedWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00013280 File Offset: 0x00011480
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00016680 File Offset: 0x00014880
		public unsafe float fixedHeight
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1088140, RefRangeEnd = 1088152, XrefRangeStart = 1088138, XrefRangeEnd = 1088140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_fixedHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				GUIStyle.set_fixedHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x000132D0 File Offset: 0x000114D0
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00013320 File Offset: 0x00011520
		public unsafe bool stretchWidth
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1088154, RefRangeEnd = 1088157, XrefRangeStart = 1088152, XrefRangeEnd = 1088154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_stretchWidth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088157, XrefRangeEnd = 1088159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_stretchWidth_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00013374 File Offset: 0x00011574
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x000133C4 File Offset: 0x000115C4
		public unsafe bool stretchHeight
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1088161, RefRangeEnd = 1088164, XrefRangeStart = 1088159, XrefRangeEnd = 1088161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_stretchHeight_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088164, XrefRangeEnd = 1088166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_stretchHeight_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00016696 File Offset: 0x00014896
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00013418 File Offset: 0x00011618
		public unsafe int fontSize
		{
			get
			{
				return GUIStyle.get_fontSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(95)]
			[CachedScanResults(RefRangeStart = 1088168, RefRangeEnd = 1088263, XrefRangeStart = 1088166, XrefRangeEnd = 1088168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_fontSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x000166A8 File Offset: 0x000148A8
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0001346C File Offset: 0x0001166C
		public unsafe FontStyle fontStyle
		{
			get
			{
				return GUIStyle.get_fontStyleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088265, RefRangeEnd = 1088267, XrefRangeStart = 1088263, XrefRangeEnd = 1088265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_fontStyle_Public_set_Void_FontStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x000166BA File Offset: 0x000148BA
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x000134C0 File Offset: 0x000116C0
		public unsafe bool richText
		{
			get
			{
				return GUIStyle.get_richTextDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088269, RefRangeEnd = 1088271, XrefRangeStart = 1088267, XrefRangeEnd = 1088269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_richText_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x000166EC File Offset: 0x000148EC
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00013514 File Offset: 0x00011714
		public unsafe Vector2 Internal_clipOffset
		{
			get
			{
				Vector2 vector;
				this.get_Internal_clipOffset_Injected(out vector);
				return vector;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088273, RefRangeEnd = 1088275, XrefRangeStart = 1088271, XrefRangeEnd = 1088273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_Internal_clipOffset_Internal_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00013568 File Offset: 0x00011768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088275, XrefRangeEnd = 1088277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Internal_Create(GUIStyle self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Create_Private_Static_IntPtr_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000135C0 File Offset: 0x000117C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088277, XrefRangeEnd = 1088279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Internal_Copy(GUIStyle self, GUIStyle other)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Copy_Private_Static_IntPtr_GUIStyle_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00013630 File Offset: 0x00011830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088279, XrefRangeEnd = 1088281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Destroy(IntPtr self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Destroy_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00013678 File Offset: 0x00011878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088281, XrefRangeEnd = 1088283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetStyleStatePtr(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_GetStyleStatePtr_Private_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000136DC File Offset: 0x000118DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088283, XrefRangeEnd = 1088285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetRectOffsetPtr(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_GetRectOffsetPtr_Private_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00013740 File Offset: 0x00011940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088285, XrefRangeEnd = 1088287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignRectOffset(int idx, IntPtr srcRectOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcRectOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_AssignRectOffset_Private_Void_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000137A8 File Offset: 0x000119A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088287, XrefRangeEnd = 1088289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Internal_GetLineHeight(IntPtr target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetLineHeight_Private_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000137FC File Offset: 0x000119FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088289, XrefRangeEnd = 1088291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Draw_Private_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000138B4 File Offset: 0x00011AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088291, XrefRangeEnd = 1088293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Draw2_Private_Void_Rect_GUIContent_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00013948 File Offset: 0x00011B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088293, XrefRangeEnd = 1088295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawCursor(Rect position, GUIContent content, int pos, Color cursorColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_DrawCursor_Private_Void_Rect_GUIContent_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000139DC File Offset: 0x00011BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088295, XrefRangeEnd = 1088297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawWithTextSelection(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, Color cursorColor, Color selectionColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drawSelectionAsComposition;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorFirst;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorLast;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorColor;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selectionColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_DrawWithTextSelection_Private_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_Boolean_Int32_Int32_Color_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00013AF8 File Offset: 0x00011CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088297, XrefRangeEnd = 1088299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Internal_GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorStringIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetCursorPixelPosition_Internal_Vector2_Rect_GUIContent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00013B88 File Offset: 0x00011D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088299, XrefRangeEnd = 1088301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Internal_GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorPixelPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetCursorStringIndex_Internal_Int32_Rect_GUIContent_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00013C18 File Offset: 0x00011E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1088303, RefRangeEnd = 1088304, XrefRangeStart = 1088301, XrefRangeEnd = 1088303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Internal_GetSelectedRenderedText(Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref localPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mContent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selectIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetSelectedRenderedText_Internal_String_Rect_GUIContent_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00013CB4 File Offset: 0x00011EB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1088306, RefRangeEnd = 1088310, XrefRangeStart = 1088304, XrefRangeEnd = 1088306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Internal_CalcSize(GUIContent content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcSize_Internal_Vector2_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00013D1C File Offset: 0x00011F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088310, XrefRangeEnd = 1088312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Internal_CalcSizeWithConstraints(GUIContent content, Vector2 maxSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcSizeWithConstraints_Internal_Vector2_GUIContent_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00013D98 File Offset: 0x00011F98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1088314, RefRangeEnd = 1088317, XrefRangeStart = 1088312, XrefRangeEnd = 1088314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Internal_CalcHeight(GUIContent content, float width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcHeight_Private_Single_GUIContent_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00013E14 File Offset: 0x00012014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088317, XrefRangeEnd = 1088319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Internal_CalcMinMaxWidth(GUIContent content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcMinMaxWidth_Private_Vector2_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00013E7C File Offset: 0x0001207C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088319, XrefRangeEnd = 1088324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMouseTooltip(string tooltip, Rect screenRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tooltip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_SetMouseTooltip_Internal_Static_Void_String_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00013EDC File Offset: 0x000120DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088324, XrefRangeEnd = 1088326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTooltipActive(string tooltip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tooltip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_IsTooltipActive_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00013F34 File Offset: 0x00012134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088326, XrefRangeEnd = 1088328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Internal_GetCursorFlashOffset()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetCursorFlashOffset_Private_Static_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00013F78 File Offset: 0x00012178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088328, XrefRangeEnd = 1088330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDefaultFont(Font font)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_SetDefaultFont_Internal_Static_Void_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00013FC4 File Offset: 0x000121C4
		[CallerCount(53)]
		[CachedScanResults(RefRangeStart = 1088336, RefRangeEnd = 1088389, XrefRangeStart = 1088330, XrefRangeEnd = 1088336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIStyle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00014010 File Offset: 0x00012210
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1088402, RefRangeEnd = 1088440, XrefRangeStart = 1088389, XrefRangeEnd = 1088402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIStyle(GUIStyle other)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00014074 File Offset: 0x00012274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088440, XrefRangeEnd = 1088452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x000140B8 File Offset: 0x000122B8
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00014104 File Offset: 0x00012304
		public unsafe string name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1088455, RefRangeEnd = 1088457, XrefRangeStart = 1088452, XrefRangeEnd = 1088455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088457, XrefRangeEnd = 1088460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00014160 File Offset: 0x00012360
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x000167F6 File Offset: 0x000149F6
		public unsafe GUIStyleState normal
		{
			[CallerCount(91)]
			[CachedScanResults(RefRangeStart = 1088464, RefRangeEnd = 1088555, XrefRangeStart = 1088460, XrefRangeEnd = 1088464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_normal_Public_get_GUIStyleState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr3) : null;
			}
			set
			{
				this.AssignStyleState(0, value.m_Ptr);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x000141B8 File Offset: 0x000123B8
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00016807 File Offset: 0x00014A07
		public unsafe GUIStyleState hover
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1088559, RefRangeEnd = 1088560, XrefRangeStart = 1088555, XrefRangeEnd = 1088559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_hover_Public_get_GUIStyleState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr3) : null;
			}
			set
			{
				this.AssignStyleState(1, value.m_Ptr);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00014210 File Offset: 0x00012410
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00016818 File Offset: 0x00014A18
		public unsafe GUIStyleState active
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1088564, RefRangeEnd = 1088567, XrefRangeStart = 1088560, XrefRangeEnd = 1088564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_active_Public_get_GUIStyleState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr3) : null;
			}
			set
			{
				this.AssignStyleState(2, value.m_Ptr);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00014268 File Offset: 0x00012468
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000142C0 File Offset: 0x000124C0
		public unsafe RectOffset border
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1088574, RefRangeEnd = 1088579, XrefRangeStart = 1088567, XrefRangeEnd = 1088574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_border_Public_get_RectOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1088582, RefRangeEnd = 1088585, XrefRangeStart = 1088579, XrefRangeEnd = 1088582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_border_Public_set_Void_RectOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0001431C File Offset: 0x0001251C
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00014374 File Offset: 0x00012574
		public unsafe RectOffset margin
		{
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 1088592, RefRangeEnd = 1088632, XrefRangeStart = 1088585, XrefRangeEnd = 1088592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_margin_Public_get_RectOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1088635, RefRangeEnd = 1088636, XrefRangeStart = 1088632, XrefRangeEnd = 1088635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_margin_Public_set_Void_RectOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000143D0 File Offset: 0x000125D0
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00014428 File Offset: 0x00012628
		public unsafe RectOffset padding
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 1088643, RefRangeEnd = 1088663, XrefRangeStart = 1088636, XrefRangeEnd = 1088643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_padding_Public_get_RectOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr3) : null;
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1088666, RefRangeEnd = 1088684, XrefRangeStart = 1088663, XrefRangeEnd = 1088666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_padding_Public_set_Void_RectOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00014484 File Offset: 0x00012684
		public unsafe float lineHeight
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1088690, RefRangeEnd = 1088705, XrefRangeStart = 1088684, XrefRangeEnd = 1088690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_lineHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000144D4 File Offset: 0x000126D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088705, XrefRangeEnd = 1088711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00014574 File Offset: 0x00012774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088711, XrefRangeEnd = 1088713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001462C File Offset: 0x0001282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088713, XrefRangeEnd = 1088715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(Rect position, GUIContent content, int controlID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000146AC File Offset: 0x000128AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1088717, RefRangeEnd = 1088719, XrefRangeStart = 1088715, XrefRangeEnd = 1088717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(Rect position, GUIContent content, int controlID, bool on)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00014740 File Offset: 0x00012940
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1088722, RefRangeEnd = 1088726, XrefRangeStart = 1088719, XrefRangeEnd = 1088722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hover;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000147E8 File Offset: 0x000129E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1088728, RefRangeEnd = 1088729, XrefRangeStart = 1088726, XrefRangeEnd = 1088728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Draw_Private_Void_Rect_GUIContent_Int32_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x000148B4 File Offset: 0x00012AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1088756, RefRangeEnd = 1088757, XrefRangeStart = 1088729, XrefRangeEnd = 1088756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawCursor(Rect position, GUIContent content, int controlID, int character)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref character;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_DrawCursor_Public_Void_Rect_GUIContent_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00014948 File Offset: 0x00012B48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1088789, RefRangeEnd = 1088791, XrefRangeStart = 1088757, XrefRangeEnd = 1088789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWithTextSelection(Rect position, GUIContent content, bool isActive, bool hasKeyboardFocus, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition, Color selectionColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstSelectedCharacter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastSelectedCharacter;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drawSelectionAsComposition;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selectionColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_DrawWithTextSelection_Internal_Void_Rect_GUIContent_Boolean_Boolean_Int32_Int32_Boolean_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00014A28 File Offset: 0x00012C28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1088807, RefRangeEnd = 1088808, XrefRangeStart = 1088791, XrefRangeEnd = 1088807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstSelectedCharacter;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastSelectedCharacter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drawSelectionAsComposition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_DrawWithTextSelection_Internal_Void_Rect_GUIContent_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00014AE0 File Offset: 0x00012CE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1088824, RefRangeEnd = 1088825, XrefRangeStart = 1088808, XrefRangeEnd = 1088824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstSelectedCharacter;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastSelectedCharacter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_DrawWithTextSelection_Public_Void_Rect_GUIContent_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00014B88 File Offset: 0x00012D88
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 1088840, RefRangeEnd = 1088881, XrefRangeStart = 1088825, XrefRangeEnd = 1088840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator GUIStyle(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_op_Implicit_Public_Static_GUIStyle_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00014BE8 File Offset: 0x00012DE8
		public unsafe static GUIStyle none
		{
			[CallerCount(31)]
			[CachedScanResults(RefRangeStart = 1088892, RefRangeEnd = 1088923, XrefRangeStart = 1088881, XrefRangeEnd = 1088892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_none_Public_Static_get_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00014C30 File Offset: 0x00012E30
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1088925, RefRangeEnd = 1088932, XrefRangeStart = 1088923, XrefRangeEnd = 1088925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorStringIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_GetCursorPixelPosition_Public_Vector2_Rect_GUIContent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00014CC0 File Offset: 0x00012EC0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1088934, RefRangeEnd = 1088945, XrefRangeStart = 1088932, XrefRangeEnd = 1088934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorPixelPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_GetCursorStringIndex_Public_Int32_Rect_GUIContent_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00014D50 File Offset: 0x00012F50
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1088306, RefRangeEnd = 1088310, XrefRangeStart = 1088306, XrefRangeEnd = 1088310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 CalcSize(GUIContent content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_CalcSize_Public_Vector2_GUIContent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00014DB8 File Offset: 0x00012FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref constraints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_CalcSizeWithConstraints_Internal_Vector2_GUIContent_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00014E34 File Offset: 0x00013034
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1088314, RefRangeEnd = 1088317, XrefRangeStart = 1088314, XrefRangeEnd = 1088317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float CalcHeight(GUIContent content, float width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_CalcHeight_Public_Single_GUIContent_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00014EB0 File Offset: 0x000130B0
		public unsafe bool isHeightDependantOnWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088945, XrefRangeEnd = 1088951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_isHeightDependantOnWidth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00014F00 File Offset: 0x00013100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1088953, RefRangeEnd = 1088954, XrefRangeStart = 1088951, XrefRangeEnd = 1088953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_CalcMinMaxWidth_Public_Void_GUIContent_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00014F84 File Offset: 0x00013184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088954, XrefRangeEnd = 1088971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00014FD0 File Offset: 0x000131D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088971, XrefRangeEnd = 1088973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_contentOffset_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_get_contentOffset_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00015028 File Offset: 0x00013228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088973, XrefRangeEnd = 1088975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_contentOffset_Injected(ref Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_contentOffset_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00015080 File Offset: 0x00013280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088975, XrefRangeEnd = 1088977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_Internal_clipOffset_Injected(ref Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_set_Internal_clipOffset_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000150D8 File Offset: 0x000132D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088977, XrefRangeEnd = 1088979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_Draw_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Draw_Injected_Private_Void_byref_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00015194 File Offset: 0x00013394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088979, XrefRangeEnd = 1088981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_Draw2_Injected(ref Rect position, GUIContent content, int controlID, bool on)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_Draw2_Injected_Private_Void_byref_Rect_GUIContent_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00015228 File Offset: 0x00013428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088981, XrefRangeEnd = 1088983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawCursor_Injected(ref Rect position, GUIContent content, int pos, ref Color cursorColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cursorColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_DrawCursor_Injected_Private_Void_byref_Rect_GUIContent_Int32_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000152BC File Offset: 0x000134BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088983, XrefRangeEnd = 1088985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawWithTextSelection_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, ref Color cursorColor, ref Color selectionColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHover;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActive;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref on;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasKeyboardFocus;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drawSelectionAsComposition;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorFirst;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorLast;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cursorColor;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &selectionColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_DrawWithTextSelection_Injected_Private_Void_byref_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_Boolean_Int32_Int32_byref_Color_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000153DC File Offset: 0x000135DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088985, XrefRangeEnd = 1088987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_GetCursorPixelPosition_Injected(ref Rect position, GUIContent content, int cursorStringIndex, out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorStringIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetCursorPixelPosition_Injected_Private_Void_byref_Rect_GUIContent_Int32_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00015470 File Offset: 0x00013670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088987, XrefRangeEnd = 1088989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Internal_GetCursorStringIndex_Injected(ref Rect position, GUIContent content, ref Vector2 cursorPixelPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cursorPixelPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetCursorStringIndex_Injected_Private_Int32_byref_Rect_GUIContent_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00015500 File Offset: 0x00013700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088989, XrefRangeEnd = 1088991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Internal_GetSelectedRenderedText_Injected(ref Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &localPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mContent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selectIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_GetSelectedRenderedText_Injected_Private_String_byref_Rect_GUIContent_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001559C File Offset: 0x0001379C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088991, XrefRangeEnd = 1088993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_CalcSize_Injected(GUIContent content, out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcSize_Injected_Private_Void_GUIContent_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001560C File Offset: 0x0001380C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088993, XrefRangeEnd = 1088995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_CalcSizeWithConstraints_Injected(GUIContent content, ref Vector2 maxSize, out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcSizeWithConstraints_Injected_Private_Void_GUIContent_byref_Vector2_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00015690 File Offset: 0x00013890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088995, XrefRangeEnd = 1088997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_CalcMinMaxWidth_Injected(GUIContent content, out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_Internal_CalcMinMaxWidth_Injected_Private_Void_GUIContent_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00015700 File Offset: 0x00013900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088997, XrefRangeEnd = 1088999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMouseTooltip_Injected(string tooltip, ref Rect screenRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tooltip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &screenRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStyle.NativeMethodInfoPtr_SetMouseTooltip_Injected_Private_Static_Void_String_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00015760 File Offset: 0x00013960
		// Note: this type is marked as 'beforefieldinit'.
		static GUIStyle()
		{
			Il2CppClassPointerStore<GUIStyle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIStyle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr);
			GUIStyle.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Ptr");
			GUIStyle.NativeFieldInfoPtr_m_Normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Normal");
			GUIStyle.NativeFieldInfoPtr_m_Hover = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Hover");
			GUIStyle.NativeFieldInfoPtr_m_Active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Active");
			GUIStyle.NativeFieldInfoPtr_m_Focused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Focused");
			GUIStyle.NativeFieldInfoPtr_m_OnNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_OnNormal");
			GUIStyle.NativeFieldInfoPtr_m_OnHover = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_OnHover");
			GUIStyle.NativeFieldInfoPtr_m_OnActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_OnActive");
			GUIStyle.NativeFieldInfoPtr_m_OnFocused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_OnFocused");
			GUIStyle.NativeFieldInfoPtr_m_Border = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Border");
			GUIStyle.NativeFieldInfoPtr_m_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Padding");
			GUIStyle.NativeFieldInfoPtr_m_Margin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Margin");
			GUIStyle.NativeFieldInfoPtr_m_Overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Overflow");
			GUIStyle.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "m_Name");
			GUIStyle.NativeFieldInfoPtr_showKeyboardFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "showKeyboardFocus");
			GUIStyle.NativeFieldInfoPtr_s_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, "s_None");
			GUIStyle.NativeMethodInfoPtr_get_rawName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663682);
			GUIStyle.NativeMethodInfoPtr_set_rawName_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663683);
			GUIStyle.NativeMethodInfoPtr_get_font_Public_get_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663684);
			GUIStyle.NativeMethodInfoPtr_set_font_Public_set_Void_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663685);
			GUIStyle.NativeMethodInfoPtr_get_imagePosition_Public_get_ImagePosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663686);
			GUIStyle.NativeMethodInfoPtr_set_alignment_Public_set_Void_TextAnchor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663687);
			GUIStyle.NativeMethodInfoPtr_get_wordWrap_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663688);
			GUIStyle.NativeMethodInfoPtr_set_wordWrap_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663689);
			GUIStyle.NativeMethodInfoPtr_set_clipping_Public_set_Void_TextClipping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663690);
			GUIStyle.NativeMethodInfoPtr_get_contentOffset_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663691);
			GUIStyle.NativeMethodInfoPtr_set_contentOffset_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663692);
			GUIStyle.NativeMethodInfoPtr_get_fixedWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663693);
			GUIStyle.NativeMethodInfoPtr_get_fixedHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663694);
			GUIStyle.NativeMethodInfoPtr_get_stretchWidth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663695);
			GUIStyle.NativeMethodInfoPtr_set_stretchWidth_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663696);
			GUIStyle.NativeMethodInfoPtr_get_stretchHeight_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663697);
			GUIStyle.NativeMethodInfoPtr_set_stretchHeight_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663698);
			GUIStyle.NativeMethodInfoPtr_set_fontSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663699);
			GUIStyle.NativeMethodInfoPtr_set_fontStyle_Public_set_Void_FontStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663700);
			GUIStyle.NativeMethodInfoPtr_set_richText_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663701);
			GUIStyle.NativeMethodInfoPtr_set_Internal_clipOffset_Internal_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663702);
			GUIStyle.NativeMethodInfoPtr_Internal_Create_Private_Static_IntPtr_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663703);
			GUIStyle.NativeMethodInfoPtr_Internal_Copy_Private_Static_IntPtr_GUIStyle_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663704);
			GUIStyle.NativeMethodInfoPtr_Internal_Destroy_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663705);
			GUIStyle.NativeMethodInfoPtr_GetStyleStatePtr_Private_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663706);
			GUIStyle.NativeMethodInfoPtr_GetRectOffsetPtr_Private_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663707);
			GUIStyle.NativeMethodInfoPtr_AssignRectOffset_Private_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663708);
			GUIStyle.NativeMethodInfoPtr_Internal_GetLineHeight_Private_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663709);
			GUIStyle.NativeMethodInfoPtr_Internal_Draw_Private_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663710);
			GUIStyle.NativeMethodInfoPtr_Internal_Draw2_Private_Void_Rect_GUIContent_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663711);
			GUIStyle.NativeMethodInfoPtr_Internal_DrawCursor_Private_Void_Rect_GUIContent_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663712);
			GUIStyle.NativeMethodInfoPtr_Internal_DrawWithTextSelection_Private_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_Boolean_Int32_Int32_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663713);
			GUIStyle.NativeMethodInfoPtr_Internal_GetCursorPixelPosition_Internal_Vector2_Rect_GUIContent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663714);
			GUIStyle.NativeMethodInfoPtr_Internal_GetCursorStringIndex_Internal_Int32_Rect_GUIContent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663715);
			GUIStyle.NativeMethodInfoPtr_Internal_GetSelectedRenderedText_Internal_String_Rect_GUIContent_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663716);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcSize_Internal_Vector2_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663717);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcSizeWithConstraints_Internal_Vector2_GUIContent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663718);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcHeight_Private_Single_GUIContent_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663719);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcMinMaxWidth_Private_Vector2_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663720);
			GUIStyle.NativeMethodInfoPtr_SetMouseTooltip_Internal_Static_Void_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663721);
			GUIStyle.NativeMethodInfoPtr_IsTooltipActive_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663722);
			GUIStyle.NativeMethodInfoPtr_Internal_GetCursorFlashOffset_Private_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663723);
			GUIStyle.NativeMethodInfoPtr_SetDefaultFont_Internal_Static_Void_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663724);
			GUIStyle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663725);
			GUIStyle.NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663726);
			GUIStyle.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663727);
			GUIStyle.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663728);
			GUIStyle.NativeMethodInfoPtr_set_name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663729);
			GUIStyle.NativeMethodInfoPtr_get_normal_Public_get_GUIStyleState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663730);
			GUIStyle.NativeMethodInfoPtr_get_hover_Public_get_GUIStyleState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663731);
			GUIStyle.NativeMethodInfoPtr_get_active_Public_get_GUIStyleState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663732);
			GUIStyle.NativeMethodInfoPtr_get_border_Public_get_RectOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663733);
			GUIStyle.NativeMethodInfoPtr_set_border_Public_set_Void_RectOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663734);
			GUIStyle.NativeMethodInfoPtr_get_margin_Public_get_RectOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663735);
			GUIStyle.NativeMethodInfoPtr_set_margin_Public_set_Void_RectOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663736);
			GUIStyle.NativeMethodInfoPtr_get_padding_Public_get_RectOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663737);
			GUIStyle.NativeMethodInfoPtr_set_padding_Public_set_Void_RectOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663738);
			GUIStyle.NativeMethodInfoPtr_get_lineHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663739);
			GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663740);
			GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663741);
			GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663742);
			GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663743);
			GUIStyle.NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663744);
			GUIStyle.NativeMethodInfoPtr_Draw_Private_Void_Rect_GUIContent_Int32_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663745);
			GUIStyle.NativeMethodInfoPtr_DrawCursor_Public_Void_Rect_GUIContent_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663746);
			GUIStyle.NativeMethodInfoPtr_DrawWithTextSelection_Internal_Void_Rect_GUIContent_Boolean_Boolean_Int32_Int32_Boolean_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663747);
			GUIStyle.NativeMethodInfoPtr_DrawWithTextSelection_Internal_Void_Rect_GUIContent_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663748);
			GUIStyle.NativeMethodInfoPtr_DrawWithTextSelection_Public_Void_Rect_GUIContent_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663749);
			GUIStyle.NativeMethodInfoPtr_op_Implicit_Public_Static_GUIStyle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663750);
			GUIStyle.NativeMethodInfoPtr_get_none_Public_Static_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663751);
			GUIStyle.NativeMethodInfoPtr_GetCursorPixelPosition_Public_Vector2_Rect_GUIContent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663752);
			GUIStyle.NativeMethodInfoPtr_GetCursorStringIndex_Public_Int32_Rect_GUIContent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663753);
			GUIStyle.NativeMethodInfoPtr_CalcSize_Public_Vector2_GUIContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663754);
			GUIStyle.NativeMethodInfoPtr_CalcSizeWithConstraints_Internal_Vector2_GUIContent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663755);
			GUIStyle.NativeMethodInfoPtr_CalcHeight_Public_Single_GUIContent_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663756);
			GUIStyle.NativeMethodInfoPtr_get_isHeightDependantOnWidth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663757);
			GUIStyle.NativeMethodInfoPtr_CalcMinMaxWidth_Public_Void_GUIContent_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663758);
			GUIStyle.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663759);
			GUIStyle.NativeMethodInfoPtr_get_contentOffset_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663761);
			GUIStyle.NativeMethodInfoPtr_set_contentOffset_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663762);
			GUIStyle.NativeMethodInfoPtr_set_Internal_clipOffset_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663763);
			GUIStyle.NativeMethodInfoPtr_Internal_Draw_Injected_Private_Void_byref_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663764);
			GUIStyle.NativeMethodInfoPtr_Internal_Draw2_Injected_Private_Void_byref_Rect_GUIContent_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663765);
			GUIStyle.NativeMethodInfoPtr_Internal_DrawCursor_Injected_Private_Void_byref_Rect_GUIContent_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663766);
			GUIStyle.NativeMethodInfoPtr_Internal_DrawWithTextSelection_Injected_Private_Void_byref_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_Boolean_Int32_Int32_byref_Color_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663767);
			GUIStyle.NativeMethodInfoPtr_Internal_GetCursorPixelPosition_Injected_Private_Void_byref_Rect_GUIContent_Int32_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663768);
			GUIStyle.NativeMethodInfoPtr_Internal_GetCursorStringIndex_Injected_Private_Int32_byref_Rect_GUIContent_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663769);
			GUIStyle.NativeMethodInfoPtr_Internal_GetSelectedRenderedText_Injected_Private_String_byref_Rect_GUIContent_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663770);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcSize_Injected_Private_Void_GUIContent_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663771);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcSizeWithConstraints_Injected_Private_Void_GUIContent_byref_Vector2_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663772);
			GUIStyle.NativeMethodInfoPtr_Internal_CalcMinMaxWidth_Injected_Private_Void_GUIContent_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663773);
			GUIStyle.NativeMethodInfoPtr_SetMouseTooltip_Injected_Private_Static_Void_String_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStyle>.NativeClassPtr, 100663774);
			GUIStyle.set_imagePositionDelegateField = IL2CPP.ResolveICall<GUIStyle.set_imagePositionDelegate>("UnityEngine.GUIStyle::set_imagePosition");
			GUIStyle.get_alignmentDelegateField = IL2CPP.ResolveICall<GUIStyle.get_alignmentDelegate>("UnityEngine.GUIStyle::get_alignment");
			GUIStyle.get_clippingDelegateField = IL2CPP.ResolveICall<GUIStyle.get_clippingDelegate>("UnityEngine.GUIStyle::get_clipping");
			GUIStyle.set_fixedWidthDelegateField = IL2CPP.ResolveICall<GUIStyle.set_fixedWidthDelegate>("UnityEngine.GUIStyle::set_fixedWidth");
			GUIStyle.set_fixedHeightDelegateField = IL2CPP.ResolveICall<GUIStyle.set_fixedHeightDelegate>("UnityEngine.GUIStyle::set_fixedHeight");
			GUIStyle.get_fontSizeDelegateField = IL2CPP.ResolveICall<GUIStyle.get_fontSizeDelegate>("UnityEngine.GUIStyle::get_fontSize");
			GUIStyle.get_fontStyleDelegateField = IL2CPP.ResolveICall<GUIStyle.get_fontStyleDelegate>("UnityEngine.GUIStyle::get_fontStyle");
			GUIStyle.get_richTextDelegateField = IL2CPP.ResolveICall<GUIStyle.get_richTextDelegate>("UnityEngine.GUIStyle::get_richText");
			GUIStyle.AssignStyleStateDelegateField = IL2CPP.ResolveICall<GUIStyle.AssignStyleStateDelegate>("UnityEngine.GUIStyle::AssignStyleState");
			GUIStyle.Internal_GetNumCharactersThatFitWithinWidthDelegateField = IL2CPP.ResolveICall<GUIStyle.Internal_GetNumCharactersThatFitWithinWidthDelegate>("UnityEngine.GUIStyle::Internal_GetNumCharactersThatFitWithinWidth");
			GUIStyle.get_clipOffset_InjectedDelegateField = IL2CPP.ResolveICall<GUIStyle.get_clipOffset_InjectedDelegate>("UnityEngine.GUIStyle::get_clipOffset_Injected");
			GUIStyle.set_clipOffset_InjectedDelegateField = IL2CPP.ResolveICall<GUIStyle.set_clipOffset_InjectedDelegate>("UnityEngine.GUIStyle::set_clipOffset_Injected");
			GUIStyle.get_Internal_clipOffset_InjectedDelegateField = IL2CPP.ResolveICall<GUIStyle.get_Internal_clipOffset_InjectedDelegate>("UnityEngine.GUIStyle::get_Internal_clipOffset_Injected");
			GUIStyle.Internal_GetHyperlinksRect_InjectedDelegateField = IL2CPP.ResolveICall<GUIStyle.Internal_GetHyperlinksRect_InjectedDelegate>("UnityEngine.GUIStyle::Internal_GetHyperlinksRect_Injected");
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000036CA File Offset: 0x000018CA
		public GUIStyle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000160D4 File Offset: 0x000142D4
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000160FC File Offset: 0x000142FC
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00016120 File Offset: 0x00014320
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00016154 File Offset: 0x00014354
		public unsafe GUIStyleState m_Normal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Normal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Normal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0001617C File Offset: 0x0001437C
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x000161B0 File Offset: 0x000143B0
		public unsafe GUIStyleState m_Hover
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Hover);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Hover), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x000161D8 File Offset: 0x000143D8
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0001620C File Offset: 0x0001440C
		public unsafe GUIStyleState m_Active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Active);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Active), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00016234 File Offset: 0x00014434
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00016268 File Offset: 0x00014468
		public unsafe GUIStyleState m_Focused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Focused);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Focused), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00016290 File Offset: 0x00014490
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x000162C4 File Offset: 0x000144C4
		public unsafe GUIStyleState m_OnNormal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnNormal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnNormal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x000162EC File Offset: 0x000144EC
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00016320 File Offset: 0x00014520
		public unsafe GUIStyleState m_OnHover
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnHover);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnHover), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00016348 File Offset: 0x00014548
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0001637C File Offset: 0x0001457C
		public unsafe GUIStyleState m_OnActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnActive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnActive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000163A4 File Offset: 0x000145A4
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000163D8 File Offset: 0x000145D8
		public unsafe GUIStyleState m_OnFocused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnFocused);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyleState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_OnFocused), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00016400 File Offset: 0x00014600
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00016434 File Offset: 0x00014634
		public unsafe RectOffset m_Border
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Border);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Border), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001645C File Offset: 0x0001465C
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00016490 File Offset: 0x00014690
		public unsafe RectOffset m_Padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Padding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Padding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000164B8 File Offset: 0x000146B8
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x000164EC File Offset: 0x000146EC
		public unsafe RectOffset m_Margin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Margin);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Margin), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00016514 File Offset: 0x00014714
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00016548 File Offset: 0x00014748
		public unsafe RectOffset m_Overflow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Overflow);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Overflow), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00016570 File Offset: 0x00014770
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x00016599 File Offset: 0x00014799
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIStyle.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x000165C0 File Offset: 0x000147C0
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000165DE File Offset: 0x000147DE
		public unsafe static bool showKeyboardFocus
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(GUIStyle.NativeFieldInfoPtr_showKeyboardFocus, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIStyle.NativeFieldInfoPtr_showKeyboardFocus, (void*)(&value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000165F0 File Offset: 0x000147F0
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0001661B File Offset: 0x0001481B
		public unsafe static GUIStyle s_None
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIStyle.NativeFieldInfoPtr_s_None, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIStyle.NativeFieldInfoPtr_s_None, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x000166CC File Offset: 0x000148CC
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x000166E2 File Offset: 0x000148E2
		public Vector2 clipOffset
		{
			get
			{
				Vector2 vector;
				this.get_clipOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_clipOffset_Injected(ref value);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00016702 File Offset: 0x00014902
		public void AssignStyleState(int idx, IntPtr srcStyleState)
		{
			GUIStyle.AssignStyleStateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), idx, srcStyleState);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001671C File Offset: 0x0001491C
		public Il2CppStructArray<Rect> Internal_GetHyperlinksRect(Rect localPosition, GUIContent mContent)
		{
			return this.Internal_GetHyperlinksRect_Injected(ref localPosition, mContent);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00016727 File Offset: 0x00014927
		public int Internal_GetNumCharactersThatFitWithinWidth(string text, float width)
		{
			return GUIStyle.Internal_GetNumCharactersThatFitWithinWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(text), width);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00016746 File Offset: 0x00014946
		public static void CleanupRoots()
		{
			GUIStyle.s_None = null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00016750 File Offset: 0x00014950
		public void InternalOnAfterDeserialize()
		{
			this.m_Normal = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(0));
			this.m_Hover = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(1));
			this.m_Active = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(2));
			this.m_Focused = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(3));
			this.m_OnNormal = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(4));
			this.m_OnHover = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(5));
			this.m_OnActive = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(6));
			this.m_OnFocused = GUIStyleState.ProduceGUIStyleStateFromDeserialization(this, this.GetStyleStatePtr(7));
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0001682C File Offset: 0x00014A2C
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x0001685E File Offset: 0x00014A5E
		public GUIStyleState onNormal
		{
			get
			{
				GUIStyleState guistyleState;
				if ((guistyleState = this.m_OnNormal) == null)
				{
					guistyleState = (this.m_OnNormal = GUIStyleState.GetGUIStyleState(this, this.GetStyleStatePtr(4)));
				}
				return guistyleState;
			}
			set
			{
				this.AssignStyleState(4, value.m_Ptr);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00016870 File Offset: 0x00014A70
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x000168A2 File Offset: 0x00014AA2
		public GUIStyleState onHover
		{
			get
			{
				GUIStyleState guistyleState;
				if ((guistyleState = this.m_OnHover) == null)
				{
					guistyleState = (this.m_OnHover = GUIStyleState.GetGUIStyleState(this, this.GetStyleStatePtr(5)));
				}
				return guistyleState;
			}
			set
			{
				this.AssignStyleState(5, value.m_Ptr);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x000168B4 File Offset: 0x00014AB4
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x000168E6 File Offset: 0x00014AE6
		public GUIStyleState onActive
		{
			get
			{
				GUIStyleState guistyleState;
				if ((guistyleState = this.m_OnActive) == null)
				{
					guistyleState = (this.m_OnActive = GUIStyleState.GetGUIStyleState(this, this.GetStyleStatePtr(6)));
				}
				return guistyleState;
			}
			set
			{
				this.AssignStyleState(6, value.m_Ptr);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000168F8 File Offset: 0x00014AF8
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0001692A File Offset: 0x00014B2A
		public GUIStyleState focused
		{
			get
			{
				GUIStyleState guistyleState;
				if ((guistyleState = this.m_Focused) == null)
				{
					guistyleState = (this.m_Focused = GUIStyleState.GetGUIStyleState(this, this.GetStyleStatePtr(3)));
				}
				return guistyleState;
			}
			set
			{
				this.AssignStyleState(3, value.m_Ptr);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001693C File Offset: 0x00014B3C
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0001696E File Offset: 0x00014B6E
		public GUIStyleState onFocused
		{
			get
			{
				GUIStyleState guistyleState;
				if ((guistyleState = this.m_OnFocused) == null)
				{
					guistyleState = (this.m_OnFocused = GUIStyleState.GetGUIStyleState(this, this.GetStyleStatePtr(7)));
				}
				return guistyleState;
			}
			set
			{
				this.AssignStyleState(7, value.m_Ptr);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00016980 File Offset: 0x00014B80
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x000169B2 File Offset: 0x00014BB2
		public RectOffset overflow
		{
			get
			{
				RectOffset rectOffset;
				if ((rectOffset = this.m_Overflow) == null)
				{
					rectOffset = (this.m_Overflow = new RectOffset(this, this.GetRectOffsetPtr(3)));
				}
				return rectOffset;
			}
			set
			{
				this.AssignRectOffset(3, value.m_Ptr);
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000169C3 File Offset: 0x00014BC3
		public void Draw(Rect position, string text, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			this.Draw(position, GUIContent.Temp(text), -1, isHover, isActive, on, hasKeyboardFocus);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000169DC File Offset: 0x00014BDC
		public void Draw(Rect position, Texture image, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
			this.Draw(position, GUIContent.Temp(image), -1, isHover, isActive, on, hasKeyboardFocus);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000169F8 File Offset: 0x00014BF8
		public int GetNumCharactersThatFitWithinWidth(string text, float width)
		{
			return this.Internal_GetNumCharactersThatFitWithinWidth(text, width);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00016A14 File Offset: 0x00014C14
		public Vector2 CalcScreenSize(Vector2 contentSize)
		{
			return new Vector2((this.fixedWidth != 0f) ? this.fixedWidth : Mathf.Ceil(contentSize.x + (float)this.padding.left + (float)this.padding.right), (this.fixedHeight != 0f) ? this.fixedHeight : Mathf.Ceil(contentSize.y + (float)this.padding.top + (float)this.padding.bottom));
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00016A9F File Offset: 0x00014C9F
		public void get_clipOffset_Injected(out Vector2 ret)
		{
			GUIStyle.get_clipOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00016AB5 File Offset: 0x00014CB5
		public void set_clipOffset_Injected(ref Vector2 value)
		{
			GUIStyle.set_clipOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00016ACB File Offset: 0x00014CCB
		public void get_Internal_clipOffset_Injected(out Vector2 ret)
		{
			GUIStyle.get_Internal_clipOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00016AE4 File Offset: 0x00014CE4
		public Il2CppStructArray<Rect> Internal_GetHyperlinksRect_Injected(ref Rect localPosition, GUIContent mContent)
		{
			IntPtr intPtr = GUIStyle.Internal_GetHyperlinksRect_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref localPosition, IL2CPP.Il2CppObjectBaseToPtr(mContent));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Rect>>(intPtr2) : null;
		}

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_m_Normal;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_m_Hover;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_m_Active;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_m_Focused;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_m_OnNormal;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_m_OnHover;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_m_OnActive;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_m_OnFocused;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_m_Border;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_m_Margin;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_m_Overflow;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeFieldInfoPtr_showKeyboardFocus;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeFieldInfoPtr_s_None;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_get_rawName_Internal_get_String_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_set_rawName_Internal_set_Void_String_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_get_font_Public_get_Font_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_set_font_Public_set_Void_Font_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_get_imagePosition_Public_get_ImagePosition_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_set_alignment_Public_set_Void_TextAnchor_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_get_wordWrap_Public_get_Boolean_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_set_wordWrap_Public_set_Void_Boolean_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_set_clipping_Public_set_Void_TextClipping_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_get_contentOffset_Public_get_Vector2_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_set_contentOffset_Public_set_Void_Vector2_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedWidth_Public_get_Single_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedHeight_Public_get_Single_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_get_stretchWidth_Public_get_Boolean_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_set_stretchWidth_Public_set_Void_Boolean_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_get_stretchHeight_Public_get_Boolean_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_set_stretchHeight_Public_set_Void_Boolean_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_set_fontSize_Public_set_Void_Int32_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_set_fontStyle_Public_set_Void_FontStyle_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_set_richText_Public_set_Void_Boolean_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_set_Internal_clipOffset_Internal_set_Void_Vector2_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Create_Private_Static_IntPtr_GUIStyle_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Copy_Private_Static_IntPtr_GUIStyle_GUIStyle_0;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Destroy_Private_Static_Void_IntPtr_0;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleStatePtr_Private_IntPtr_Int32_0;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeMethodInfoPtr_GetRectOffsetPtr_Private_IntPtr_Int32_0;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_AssignRectOffset_Private_Void_Int32_IntPtr_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetLineHeight_Private_Static_Single_IntPtr_0;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Draw_Private_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Draw2_Private_Void_Rect_GUIContent_Int32_Boolean_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawCursor_Private_Void_Rect_GUIContent_Int32_Color_0;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawWithTextSelection_Private_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_Boolean_Int32_Int32_Color_Color_0;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCursorPixelPosition_Internal_Vector2_Rect_GUIContent_Int32_0;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCursorStringIndex_Internal_Int32_Rect_GUIContent_Vector2_0;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetSelectedRenderedText_Internal_String_Rect_GUIContent_Int32_Int32_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcSize_Internal_Vector2_GUIContent_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcSizeWithConstraints_Internal_Vector2_GUIContent_Vector2_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcHeight_Private_Single_GUIContent_Single_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcMinMaxWidth_Private_Vector2_GUIContent_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr_SetMouseTooltip_Internal_Static_Void_String_Rect_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr_IsTooltipActive_Internal_Static_Boolean_String_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCursorFlashOffset_Private_Static_Single_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultFont_Internal_Static_Void_Font_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Public_set_Void_String_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_get_normal_Public_get_GUIStyleState_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_get_hover_Public_get_GUIStyleState_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_get_active_Public_get_GUIStyleState_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_get_border_Public_get_RectOffset_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_set_border_Public_set_Void_RectOffset_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_get_margin_Public_get_RectOffset_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_set_margin_Public_set_Void_RectOffset_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_get_padding_Public_get_RectOffset_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_set_padding_Public_set_Void_RectOffset_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_get_lineHeight_Public_get_Single_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Public_Void_Rect_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_Boolean_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Public_Void_Rect_GUIContent_Int32_Boolean_Boolean_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Private_Void_Rect_GUIContent_Int32_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_DrawCursor_Public_Void_Rect_GUIContent_Int32_Int32_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_DrawWithTextSelection_Internal_Void_Rect_GUIContent_Boolean_Boolean_Int32_Int32_Boolean_Color_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_DrawWithTextSelection_Internal_Void_Rect_GUIContent_Int32_Int32_Int32_Boolean_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_DrawWithTextSelection_Public_Void_Rect_GUIContent_Int32_Int32_Int32_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_GUIStyle_String_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_get_none_Public_Static_get_GUIStyle_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPixelPosition_Public_Vector2_Rect_GUIContent_Int32_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorStringIndex_Public_Int32_Rect_GUIContent_Vector2_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_CalcSize_Public_Vector2_GUIContent_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_CalcSizeWithConstraints_Internal_Vector2_GUIContent_Vector2_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_CalcHeight_Public_Single_GUIContent_Single_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_get_isHeightDependantOnWidth_Public_get_Boolean_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_CalcMinMaxWidth_Public_Void_GUIContent_byref_Single_byref_Single_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_get_contentOffset_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_set_contentOffset_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_set_Internal_clipOffset_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Draw_Injected_Private_Void_byref_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Draw2_Injected_Private_Void_byref_Rect_GUIContent_Int32_Boolean_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawCursor_Injected_Private_Void_byref_Rect_GUIContent_Int32_byref_Color_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawWithTextSelection_Injected_Private_Void_byref_Rect_GUIContent_Boolean_Boolean_Boolean_Boolean_Boolean_Int32_Int32_byref_Color_byref_Color_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCursorPixelPosition_Injected_Private_Void_byref_Rect_GUIContent_Int32_byref_Vector2_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCursorStringIndex_Injected_Private_Int32_byref_Rect_GUIContent_byref_Vector2_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetSelectedRenderedText_Injected_Private_String_byref_Rect_GUIContent_Int32_Int32_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcSize_Injected_Private_Void_GUIContent_byref_Vector2_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcSizeWithConstraints_Injected_Private_Void_GUIContent_byref_Vector2_byref_Vector2_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CalcMinMaxWidth_Injected_Private_Void_GUIContent_byref_Vector2_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_SetMouseTooltip_Injected_Private_Static_Void_String_byref_Rect_0;

		// Token: 0x040002B6 RID: 694
		private static readonly GUIStyle.set_imagePositionDelegate set_imagePositionDelegateField;

		// Token: 0x040002B7 RID: 695
		private static readonly GUIStyle.get_alignmentDelegate get_alignmentDelegateField;

		// Token: 0x040002B8 RID: 696
		private static readonly GUIStyle.get_clippingDelegate get_clippingDelegateField;

		// Token: 0x040002B9 RID: 697
		private static readonly GUIStyle.set_fixedWidthDelegate set_fixedWidthDelegateField;

		// Token: 0x040002BA RID: 698
		private static readonly GUIStyle.set_fixedHeightDelegate set_fixedHeightDelegateField;

		// Token: 0x040002BB RID: 699
		private static readonly GUIStyle.get_fontSizeDelegate get_fontSizeDelegateField;

		// Token: 0x040002BC RID: 700
		private static readonly GUIStyle.get_fontStyleDelegate get_fontStyleDelegateField;

		// Token: 0x040002BD RID: 701
		private static readonly GUIStyle.get_richTextDelegate get_richTextDelegateField;

		// Token: 0x040002BE RID: 702
		private static readonly GUIStyle.AssignStyleStateDelegate AssignStyleStateDelegateField;

		// Token: 0x040002BF RID: 703
		private static readonly GUIStyle.Internal_GetNumCharactersThatFitWithinWidthDelegate Internal_GetNumCharactersThatFitWithinWidthDelegateField;

		// Token: 0x040002C0 RID: 704
		private static readonly GUIStyle.get_clipOffset_InjectedDelegate get_clipOffset_InjectedDelegateField;

		// Token: 0x040002C1 RID: 705
		private static readonly GUIStyle.set_clipOffset_InjectedDelegate set_clipOffset_InjectedDelegateField;

		// Token: 0x040002C2 RID: 706
		private static readonly GUIStyle.get_Internal_clipOffset_InjectedDelegate get_Internal_clipOffset_InjectedDelegateField;

		// Token: 0x040002C3 RID: 707
		private static readonly GUIStyle.Internal_GetHyperlinksRect_InjectedDelegate Internal_GetHyperlinksRect_InjectedDelegateField;

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x060004B6 RID: 1206
		private delegate void set_imagePositionDelegate(IntPtr @this, ImagePosition value);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x060004B8 RID: 1208
		private delegate TextAnchor get_alignmentDelegate(IntPtr @this);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x060004BA RID: 1210
		private delegate TextClipping get_clippingDelegate(IntPtr @this);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x060004BC RID: 1212
		private delegate void set_fixedWidthDelegate(IntPtr @this, float value);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x060004BE RID: 1214
		private delegate void set_fixedHeightDelegate(IntPtr @this, float value);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x060004C0 RID: 1216
		private delegate int get_fontSizeDelegate(IntPtr @this);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x060004C2 RID: 1218
		private delegate FontStyle get_fontStyleDelegate(IntPtr @this);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x060004C4 RID: 1220
		private delegate bool get_richTextDelegate(IntPtr @this);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x060004C6 RID: 1222
		private delegate void AssignStyleStateDelegate(IntPtr @this, int idx, IntPtr srcStyleState);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x060004C8 RID: 1224
		private delegate int Internal_GetNumCharactersThatFitWithinWidthDelegate(IntPtr @this, IntPtr text, float width);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x060004CA RID: 1226
		private delegate void get_clipOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x060004CC RID: 1228
		private delegate void set_clipOffset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x060004CE RID: 1230
		private delegate void get_Internal_clipOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x060004D0 RID: 1232
		private delegate IntPtr Internal_GetHyperlinksRect_InjectedDelegate(IntPtr @this, IntPtr localPosition, IntPtr mContent);
	}
}
