using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000013 RID: 19
	public static class TMPro_ExtensionMethods : global::Il2CppSystem.Object
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907134, XrefRangeEnd = 907139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> ToIntArray(this string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_ToIntArray_Public_Static_Il2CppStructArray_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000C244 File Offset: 0x0000A444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907139, XrefRangeEnd = 907147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ArrayToString(this Il2CppStructArray<char> chars)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_ArrayToString_Public_Static_String_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000C298 File Offset: 0x0000A498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907147, XrefRangeEnd = 907154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IntToString(this Il2CppStructArray<int> unicodes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unicodes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_IntToString_Public_Static_String_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000C2EC File Offset: 0x0000A4EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 907165, RefRangeEnd = 907166, XrefRangeStart = 907154, XrefRangeEnd = 907165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UintToString(this List<uint> unicodes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unicodes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_UintToString_Internal_Static_String_List_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000C340 File Offset: 0x0000A540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907166, XrefRangeEnd = 907172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IntToString(this Il2CppStructArray<int> unicodes, int start, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unicodes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_IntToString_Public_Static_String_Il2CppStructArray_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907172, XrefRangeEnd = 907175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindInstanceID<T>(this List<T> list, T target) where T : global::UnityEngine.Object
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = target;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref target;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.MethodInfoStoreGeneric_FindInstanceID_Public_Static_Int32_List_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000C46C File Offset: 0x0000A66C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 907175, RefRangeEnd = 907181, XrefRangeStart = 907175, XrefRangeEnd = 907175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Compare(this Color32 a, Color32 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Color32_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		[CallerCount(0)]
		public unsafe static bool CompareRGB(this Color32 a, Color32 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_CompareRGB_Public_Static_Boolean_Color32_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000C53C File Offset: 0x0000A73C
		[CallerCount(0)]
		public unsafe static bool Compare(this Color a, Color b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Color_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		[CallerCount(0)]
		public unsafe static bool CompareRGB(this Color a, Color b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_CompareRGB_Public_Static_Boolean_Color_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000C60C File Offset: 0x0000A80C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 907181, RefRangeEnd = 907193, XrefRangeStart = 907181, XrefRangeEnd = 907181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 Multiply(this Color32 c1, Color32 c2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Multiply_Public_Static_Color32_Color32_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000C674 File Offset: 0x0000A874
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 907181, RefRangeEnd = 907193, XrefRangeStart = 907181, XrefRangeEnd = 907193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 Tint(this Color32 c1, Color32 c2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Tint_Public_Static_Color32_Color32_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907193, XrefRangeEnd = 907197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 Tint(this Color32 c1, float tint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Tint_Public_Static_Color32_Color32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C744 File Offset: 0x0000A944
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 907197, RefRangeEnd = 907201, XrefRangeStart = 907197, XrefRangeEnd = 907197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color MinAlpha(this Color c1, Color c2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_MinAlpha_Public_Static_Color_Color_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C7AC File Offset: 0x0000A9AC
		[CallerCount(0)]
		public unsafe static bool Compare(this Vector3 v1, Vector3 v2, int accuracy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accuracy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Vector3_Vector3_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000C828 File Offset: 0x0000AA28
		[CallerCount(0)]
		public unsafe static bool Compare(this Quaternion q1, Quaternion q2, int accuracy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref q2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accuracy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Quaternion_Quaternion_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		// Note: this type is marked as 'beforefieldinit'.
		static TMPro_ExtensionMethods()
		{
			Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMPro_ExtensionMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_ToIntArray_Public_Static_Il2CppStructArray_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663551);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_ArrayToString_Public_Static_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663552);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_IntToString_Public_Static_String_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663553);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_UintToString_Internal_Static_String_List_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663554);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_IntToString_Public_Static_String_Il2CppStructArray_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663555);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_FindInstanceID_Public_Static_Int32_List_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663556);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Color32_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663557);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_CompareRGB_Public_Static_Boolean_Color32_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663558);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663559);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_CompareRGB_Public_Static_Boolean_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663560);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Multiply_Public_Static_Color32_Color32_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663561);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Tint_Public_Static_Color32_Color32_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663562);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Tint_Public_Static_Color32_Color32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663563);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_MinAlpha_Public_Static_Color_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663564);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Vector3_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663565);
			TMPro_ExtensionMethods.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Quaternion_Quaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr, 100663566);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002240 File Offset: 0x00000440
		public TMPro_ExtensionMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_ToIntArray_Public_Static_Il2CppStructArray_1_Int32_String_0;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_ArrayToString_Public_Static_String_Il2CppStructArray_1_Char_0;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_IntToString_Public_Static_String_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeMethodInfoPtr_UintToString_Internal_Static_String_List_1_UInt32_0;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_IntToString_Public_Static_String_Il2CppStructArray_1_Int32_Int32_Int32_0;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_FindInstanceID_Public_Static_Int32_List_1_T_T_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Boolean_Color32_Color32_0;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_CompareRGB_Public_Static_Boolean_Color32_Color32_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Boolean_Color_Color_0;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeMethodInfoPtr_CompareRGB_Public_Static_Boolean_Color_Color_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Public_Static_Color32_Color32_Color32_0;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_Tint_Public_Static_Color32_Color32_Color32_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_Tint_Public_Static_Color32_Color32_Single_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_MinAlpha_Public_Static_Color_Color_Color_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Boolean_Vector3_Vector3_Int32_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Boolean_Quaternion_Quaternion_Int32_0;

		// Token: 0x02000014 RID: 20
		private sealed class MethodInfoStoreGeneric_FindInstanceID_Public_Static_Int32_List_1_T_T_0<T>
		{
			// Token: 0x040001A0 RID: 416
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TMPro_ExtensionMethods.NativeMethodInfoPtr_FindInstanceID_Public_Static_Int32_List_1_T_T_0, Il2CppClassPointerStore<TMPro_ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
