using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200005C RID: 92
	public class GUIUtility : Object
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00016C3C File Offset: 0x00014E3C
		public unsafe static float pixelsPerPoint
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1089012, RefRangeEnd = 1089020, XrefRangeStart = 1089010, XrefRangeEnd = 1089012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_pixelsPerPoint_Internal_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00016C80 File Offset: 0x00014E80
		public unsafe static int guiDepth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089020, XrefRangeEnd = 1089022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_guiDepth_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001891A File Offset: 0x00016B1A
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00016CC4 File Offset: 0x00014EC4
		public unsafe static bool mouseUsed
		{
			get
			{
				return GUIUtility.get_mouseUsedDelegateField();
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1089024, RefRangeEnd = 1089026, XrefRangeStart = 1089022, XrefRangeEnd = 1089024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_mouseUsed_Internal_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00016D0C File Offset: 0x00014F0C
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00016D50 File Offset: 0x00014F50
		public unsafe static bool textFieldInput
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089026, XrefRangeEnd = 1089028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_textFieldInput_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1089030, RefRangeEnd = 1089032, XrefRangeStart = 1089028, XrefRangeEnd = 1089030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_textFieldInput_Internal_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00016D98 File Offset: 0x00014F98
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00016DD4 File Offset: 0x00014FD4
		public unsafe static string systemCopyBuffer
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1089034, RefRangeEnd = 1089036, XrefRangeStart = 1089032, XrefRangeEnd = 1089034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_systemCopyBuffer_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1089038, RefRangeEnd = 1089043, XrefRangeStart = 1089036, XrefRangeEnd = 1089038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_systemCopyBuffer_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00016E20 File Offset: 0x00015020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089043, XrefRangeEnd = 1089045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_GetControlID(int hint, FocusType focusType, Rect rect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref focusType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_GetControlID_Private_Static_Int32_Int32_FocusType_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00016E9C File Offset: 0x0001509C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1089049, RefRangeEnd = 1089056, XrefRangeStart = 1089045, XrefRangeEnd = 1089049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetControlID(int hint, FocusType focusType, Rect rect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref focusType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_Int32_FocusType_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00016F18 File Offset: 0x00015118
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089058, RefRangeEnd = 1089059, XrefRangeStart = 1089056, XrefRangeEnd = 1089058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginContainerFromOwner(ScriptableObject owner)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_BeginContainerFromOwner_Internal_Static_Void_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00016F64 File Offset: 0x00015164
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089061, RefRangeEnd = 1089062, XrefRangeStart = 1089059, XrefRangeEnd = 1089061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginContainer(ObjectGUIState objectGUIState)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectGUIState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_BeginContainer_Internal_Static_Void_ObjectGUIState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00016FB0 File Offset: 0x000151B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089062, XrefRangeEnd = 1089064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_EndContainer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_EndContainer_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00016FE4 File Offset: 0x000151E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089064, XrefRangeEnd = 1089066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CheckForTabEvent(Event evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_CheckForTabEvent_Internal_Static_Int32_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001703C File Offset: 0x0001523C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089068, RefRangeEnd = 1089070, XrefRangeStart = 1089066, XrefRangeEnd = 1089068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetKeyboardControlToFirstControlId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_SetKeyboardControlToFirstControlId_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00017070 File Offset: 0x00015270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089072, RefRangeEnd = 1089073, XrefRangeStart = 1089070, XrefRangeEnd = 1089072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetKeyboardControlToLastControlId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_SetKeyboardControlToLastControlId_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000170A4 File Offset: 0x000152A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089073, XrefRangeEnd = 1089075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasFocusableControls()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_HasFocusableControls_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000170E8 File Offset: 0x000152E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089077, RefRangeEnd = 1089078, XrefRangeStart = 1089075, XrefRangeEnd = 1089077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool OwnsId(int id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_OwnsId_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001713C File Offset: 0x0001533C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089078, XrefRangeEnd = 1089080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect AlignRectToDevice(Rect rect, out int widthInPixels, out int heightInPixels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &widthInPixels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &heightInPixels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_AlignRectToDevice_Public_Static_Rect_Rect_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000171B8 File Offset: 0x000153B8
		public unsafe static string compositionString
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1089082, RefRangeEnd = 1089090, XrefRangeStart = 1089080, XrefRangeEnd = 1089082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_compositionString_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001894E File Offset: 0x00016B4E
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x000171F4 File Offset: 0x000153F4
		public unsafe static IMECompositionMode imeCompositionMode
		{
			get
			{
				return GUIUtility.get_imeCompositionModeDelegateField();
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1089092, RefRangeEnd = 1089094, XrefRangeStart = 1089090, XrefRangeEnd = 1089092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_imeCompositionMode_Internal_Static_set_Void_IMECompositionMode_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0001895C File Offset: 0x00016B5C
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0001723C File Offset: 0x0001543C
		public unsafe static Vector2 compositionCursorPos
		{
			get
			{
				Vector2 vector;
				GUIUtility.get_compositionCursorPos_Injected(out vector);
				return vector;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1089096, RefRangeEnd = 1089097, XrefRangeStart = 1089094, XrefRangeEnd = 1089096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_compositionCursorPos_Internal_Static_set_Void_Vector2_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00017284 File Offset: 0x00015484
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1089099, RefRangeEnd = 1089116, XrefRangeStart = 1089097, XrefRangeEnd = 1089099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_GetHotControl()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_GetHotControl_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000172C8 File Offset: 0x000154C8
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1089118, RefRangeEnd = 1089137, XrefRangeStart = 1089116, XrefRangeEnd = 1089118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_GetKeyboardControl()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_GetKeyboardControl_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001730C File Offset: 0x0001550C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1089139, RefRangeEnd = 1089149, XrefRangeStart = 1089137, XrefRangeEnd = 1089139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SetHotControl(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_SetHotControl_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00017354 File Offset: 0x00015554
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1089151, RefRangeEnd = 1089155, XrefRangeStart = 1089149, XrefRangeEnd = 1089151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SetKeyboardControl(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_SetKeyboardControl_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001739C File Offset: 0x0001559C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089155, XrefRangeEnd = 1089157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Internal_GetDefaultSkin(int skinMode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skinMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_GetDefaultSkin_Private_Static_Object_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000173F8 File Offset: 0x000155F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089157, XrefRangeEnd = 1089159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_ExitGUI()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_ExitGUI_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001742C File Offset: 0x0001562C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089159, XrefRangeEnd = 1089161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MarkGUIChanged()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_MarkGUIChanged_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00017460 File Offset: 0x00015660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089166, RefRangeEnd = 1089167, XrefRangeStart = 1089161, XrefRangeEnd = 1089166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetControlID(FocusType focus)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_FocusType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000174B4 File Offset: 0x000156B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089171, RefRangeEnd = 1089172, XrefRangeStart = 1089167, XrefRangeEnd = 1089171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetControlID(FocusType focus, Rect position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focus;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_FocusType_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001751C File Offset: 0x0001571C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1089177, RefRangeEnd = 1089192, XrefRangeStart = 1089172, XrefRangeEnd = 1089177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetControlID(int hint, FocusType focus)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref focus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_Int32_FocusType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00017584 File Offset: 0x00015784
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1089196, RefRangeEnd = 1089200, XrefRangeStart = 1089192, XrefRangeEnd = 1089196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetStateObject(Type t, int controlID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_GetStateObject_Public_Static_Object_Type_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x000175F8 File Offset: 0x000157F8
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0001763C File Offset: 0x0001583C
		public unsafe static bool guiIsExiting
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089200, XrefRangeEnd = 1089202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_guiIsExiting_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089202, XrefRangeEnd = 1089204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_guiIsExiting_Internal_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00017684 File Offset: 0x00015884
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x000176C8 File Offset: 0x000158C8
		public unsafe static int hotControl
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1089099, RefRangeEnd = 1089116, XrefRangeStart = 1089099, XrefRangeEnd = 1089116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_hotControl_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1089139, RefRangeEnd = 1089149, XrefRangeStart = 1089139, XrefRangeEnd = 1089149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_hotControl_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00017710 File Offset: 0x00015910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089204, XrefRangeEnd = 1089206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TakeCapture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_TakeCapture_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00017744 File Offset: 0x00015944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089206, XrefRangeEnd = 1089208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveCapture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_RemoveCapture_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00017778 File Offset: 0x00015978
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x000177BC File Offset: 0x000159BC
		public unsafe static int keyboardControl
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 1089118, RefRangeEnd = 1089137, XrefRangeStart = 1089118, XrefRangeEnd = 1089137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_get_keyboardControl_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1089151, RefRangeEnd = 1089155, XrefRangeStart = 1089151, XrefRangeEnd = 1089155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_keyboardControl_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00017804 File Offset: 0x00015A04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089211, RefRangeEnd = 1089213, XrefRangeStart = 1089208, XrefRangeEnd = 1089211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasKeyFocus(int controlID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref controlID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_HasKeyFocus_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00017858 File Offset: 0x00015A58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089219, RefRangeEnd = 1089220, XrefRangeStart = 1089213, XrefRangeEnd = 1089219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExitGUI()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_ExitGUI_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001788C File Offset: 0x00015A8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089225, RefRangeEnd = 1089227, XrefRangeStart = 1089220, XrefRangeEnd = 1089225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUISkin GetDefaultSkin()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_GetDefaultSkin_Internal_Static_GUISkin_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUISkin>(intPtr3) : null;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000178D4 File Offset: 0x00015AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089227, XrefRangeEnd = 1089229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessEvent(int instanceID, IntPtr nativeEventPtr, out bool result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeEventPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_ProcessEvent_Internal_Static_Void_Int32_IntPtr_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00017940 File Offset: 0x00015B40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089233, RefRangeEnd = 1089235, XrefRangeStart = 1089229, XrefRangeEnd = 1089233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndContainer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_EndContainer_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00017974 File Offset: 0x00015B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089235, XrefRangeEnd = 1089253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginGUI(int skinMode, int instanceID, int useGUILayout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skinMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instanceID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useGUILayout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_BeginGUI_Internal_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000179E0 File Offset: 0x00015BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089253, XrefRangeEnd = 1089277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndGUI(int layoutType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layoutType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_EndGUI_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00017A28 File Offset: 0x00015C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089277, XrefRangeEnd = 1089284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndGUIFromException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_EndGUIFromException_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00017A80 File Offset: 0x00015C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089284, XrefRangeEnd = 1089286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndContainerGUIFromException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_EndContainerGUIFromException_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00017AD8 File Offset: 0x00015CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089298, RefRangeEnd = 1089299, XrefRangeStart = 1089286, XrefRangeEnd = 1089298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetGlobalState()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_ResetGlobalState_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00017B0C File Offset: 0x00015D0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1089304, RefRangeEnd = 1089307, XrefRangeStart = 1089299, XrefRangeEnd = 1089304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsExitGUIException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_IsExitGUIException_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00017B64 File Offset: 0x00015D64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1089304, RefRangeEnd = 1089307, XrefRangeStart = 1089304, XrefRangeEnd = 1089307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldRethrowException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_ShouldRethrowException_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00017BBC File Offset: 0x00015DBC
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 1089309, RefRangeEnd = 1089389, XrefRangeStart = 1089307, XrefRangeEnd = 1089309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckOnGUI()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_CheckOnGUI_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00017BF0 File Offset: 0x00015DF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089394, RefRangeEnd = 1089396, XrefRangeStart = 1089389, XrefRangeEnd = 1089394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float RoundToPixelGrid(float v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_RoundToPixelGrid_Internal_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00017C44 File Offset: 0x00015E44
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1089412, RefRangeEnd = 1089431, XrefRangeStart = 1089396, XrefRangeEnd = 1089412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScaleAroundPivot(Vector2 scale, Vector2 pivotPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scale;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pivotPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_ScaleAroundPivot_Public_Static_Void_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00017C9C File Offset: 0x00015E9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089433, RefRangeEnd = 1089434, XrefRangeStart = 1089431, XrefRangeEnd = 1089433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect AlignRectToDevice(Rect rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_AlignRectToDevice_Public_Static_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00017CF0 File Offset: 0x00015EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089434, XrefRangeEnd = 1089438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HitTest(Rect rect, Vector2 point, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Vector2_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00017D6C File Offset: 0x00015F6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089442, RefRangeEnd = 1089443, XrefRangeStart = 1089438, XrefRangeEnd = 1089442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDirectManipulationDevice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Vector2_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00017DE8 File Offset: 0x00015FE8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1089450, RefRangeEnd = 1089453, XrefRangeStart = 1089443, XrefRangeEnd = 1089450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HitTest(Rect rect, Event evt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Event_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00017E54 File Offset: 0x00016054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089453, XrefRangeEnd = 1089455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_GetControlID_Injected(int hint, FocusType focusType, ref Rect rect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hint;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref focusType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_Internal_GetControlID_Injected_Private_Static_Int32_Int32_FocusType_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00017ED0 File Offset: 0x000160D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089455, XrefRangeEnd = 1089457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AlignRectToDevice_Injected(ref Rect rect, out int widthInPixels, out int heightInPixels, out Rect ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &widthInPixels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &heightInPixels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_AlignRectToDevice_Injected_Private_Static_Void_byref_Rect_byref_Int32_byref_Int32_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00017F54 File Offset: 0x00016154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089457, XrefRangeEnd = 1089459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void set_compositionCursorPos_Injected(ref Vector2 value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIUtility.NativeMethodInfoPtr_set_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00017F9C File Offset: 0x0001619C
		// Note: this type is marked as 'beforefieldinit'.
		static GUIUtility()
		{
			Il2CppClassPointerStore<GUIUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr);
			GUIUtility.NativeFieldInfoPtr_s_ControlCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "s_ControlCount");
			GUIUtility.NativeFieldInfoPtr_s_SkinMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "s_SkinMode");
			GUIUtility.NativeFieldInfoPtr_s_OriginalID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "s_OriginalID");
			GUIUtility.NativeFieldInfoPtr_takeCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "takeCapture");
			GUIUtility.NativeFieldInfoPtr_releaseCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "releaseCapture");
			GUIUtility.NativeFieldInfoPtr_processEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "processEvent");
			GUIUtility.NativeFieldInfoPtr_cleanupRoots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "cleanupRoots");
			GUIUtility.NativeFieldInfoPtr_endContainerGUIFromException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "endContainerGUIFromException");
			GUIUtility.NativeFieldInfoPtr_guiChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "guiChanged");
			GUIUtility.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "<guiIsExiting>k__BackingField");
			GUIUtility.NativeFieldInfoPtr_s_HasCurrentWindowKeyFocusFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, "s_HasCurrentWindowKeyFocusFunc");
			GUIUtility.NativeMethodInfoPtr_get_pixelsPerPoint_Internal_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663776);
			GUIUtility.NativeMethodInfoPtr_get_guiDepth_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663777);
			GUIUtility.NativeMethodInfoPtr_set_mouseUsed_Internal_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663778);
			GUIUtility.NativeMethodInfoPtr_get_textFieldInput_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663779);
			GUIUtility.NativeMethodInfoPtr_set_textFieldInput_Internal_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663780);
			GUIUtility.NativeMethodInfoPtr_get_systemCopyBuffer_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663781);
			GUIUtility.NativeMethodInfoPtr_set_systemCopyBuffer_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663782);
			GUIUtility.NativeMethodInfoPtr_Internal_GetControlID_Private_Static_Int32_Int32_FocusType_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663783);
			GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_Int32_FocusType_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663784);
			GUIUtility.NativeMethodInfoPtr_BeginContainerFromOwner_Internal_Static_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663785);
			GUIUtility.NativeMethodInfoPtr_BeginContainer_Internal_Static_Void_ObjectGUIState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663786);
			GUIUtility.NativeMethodInfoPtr_Internal_EndContainer_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663787);
			GUIUtility.NativeMethodInfoPtr_CheckForTabEvent_Internal_Static_Int32_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663788);
			GUIUtility.NativeMethodInfoPtr_SetKeyboardControlToFirstControlId_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663789);
			GUIUtility.NativeMethodInfoPtr_SetKeyboardControlToLastControlId_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663790);
			GUIUtility.NativeMethodInfoPtr_HasFocusableControls_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663791);
			GUIUtility.NativeMethodInfoPtr_OwnsId_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663792);
			GUIUtility.NativeMethodInfoPtr_AlignRectToDevice_Public_Static_Rect_Rect_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663793);
			GUIUtility.NativeMethodInfoPtr_get_compositionString_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663794);
			GUIUtility.NativeMethodInfoPtr_set_imeCompositionMode_Internal_Static_set_Void_IMECompositionMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663795);
			GUIUtility.NativeMethodInfoPtr_set_compositionCursorPos_Internal_Static_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663796);
			GUIUtility.NativeMethodInfoPtr_Internal_GetHotControl_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663797);
			GUIUtility.NativeMethodInfoPtr_Internal_GetKeyboardControl_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663798);
			GUIUtility.NativeMethodInfoPtr_Internal_SetHotControl_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663799);
			GUIUtility.NativeMethodInfoPtr_Internal_SetKeyboardControl_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663800);
			GUIUtility.NativeMethodInfoPtr_Internal_GetDefaultSkin_Private_Static_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663801);
			GUIUtility.NativeMethodInfoPtr_Internal_ExitGUI_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663802);
			GUIUtility.NativeMethodInfoPtr_MarkGUIChanged_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663803);
			GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_FocusType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663804);
			GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_FocusType_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663805);
			GUIUtility.NativeMethodInfoPtr_GetControlID_Public_Static_Int32_Int32_FocusType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663806);
			GUIUtility.NativeMethodInfoPtr_GetStateObject_Public_Static_Object_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663807);
			GUIUtility.NativeMethodInfoPtr_get_guiIsExiting_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663808);
			GUIUtility.NativeMethodInfoPtr_set_guiIsExiting_Internal_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663809);
			GUIUtility.NativeMethodInfoPtr_get_hotControl_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663810);
			GUIUtility.NativeMethodInfoPtr_set_hotControl_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663811);
			GUIUtility.NativeMethodInfoPtr_TakeCapture_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663812);
			GUIUtility.NativeMethodInfoPtr_RemoveCapture_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663813);
			GUIUtility.NativeMethodInfoPtr_get_keyboardControl_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663814);
			GUIUtility.NativeMethodInfoPtr_set_keyboardControl_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663815);
			GUIUtility.NativeMethodInfoPtr_HasKeyFocus_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663816);
			GUIUtility.NativeMethodInfoPtr_ExitGUI_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663817);
			GUIUtility.NativeMethodInfoPtr_GetDefaultSkin_Internal_Static_GUISkin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663818);
			GUIUtility.NativeMethodInfoPtr_ProcessEvent_Internal_Static_Void_Int32_IntPtr_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663819);
			GUIUtility.NativeMethodInfoPtr_EndContainer_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663820);
			GUIUtility.NativeMethodInfoPtr_BeginGUI_Internal_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663821);
			GUIUtility.NativeMethodInfoPtr_EndGUI_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663822);
			GUIUtility.NativeMethodInfoPtr_EndGUIFromException_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663823);
			GUIUtility.NativeMethodInfoPtr_EndContainerGUIFromException_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663824);
			GUIUtility.NativeMethodInfoPtr_ResetGlobalState_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663825);
			GUIUtility.NativeMethodInfoPtr_IsExitGUIException_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663826);
			GUIUtility.NativeMethodInfoPtr_ShouldRethrowException_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663827);
			GUIUtility.NativeMethodInfoPtr_CheckOnGUI_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663828);
			GUIUtility.NativeMethodInfoPtr_RoundToPixelGrid_Internal_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663829);
			GUIUtility.NativeMethodInfoPtr_ScaleAroundPivot_Public_Static_Void_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663830);
			GUIUtility.NativeMethodInfoPtr_AlignRectToDevice_Public_Static_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663831);
			GUIUtility.NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663832);
			GUIUtility.NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663833);
			GUIUtility.NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663834);
			GUIUtility.NativeMethodInfoPtr_Internal_GetControlID_Injected_Private_Static_Int32_Int32_FocusType_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663835);
			GUIUtility.NativeMethodInfoPtr_AlignRectToDevice_Injected_Private_Static_Void_byref_Rect_byref_Int32_byref_Int32_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663836);
			GUIUtility.NativeMethodInfoPtr_set_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIUtility>.NativeClassPtr, 100663837);
			GUIUtility.get_hasModalWindowDelegateField = IL2CPP.ResolveICall<GUIUtility.get_hasModalWindowDelegate>("UnityEngine.GUIUtility::get_hasModalWindow");
			GUIUtility.get_mouseUsedDelegateField = IL2CPP.ResolveICall<GUIUtility.get_mouseUsedDelegate>("UnityEngine.GUIUtility::get_mouseUsed");
			GUIUtility.get_manualTex2SRGBEnabledDelegateField = IL2CPP.ResolveICall<GUIUtility.get_manualTex2SRGBEnabledDelegate>("UnityEngine.GUIUtility::get_manualTex2SRGBEnabled");
			GUIUtility.set_manualTex2SRGBEnabledDelegateField = IL2CPP.ResolveICall<GUIUtility.set_manualTex2SRGBEnabledDelegate>("UnityEngine.GUIUtility::set_manualTex2SRGBEnabled");
			GUIUtility.GetPermanentControlIDDelegateField = IL2CPP.ResolveICall<GUIUtility.GetPermanentControlIDDelegate>("UnityEngine.GUIUtility::GetPermanentControlID");
			GUIUtility.get_imeCompositionModeDelegateField = IL2CPP.ResolveICall<GUIUtility.get_imeCompositionModeDelegate>("UnityEngine.GUIUtility::get_imeCompositionMode");
			GUIUtility.GetChangedDelegateField = IL2CPP.ResolveICall<GUIUtility.GetChangedDelegate>("UnityEngine.GUIUtility::GetChanged");
			GUIUtility.SetChangedDelegateField = IL2CPP.ResolveICall<GUIUtility.SetChangedDelegate>("UnityEngine.GUIUtility::SetChanged");
			GUIUtility.SetDidGUIWindowsEatLastEventDelegateField = IL2CPP.ResolveICall<GUIUtility.SetDidGUIWindowsEatLastEventDelegate>("UnityEngine.GUIUtility::SetDidGUIWindowsEatLastEvent");
			GUIUtility.Internal_GetBuiltinSkinDelegateField = IL2CPP.ResolveICall<GUIUtility.Internal_GetBuiltinSkinDelegate>("UnityEngine.GUIUtility::Internal_GetBuiltinSkin");
			GUIUtility.get_s_EditorScreenPointOffset_InjectedDelegateField = IL2CPP.ResolveICall<GUIUtility.get_s_EditorScreenPointOffset_InjectedDelegate>("UnityEngine.GUIUtility::get_s_EditorScreenPointOffset_Injected");
			GUIUtility.set_s_EditorScreenPointOffset_InjectedDelegateField = IL2CPP.ResolveICall<GUIUtility.set_s_EditorScreenPointOffset_InjectedDelegate>("UnityEngine.GUIUtility::set_s_EditorScreenPointOffset_Injected");
			GUIUtility.get_compositionCursorPos_InjectedDelegateField = IL2CPP.ResolveICall<GUIUtility.get_compositionCursorPos_InjectedDelegate>("UnityEngine.GUIUtility::get_compositionCursorPos_Injected");
			GUIUtility.Internal_MultiplyPoint_InjectedDelegateField = IL2CPP.ResolveICall<GUIUtility.Internal_MultiplyPoint_InjectedDelegate>("UnityEngine.GUIUtility::Internal_MultiplyPoint_Injected");
			GUIUtility.InternalWindowToScreenPoint_InjectedDelegateField = IL2CPP.ResolveICall<GUIUtility.InternalWindowToScreenPoint_InjectedDelegate>("UnityEngine.GUIUtility::InternalWindowToScreenPoint_Injected");
			GUIUtility.InternalScreenToWindowPoint_InjectedDelegateField = IL2CPP.ResolveICall<GUIUtility.InternalScreenToWindowPoint_InjectedDelegate>("UnityEngine.GUIUtility::InternalScreenToWindowPoint_Injected");
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000036CA File Offset: 0x000018CA
		public GUIUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00018670 File Offset: 0x00016870
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0001868E File Offset: 0x0001688E
		public unsafe static int s_ControlCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_s_ControlCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_s_ControlCount, (void*)(&value));
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x000186A0 File Offset: 0x000168A0
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x000186BE File Offset: 0x000168BE
		public unsafe static int s_SkinMode
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_s_SkinMode, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_s_SkinMode, (void*)(&value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x000186D0 File Offset: 0x000168D0
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x000186EE File Offset: 0x000168EE
		public unsafe static int s_OriginalID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_s_OriginalID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_s_OriginalID, (void*)(&value));
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00018700 File Offset: 0x00016900
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x0001872B File Offset: 0x0001692B
		public unsafe static Action takeCapture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_takeCapture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_takeCapture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00018740 File Offset: 0x00016940
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0001876B File Offset: 0x0001696B
		public unsafe static Action releaseCapture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_releaseCapture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_releaseCapture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00018780 File Offset: 0x00016980
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x000187AB File Offset: 0x000169AB
		public unsafe static Func<int, IntPtr, bool> processEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_processEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, IntPtr, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_processEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x000187C0 File Offset: 0x000169C0
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x000187EB File Offset: 0x000169EB
		public unsafe static Action cleanupRoots
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_cleanupRoots, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_cleanupRoots, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00018800 File Offset: 0x00016A00
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001882B File Offset: 0x00016A2B
		public unsafe static Func<Exception, bool> endContainerGUIFromException
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_endContainerGUIFromException, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Exception, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_endContainerGUIFromException, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00018840 File Offset: 0x00016A40
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0001886B File Offset: 0x00016A6B
		public unsafe static Action guiChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_guiChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_guiChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00018880 File Offset: 0x00016A80
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x0001889E File Offset: 0x00016A9E
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x000188B0 File Offset: 0x00016AB0
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x000188DB File Offset: 0x00016ADB
		public unsafe static Func<bool> s_HasCurrentWindowKeyFocusFunc
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIUtility.NativeFieldInfoPtr_s_HasCurrentWindowKeyFocusFunc, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIUtility.NativeFieldInfoPtr_s_HasCurrentWindowKeyFocusFunc, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x000188F0 File Offset: 0x00016AF0
		public static bool hasModalWindow
		{
			get
			{
				return GUIUtility.get_hasModalWindowDelegateField();
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x000188FC File Offset: 0x00016AFC
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00018911 File Offset: 0x00016B11
		public static Vector2 s_EditorScreenPointOffset
		{
			get
			{
				Vector2 vector;
				GUIUtility.get_s_EditorScreenPointOffset_Injected(out vector);
				return vector;
			}
			set
			{
				GUIUtility.set_s_EditorScreenPointOffset_Injected(ref value);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00018926 File Offset: 0x00016B26
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00018932 File Offset: 0x00016B32
		public static bool manualTex2SRGBEnabled
		{
			get
			{
				return GUIUtility.get_manualTex2SRGBEnabledDelegateField();
			}
			set
			{
				GUIUtility.set_manualTex2SRGBEnabledDelegateField(value);
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00018942 File Offset: 0x00016B42
		public static int GetPermanentControlID()
		{
			return GUIUtility.GetPermanentControlIDDelegateField();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00018974 File Offset: 0x00016B74
		public static Vector3 Internal_MultiplyPoint(Vector3 point, Matrix4x4 transform)
		{
			Vector3 vector;
			GUIUtility.Internal_MultiplyPoint_Injected(ref point, ref transform, out vector);
			return vector;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001898D File Offset: 0x00016B8D
		public static bool GetChanged()
		{
			return GUIUtility.GetChangedDelegateField();
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00018999 File Offset: 0x00016B99
		public static void SetChanged(bool changed)
		{
			GUIUtility.SetChangedDelegateField(changed);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000189A9 File Offset: 0x00016BA9
		public static void SetDidGUIWindowsEatLastEvent(bool value)
		{
			GUIUtility.SetDidGUIWindowsEatLastEventDelegateField(value);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x000189BC File Offset: 0x00016BBC
		public static Object Internal_GetBuiltinSkin(int skin)
		{
			IntPtr intPtr = GUIUtility.Internal_GetBuiltinSkinDelegateField(skin);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000189F0 File Offset: 0x00016BF0
		public static Vector2 InternalWindowToScreenPoint(Vector2 windowPoint)
		{
			Vector2 vector;
			GUIUtility.InternalWindowToScreenPoint_Injected(ref windowPoint, out vector);
			return vector;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00018A08 File Offset: 0x00016C08
		public static Vector2 InternalScreenToWindowPoint(Vector2 screenPoint)
		{
			Vector2 vector;
			GUIUtility.InternalScreenToWindowPoint_Injected(ref screenPoint, out vector);
			return vector;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00018A20 File Offset: 0x00016C20
		public static int GetControlID(GUIContent contents, FocusType focus)
		{
			return GUIUtility.GetControlID(contents.hash, focus);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00018A40 File Offset: 0x00016C40
		public static int GetControlID(GUIContent contents, FocusType focus, Rect position)
		{
			return GUIUtility.GetControlID(contents.hash, focus, position);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00018A60 File Offset: 0x00016C60
		public static Object QueryStateObject(Type t, int controlID)
		{
			return GUIStateObjects.QueryStateObject(t, controlID);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00018A7C File Offset: 0x00016C7C
		public static GUISkin GetDefaultSkin(int skinMode)
		{
			return GUIUtility.Internal_GetDefaultSkin(skinMode).TryCast<GUISkin>();
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00018A9C File Offset: 0x00016C9C
		public static GUISkin GetBuiltinSkin(int skin)
		{
			return GUIUtility.Internal_GetBuiltinSkin(skin).TryCast<GUISkin>();
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00003D16 File Offset: 0x00001F16
		public static void CleanupRoots()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00018ABC File Offset: 0x00016CBC
		public static Vector2 GUIToScreenPoint(Vector2 guiPoint)
		{
			return GUIUtility.InternalWindowToScreenPoint(GUIClip.UnclipToWindow(guiPoint));
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00018ADC File Offset: 0x00016CDC
		public static Rect GUIToScreenRect(Rect guiRect)
		{
			Vector2 vector = GUIUtility.GUIToScreenPoint(new Vector2(guiRect.x, guiRect.y));
			guiRect.x = vector.x;
			guiRect.y = vector.y;
			return guiRect;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00018B24 File Offset: 0x00016D24
		public static Vector2 ScreenToGUIPoint(Vector2 screenPoint)
		{
			return GUIClip.ClipToWindow(GUIUtility.InternalScreenToWindowPoint(screenPoint));
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00018B44 File Offset: 0x00016D44
		public static Rect ScreenToGUIRect(Rect screenRect)
		{
			Vector2 vector = GUIUtility.ScreenToGUIPoint(new Vector2(screenRect.x, screenRect.y));
			screenRect.x = vector.x;
			screenRect.y = vector.y;
			return screenRect;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00018B8C File Offset: 0x00016D8C
		public static void RotateAroundPivot(float angle, Vector2 pivotPoint)
		{
			Matrix4x4 matrix = ObjectPublicIns_DaIns_GUReIns_GeUnique.matrix;
			ObjectPublicIns_DaIns_GUReIns_GeUnique.matrix = Matrix4x4.identity;
			Vector2 vector = GUIClip.Unclip(pivotPoint);
			Matrix4x4 matrix4x = Matrix4x4.TRS(vector, Quaternion.Euler(0f, 0f, angle), Vector3.one) * Matrix4x4.TRS(-vector, Quaternion.identity, Vector3.one);
			ObjectPublicIns_DaIns_GUReIns_GeUnique.matrix = matrix4x * matrix;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00018BFF File Offset: 0x00016DFF
		public static void get_s_EditorScreenPointOffset_Injected(out Vector2 ret)
		{
			GUIUtility.get_s_EditorScreenPointOffset_InjectedDelegateField(out ret);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00018C0F File Offset: 0x00016E0F
		public static void set_s_EditorScreenPointOffset_Injected(ref Vector2 value)
		{
			GUIUtility.set_s_EditorScreenPointOffset_InjectedDelegateField(ref value);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00018C1F File Offset: 0x00016E1F
		public static void get_compositionCursorPos_Injected(out Vector2 ret)
		{
			GUIUtility.get_compositionCursorPos_InjectedDelegateField(out ret);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00018C2F File Offset: 0x00016E2F
		public static void Internal_MultiplyPoint_Injected(ref Vector3 point, ref Matrix4x4 transform, out Vector3 ret)
		{
			GUIUtility.Internal_MultiplyPoint_InjectedDelegateField(ref point, ref transform, out ret);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00018C47 File Offset: 0x00016E47
		public static void InternalWindowToScreenPoint_Injected(ref Vector2 windowPoint, out Vector2 ret)
		{
			GUIUtility.InternalWindowToScreenPoint_InjectedDelegateField(ref windowPoint, out ret);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00018C5B File Offset: 0x00016E5B
		public static void InternalScreenToWindowPoint_Injected(ref Vector2 screenPoint, out Vector2 ret)
		{
			GUIUtility.InternalScreenToWindowPoint_InjectedDelegateField(ref screenPoint, out ret);
		}

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeFieldInfoPtr_s_ControlCount;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeFieldInfoPtr_s_SkinMode;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeFieldInfoPtr_s_OriginalID;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeFieldInfoPtr_takeCapture;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_releaseCapture;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeFieldInfoPtr_processEvent;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeFieldInfoPtr_cleanupRoots;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeFieldInfoPtr_endContainerGUIFromException;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeFieldInfoPtr_guiChanged;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeFieldInfoPtr_s_HasCurrentWindowKeyFocusFunc;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelsPerPoint_Internal_Static_get_Single_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_get_guiDepth_Internal_Static_get_Int32_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_set_mouseUsed_Internal_Static_set_Void_Boolean_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_get_textFieldInput_Internal_Static_get_Boolean_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_set_textFieldInput_Internal_Static_set_Void_Boolean_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_get_systemCopyBuffer_Public_Static_get_String_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_set_systemCopyBuffer_Public_Static_set_Void_String_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetControlID_Private_Static_Int32_Int32_FocusType_Rect_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_GetControlID_Public_Static_Int32_Int32_FocusType_Rect_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_BeginContainerFromOwner_Internal_Static_Void_ScriptableObject_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_BeginContainer_Internal_Static_Void_ObjectGUIState_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_Internal_EndContainer_Internal_Static_Void_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_CheckForTabEvent_Internal_Static_Int32_Event_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyboardControlToFirstControlId_Internal_Static_Void_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyboardControlToLastControlId_Internal_Static_Void_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_HasFocusableControls_Internal_Static_Boolean_0;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_OwnsId_Internal_Static_Boolean_Int32_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_AlignRectToDevice_Public_Static_Rect_Rect_byref_Int32_byref_Int32_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_get_compositionString_Internal_Static_get_String_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_set_imeCompositionMode_Internal_Static_set_Void_IMECompositionMode_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_set_compositionCursorPos_Internal_Static_set_Void_Vector2_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetHotControl_Private_Static_Int32_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetKeyboardControl_Private_Static_Int32_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetHotControl_Private_Static_Void_Int32_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetKeyboardControl_Private_Static_Void_Int32_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetDefaultSkin_Private_Static_Object_Int32_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_Internal_ExitGUI_Private_Static_Void_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_MarkGUIChanged_Private_Static_Void_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_GetControlID_Public_Static_Int32_FocusType_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_GetControlID_Public_Static_Int32_FocusType_Rect_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_GetControlID_Public_Static_Int32_Int32_FocusType_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_GetStateObject_Public_Static_Object_Type_Int32_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_get_guiIsExiting_Internal_Static_get_Boolean_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_set_guiIsExiting_Internal_Static_set_Void_Boolean_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_get_hotControl_Public_Static_get_Int32_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_set_hotControl_Public_Static_set_Void_Int32_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_TakeCapture_Internal_Static_Void_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCapture_Internal_Static_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_get_keyboardControl_Public_Static_get_Int32_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_set_keyboardControl_Public_Static_set_Void_Int32_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_HasKeyFocus_Internal_Static_Boolean_Int32_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_ExitGUI_Public_Static_Void_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultSkin_Internal_Static_GUISkin_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Internal_Static_Void_Int32_IntPtr_byref_Boolean_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_EndContainer_Internal_Static_Void_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_BeginGUI_Internal_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_EndGUI_Internal_Static_Void_Int32_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_EndGUIFromException_Internal_Static_Boolean_Exception_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_EndContainerGUIFromException_Internal_Static_Boolean_Exception_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_ResetGlobalState_Internal_Static_Void_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_IsExitGUIException_Internal_Static_Boolean_Exception_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_ShouldRethrowException_Internal_Static_Boolean_Exception_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_CheckOnGUI_Internal_Static_Void_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_RoundToPixelGrid_Internal_Static_Single_Single_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_ScaleAroundPivot_Public_Static_Void_Vector2_Vector2_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_AlignRectToDevice_Public_Static_Rect_Rect_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Vector2_Int32_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Vector2_Boolean_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_HitTest_Internal_Static_Boolean_Rect_Event_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetControlID_Injected_Private_Static_Int32_Int32_FocusType_byref_Rect_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_AlignRectToDevice_Injected_Private_Static_Void_byref_Rect_byref_Int32_byref_Int32_byref_Rect_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_set_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0;

		// Token: 0x04000317 RID: 791
		private static readonly GUIUtility.get_hasModalWindowDelegate get_hasModalWindowDelegateField;

		// Token: 0x04000318 RID: 792
		private static readonly GUIUtility.get_mouseUsedDelegate get_mouseUsedDelegateField;

		// Token: 0x04000319 RID: 793
		private static readonly GUIUtility.get_manualTex2SRGBEnabledDelegate get_manualTex2SRGBEnabledDelegateField;

		// Token: 0x0400031A RID: 794
		private static readonly GUIUtility.set_manualTex2SRGBEnabledDelegate set_manualTex2SRGBEnabledDelegateField;

		// Token: 0x0400031B RID: 795
		private static readonly GUIUtility.GetPermanentControlIDDelegate GetPermanentControlIDDelegateField;

		// Token: 0x0400031C RID: 796
		private static readonly GUIUtility.get_imeCompositionModeDelegate get_imeCompositionModeDelegateField;

		// Token: 0x0400031D RID: 797
		private static readonly GUIUtility.GetChangedDelegate GetChangedDelegateField;

		// Token: 0x0400031E RID: 798
		private static readonly GUIUtility.SetChangedDelegate SetChangedDelegateField;

		// Token: 0x0400031F RID: 799
		private static readonly GUIUtility.SetDidGUIWindowsEatLastEventDelegate SetDidGUIWindowsEatLastEventDelegateField;

		// Token: 0x04000320 RID: 800
		private static readonly GUIUtility.Internal_GetBuiltinSkinDelegate Internal_GetBuiltinSkinDelegateField;

		// Token: 0x04000321 RID: 801
		private static readonly GUIUtility.get_s_EditorScreenPointOffset_InjectedDelegate get_s_EditorScreenPointOffset_InjectedDelegateField;

		// Token: 0x04000322 RID: 802
		private static readonly GUIUtility.set_s_EditorScreenPointOffset_InjectedDelegate set_s_EditorScreenPointOffset_InjectedDelegateField;

		// Token: 0x04000323 RID: 803
		private static readonly GUIUtility.get_compositionCursorPos_InjectedDelegate get_compositionCursorPos_InjectedDelegateField;

		// Token: 0x04000324 RID: 804
		private static readonly GUIUtility.Internal_MultiplyPoint_InjectedDelegate Internal_MultiplyPoint_InjectedDelegateField;

		// Token: 0x04000325 RID: 805
		private static readonly GUIUtility.InternalWindowToScreenPoint_InjectedDelegate InternalWindowToScreenPoint_InjectedDelegateField;

		// Token: 0x04000326 RID: 806
		private static readonly GUIUtility.InternalScreenToWindowPoint_InjectedDelegate InternalScreenToWindowPoint_InjectedDelegateField;

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x0600054E RID: 1358
		private delegate bool get_hasModalWindowDelegate();

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000550 RID: 1360
		private delegate bool get_mouseUsedDelegate();

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x06000552 RID: 1362
		private delegate bool get_manualTex2SRGBEnabledDelegate();

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x06000554 RID: 1364
		private delegate void set_manualTex2SRGBEnabledDelegate(bool value);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x06000556 RID: 1366
		private delegate int GetPermanentControlIDDelegate();

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x06000558 RID: 1368
		private delegate IMECompositionMode get_imeCompositionModeDelegate();

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x0600055A RID: 1370
		private delegate bool GetChangedDelegate();

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x0600055C RID: 1372
		private delegate void SetChangedDelegate(bool changed);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x0600055E RID: 1374
		private delegate void SetDidGUIWindowsEatLastEventDelegate(bool value);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000560 RID: 1376
		private delegate IntPtr Internal_GetBuiltinSkinDelegate(int skin);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x06000562 RID: 1378
		private delegate void get_s_EditorScreenPointOffset_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x06000564 RID: 1380
		private delegate void set_s_EditorScreenPointOffset_InjectedDelegate(IntPtr value);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x06000566 RID: 1382
		private delegate void get_compositionCursorPos_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x06000568 RID: 1384
		private delegate void Internal_MultiplyPoint_InjectedDelegate(IntPtr point, IntPtr transform, [Out] IntPtr ret);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x0600056A RID: 1386
		private delegate void InternalWindowToScreenPoint_InjectedDelegate(IntPtr windowPoint, [Out] IntPtr ret);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x0600056C RID: 1388
		private delegate void InternalScreenToWindowPoint_InjectedDelegate(IntPtr screenPoint, [Out] IntPtr ret);
	}
}
