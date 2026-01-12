using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	public class Input : Object
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002AE8 File Offset: 0x00000CE8
		[CallerCount(124)]
		[CachedScanResults(RefRangeStart = 1179141, RefRangeEnd = 1179265, XrefRangeStart = 1179139, XrefRangeEnd = 1179141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetKeyInt(KeyCode key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetKeyInt_Private_Static_Boolean_KeyCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002B3C File Offset: 0x00000D3C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1179267, RefRangeEnd = 1179272, XrefRangeStart = 1179265, XrefRangeEnd = 1179267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetKeyUpInt(KeyCode key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetKeyUpInt_Private_Static_Boolean_KeyCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002B90 File Offset: 0x00000D90
		[CallerCount(85)]
		[CachedScanResults(RefRangeStart = 1179274, RefRangeEnd = 1179359, XrefRangeStart = 1179272, XrefRangeEnd = 1179274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetKeyDownInt(KeyCode key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetKeyDownInt_Private_Static_Boolean_KeyCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002BE4 File Offset: 0x00000DE4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1179361, RefRangeEnd = 1179377, XrefRangeStart = 1179359, XrefRangeEnd = 1179361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetAxis(string axisName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(axisName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetAxis_Public_Static_Single_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002C3C File Offset: 0x00000E3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1179379, RefRangeEnd = 1179381, XrefRangeStart = 1179377, XrefRangeEnd = 1179379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetAxisRaw(string axisName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(axisName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetAxisRaw_Public_Static_Single_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002C94 File Offset: 0x00000E94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1179383, RefRangeEnd = 1179386, XrefRangeStart = 1179381, XrefRangeEnd = 1179383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetButton(string buttonName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buttonName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetButton_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002CEC File Offset: 0x00000EEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1179388, RefRangeEnd = 1179390, XrefRangeStart = 1179386, XrefRangeEnd = 1179388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetButtonDown(string buttonName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buttonName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetButtonDown_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002D44 File Offset: 0x00000F44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1179392, RefRangeEnd = 1179393, XrefRangeStart = 1179390, XrefRangeEnd = 1179392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetButtonUp(string buttonName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buttonName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetButtonUp_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002D9C File Offset: 0x00000F9C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1179395, RefRangeEnd = 1179405, XrefRangeStart = 1179393, XrefRangeEnd = 1179395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetMouseButton(int button)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref button;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetMouseButton_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1179407, RefRangeEnd = 1179423, XrefRangeStart = 1179405, XrefRangeEnd = 1179407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetMouseButtonDown(int button)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref button;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetMouseButtonDown_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002E44 File Offset: 0x00001044
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1179425, RefRangeEnd = 1179426, XrefRangeStart = 1179423, XrefRangeEnd = 1179425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetMouseButtonUp(int button)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref button;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetMouseButtonUp_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002E98 File Offset: 0x00001098
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1179428, RefRangeEnd = 1179432, XrefRangeStart = 1179426, XrefRangeEnd = 1179428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Touch GetTouch(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetTouch_Public_Static_Touch_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002EEC File Offset: 0x000010EC
		[CallerCount(124)]
		[CachedScanResults(RefRangeStart = 1179141, RefRangeEnd = 1179265, XrefRangeStart = 1179141, XrefRangeEnd = 1179265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetKey(KeyCode key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetKey_Public_Static_Boolean_KeyCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002F40 File Offset: 0x00001140
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1179267, RefRangeEnd = 1179272, XrefRangeStart = 1179267, XrefRangeEnd = 1179272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetKeyUp(KeyCode key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetKeyUp_Public_Static_Boolean_KeyCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002F94 File Offset: 0x00001194
		[CallerCount(85)]
		[CachedScanResults(RefRangeStart = 1179274, RefRangeEnd = 1179359, XrefRangeStart = 1179274, XrefRangeEnd = 1179359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetKeyDown(KeyCode key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetKeyDown_Public_Static_Boolean_KeyCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002FE8 File Offset: 0x000011E8
		public unsafe static bool anyKey
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1179434, RefRangeEnd = 1179435, XrefRangeStart = 1179432, XrefRangeEnd = 1179434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_anyKey_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000302C File Offset: 0x0000122C
		public unsafe static bool anyKeyDown
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1179437, RefRangeEnd = 1179438, XrefRangeStart = 1179435, XrefRangeEnd = 1179437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_anyKeyDown_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00003070 File Offset: 0x00001270
		public unsafe static Vector3 mousePosition
		{
			[CallerCount(197)]
			[CachedScanResults(RefRangeStart = 1179440, RefRangeEnd = 1179637, XrefRangeStart = 1179438, XrefRangeEnd = 1179440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_mousePosition_Public_Static_get_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000030B4 File Offset: 0x000012B4
		public unsafe static Vector2 mouseScrollDelta
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1179639, RefRangeEnd = 1179641, XrefRangeStart = 1179637, XrefRangeEnd = 1179639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_mouseScrollDelta_Public_Static_get_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000030F8 File Offset: 0x000012F8
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000313C File Offset: 0x0000133C
		public unsafe static IMECompositionMode imeCompositionMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1179643, RefRangeEnd = 1179644, XrefRangeStart = 1179641, XrefRangeEnd = 1179643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_imeCompositionMode_Public_Static_get_IMECompositionMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1179646, RefRangeEnd = 1179647, XrefRangeStart = 1179644, XrefRangeEnd = 1179646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_set_imeCompositionMode_Public_Static_set_Void_IMECompositionMode_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00003184 File Offset: 0x00001384
		public unsafe static string compositionString
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1179649, RefRangeEnd = 1179652, XrefRangeStart = 1179647, XrefRangeEnd = 1179649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_compositionString_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000031C0 File Offset: 0x000013C0
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003204 File Offset: 0x00001404
		public unsafe static Vector2 compositionCursorPos
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1179654, RefRangeEnd = 1179655, XrefRangeStart = 1179652, XrefRangeEnd = 1179654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_compositionCursorPos_Public_Static_get_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1179657, RefRangeEnd = 1179658, XrefRangeStart = 1179655, XrefRangeEnd = 1179657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_set_compositionCursorPos_Public_Static_set_Void_Vector2_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000324C File Offset: 0x0000144C
		public unsafe static bool mousePresent
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1179660, RefRangeEnd = 1179662, XrefRangeStart = 1179658, XrefRangeEnd = 1179660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_mousePresent_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003290 File Offset: 0x00001490
		public unsafe static int touchCount
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1179664, RefRangeEnd = 1179669, XrefRangeStart = 1179662, XrefRangeEnd = 1179664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_touchCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000032D4 File Offset: 0x000014D4
		public unsafe static bool touchSupported
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1179671, RefRangeEnd = 1179673, XrefRangeStart = 1179669, XrefRangeEnd = 1179671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_touchSupported_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003318 File Offset: 0x00001518
		public unsafe static Il2CppStructArray<Touch> touches
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1179680, RefRangeEnd = 1179684, XrefRangeStart = 1179673, XrefRangeEnd = 1179680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_touches_Public_Static_get_Il2CppStructArray_1_Touch_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Touch>>(intPtr3) : null;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003360 File Offset: 0x00001560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179684, XrefRangeEnd = 1179686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckDisabled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_CheckDisabled_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000033A4 File Offset: 0x000015A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179686, XrefRangeEnd = 1179688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetTouch_Injected(int index, out Touch ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_GetTouch_Injected_Private_Static_Void_Int32_byref_Touch_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003400 File Offset: 0x00001600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179688, XrefRangeEnd = 1179690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_mousePosition_Injected(out Vector3 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_mousePosition_Injected_Private_Static_Void_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003448 File Offset: 0x00001648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179690, XrefRangeEnd = 1179692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_mouseScrollDelta_Injected(out Vector2 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_mouseScrollDelta_Injected_Private_Static_Void_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003490 File Offset: 0x00001690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179692, XrefRangeEnd = 1179694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_compositionCursorPos_Injected(out Vector2 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_get_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000034D8 File Offset: 0x000016D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179694, XrefRangeEnd = 1179696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void set_compositionCursorPos_Injected(ref Vector2 value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Input.NativeMethodInfoPtr_set_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003520 File Offset: 0x00001720
		// Note: this type is marked as 'beforefieldinit'.
		static Input()
		{
			Il2CppClassPointerStore<Input>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.InputLegacyModule.dll", "UnityEngine", "Input");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Input>.NativeClassPtr);
			Input.NativeMethodInfoPtr_GetKeyInt_Private_Static_Boolean_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663318);
			Input.NativeMethodInfoPtr_GetKeyUpInt_Private_Static_Boolean_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663319);
			Input.NativeMethodInfoPtr_GetKeyDownInt_Private_Static_Boolean_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663320);
			Input.NativeMethodInfoPtr_GetAxis_Public_Static_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663321);
			Input.NativeMethodInfoPtr_GetAxisRaw_Public_Static_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663322);
			Input.NativeMethodInfoPtr_GetButton_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663323);
			Input.NativeMethodInfoPtr_GetButtonDown_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663324);
			Input.NativeMethodInfoPtr_GetButtonUp_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663325);
			Input.NativeMethodInfoPtr_GetMouseButton_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663326);
			Input.NativeMethodInfoPtr_GetMouseButtonDown_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663327);
			Input.NativeMethodInfoPtr_GetMouseButtonUp_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663328);
			Input.NativeMethodInfoPtr_GetTouch_Public_Static_Touch_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663329);
			Input.NativeMethodInfoPtr_GetKey_Public_Static_Boolean_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663330);
			Input.NativeMethodInfoPtr_GetKeyUp_Public_Static_Boolean_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663331);
			Input.NativeMethodInfoPtr_GetKeyDown_Public_Static_Boolean_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663332);
			Input.NativeMethodInfoPtr_get_anyKey_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663333);
			Input.NativeMethodInfoPtr_get_anyKeyDown_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663334);
			Input.NativeMethodInfoPtr_get_mousePosition_Public_Static_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663335);
			Input.NativeMethodInfoPtr_get_mouseScrollDelta_Public_Static_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663336);
			Input.NativeMethodInfoPtr_get_imeCompositionMode_Public_Static_get_IMECompositionMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663337);
			Input.NativeMethodInfoPtr_set_imeCompositionMode_Public_Static_set_Void_IMECompositionMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663338);
			Input.NativeMethodInfoPtr_get_compositionString_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663339);
			Input.NativeMethodInfoPtr_get_compositionCursorPos_Public_Static_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663340);
			Input.NativeMethodInfoPtr_set_compositionCursorPos_Public_Static_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663341);
			Input.NativeMethodInfoPtr_get_mousePresent_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663342);
			Input.NativeMethodInfoPtr_get_touchCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663343);
			Input.NativeMethodInfoPtr_get_touchSupported_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663344);
			Input.NativeMethodInfoPtr_get_touches_Public_Static_get_Il2CppStructArray_1_Touch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663345);
			Input.NativeMethodInfoPtr_CheckDisabled_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663346);
			Input.NativeMethodInfoPtr_GetTouch_Injected_Private_Static_Void_Int32_byref_Touch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663347);
			Input.NativeMethodInfoPtr_get_mousePosition_Injected_Private_Static_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663348);
			Input.NativeMethodInfoPtr_get_mouseScrollDelta_Injected_Private_Static_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663349);
			Input.NativeMethodInfoPtr_get_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663350);
			Input.NativeMethodInfoPtr_set_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Input>.NativeClassPtr, 100663351);
			Input.GetKeyStringDelegateField = IL2CPP.ResolveICall<Input.GetKeyStringDelegate>("UnityEngine.Input::GetKeyString");
			Input.GetKeyUpStringDelegateField = IL2CPP.ResolveICall<Input.GetKeyUpStringDelegate>("UnityEngine.Input::GetKeyUpString");
			Input.GetKeyDownStringDelegateField = IL2CPP.ResolveICall<Input.GetKeyDownStringDelegate>("UnityEngine.Input::GetKeyDownString");
			Input.ResetInputAxesDelegateField = IL2CPP.ResolveICall<Input.ResetInputAxesDelegate>("UnityEngine.Input::ResetInputAxes");
			Input.IsJoystickPreconfiguredDelegateField = IL2CPP.ResolveICall<Input.IsJoystickPreconfiguredDelegate>("UnityEngine.Input::IsJoystickPreconfigured");
			Input.GetJoystickNamesDelegateField = IL2CPP.ResolveICall<Input.GetJoystickNamesDelegate>("UnityEngine.Input::GetJoystickNames");
			Input.get_simulateMouseWithTouchesDelegateField = IL2CPP.ResolveICall<Input.get_simulateMouseWithTouchesDelegate>("UnityEngine.Input::get_simulateMouseWithTouches");
			Input.set_simulateMouseWithTouchesDelegateField = IL2CPP.ResolveICall<Input.set_simulateMouseWithTouchesDelegate>("UnityEngine.Input::set_simulateMouseWithTouches");
			Input.get_inputStringDelegateField = IL2CPP.ResolveICall<Input.get_inputStringDelegate>("UnityEngine.Input::get_inputString");
			Input.get_imeIsSelectedDelegateField = IL2CPP.ResolveICall<Input.get_imeIsSelectedDelegate>("UnityEngine.Input::get_imeIsSelected");
			Input.get_eatKeyPressOnTextFieldFocusDelegateField = IL2CPP.ResolveICall<Input.get_eatKeyPressOnTextFieldFocusDelegate>("UnityEngine.Input::get_eatKeyPressOnTextFieldFocus");
			Input.set_eatKeyPressOnTextFieldFocusDelegateField = IL2CPP.ResolveICall<Input.set_eatKeyPressOnTextFieldFocusDelegate>("UnityEngine.Input::set_eatKeyPressOnTextFieldFocus");
			Input.get_touchPressureSupportedDelegateField = IL2CPP.ResolveICall<Input.get_touchPressureSupportedDelegate>("UnityEngine.Input::get_touchPressureSupported");
			Input.get_stylusTouchSupportedDelegateField = IL2CPP.ResolveICall<Input.get_stylusTouchSupportedDelegate>("UnityEngine.Input::get_stylusTouchSupported");
			Input.get_multiTouchEnabledDelegateField = IL2CPP.ResolveICall<Input.get_multiTouchEnabledDelegate>("UnityEngine.Input::get_multiTouchEnabled");
			Input.set_multiTouchEnabledDelegateField = IL2CPP.ResolveICall<Input.set_multiTouchEnabledDelegate>("UnityEngine.Input::set_multiTouchEnabled");
			Input.get_isGyroAvailableDelegateField = IL2CPP.ResolveICall<Input.get_isGyroAvailableDelegate>("UnityEngine.Input::get_isGyroAvailable");
			Input.get_deviceOrientationDelegateField = IL2CPP.ResolveICall<Input.get_deviceOrientationDelegate>("UnityEngine.Input::get_deviceOrientation");
			Input.get_compensateSensorsDelegateField = IL2CPP.ResolveICall<Input.get_compensateSensorsDelegate>("UnityEngine.Input::get_compensateSensors");
			Input.set_compensateSensorsDelegateField = IL2CPP.ResolveICall<Input.set_compensateSensorsDelegate>("UnityEngine.Input::set_compensateSensors");
			Input.get_accelerationEventCountDelegateField = IL2CPP.ResolveICall<Input.get_accelerationEventCountDelegate>("UnityEngine.Input::get_accelerationEventCount");
			Input.get_backButtonLeavesAppDelegateField = IL2CPP.ResolveICall<Input.get_backButtonLeavesAppDelegate>("UnityEngine.Input::get_backButtonLeavesApp");
			Input.set_backButtonLeavesAppDelegateField = IL2CPP.ResolveICall<Input.set_backButtonLeavesAppDelegate>("UnityEngine.Input::set_backButtonLeavesApp");
			Input.GetGyroInternalDelegateField = IL2CPP.ResolveICall<Input.GetGyroInternalDelegate>("UnityEngine.Input::GetGyroInternal");
			Input.GetAccelerationEvent_InjectedDelegateField = IL2CPP.ResolveICall<Input.GetAccelerationEvent_InjectedDelegate>("UnityEngine.Input::GetAccelerationEvent_Injected");
			Input.SimulateTouchInternal_InjectedDelegateField = IL2CPP.ResolveICall<Input.SimulateTouchInternal_InjectedDelegate>("UnityEngine.Input::SimulateTouchInternal_Injected");
			Input.get_acceleration_InjectedDelegateField = IL2CPP.ResolveICall<Input.get_acceleration_InjectedDelegate>("UnityEngine.Input::get_acceleration_Injected");
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002ADC File Offset: 0x00000CDC
		public Input(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000398D File Offset: 0x00001B8D
		public static bool GetKeyString(string name)
		{
			return Input.GetKeyStringDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000039A2 File Offset: 0x00001BA2
		public static bool GetKeyUpString(string name)
		{
			return Input.GetKeyUpStringDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000039B7 File Offset: 0x00001BB7
		public static bool GetKeyDownString(string name)
		{
			return Input.GetKeyDownStringDelegateField(IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000039CC File Offset: 0x00001BCC
		public static void ResetInputAxes()
		{
			Input.ResetInputAxesDelegateField();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000039D8 File Offset: 0x00001BD8
		public static bool IsJoystickPreconfigured(string joystickName)
		{
			return Input.IsJoystickPreconfiguredDelegateField(IL2CPP.ManagedStringToIl2Cpp(joystickName));
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000039F0 File Offset: 0x00001BF0
		public static Il2CppStringArray GetJoystickNames()
		{
			IntPtr intPtr = Input.GetJoystickNamesDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003A20 File Offset: 0x00001C20
		public static AccelerationEvent GetAccelerationEvent(int index)
		{
			AccelerationEvent accelerationEvent;
			Input.GetAccelerationEvent_Injected(index, out accelerationEvent);
			return accelerationEvent;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003A38 File Offset: 0x00001C38
		public static bool GetKey(string name)
		{
			return Input.GetKeyString(name);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003A50 File Offset: 0x00001C50
		public static bool GetKeyUp(string name)
		{
			return Input.GetKeyUpString(name);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003A68 File Offset: 0x00001C68
		public static bool GetKeyDown(string name)
		{
			return Input.GetKeyDownString(name);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003A80 File Offset: 0x00001C80
		public static void SimulateTouch(Touch touch)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003A83 File Offset: 0x00001C83
		public static void SimulateTouchInternal(Touch touch, long timestamp)
		{
			Input.SimulateTouchInternal_Injected(ref touch, timestamp);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003A8D File Offset: 0x00001C8D
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003A99 File Offset: 0x00001C99
		public static bool simulateMouseWithTouches
		{
			get
			{
				return Input.get_simulateMouseWithTouchesDelegateField();
			}
			set
			{
				Input.set_simulateMouseWithTouchesDelegateField(value);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003AAC File Offset: 0x00001CAC
		public static string inputString
		{
			get
			{
				IntPtr intPtr = Input.get_inputStringDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public static bool imeIsSelected
		{
			get
			{
				return Input.get_imeIsSelectedDelegateField();
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003ADC File Offset: 0x00001CDC
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003AE8 File Offset: 0x00001CE8
		public static bool eatKeyPressOnTextFieldFocus
		{
			get
			{
				return Input.get_eatKeyPressOnTextFieldFocusDelegateField();
			}
			set
			{
				Input.set_eatKeyPressOnTextFieldFocusDelegateField(value);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003AF8 File Offset: 0x00001CF8
		public static bool touchPressureSupported
		{
			get
			{
				return Input.get_touchPressureSupportedDelegateField();
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003B04 File Offset: 0x00001D04
		public static bool stylusTouchSupported
		{
			get
			{
				return Input.get_stylusTouchSupportedDelegateField();
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003B10 File Offset: 0x00001D10
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003B1C File Offset: 0x00001D1C
		public static bool multiTouchEnabled
		{
			get
			{
				return Input.get_multiTouchEnabledDelegateField();
			}
			set
			{
				Input.set_multiTouchEnabledDelegateField(value);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003B2C File Offset: 0x00001D2C
		public static bool isGyroAvailable
		{
			get
			{
				return Input.get_isGyroAvailableDelegateField();
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003B38 File Offset: 0x00001D38
		public static DeviceOrientation deviceOrientation
		{
			get
			{
				return Input.get_deviceOrientationDelegateField();
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003B44 File Offset: 0x00001D44
		public static Vector3 acceleration
		{
			get
			{
				Vector3 vector;
				Input.get_acceleration_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003B59 File Offset: 0x00001D59
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003B65 File Offset: 0x00001D65
		public static bool compensateSensors
		{
			get
			{
				return Input.get_compensateSensorsDelegateField();
			}
			set
			{
				Input.set_compensateSensorsDelegateField(value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003B75 File Offset: 0x00001D75
		public static int accelerationEventCount
		{
			get
			{
				return Input.get_accelerationEventCountDelegateField();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003B81 File Offset: 0x00001D81
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003B8D File Offset: 0x00001D8D
		public static bool backButtonLeavesApp
		{
			get
			{
				return Input.get_backButtonLeavesAppDelegateField();
			}
			set
			{
				Input.set_backButtonLeavesAppDelegateField(value);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003B9D File Offset: 0x00001D9D
		public static LocationService location
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003B9D File Offset: 0x00001D9D
		public static Compass compass
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003BAA File Offset: 0x00001DAA
		public static int GetGyroInternal()
		{
			return Input.GetGyroInternalDelegateField();
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003B9D File Offset: 0x00001D9D
		public static Gyroscope gyro
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003BB8 File Offset: 0x00001DB8
		public static Il2CppStructArray<AccelerationEvent> accelerationEvents
		{
			get
			{
				int accelerationEventCount = Input.accelerationEventCount;
				Il2CppStructArray<AccelerationEvent> il2CppStructArray = new AccelerationEvent[accelerationEventCount];
				for (int i = 0; i < accelerationEventCount; i++)
				{
					il2CppStructArray[i] = Input.GetAccelerationEvent(i);
				}
				return il2CppStructArray;
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003BF7 File Offset: 0x00001DF7
		public static void GetAccelerationEvent_Injected(int index, out AccelerationEvent ret)
		{
			Input.GetAccelerationEvent_InjectedDelegateField(index, out ret);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003C0B File Offset: 0x00001E0B
		public static void SimulateTouchInternal_Injected(ref Touch touch, long timestamp)
		{
			Input.SimulateTouchInternal_InjectedDelegateField(ref touch, timestamp);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003C1F File Offset: 0x00001E1F
		public static void get_acceleration_Injected(out Vector3 ret)
		{
			Input.get_acceleration_InjectedDelegateField(out ret);
		}

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyInt_Private_Static_Boolean_KeyCode_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyUpInt_Private_Static_Boolean_KeyCode_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyDownInt_Private_Static_Boolean_KeyCode_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_GetAxis_Public_Static_Single_String_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_GetAxisRaw_Public_Static_Single_String_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_GetButton_Public_Static_Boolean_String_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_GetButtonDown_Public_Static_Boolean_String_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_GetButtonUp_Public_Static_Boolean_String_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_GetMouseButton_Public_Static_Boolean_Int32_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_GetMouseButtonDown_Public_Static_Boolean_Int32_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_GetMouseButtonUp_Public_Static_Boolean_Int32_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_GetTouch_Public_Static_Touch_Int32_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_GetKey_Public_Static_Boolean_KeyCode_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyUp_Public_Static_Boolean_KeyCode_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyDown_Public_Static_Boolean_KeyCode_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_get_anyKey_Public_Static_get_Boolean_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_get_anyKeyDown_Public_Static_get_Boolean_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_get_mousePosition_Public_Static_get_Vector3_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_get_mouseScrollDelta_Public_Static_get_Vector2_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_get_imeCompositionMode_Public_Static_get_IMECompositionMode_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_set_imeCompositionMode_Public_Static_set_Void_IMECompositionMode_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_get_compositionString_Public_Static_get_String_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_get_compositionCursorPos_Public_Static_get_Vector2_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_set_compositionCursorPos_Public_Static_set_Void_Vector2_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_get_mousePresent_Public_Static_get_Boolean_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_get_touchCount_Public_Static_get_Int32_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_get_touchSupported_Public_Static_get_Boolean_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_get_touches_Public_Static_get_Il2CppStructArray_1_Touch_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_CheckDisabled_Internal_Static_Boolean_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_GetTouch_Injected_Private_Static_Void_Int32_byref_Touch_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_get_mousePosition_Injected_Private_Static_Void_byref_Vector3_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_get_mouseScrollDelta_Injected_Private_Static_Void_byref_Vector2_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_get_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_set_compositionCursorPos_Injected_Private_Static_Void_byref_Vector2_0;

		// Token: 0x04000062 RID: 98
		private static readonly Input.GetKeyStringDelegate GetKeyStringDelegateField;

		// Token: 0x04000063 RID: 99
		private static readonly Input.GetKeyUpStringDelegate GetKeyUpStringDelegateField;

		// Token: 0x04000064 RID: 100
		private static readonly Input.GetKeyDownStringDelegate GetKeyDownStringDelegateField;

		// Token: 0x04000065 RID: 101
		private static readonly Input.ResetInputAxesDelegate ResetInputAxesDelegateField;

		// Token: 0x04000066 RID: 102
		private static readonly Input.IsJoystickPreconfiguredDelegate IsJoystickPreconfiguredDelegateField;

		// Token: 0x04000067 RID: 103
		private static readonly Input.GetJoystickNamesDelegate GetJoystickNamesDelegateField;

		// Token: 0x04000068 RID: 104
		private static readonly Input.get_simulateMouseWithTouchesDelegate get_simulateMouseWithTouchesDelegateField;

		// Token: 0x04000069 RID: 105
		private static readonly Input.set_simulateMouseWithTouchesDelegate set_simulateMouseWithTouchesDelegateField;

		// Token: 0x0400006A RID: 106
		private static readonly Input.get_inputStringDelegate get_inputStringDelegateField;

		// Token: 0x0400006B RID: 107
		private static readonly Input.get_imeIsSelectedDelegate get_imeIsSelectedDelegateField;

		// Token: 0x0400006C RID: 108
		private static readonly Input.get_eatKeyPressOnTextFieldFocusDelegate get_eatKeyPressOnTextFieldFocusDelegateField;

		// Token: 0x0400006D RID: 109
		private static readonly Input.set_eatKeyPressOnTextFieldFocusDelegate set_eatKeyPressOnTextFieldFocusDelegateField;

		// Token: 0x0400006E RID: 110
		private static readonly Input.get_touchPressureSupportedDelegate get_touchPressureSupportedDelegateField;

		// Token: 0x0400006F RID: 111
		private static readonly Input.get_stylusTouchSupportedDelegate get_stylusTouchSupportedDelegateField;

		// Token: 0x04000070 RID: 112
		private static readonly Input.get_multiTouchEnabledDelegate get_multiTouchEnabledDelegateField;

		// Token: 0x04000071 RID: 113
		private static readonly Input.set_multiTouchEnabledDelegate set_multiTouchEnabledDelegateField;

		// Token: 0x04000072 RID: 114
		private static readonly Input.get_isGyroAvailableDelegate get_isGyroAvailableDelegateField;

		// Token: 0x04000073 RID: 115
		private static readonly Input.get_deviceOrientationDelegate get_deviceOrientationDelegateField;

		// Token: 0x04000074 RID: 116
		private static readonly Input.get_compensateSensorsDelegate get_compensateSensorsDelegateField;

		// Token: 0x04000075 RID: 117
		private static readonly Input.set_compensateSensorsDelegate set_compensateSensorsDelegateField;

		// Token: 0x04000076 RID: 118
		private static readonly Input.get_accelerationEventCountDelegate get_accelerationEventCountDelegateField;

		// Token: 0x04000077 RID: 119
		private static readonly Input.get_backButtonLeavesAppDelegate get_backButtonLeavesAppDelegateField;

		// Token: 0x04000078 RID: 120
		private static readonly Input.set_backButtonLeavesAppDelegate set_backButtonLeavesAppDelegateField;

		// Token: 0x04000079 RID: 121
		private static readonly Input.GetGyroInternalDelegate GetGyroInternalDelegateField;

		// Token: 0x0400007A RID: 122
		private static readonly Input.GetAccelerationEvent_InjectedDelegate GetAccelerationEvent_InjectedDelegateField;

		// Token: 0x0400007B RID: 123
		private static readonly Input.SimulateTouchInternal_InjectedDelegate SimulateTouchInternal_InjectedDelegateField;

		// Token: 0x0400007C RID: 124
		private static readonly Input.get_acceleration_InjectedDelegate get_acceleration_InjectedDelegateField;

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000070 RID: 112
		private delegate bool GetKeyStringDelegate(IntPtr name);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000072 RID: 114
		private delegate bool GetKeyUpStringDelegate(IntPtr name);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000074 RID: 116
		private delegate bool GetKeyDownStringDelegate(IntPtr name);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000076 RID: 118
		private delegate void ResetInputAxesDelegate();

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000078 RID: 120
		private delegate bool IsJoystickPreconfiguredDelegate(IntPtr joystickName);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600007A RID: 122
		private delegate IntPtr GetJoystickNamesDelegate();

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600007C RID: 124
		private delegate bool get_simulateMouseWithTouchesDelegate();

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600007E RID: 126
		private delegate void set_simulateMouseWithTouchesDelegate(bool value);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000080 RID: 128
		private delegate IntPtr get_inputStringDelegate();

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000082 RID: 130
		private delegate bool get_imeIsSelectedDelegate();

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000084 RID: 132
		private delegate bool get_eatKeyPressOnTextFieldFocusDelegate();

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000086 RID: 134
		private delegate void set_eatKeyPressOnTextFieldFocusDelegate(bool value);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000088 RID: 136
		private delegate bool get_touchPressureSupportedDelegate();

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600008A RID: 138
		private delegate bool get_stylusTouchSupportedDelegate();

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600008C RID: 140
		private delegate bool get_multiTouchEnabledDelegate();

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600008E RID: 142
		private delegate void set_multiTouchEnabledDelegate(bool value);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000090 RID: 144
		private delegate bool get_isGyroAvailableDelegate();

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000092 RID: 146
		private delegate DeviceOrientation get_deviceOrientationDelegate();

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000094 RID: 148
		private delegate bool get_compensateSensorsDelegate();

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000096 RID: 150
		private delegate void set_compensateSensorsDelegate(bool value);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000098 RID: 152
		private delegate int get_accelerationEventCountDelegate();

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x0600009A RID: 154
		private delegate bool get_backButtonLeavesAppDelegate();

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600009C RID: 156
		private delegate void set_backButtonLeavesAppDelegate(bool value);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600009E RID: 158
		private delegate int GetGyroInternalDelegate();

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000A0 RID: 160
		private delegate void GetAccelerationEvent_InjectedDelegate(int index, [Out] IntPtr ret);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000A2 RID: 162
		private delegate void SimulateTouchInternal_InjectedDelegate(IntPtr touch, long timestamp);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000A4 RID: 164
		private delegate void get_acceleration_InjectedDelegate([Out] IntPtr ret);
	}
}
