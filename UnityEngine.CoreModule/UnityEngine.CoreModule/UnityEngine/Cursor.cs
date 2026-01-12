using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020004F6 RID: 1270
	public class Cursor : Object
	{
		// Token: 0x06001817 RID: 6167 RVA: 0x00045188 File Offset: 0x00043388
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 772799, RefRangeEnd = 772804, XrefRangeStart = 772797, XrefRangeEnd = 772799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCursor(Texture2D texture, Vector2 hotspot, CursorMode cursorMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hotspot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cursor.NativeMethodInfoPtr_SetCursor_Public_Static_Void_Texture2D_Vector2_CursorMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x000453F3 File Offset: 0x000435F3
		// (set) Token: 0x06001818 RID: 6168 RVA: 0x000451F8 File Offset: 0x000433F8
		public unsafe static bool visible
		{
			get
			{
				return Cursor.get_visibleDelegateField();
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 772806, RefRangeEnd = 772810, XrefRangeStart = 772804, XrefRangeEnd = 772806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cursor.NativeMethodInfoPtr_set_visible_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x00045240 File Offset: 0x00043440
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x00045284 File Offset: 0x00043484
		public unsafe static CursorLockMode lockState
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 772812, RefRangeEnd = 772815, XrefRangeStart = 772810, XrefRangeEnd = 772812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cursor.NativeMethodInfoPtr_get_lockState_Public_Static_get_CursorLockMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 772817, RefRangeEnd = 772821, XrefRangeStart = 772815, XrefRangeEnd = 772817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cursor.NativeMethodInfoPtr_set_lockState_Public_Static_set_Void_CursorLockMode_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x000452CC File Offset: 0x000434CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772821, XrefRangeEnd = 772823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCursor_Injected(Texture2D texture, ref Vector2 hotspot, CursorMode cursorMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hotspot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cursor.NativeMethodInfoPtr_SetCursor_Injected_Private_Static_Void_Texture2D_byref_Vector2_CursorMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x00045340 File Offset: 0x00043540
		// Note: this type is marked as 'beforefieldinit'.
		static Cursor()
		{
			Il2CppClassPointerStore<Cursor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Cursor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Cursor>.NativeClassPtr);
			Cursor.NativeMethodInfoPtr_SetCursor_Public_Static_Void_Texture2D_Vector2_CursorMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cursor>.NativeClassPtr, 100664791);
			Cursor.NativeMethodInfoPtr_set_visible_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cursor>.NativeClassPtr, 100664792);
			Cursor.NativeMethodInfoPtr_get_lockState_Public_Static_get_CursorLockMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cursor>.NativeClassPtr, 100664793);
			Cursor.NativeMethodInfoPtr_set_lockState_Public_Static_set_Void_CursorLockMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cursor>.NativeClassPtr, 100664794);
			Cursor.NativeMethodInfoPtr_SetCursor_Injected_Private_Static_Void_Texture2D_byref_Vector2_CursorMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cursor>.NativeClassPtr, 100664795);
			Cursor.get_visibleDelegateField = IL2CPP.ResolveICall<Cursor.get_visibleDelegate>("UnityEngine.Cursor::get_visible");
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Cursor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x000453E3 File Offset: 0x000435E3
		public static void SetCursor(Texture2D texture, CursorMode cursorMode)
		{
			Cursor.SetCursor(texture, Vector2.zero, cursorMode);
		}

		// Token: 0x04000D76 RID: 3446
		private static readonly IntPtr NativeMethodInfoPtr_SetCursor_Public_Static_Void_Texture2D_Vector2_CursorMode_0;

		// Token: 0x04000D77 RID: 3447
		private static readonly IntPtr NativeMethodInfoPtr_set_visible_Public_Static_set_Void_Boolean_0;

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeMethodInfoPtr_get_lockState_Public_Static_get_CursorLockMode_0;

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeMethodInfoPtr_set_lockState_Public_Static_set_Void_CursorLockMode_0;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeMethodInfoPtr_SetCursor_Injected_Private_Static_Void_Texture2D_byref_Vector2_CursorMode_0;

		// Token: 0x04000D7B RID: 3451
		private static readonly Cursor.get_visibleDelegate get_visibleDelegateField;

		// Token: 0x020004F7 RID: 1271
		// (Invoke) Token: 0x06001821 RID: 6177
		private delegate bool get_visibleDelegate();
	}
}
