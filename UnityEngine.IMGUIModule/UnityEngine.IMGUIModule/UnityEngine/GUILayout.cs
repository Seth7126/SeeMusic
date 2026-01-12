using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000039 RID: 57
	public class GUILayout : Object
	{
		// Token: 0x06000202 RID: 514 RVA: 0x0000A930 File Offset: 0x00008B30
		[CallerCount(297)]
		[CachedScanResults(RefRangeStart = 1084904, RefRangeEnd = 1085201, XrefRangeStart = 1084890, XrefRangeEnd = 1084904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Label(string text, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Label_Public_Static_Void_String_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000A9A8 File Offset: 0x00008BA8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 1085206, RefRangeEnd = 1085228, XrefRangeStart = 1085201, XrefRangeEnd = 1085206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Label(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Label_Public_Static_Void_String_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000AA38 File Offset: 0x00008C38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1085243, RefRangeEnd = 1085245, XrefRangeStart = 1085228, XrefRangeEnd = 1085243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoLabel(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoLabel_Private_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000AAB4 File Offset: 0x00008CB4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1085268, RefRangeEnd = 1085287, XrefRangeStart = 1085245, XrefRangeEnd = 1085268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Box(string text, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Box_Public_Static_Void_String_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000AB2C File Offset: 0x00008D2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1085287, XrefRangeEnd = 1085298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoBox(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoBox_Private_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000ABA8 File Offset: 0x00008DA8
		[CallerCount(112)]
		[CachedScanResults(RefRangeStart = 1085312, RefRangeEnd = 1085424, XrefRangeStart = 1085298, XrefRangeEnd = 1085312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Button(string text, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Button_Public_Static_Boolean_String_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000AC30 File Offset: 0x00008E30
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1085429, RefRangeEnd = 1085441, XrefRangeStart = 1085424, XrefRangeEnd = 1085429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Button(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Button_Public_Static_Boolean_String_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000ACD0 File Offset: 0x00008ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1085452, RefRangeEnd = 1085454, XrefRangeStart = 1085441, XrefRangeEnd = 1085452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoButton(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoButton_Private_Static_Boolean_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000AD58 File Offset: 0x00008F58
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1085463, RefRangeEnd = 1085479, XrefRangeStart = 1085454, XrefRangeEnd = 1085463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TextField(string text, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_TextField_Public_Static_String_String_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000ADD8 File Offset: 0x00008FD8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1085488, RefRangeEnd = 1085492, XrefRangeStart = 1085479, XrefRangeEnd = 1085488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TextField(string text, int maxLength, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_TextField_Public_Static_String_String_Int32_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000AE6C File Offset: 0x0000906C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1085521, RefRangeEnd = 1085523, XrefRangeStart = 1085492, XrefRangeEnd = 1085521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DoTextField(string text, int maxLength, bool multiline, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiline;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoTextField_Private_Static_String_String_Int32_Boolean_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000AF18 File Offset: 0x00009118
		[CallerCount(66)]
		[CachedScanResults(RefRangeStart = 1085546, RefRangeEnd = 1085612, XrefRangeStart = 1085523, XrefRangeEnd = 1085546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Toggle(bool value, string text, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Toggle_Public_Static_Boolean_Boolean_String_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000AFB0 File Offset: 0x000091B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1085612, XrefRangeEnd = 1085623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoToggle(bool value, GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoToggle_Private_Static_Boolean_Boolean_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000B04C File Offset: 0x0000924C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1085636, RefRangeEnd = 1085637, XrefRangeStart = 1085623, XrefRangeEnd = 1085636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Toolbar(int selected, Il2CppStringArray texts, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texts);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppStringArray_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000B0E4 File Offset: 0x000092E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1085637, XrefRangeEnd = 1085638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000B194 File Offset: 0x00009394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1085638, XrefRangeEnd = 1085639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buttonSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_GUIStyle_ToolbarButtonSize_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000B258 File Offset: 0x00009458
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1085682, RefRangeEnd = 1085685, XrefRangeStart = 1085639, XrefRangeEnd = 1085682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, Il2CppStructArray<bool> enabled, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enabled);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buttonSize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_Il2CppStructArray_1_Boolean_GUIStyle_ToolbarButtonSize_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000B334 File Offset: 0x00009534
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1085708, RefRangeEnd = 1085732, XrefRangeStart = 1085685, XrefRangeEnd = 1085708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SelectionGrid(int selected, Il2CppStringArray texts, int xCount, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texts);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_SelectionGrid_Public_Static_Int32_Int32_Il2CppStringArray_Int32_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000B3E0 File Offset: 0x000095E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1085732, XrefRangeEnd = 1085743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SelectionGrid(int selected, Il2CppReferenceArray<GUIContent> contents, int xCount, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contents);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_SelectionGrid_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000B4A4 File Offset: 0x000096A4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1085776, RefRangeEnd = 1085780, XrefRangeStart = 1085743, XrefRangeEnd = 1085776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HorizontalSlider(float value, float leftValue, float rightValue, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_HorizontalSlider_Public_Static_Single_Single_Single_Single_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000B54C File Offset: 0x0000974C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1085780, XrefRangeEnd = 1085800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DoHorizontalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slider);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(thumb);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoHorizontalSlider_Private_Static_Single_Single_Single_Single_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000B610 File Offset: 0x00009810
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 1085839, RefRangeEnd = 1085878, XrefRangeStart = 1085800, XrefRangeEnd = 1085839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Space(float pixels)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pixels;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Space_Public_Static_Void_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000B658 File Offset: 0x00009858
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1085930, RefRangeEnd = 1085933, XrefRangeStart = 1085878, XrefRangeEnd = 1085930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlexibleSpace()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_FlexibleSpace_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000B68C File Offset: 0x0000988C
		[CallerCount(105)]
		[CachedScanResults(RefRangeStart = 1085963, RefRangeEnd = 1086068, XrefRangeStart = 1085933, XrefRangeEnd = 1085963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginHorizontal(Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginHorizontal_Public_Static_Void_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000B6EC File Offset: 0x000098EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1086068, XrefRangeEnd = 1086090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginHorizontal(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginHorizontal_Public_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B77C File Offset: 0x0000997C
		[CallerCount(99)]
		[CachedScanResults(RefRangeStart = 1084715, RefRangeEnd = 1084814, XrefRangeStart = 1084715, XrefRangeEnd = 1084814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndHorizontal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_EndHorizontal_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000B7B0 File Offset: 0x000099B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086099, RefRangeEnd = 1086100, XrefRangeStart = 1086090, XrefRangeEnd = 1086099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginVertical(Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginVertical_Public_Static_Void_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000B810 File Offset: 0x00009A10
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1086105, RefRangeEnd = 1086113, XrefRangeStart = 1086100, XrefRangeEnd = 1086105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginVertical(GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginVertical_Public_Static_Void_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000B888 File Offset: 0x00009A88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1086135, RefRangeEnd = 1086139, XrefRangeStart = 1086113, XrefRangeEnd = 1086135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginVertical(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginVertical_Public_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000B918 File Offset: 0x00009B18
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1084846, RefRangeEnd = 1084855, XrefRangeStart = 1084846, XrefRangeEnd = 1084855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndVertical()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_EndVertical_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000B94C File Offset: 0x00009B4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086148, RefRangeEnd = 1086149, XrefRangeStart = 1086139, XrefRangeEnd = 1086148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginArea(Rect screenRect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000B994 File Offset: 0x00009B94
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1086154, RefRangeEnd = 1086166, XrefRangeStart = 1086149, XrefRangeEnd = 1086154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginArea(Rect screenRect, GUIStyle style)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1086197, RefRangeEnd = 1086200, XrefRangeStart = 1086166, XrefRangeEnd = 1086197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginArea(Rect screenRect, GUIContent content, GUIStyle style)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_GUIContent_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000BA6C File Offset: 0x00009C6C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1086221, RefRangeEnd = 1086235, XrefRangeStart = 1086200, XrefRangeEnd = 1086221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndArea()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_EndArea_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000BAA0 File Offset: 0x00009CA0
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 1086254, RefRangeEnd = 1086290, XrefRangeStart = 1086235, XrefRangeEnd = 1086254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 BeginScrollView(Vector2 scrollPosition, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scrollPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000BB20 File Offset: 0x00009D20
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1086309, RefRangeEnd = 1086327, XrefRangeStart = 1086290, XrefRangeEnd = 1086309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scrollPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysShowHorizontal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysShowVertical;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000BBC8 File Offset: 0x00009DC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1086327, XrefRangeEnd = 1086336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scrollPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysShowHorizontal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysShowVertical;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(horizontalScrollbar);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(verticalScrollbar);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1086361, RefRangeEnd = 1086367, XrefRangeStart = 1086336, XrefRangeEnd = 1086361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scrollPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysShowHorizontal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysShowVertical;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(horizontalScrollbar);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(verticalScrollbar);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(background);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_GUIStyle_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000BD90 File Offset: 0x00009F90
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 1086375, RefRangeEnd = 1086431, XrefRangeStart = 1086367, XrefRangeEnd = 1086375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndScrollView()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_EndScrollView_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086439, RefRangeEnd = 1086440, XrefRangeStart = 1086431, XrefRangeEnd = 1086439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndScrollView(bool handleScrollWheel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handleScrollWheel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_EndScrollView_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000BE0C File Offset: 0x0000A00C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086453, RefRangeEnd = 1086454, XrefRangeStart = 1086440, XrefRangeEnd = 1086453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, string text, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenRect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(func);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Window_Public_Static_Rect_Int32_Rect_WindowFunction_String_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000BED0 File Offset: 0x0000A0D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086495, RefRangeEnd = 1086496, XrefRangeStart = 1086454, XrefRangeEnd = 1086495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect DoWindow(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenRect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(func);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_DoWindow_Private_Static_Rect_Int32_Rect_WindowFunction_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000BF98 File Offset: 0x0000A198
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 1086504, RefRangeEnd = 1086534, XrefRangeStart = 1086496, XrefRangeEnd = 1086504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption Width(float width)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Width_Public_Static_GUILayoutOption_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1086542, RefRangeEnd = 1086544, XrefRangeStart = 1086534, XrefRangeEnd = 1086542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption MinWidth(float minWidth)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minWidth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_MinWidth_Public_Static_GUILayoutOption_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000C050 File Offset: 0x0000A250
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1086552, RefRangeEnd = 1086558, XrefRangeStart = 1086544, XrefRangeEnd = 1086552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption MaxWidth(float maxWidth)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxWidth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_MaxWidth_Public_Static_GUILayoutOption_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000C0AC File Offset: 0x0000A2AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1086566, RefRangeEnd = 1086572, XrefRangeStart = 1086558, XrefRangeEnd = 1086566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption Height(float height)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref height;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_Height_Public_Static_GUILayoutOption_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000C108 File Offset: 0x0000A308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086580, RefRangeEnd = 1086581, XrefRangeStart = 1086572, XrefRangeEnd = 1086580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption MaxHeight(float maxHeight)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxHeight;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_MaxHeight_Public_Static_GUILayoutOption_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000C164 File Offset: 0x0000A364
		[CallerCount(79)]
		[CachedScanResults(RefRangeStart = 1086589, RefRangeEnd = 1086668, XrefRangeStart = 1086581, XrefRangeEnd = 1086589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption ExpandWidth(bool expand)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expand;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_ExpandWidth_Public_Static_GUILayoutOption_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086676, RefRangeEnd = 1086677, XrefRangeStart = 1086668, XrefRangeEnd = 1086676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutOption ExpandHeight(bool expand)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expand;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.NativeMethodInfoPtr_ExpandHeight_Public_Static_GUILayoutOption_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutOption>(intPtr3) : null;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000C219 File Offset: 0x0000A419
		public static void Label(string text, params GUILayoutOption[] options)
		{
			GUILayout.Label(text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000C22D File Offset: 0x0000A42D
		public static void Label(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.Label(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000C245 File Offset: 0x0000A445
		public static void Box(string text, params GUILayoutOption[] options)
		{
			GUILayout.Box(text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C259 File Offset: 0x0000A459
		public static bool Button(string text, params GUILayoutOption[] options)
		{
			return GUILayout.Button(text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C26D File Offset: 0x0000A46D
		public static bool Button(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Button(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000C285 File Offset: 0x0000A485
		public static string TextField(string text, params GUILayoutOption[] options)
		{
			return GUILayout.TextField(text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C299 File Offset: 0x0000A499
		public static string TextField(string text, int maxLength, params GUILayoutOption[] options)
		{
			return GUILayout.TextField(text, maxLength, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000C2B1 File Offset: 0x0000A4B1
		public static bool Toggle(bool value, string text, params GUILayoutOption[] options)
		{
			return GUILayout.Toggle(value, text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000C2C9 File Offset: 0x0000A4C9
		public static int Toolbar(int selected, Il2CppStringArray texts, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, texts, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C2E1 File Offset: 0x0000A4E1
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, contents, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C2FD File Offset: 0x0000A4FD
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, contents, style, buttonSize, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000C31D File Offset: 0x0000A51D
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, Il2CppStructArray<bool> enabled, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, contents, enabled, style, buttonSize, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000C341 File Offset: 0x0000A541
		public static int SelectionGrid(int selected, Il2CppStringArray texts, int xCount, params GUILayoutOption[] options)
		{
			return GUILayout.SelectionGrid(selected, texts, xCount, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000C35D File Offset: 0x0000A55D
		public static int SelectionGrid(int selected, Il2CppReferenceArray<GUIContent> contents, int xCount, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.SelectionGrid(selected, contents, xCount, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000C37D File Offset: 0x0000A57D
		public static float HorizontalSlider(float value, float leftValue, float rightValue, params GUILayoutOption[] options)
		{
			return GUILayout.HorizontalSlider(value, leftValue, rightValue, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000C399 File Offset: 0x0000A599
		public static void BeginHorizontal(params GUILayoutOption[] options)
		{
			GUILayout.BeginHorizontal(new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000C3A9 File Offset: 0x0000A5A9
		public static void BeginHorizontal(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginHorizontal(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000C3C1 File Offset: 0x0000A5C1
		public static void BeginVertical(params GUILayoutOption[] options)
		{
			GUILayout.BeginVertical(new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000C3D1 File Offset: 0x0000A5D1
		public static void BeginVertical(GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginVertical(style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000C3E5 File Offset: 0x0000A5E5
		public static void BeginVertical(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginVertical(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000C3FD File Offset: 0x0000A5FD
		public static Vector2 BeginScrollView(Vector2 scrollPosition, params GUILayoutOption[] options)
		{
			return GUILayout.BeginScrollView(scrollPosition, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000C411 File Offset: 0x0000A611
		public static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, params GUILayoutOption[] options)
		{
			return GUILayout.BeginScrollView(scrollPosition, alwaysShowHorizontal, alwaysShowVertical, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000C42D File Offset: 0x0000A62D
		public static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, params GUILayoutOption[] options)
		{
			return GUILayout.BeginScrollView(scrollPosition, alwaysShowHorizontal, alwaysShowVertical, horizontalScrollbar, verticalScrollbar, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000C451 File Offset: 0x0000A651
		public static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background, params GUILayoutOption[] options)
		{
			return GUILayout.BeginScrollView(scrollPosition, alwaysShowHorizontal, alwaysShowVertical, horizontalScrollbar, verticalScrollbar, background, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000C479 File Offset: 0x0000A679
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, string text, params GUILayoutOption[] options)
		{
			return GUILayout.Window(id, screenRect, func, text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000C49C File Offset: 0x0000A69C
		// Note: this type is marked as 'beforefieldinit'.
		static GUILayout()
		{
			Il2CppClassPointerStore<GUILayout>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUILayout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayout>.NativeClassPtr);
			GUILayout.NativeMethodInfoPtr_Label_Public_Static_Void_String_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663503);
			GUILayout.NativeMethodInfoPtr_Label_Public_Static_Void_String_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663504);
			GUILayout.NativeMethodInfoPtr_DoLabel_Private_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663505);
			GUILayout.NativeMethodInfoPtr_Box_Public_Static_Void_String_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663506);
			GUILayout.NativeMethodInfoPtr_DoBox_Private_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663507);
			GUILayout.NativeMethodInfoPtr_Button_Public_Static_Boolean_String_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663508);
			GUILayout.NativeMethodInfoPtr_Button_Public_Static_Boolean_String_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663509);
			GUILayout.NativeMethodInfoPtr_DoButton_Private_Static_Boolean_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663510);
			GUILayout.NativeMethodInfoPtr_TextField_Public_Static_String_String_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663511);
			GUILayout.NativeMethodInfoPtr_TextField_Public_Static_String_String_Int32_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663512);
			GUILayout.NativeMethodInfoPtr_DoTextField_Private_Static_String_String_Int32_Boolean_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663513);
			GUILayout.NativeMethodInfoPtr_Toggle_Public_Static_Boolean_Boolean_String_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663514);
			GUILayout.NativeMethodInfoPtr_DoToggle_Private_Static_Boolean_Boolean_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663515);
			GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppStringArray_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663516);
			GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663517);
			GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_GUIStyle_ToolbarButtonSize_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663518);
			GUILayout.NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_Il2CppStructArray_1_Boolean_GUIStyle_ToolbarButtonSize_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663519);
			GUILayout.NativeMethodInfoPtr_SelectionGrid_Public_Static_Int32_Int32_Il2CppStringArray_Int32_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663520);
			GUILayout.NativeMethodInfoPtr_SelectionGrid_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663521);
			GUILayout.NativeMethodInfoPtr_HorizontalSlider_Public_Static_Single_Single_Single_Single_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663522);
			GUILayout.NativeMethodInfoPtr_DoHorizontalSlider_Private_Static_Single_Single_Single_Single_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663523);
			GUILayout.NativeMethodInfoPtr_Space_Public_Static_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663524);
			GUILayout.NativeMethodInfoPtr_FlexibleSpace_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663525);
			GUILayout.NativeMethodInfoPtr_BeginHorizontal_Public_Static_Void_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663526);
			GUILayout.NativeMethodInfoPtr_BeginHorizontal_Public_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663527);
			GUILayout.NativeMethodInfoPtr_EndHorizontal_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663528);
			GUILayout.NativeMethodInfoPtr_BeginVertical_Public_Static_Void_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663529);
			GUILayout.NativeMethodInfoPtr_BeginVertical_Public_Static_Void_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663530);
			GUILayout.NativeMethodInfoPtr_BeginVertical_Public_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663531);
			GUILayout.NativeMethodInfoPtr_EndVertical_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663532);
			GUILayout.NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663533);
			GUILayout.NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663534);
			GUILayout.NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_GUIContent_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663535);
			GUILayout.NativeMethodInfoPtr_EndArea_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663536);
			GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663537);
			GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663538);
			GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663539);
			GUILayout.NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_GUIStyle_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663540);
			GUILayout.NativeMethodInfoPtr_EndScrollView_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663541);
			GUILayout.NativeMethodInfoPtr_EndScrollView_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663542);
			GUILayout.NativeMethodInfoPtr_Window_Public_Static_Rect_Int32_Rect_WindowFunction_String_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663543);
			GUILayout.NativeMethodInfoPtr_DoWindow_Private_Static_Rect_Int32_Rect_WindowFunction_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663544);
			GUILayout.NativeMethodInfoPtr_Width_Public_Static_GUILayoutOption_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663545);
			GUILayout.NativeMethodInfoPtr_MinWidth_Public_Static_GUILayoutOption_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663546);
			GUILayout.NativeMethodInfoPtr_MaxWidth_Public_Static_GUILayoutOption_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663547);
			GUILayout.NativeMethodInfoPtr_Height_Public_Static_GUILayoutOption_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663548);
			GUILayout.NativeMethodInfoPtr_MaxHeight_Public_Static_GUILayoutOption_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663549);
			GUILayout.NativeMethodInfoPtr_ExpandWidth_Public_Static_GUILayoutOption_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663550);
			GUILayout.NativeMethodInfoPtr_ExpandHeight_Public_Static_GUILayoutOption_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, 100663551);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000036CA File Offset: 0x000018CA
		public GUILayout(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		public static void Label(Texture image, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoLabel(GUIContent.Temp(image), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.label, options);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000C8BA File Offset: 0x0000AABA
		public static void Label(Texture image, params GUILayoutOption[] options)
		{
			GUILayout.Label(image, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C8CE File Offset: 0x0000AACE
		public static void Label(GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoLabel(content, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.label, options);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C8E3 File Offset: 0x0000AAE3
		public static void Label(GUIContent content, params GUILayoutOption[] options)
		{
			GUILayout.Label(content, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C8F7 File Offset: 0x0000AAF7
		public static void Label(Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoLabel(GUIContent.Temp(image), style, options);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C908 File Offset: 0x0000AB08
		public static void Label(Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.Label(image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C920 File Offset: 0x0000AB20
		public static void Label(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoLabel(content, style, options);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000C92C File Offset: 0x0000AB2C
		public static void Label(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.Label(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000C944 File Offset: 0x0000AB44
		public static void Box(Texture image, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoBox(GUIContent.Temp(image), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.box, options);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000C95E File Offset: 0x0000AB5E
		public static void Box(Texture image, params GUILayoutOption[] options)
		{
			GUILayout.Box(image, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000C972 File Offset: 0x0000AB72
		public static void Box(GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoBox(content, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.box, options);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C987 File Offset: 0x0000AB87
		public static void Box(GUIContent content, params GUILayoutOption[] options)
		{
			GUILayout.Box(content, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C99B File Offset: 0x0000AB9B
		public static void Box(Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoBox(GUIContent.Temp(image), style, options);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C9AC File Offset: 0x0000ABAC
		public static void Box(Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.Box(image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		public static void Box(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoBox(GUIContent.Temp(text), style, options);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C9D5 File Offset: 0x0000ABD5
		public static void Box(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.Box(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C9ED File Offset: 0x0000ABED
		public static void Box(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.DoBox(content, style, options);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C9F9 File Offset: 0x0000ABF9
		public static void Box(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.Box(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000CA14 File Offset: 0x0000AC14
		public static bool Button(Texture image, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoButton(GUIContent.Temp(image), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000CA3C File Offset: 0x0000AC3C
		public static bool Button(Texture image, params GUILayoutOption[] options)
		{
			return GUILayout.Button(image, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000CA50 File Offset: 0x0000AC50
		public static bool Button(GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoButton(content, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000CA73 File Offset: 0x0000AC73
		public static bool Button(GUIContent content, params GUILayoutOption[] options)
		{
			return GUILayout.Button(content, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CA88 File Offset: 0x0000AC88
		public static bool Button(Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoButton(GUIContent.Temp(image), style, options);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CAA7 File Offset: 0x0000ACA7
		public static bool Button(Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Button(image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CAC0 File Offset: 0x0000ACC0
		public static bool Button(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoButton(content, style, options);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CADA File Offset: 0x0000ACDA
		public static bool Button(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Button(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CAF4 File Offset: 0x0000ACF4
		public static bool RepeatButton(Texture image, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoRepeatButton(GUIContent.Temp(image), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CB1C File Offset: 0x0000AD1C
		public static bool RepeatButton(Texture image, params GUILayoutOption[] options)
		{
			return GUILayout.RepeatButton(image, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CB30 File Offset: 0x0000AD30
		public static bool RepeatButton(string text, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoRepeatButton(GUIContent.Temp(text), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public static bool RepeatButton(string text, params GUILayoutOption[] options)
		{
			return GUILayout.RepeatButton(text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000CB6C File Offset: 0x0000AD6C
		public static bool RepeatButton(GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoRepeatButton(content, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000CB8F File Offset: 0x0000AD8F
		public static bool RepeatButton(GUIContent content, params GUILayoutOption[] options)
		{
			return GUILayout.RepeatButton(content, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
		public static bool RepeatButton(Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoRepeatButton(GUIContent.Temp(image), style, options);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000CBC3 File Offset: 0x0000ADC3
		public static bool RepeatButton(Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.RepeatButton(image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000CBDC File Offset: 0x0000ADDC
		public static bool RepeatButton(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoRepeatButton(GUIContent.Temp(text), style, options);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000CBFB File Offset: 0x0000ADFB
		public static bool RepeatButton(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.RepeatButton(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000CC14 File Offset: 0x0000AE14
		public static bool RepeatButton(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoRepeatButton(content, style, options);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000CC2E File Offset: 0x0000AE2E
		public static bool RepeatButton(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.RepeatButton(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000CC48 File Offset: 0x0000AE48
		public static bool DoRepeatButton(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return ObjectPublicIns_DaIns_GUReIns_GeUnique.RepeatButton(GUILayoutUtility.GetRect(content, style, options), content, style);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000CC6C File Offset: 0x0000AE6C
		public static string TextField(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoTextField(text, -1, false, style, options);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000CC88 File Offset: 0x0000AE88
		public static string TextField(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.TextField(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		public static string TextField(string text, int maxLength, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoTextField(text, maxLength, false, style, options);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000CCBC File Offset: 0x0000AEBC
		public static string TextField(string text, int maxLength, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.TextField(text, maxLength, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000CCD8 File Offset: 0x0000AED8
		public static string PasswordField(string password, char maskChar, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.PasswordField(password, maskChar, -1, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.textField, options);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000CCFD File Offset: 0x0000AEFD
		public static string PasswordField(string password, char maskChar, params GUILayoutOption[] options)
		{
			return GUILayout.PasswordField(password, maskChar, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000CD18 File Offset: 0x0000AF18
		public static string PasswordField(string password, char maskChar, int maxLength, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.PasswordField(password, maskChar, maxLength, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.textField, options);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000CD3D File Offset: 0x0000AF3D
		public static string PasswordField(string password, char maskChar, int maxLength, params GUILayoutOption[] options)
		{
			return GUILayout.PasswordField(password, maskChar, maxLength, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000CD5C File Offset: 0x0000AF5C
		public static string PasswordField(string password, char maskChar, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.PasswordField(password, maskChar, -1, style, options);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000CD78 File Offset: 0x0000AF78
		public static string PasswordField(string password, char maskChar, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.PasswordField(password, maskChar, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000CD94 File Offset: 0x0000AF94
		public static string PasswordField(string password, char maskChar, int maxLength, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUIContent guicontent = GUIContent.Temp(ObjectPublicIns_DaIns_GUReIns_GeUnique.PasswordFieldGetStrToShow(password, maskChar));
			return ObjectPublicIns_DaIns_GUReIns_GeUnique.PasswordField(GUILayoutUtility.GetRect(guicontent, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.textField, options), password, maskChar, maxLength, style);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000CDCE File Offset: 0x0000AFCE
		public static string PasswordField(string password, char maskChar, int maxLength, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.PasswordField(password, maskChar, maxLength, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
		public static string TextArea(string text, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoTextField(text, -1, true, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.textArea, options);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000CE15 File Offset: 0x0000B015
		public static string TextArea(string text, params GUILayoutOption[] options)
		{
			return GUILayout.TextArea(text, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000CE2C File Offset: 0x0000B02C
		public static string TextArea(string text, int maxLength, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoTextField(text, maxLength, true, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.textArea, options);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000CE51 File Offset: 0x0000B051
		public static string TextArea(string text, int maxLength, params GUILayoutOption[] options)
		{
			return GUILayout.TextArea(text, maxLength, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000CE6C File Offset: 0x0000B06C
		public static string TextArea(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoTextField(text, -1, true, style, options);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000CE88 File Offset: 0x0000B088
		public static string TextArea(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.TextArea(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		public static string TextArea(string text, int maxLength, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoTextField(text, maxLength, true, style, options);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		public static string TextArea(string text, int maxLength, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.TextArea(text, maxLength, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		public static bool Toggle(bool value, Texture image, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoToggle(value, GUIContent.Temp(image), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.toggle, options);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000CF01 File Offset: 0x0000B101
		public static bool Toggle(bool value, Texture image, params GUILayoutOption[] options)
		{
			return GUILayout.Toggle(value, image, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000CF1C File Offset: 0x0000B11C
		public static bool Toggle(bool value, GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoToggle(value, content, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.toggle, options);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000CF40 File Offset: 0x0000B140
		public static bool Toggle(bool value, GUIContent content, params GUILayoutOption[] options)
		{
			return GUILayout.Toggle(value, content, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000CF58 File Offset: 0x0000B158
		public static bool Toggle(bool value, Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoToggle(value, GUIContent.Temp(image), style, options);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000CF78 File Offset: 0x0000B178
		public static bool Toggle(bool value, Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toggle(value, image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000CF94 File Offset: 0x0000B194
		public static bool Toggle(bool value, string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoToggle(value, GUIContent.Temp(text), style, options);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public static bool Toggle(bool value, string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toggle(value, text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000CFD0 File Offset: 0x0000B1D0
		public static bool Toggle(bool value, GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoToggle(value, content, style, options);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000CFEB File Offset: 0x0000B1EB
		public static bool Toggle(bool value, GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toggle(value, content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D008 File Offset: 0x0000B208
		public static int Toolbar(int selected, Il2CppReferenceArray<Texture> images, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, GUIContent.Temp(images), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D031 File Offset: 0x0000B231
		public static int Toolbar(int selected, Il2CppReferenceArray<Texture> images, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, images, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D04C File Offset: 0x0000B24C
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, contents, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000D070 File Offset: 0x0000B270
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, contents, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000D088 File Offset: 0x0000B288
		public static int Toolbar(int selected, Il2CppStringArray texts, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, GUIContent.Temp(texts), style, options);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		public static int Toolbar(int selected, Il2CppStringArray texts, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, texts, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
		public static int Toolbar(int selected, Il2CppReferenceArray<Texture> images, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, GUIContent.Temp(images), style, options);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000D0E4 File Offset: 0x0000B2E4
		public static int Toolbar(int selected, Il2CppReferenceArray<Texture> images, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, images, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000D100 File Offset: 0x0000B300
		public static int Toolbar(int selected, Il2CppStringArray texts, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, GUIContent.Temp(texts), style, buttonSize, options);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000D122 File Offset: 0x0000B322
		public static int Toolbar(int selected, Il2CppStringArray texts, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, texts, style, buttonSize, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000D144 File Offset: 0x0000B344
		public static int Toolbar(int selected, Il2CppReferenceArray<Texture> images, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, GUIContent.Temp(images), style, buttonSize, options);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D166 File Offset: 0x0000B366
		public static int Toolbar(int selected, Il2CppReferenceArray<Texture> images, GUIStyle style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize buttonSize, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, images, style, buttonSize, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000D188 File Offset: 0x0000B388
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, Il2CppStructArray<bool> enabled, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.Toolbar(selected, contents, enabled, style, ObjectPublicIns_DaIns_GUReIns_GeUnique.ToolbarButtonSize.Fixed, options);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D1A6 File Offset: 0x0000B3A6
		public static int Toolbar(int selected, Il2CppReferenceArray<GUIContent> contents, Il2CppStructArray<bool> enabled, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Toolbar(selected, contents, enabled, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D1C8 File Offset: 0x0000B3C8
		public static int SelectionGrid(int selected, Il2CppReferenceArray<Texture> images, int xCount, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.SelectionGrid(selected, GUIContent.Temp(images), xCount, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D1F2 File Offset: 0x0000B3F2
		public static int SelectionGrid(int selected, Il2CppReferenceArray<Texture> images, int xCount, params GUILayoutOption[] options)
		{
			return GUILayout.SelectionGrid(selected, images, xCount, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D210 File Offset: 0x0000B410
		public static int SelectionGrid(int selected, Il2CppReferenceArray<GUIContent> content, int xCount, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.SelectionGrid(selected, content, xCount, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.button, options);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D235 File Offset: 0x0000B435
		public static int SelectionGrid(int selected, Il2CppReferenceArray<GUIContent> content, int xCount, params GUILayoutOption[] options)
		{
			return GUILayout.SelectionGrid(selected, content, xCount, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000D254 File Offset: 0x0000B454
		public static int SelectionGrid(int selected, Il2CppStringArray texts, int xCount, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.SelectionGrid(selected, GUIContent.Temp(texts), xCount, style, options);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000D276 File Offset: 0x0000B476
		public static int SelectionGrid(int selected, Il2CppStringArray texts, int xCount, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.SelectionGrid(selected, texts, xCount, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000D298 File Offset: 0x0000B498
		public static int SelectionGrid(int selected, Il2CppReferenceArray<Texture> images, int xCount, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.SelectionGrid(selected, GUIContent.Temp(images), xCount, style, options);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000D2BA File Offset: 0x0000B4BA
		public static int SelectionGrid(int selected, Il2CppReferenceArray<Texture> images, int xCount, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.SelectionGrid(selected, images, xCount, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		public static float HorizontalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoHorizontalSlider(value, leftValue, rightValue, slider, thumb, options);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000D2FB File Offset: 0x0000B4FB
		public static float HorizontalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, params GUILayoutOption[] options)
		{
			return GUILayout.HorizontalSlider(value, leftValue, rightValue, slider, thumb, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000D320 File Offset: 0x0000B520
		public static float VerticalSlider(float value, float leftValue, float rightValue, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoVerticalSlider(value, leftValue, rightValue, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.verticalSlider, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.verticalSliderThumb, options);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000D34F File Offset: 0x0000B54F
		public static float VerticalSlider(float value, float leftValue, float rightValue, params GUILayoutOption[] options)
		{
			return GUILayout.VerticalSlider(value, leftValue, rightValue, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000D36C File Offset: 0x0000B56C
		public static float VerticalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoVerticalSlider(value, leftValue, rightValue, slider, thumb, options);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000D38B File Offset: 0x0000B58B
		public static float VerticalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, params GUILayoutOption[] options)
		{
			return GUILayout.VerticalSlider(value, leftValue, rightValue, slider, thumb, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000D3B0 File Offset: 0x0000B5B0
		public static float DoVerticalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return ObjectPublicIns_DaIns_GUReIns_GeUnique.VerticalSlider(GUILayoutUtility.GetRect(GUIContent.Temp("\n\n\n\n\n"), slider, options), value, leftValue, rightValue, slider, thumb);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000D3DF File Offset: 0x0000B5DF
		public static float DoVerticalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, params GUILayoutOption[] options)
		{
			return GUILayout.DoVerticalSlider(value, leftValue, rightValue, slider, thumb, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D404 File Offset: 0x0000B604
		public static float HorizontalScrollbar(float value, float size, float leftValue, float rightValue, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.HorizontalScrollbar(value, size, leftValue, rightValue, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.horizontalScrollbar, options);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000D42B File Offset: 0x0000B62B
		public static float HorizontalScrollbar(float value, float size, float leftValue, float rightValue, params GUILayoutOption[] options)
		{
			return GUILayout.HorizontalScrollbar(value, size, leftValue, rightValue, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000D44C File Offset: 0x0000B64C
		public static float HorizontalScrollbar(float value, float size, float leftValue, float rightValue, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return ObjectPublicIns_DaIns_GUReIns_GeUnique.HorizontalScrollbar(GUILayoutUtility.GetRect(GUIContent.Temp("mmmm"), style, options), value, size, leftValue, rightValue, style);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000D47C File Offset: 0x0000B67C
		public static float HorizontalScrollbar(float value, float size, float leftValue, float rightValue, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.HorizontalScrollbar(value, size, leftValue, rightValue, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
		public static float VerticalScrollbar(float value, float size, float topValue, float bottomValue, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.VerticalScrollbar(value, size, topValue, bottomValue, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.verticalScrollbar, options);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000D4C7 File Offset: 0x0000B6C7
		public static float VerticalScrollbar(float value, float size, float topValue, float bottomValue, params GUILayoutOption[] options)
		{
			return GUILayout.VerticalScrollbar(value, size, topValue, bottomValue, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000D4E8 File Offset: 0x0000B6E8
		public static float VerticalScrollbar(float value, float size, float topValue, float bottomValue, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return ObjectPublicIns_DaIns_GUReIns_GeUnique.VerticalScrollbar(GUILayoutUtility.GetRect(GUIContent.Temp("\n\n\n\n"), style, options), value, size, topValue, bottomValue, style);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000D518 File Offset: 0x0000B718
		public static float VerticalScrollbar(float value, float size, float topValue, float bottomValue, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.VerticalScrollbar(value, size, topValue, bottomValue, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000D53C File Offset: 0x0000B73C
		public static void BeginHorizontal(GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.BeginHorizontal(GUIContent.none, style, options);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000D54C File Offset: 0x0000B74C
		public static void BeginHorizontal(GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginHorizontal(style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000D560 File Offset: 0x0000B760
		public static void BeginHorizontal(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.BeginHorizontal(GUIContent.Temp(text), style, options);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000D571 File Offset: 0x0000B771
		public static void BeginHorizontal(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginHorizontal(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000D589 File Offset: 0x0000B789
		public static void BeginHorizontal(Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.BeginHorizontal(GUIContent.Temp(image), style, options);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000D59A File Offset: 0x0000B79A
		public static void BeginHorizontal(Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginHorizontal(image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000D5B2 File Offset: 0x0000B7B2
		public static void BeginVertical(string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.BeginVertical(GUIContent.Temp(text), style, options);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000D5C3 File Offset: 0x0000B7C3
		public static void BeginVertical(string text, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginVertical(text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000D5DB File Offset: 0x0000B7DB
		public static void BeginVertical(Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			GUILayout.BeginVertical(GUIContent.Temp(image), style, options);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000D5EC File Offset: 0x0000B7EC
		public static void BeginVertical(Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			GUILayout.BeginVertical(image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000D604 File Offset: 0x0000B804
		public static void BeginArea(Rect screenRect, string text)
		{
			GUILayout.BeginArea(screenRect, GUIContent.Temp(text), GUIStyle.none);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000D619 File Offset: 0x0000B819
		public static void BeginArea(Rect screenRect, Texture image)
		{
			GUILayout.BeginArea(screenRect, GUIContent.Temp(image), GUIStyle.none);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000D62E File Offset: 0x0000B82E
		public static void BeginArea(Rect screenRect, GUIContent content)
		{
			GUILayout.BeginArea(screenRect, content, GUIStyle.none);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000D63E File Offset: 0x0000B83E
		public static void BeginArea(Rect screenRect, string text, GUIStyle style)
		{
			GUILayout.BeginArea(screenRect, GUIContent.Temp(text), style);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000D64F File Offset: 0x0000B84F
		public static void BeginArea(Rect screenRect, Texture image, GUIStyle style)
		{
			GUILayout.BeginArea(screenRect, GUIContent.Temp(image), style);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000D660 File Offset: 0x0000B860
		public static Vector2 BeginScrollView(Vector2 scrollPosition, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.BeginScrollView(scrollPosition, false, false, horizontalScrollbar, verticalScrollbar, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.scrollView, options);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000D687 File Offset: 0x0000B887
		public static Vector2 BeginScrollView(Vector2 scrollPosition, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, params GUILayoutOption[] options)
		{
			return GUILayout.BeginScrollView(scrollPosition, horizontalScrollbar, verticalScrollbar, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
		public static Vector2 BeginScrollView(Vector2 scrollPosition, GUIStyle style)
		{
			Il2CppReferenceArray<GUILayoutOption> il2CppReferenceArray = null;
			return GUILayout.BeginScrollView(scrollPosition, style, il2CppReferenceArray);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
		public static Vector2 BeginScrollView(Vector2 scrollPosition, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			string name = style.name;
			GUIStyle guistyle = ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.FindStyle(name + "VerticalScrollbar");
			bool flag = guistyle == null;
			if (flag)
			{
				guistyle = ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.verticalScrollbar;
			}
			GUIStyle guistyle2 = ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.FindStyle(name + "HorizontalScrollbar");
			bool flag2 = guistyle2 == null;
			if (flag2)
			{
				guistyle2 = ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.horizontalScrollbar;
			}
			return GUILayout.BeginScrollView(scrollPosition, false, false, guistyle2, guistyle, style, options);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000D73B File Offset: 0x0000B93B
		public static Vector2 BeginScrollView(Vector2 scrollPosition, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.BeginScrollView(scrollPosition, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000D754 File Offset: 0x0000B954
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, Texture image, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoWindow(id, screenRect, func, GUIContent.Temp(image), ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.window, options);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000D780 File Offset: 0x0000B980
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, Texture image, params GUILayoutOption[] options)
		{
			return GUILayout.Window(id, screenRect, func, image, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000D7A0 File Offset: 0x0000B9A0
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, GUIContent content, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoWindow(id, screenRect, func, content, ObjectPublicIns_DaIns_GUReIns_GeUnique.skin.window, options);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000D7C7 File Offset: 0x0000B9C7
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, GUIContent content, params GUILayoutOption[] options)
		{
			return GUILayout.Window(id, screenRect, func, content, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, string text, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoWindow(id, screenRect, func, GUIContent.Temp(text), style, options);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000D80C File Offset: 0x0000BA0C
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Window(id, screenRect, func, text, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000D830 File Offset: 0x0000BA30
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, Texture image, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoWindow(id, screenRect, func, GUIContent.Temp(image), style, options);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000D854 File Offset: 0x0000BA54
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, Texture image, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Window(id, screenRect, func, image, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000D878 File Offset: 0x0000BA78
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayout.DoWindow(id, screenRect, func, content, style, options);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000D897 File Offset: 0x0000BA97
		public static Rect Window(int id, Rect screenRect, ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction func, GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayout.Window(id, screenRect, func, content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000D8BC File Offset: 0x0000BABC
		public static GUILayoutOption MinHeight(float minHeight)
		{
			return new GUILayoutOption(GUILayoutOption.Type.minHeight, minHeight);
		}

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_Void_String_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_Void_String_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_DoLabel_Private_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_Box_Public_Static_Void_String_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_DoBox_Private_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_Button_Public_Static_Boolean_String_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_Button_Public_Static_Boolean_String_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_DoButton_Private_Static_Boolean_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_TextField_Public_Static_String_String_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_TextField_Public_Static_String_String_Int32_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_DoTextField_Private_Static_String_String_Int32_Boolean_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_Toggle_Public_Static_Boolean_Boolean_String_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_DoToggle_Private_Static_Boolean_Boolean_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppStringArray_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_GUIStyle_ToolbarButtonSize_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_Toolbar_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_Il2CppStructArray_1_Boolean_GUIStyle_ToolbarButtonSize_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_SelectionGrid_Public_Static_Int32_Int32_Il2CppStringArray_Int32_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_SelectionGrid_Public_Static_Int32_Int32_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_HorizontalSlider_Public_Static_Single_Single_Single_Single_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_DoHorizontalSlider_Private_Static_Single_Single_Single_Single_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_Space_Public_Static_Void_Single_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_FlexibleSpace_Public_Static_Void_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_BeginHorizontal_Public_Static_Void_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_BeginHorizontal_Public_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_EndHorizontal_Public_Static_Void_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_BeginVertical_Public_Static_Void_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_BeginVertical_Public_Static_Void_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_BeginVertical_Public_Static_Void_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_EndVertical_Public_Static_Void_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_GUIStyle_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_BeginArea_Public_Static_Void_Rect_GUIContent_GUIStyle_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_EndArea_Public_Static_Void_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_BeginScrollView_Public_Static_Vector2_Vector2_Boolean_Boolean_GUIStyle_GUIStyle_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_EndScrollView_Public_Static_Void_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_EndScrollView_Internal_Static_Void_Boolean_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_Window_Public_Static_Rect_Int32_Rect_WindowFunction_String_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_DoWindow_Private_Static_Rect_Int32_Rect_WindowFunction_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_Width_Public_Static_GUILayoutOption_Single_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_MinWidth_Public_Static_GUILayoutOption_Single_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_MaxWidth_Public_Static_GUILayoutOption_Single_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_Height_Public_Static_GUILayoutOption_Single_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_MaxHeight_Public_Static_GUILayoutOption_Single_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_ExpandWidth_Public_Static_GUILayoutOption_Boolean_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_ExpandHeight_Public_Static_GUILayoutOption_Boolean_0;

		// Token: 0x0200003A RID: 58
		public sealed class LayoutedWindow : Object
		{
			// Token: 0x060002D8 RID: 728 RVA: 0x0000D8DC File Offset: 0x0000BADC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084643, XrefRangeEnd = 1084647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LayoutedWindow(ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction f, Rect screenRect, GUIContent content, Il2CppReferenceArray<GUILayoutOption> options, GUIStyle style)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenRect;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(content);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.LayoutedWindow.NativeMethodInfoPtr__ctor_Internal_Void_WindowFunction_Rect_GUIContent_Il2CppReferenceArray_1_GUILayoutOption_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002D9 RID: 729 RVA: 0x0000D99C File Offset: 0x0000BB9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084647, XrefRangeEnd = 1084659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void DoWindow(int windowID)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref windowID;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.LayoutedWindow.NativeMethodInfoPtr_DoWindow_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002DA RID: 730 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
			// Note: this type is marked as 'beforefieldinit'.
			static LayoutedWindow()
			{
				Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, "LayoutedWindow");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr);
				GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Func = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr, "m_Func");
				GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_ScreenRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr, "m_ScreenRect");
				GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr, "m_Options");
				GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr, "m_Style");
				GUILayout.LayoutedWindow.NativeMethodInfoPtr__ctor_Internal_Void_WindowFunction_Rect_GUIContent_Il2CppReferenceArray_1_GUILayoutOption_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr, 100663552);
				GUILayout.LayoutedWindow.NativeMethodInfoPtr_DoWindow_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.LayoutedWindow>.NativeClassPtr, 100663553);
			}

			// Token: 0x060002DB RID: 731 RVA: 0x000036CA File Offset: 0x000018CA
			public LayoutedWindow(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060002DC RID: 732 RVA: 0x0000DA94 File Offset: 0x0000BC94
			// (set) Token: 0x060002DD RID: 733 RVA: 0x0000DAC8 File Offset: 0x0000BCC8
			public unsafe ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction m_Func
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Func);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicIns_DaIns_GUReIns_GeUnique.WindowFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Func), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060002DE RID: 734 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
			// (set) Token: 0x060002DF RID: 735 RVA: 0x0000DB18 File Offset: 0x0000BD18
			public unsafe Rect m_ScreenRect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_ScreenRect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_ScreenRect)) = value;
				}
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000DB3C File Offset: 0x0000BD3C
			// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000DB70 File Offset: 0x0000BD70
			public unsafe Il2CppReferenceArray<GUILayoutOption> m_Options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUILayoutOption>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000DB98 File Offset: 0x0000BD98
			// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000DBCC File Offset: 0x0000BDCC
			public unsafe GUIStyle m_Style
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Style);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.LayoutedWindow.NativeFieldInfoPtr_m_Style), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeFieldInfoPtr_m_Func;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeFieldInfoPtr_m_ScreenRect;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeFieldInfoPtr_m_Options;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeFieldInfoPtr_m_Style;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_WindowFunction_Rect_GUIContent_Il2CppReferenceArray_1_GUILayoutOption_GUIStyle_0;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeMethodInfoPtr_DoWindow_Public_Void_Int32_0;
		}

		// Token: 0x0200003B RID: 59
		public class HorizontalScope : ObjectPublicIns_DaIns_GUReIns_GeUnique.Scope
		{
			// Token: 0x060002E4 RID: 740 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 1084690, RefRangeEnd = 1084711, XrefRangeStart = 1084659, XrefRangeEnd = 1084690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HorizontalScope(Il2CppReferenceArray<GUILayoutOption> options = null)
			{
				if (options == null)
				{
					options = new Il2CppReferenceArray<GUILayoutOption>(0L);
				}
				this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayout.HorizontalScope>.NativeClassPtr));
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.HorizontalScope.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002E5 RID: 741 RVA: 0x0000DC6C File Offset: 0x0000BE6C
			[CallerCount(99)]
			[CachedScanResults(RefRangeStart = 1084715, RefRangeEnd = 1084814, XrefRangeStart = 1084711, XrefRangeEnd = 1084715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CloseScope()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayout.HorizontalScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E6 RID: 742 RVA: 0x0000DCB9 File Offset: 0x0000BEB9
			public HorizontalScope(params GUILayoutOption[] options)
				: this(new Il2CppReferenceArray<GUILayoutOption>(options))
			{
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x0000DCCC File Offset: 0x0000BECC
			// Note: this type is marked as 'beforefieldinit'.
			static HorizontalScope()
			{
				Il2CppClassPointerStore<GUILayout.HorizontalScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, "HorizontalScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayout.HorizontalScope>.NativeClassPtr);
				GUILayout.HorizontalScope.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.HorizontalScope>.NativeClassPtr, 100663554);
				GUILayout.HorizontalScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.HorizontalScope>.NativeClassPtr, 100663555);
			}

			// Token: 0x060002E8 RID: 744 RVA: 0x0000DD1F File Offset: 0x0000BF1F
			public HorizontalScope(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_GUILayoutOption_0;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0;
		}

		// Token: 0x0200003C RID: 60
		public class VerticalScope : ObjectPublicIns_DaIns_GUReIns_GeUnique.Scope
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x0000DD28 File Offset: 0x0000BF28
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1084828, RefRangeEnd = 1084832, XrefRangeStart = 1084814, XrefRangeEnd = 1084828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VerticalScope(Il2CppReferenceArray<GUILayoutOption> options = null)
			{
				if (options == null)
				{
					options = new Il2CppReferenceArray<GUILayoutOption>(0L);
				}
				this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr));
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.VerticalScope.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1084838, RefRangeEnd = 1084842, XrefRangeStart = 1084832, XrefRangeEnd = 1084838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VerticalScope(GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
			{
				if (options == null)
				{
					options = new Il2CppReferenceArray<GUILayoutOption>(0L);
				}
				this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr));
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.VerticalScope.NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EB RID: 747 RVA: 0x0000DE30 File Offset: 0x0000C030
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1084846, RefRangeEnd = 1084855, XrefRangeStart = 1084842, XrefRangeEnd = 1084846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CloseScope()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayout.VerticalScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EC RID: 748 RVA: 0x0000DE7D File Offset: 0x0000C07D
			public VerticalScope(params GUILayoutOption[] options)
				: this(new Il2CppReferenceArray<GUILayoutOption>(options))
			{
			}

			// Token: 0x060002ED RID: 749 RVA: 0x0000DE8E File Offset: 0x0000C08E
			public VerticalScope(GUIStyle style, params GUILayoutOption[] options)
				: this(style, new Il2CppReferenceArray<GUILayoutOption>(options))
			{
			}

			// Token: 0x060002EE RID: 750 RVA: 0x0000DEA4 File Offset: 0x0000C0A4
			// Note: this type is marked as 'beforefieldinit'.
			static VerticalScope()
			{
				Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, "VerticalScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr);
				GUILayout.VerticalScope.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr, 100663556);
				GUILayout.VerticalScope.NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr, 100663557);
				GUILayout.VerticalScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.VerticalScope>.NativeClassPtr, 100663558);
			}

			// Token: 0x060002EF RID: 751 RVA: 0x0000DD1F File Offset: 0x0000BF1F
			public VerticalScope(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_GUILayoutOption_0;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0;
		}

		// Token: 0x0200003D RID: 61
		public class AreaScope : ObjectPublicIns_DaIns_GUReIns_GeUnique.Scope
		{
			// Token: 0x060002F0 RID: 752 RVA: 0x0000DF0C File Offset: 0x0000C10C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1084865, RefRangeEnd = 1084866, XrefRangeStart = 1084855, XrefRangeEnd = 1084865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AreaScope(Rect screenRect)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayout.AreaScope>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref screenRect;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.AreaScope.NativeMethodInfoPtr__ctor_Public_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002F1 RID: 753 RVA: 0x0000DF6C File Offset: 0x0000C16C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084866, XrefRangeEnd = 1084867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CloseScope()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayout.AreaScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F2 RID: 754 RVA: 0x0000DFBC File Offset: 0x0000C1BC
			// Note: this type is marked as 'beforefieldinit'.
			static AreaScope()
			{
				Il2CppClassPointerStore<GUILayout.AreaScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, "AreaScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayout.AreaScope>.NativeClassPtr);
				GUILayout.AreaScope.NativeMethodInfoPtr__ctor_Public_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.AreaScope>.NativeClassPtr, 100663559);
				GUILayout.AreaScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.AreaScope>.NativeClassPtr, 100663560);
			}

			// Token: 0x060002F3 RID: 755 RVA: 0x0000DD1F File Offset: 0x0000BF1F
			public AreaScope(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Rect_0;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0;
		}

		// Token: 0x0200003E RID: 62
		public class ScrollViewScope : ObjectPublicIns_DaIns_GUReIns_GeUnique.Scope
		{
			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000E010 File Offset: 0x0000C210
			// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000E060 File Offset: 0x0000C260
			public unsafe Vector2 scrollPosition
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.ScrollViewScope.NativeMethodInfoPtr_get_scrollPosition_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.ScrollViewScope.NativeMethodInfoPtr_set_scrollPosition_Private_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
			// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000E104 File Offset: 0x0000C304
			public unsafe bool handleScrollWheel
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.ScrollViewScope.NativeMethodInfoPtr_get_handleScrollWheel_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.ScrollViewScope.NativeMethodInfoPtr_set_handleScrollWheel_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x0000E158 File Offset: 0x0000C358
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1084887, RefRangeEnd = 1084889, XrefRangeStart = 1084867, XrefRangeEnd = 1084887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScrollViewScope(Vector2 scrollPosition, Il2CppReferenceArray<GUILayoutOption> options = null)
			{
				if (options == null)
				{
					options = new Il2CppReferenceArray<GUILayoutOption>(0L);
				}
				this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr));
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref scrollPosition;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayout.ScrollViewScope.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F9 RID: 761 RVA: 0x0000E1E4 File Offset: 0x0000C3E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1084889, XrefRangeEnd = 1084890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CloseScope()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayout.ScrollViewScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FA RID: 762 RVA: 0x0000E231 File Offset: 0x0000C431
			public ScrollViewScope(Vector2 scrollPosition, params GUILayoutOption[] options)
				: this(scrollPosition, new Il2CppReferenceArray<GUILayoutOption>(options))
			{
			}

			// Token: 0x060002FB RID: 763 RVA: 0x0000E248 File Offset: 0x0000C448
			// Note: this type is marked as 'beforefieldinit'.
			static ScrollViewScope()
			{
				Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUILayout>.NativeClassPtr, "ScrollViewScope");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr);
				GUILayout.ScrollViewScope.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, "<scrollPosition>k__BackingField");
				GUILayout.ScrollViewScope.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, "<handleScrollWheel>k__BackingField");
				GUILayout.ScrollViewScope.NativeMethodInfoPtr_get_scrollPosition_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, 100663561);
				GUILayout.ScrollViewScope.NativeMethodInfoPtr_set_scrollPosition_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, 100663562);
				GUILayout.ScrollViewScope.NativeMethodInfoPtr_get_handleScrollWheel_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, 100663563);
				GUILayout.ScrollViewScope.NativeMethodInfoPtr_set_handleScrollWheel_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, 100663564);
				GUILayout.ScrollViewScope.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, 100663565);
				GUILayout.ScrollViewScope.NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayout.ScrollViewScope>.NativeClassPtr, 100663566);
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0000DD1F File Offset: 0x0000BF1F
			public ScrollViewScope(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060002FD RID: 765 RVA: 0x0000E314 File Offset: 0x0000C514
			// (set) Token: 0x060002FE RID: 766 RVA: 0x0000E33C File Offset: 0x0000C53C
			public unsafe Vector2 field_Private_Vector2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.ScrollViewScope.NativeFieldInfoPtr_field_Private_Vector2_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.ScrollViewScope.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060002FF RID: 767 RVA: 0x0000E360 File Offset: 0x0000C560
			// (set) Token: 0x06000300 RID: 768 RVA: 0x0000E388 File Offset: 0x0000C588
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.ScrollViewScope.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayout.ScrollViewScope.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeMethodInfoPtr_get_scrollPosition_Public_get_Vector2_0;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeMethodInfoPtr_set_scrollPosition_Private_set_Void_Vector2_0;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeMethodInfoPtr_get_handleScrollWheel_Public_get_Boolean_0;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeMethodInfoPtr_set_handleScrollWheel_Public_set_Void_Boolean_0;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2_Il2CppReferenceArray_1_GUILayoutOption_0;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeMethodInfoPtr_CloseScope_Protected_Virtual_Void_0;
		}
	}
}
