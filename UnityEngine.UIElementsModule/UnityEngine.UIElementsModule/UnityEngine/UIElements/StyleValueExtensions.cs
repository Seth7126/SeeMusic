using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x02000288 RID: 648
	public static class StyleValueExtensions : Object
	{
		// Token: 0x060022F3 RID: 8947 RVA: 0x000A4E54 File Offset: 0x000A3054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661263, RefRangeEnd = 661264, XrefRangeStart = 661249, XrefRangeEnd = 661263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DebugString<T>(this IStyleValue<T> styleValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(styleValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.MethodInfoStoreGeneric_DebugString_Internal_Static_String_IStyleValue_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000A4EA8 File Offset: 0x000A30A8
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 661277, RefRangeEnd = 661314, XrefRangeStart = 661264, XrefRangeEnd = 661277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static YogaValue ToYogaValue(this Length length)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.NativeMethodInfoPtr_ToYogaValue_Internal_Static_YogaValue_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000A4EFC File Offset: 0x000A30FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661314, XrefRangeEnd = 661318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Length ToLength(this StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.NativeMethodInfoPtr_ToLength_Internal_Static_Length_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000A4F50 File Offset: 0x000A3150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661318, XrefRangeEnd = 661334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rotate ToRotate(this StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.NativeMethodInfoPtr_ToRotate_Internal_Static_Rotate_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000A4FA4 File Offset: 0x000A31A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661334, XrefRangeEnd = 661340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scale ToScale(this StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.NativeMethodInfoPtr_ToScale_Internal_Static_Scale_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000A4FF8 File Offset: 0x000A31F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661340, XrefRangeEnd = 661353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Translate ToTranslate(this StyleKeyword keyword)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keyword;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.NativeMethodInfoPtr_ToTranslate_Internal_Static_Translate_StyleKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x000A504C File Offset: 0x000A324C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661353, XrefRangeEnd = 661357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Length ToLength(this StyleLength styleLength)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref styleLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.NativeMethodInfoPtr_ToLength_Internal_Static_Length_StyleLength_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000A50A0 File Offset: 0x000A32A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 661358, RefRangeEnd = 661362, XrefRangeStart = 661357, XrefRangeEnd = 661358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyFrom<T>(this List<T> list, List<T> other)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueExtensions.MethodInfoStoreGeneric_CopyFrom_Internal_Static_Void_List_1_T_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000A5104 File Offset: 0x000A3304
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValueExtensions()
		{
			Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleValueExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr);
			StyleValueExtensions.NativeMethodInfoPtr_DebugString_Internal_Static_String_IStyleValue_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667396);
			StyleValueExtensions.NativeMethodInfoPtr_ToYogaValue_Internal_Static_YogaValue_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667397);
			StyleValueExtensions.NativeMethodInfoPtr_ToLength_Internal_Static_Length_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667398);
			StyleValueExtensions.NativeMethodInfoPtr_ToRotate_Internal_Static_Rotate_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667399);
			StyleValueExtensions.NativeMethodInfoPtr_ToScale_Internal_Static_Scale_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667400);
			StyleValueExtensions.NativeMethodInfoPtr_ToTranslate_Internal_Static_Translate_StyleKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667401);
			StyleValueExtensions.NativeMethodInfoPtr_ToLength_Internal_Static_Length_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667402);
			StyleValueExtensions.NativeMethodInfoPtr_CopyFrom_Internal_Static_Void_List_1_T_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr, 100667403);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleValueExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400182C RID: 6188
		private static readonly IntPtr NativeMethodInfoPtr_DebugString_Internal_Static_String_IStyleValue_1_T_0;

		// Token: 0x0400182D RID: 6189
		private static readonly IntPtr NativeMethodInfoPtr_ToYogaValue_Internal_Static_YogaValue_Length_0;

		// Token: 0x0400182E RID: 6190
		private static readonly IntPtr NativeMethodInfoPtr_ToLength_Internal_Static_Length_StyleKeyword_0;

		// Token: 0x0400182F RID: 6191
		private static readonly IntPtr NativeMethodInfoPtr_ToRotate_Internal_Static_Rotate_StyleKeyword_0;

		// Token: 0x04001830 RID: 6192
		private static readonly IntPtr NativeMethodInfoPtr_ToScale_Internal_Static_Scale_StyleKeyword_0;

		// Token: 0x04001831 RID: 6193
		private static readonly IntPtr NativeMethodInfoPtr_ToTranslate_Internal_Static_Translate_StyleKeyword_0;

		// Token: 0x04001832 RID: 6194
		private static readonly IntPtr NativeMethodInfoPtr_ToLength_Internal_Static_Length_StyleLength_0;

		// Token: 0x04001833 RID: 6195
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Internal_Static_Void_List_1_T_List_1_T_0;

		// Token: 0x02000289 RID: 649
		private sealed class MethodInfoStoreGeneric_DebugString_Internal_Static_String_IStyleValue_1_T_0<T>
		{
			// Token: 0x04001834 RID: 6196
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StyleValueExtensions.NativeMethodInfoPtr_DebugString_Internal_Static_String_IStyleValue_1_T_0, Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200028A RID: 650
		private sealed class MethodInfoStoreGeneric_CopyFrom_Internal_Static_Void_List_1_T_List_1_T_0<T>
		{
			// Token: 0x04001835 RID: 6197
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StyleValueExtensions.NativeMethodInfoPtr_CopyFrom_Internal_Static_Void_List_1_T_List_1_T_0, Il2CppClassPointerStore<StyleValueExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
