using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x020000A6 RID: 166
	public class TMP_TextParsingUtilities : Object
	{
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00046E7C File Offset: 0x0004507C
		public unsafe static TMP_TextParsingUtilities instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920242, XrefRangeEnd = 920246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_TextParsingUtilities_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_TextParsingUtilities>(intPtr3) : null;
			}
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00046EC4 File Offset: 0x000450C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 920254, RefRangeEnd = 920258, XrefRangeStart = 920246, XrefRangeEnd = 920254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetHashCode(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00046F1C File Offset: 0x0004511C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 920260, RefRangeEnd = 920262, XrefRangeStart = 920258, XrefRangeEnd = 920260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetHashCodeCaseSensitive(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_GetHashCodeCaseSensitive_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00046F74 File Offset: 0x00045174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920262, XrefRangeEnd = 920265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToLowerASCIIFast(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_ToLowerASCIIFast_Public_Static_Char_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00046FC8 File Offset: 0x000451C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 920268, RefRangeEnd = 920272, XrefRangeStart = 920265, XrefRangeEnd = 920268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToUpperASCIIFast(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_ToUpperASCIIFast_Public_Static_Char_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0004701C File Offset: 0x0004521C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920272, XrefRangeEnd = 920275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUpperASCIIFast(uint c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_ToUpperASCIIFast_Public_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00047070 File Offset: 0x00045270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920275, XrefRangeEnd = 920278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToLowerASCIIFast(uint c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_ToLowerASCIIFast_Public_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000470C4 File Offset: 0x000452C4
		[CallerCount(0)]
		public unsafe static bool IsHighSurrogate(uint c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_IsHighSurrogate_Public_Static_Boolean_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00047118 File Offset: 0x00045318
		[CallerCount(0)]
		public unsafe static bool IsLowSurrogate(uint c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_IsLowSurrogate_Public_Static_Boolean_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0004716C File Offset: 0x0004536C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920278, RefRangeEnd = 920279, XrefRangeStart = 920278, XrefRangeEnd = 920278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ConvertToUTF32(uint highSurrogate, uint lowSurrogate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref highSurrogate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowSurrogate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr_ConvertToUTF32_Internal_Static_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x000471D4 File Offset: 0x000453D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_TextParsingUtilities()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextParsingUtilities.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00047220 File Offset: 0x00045420
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_TextParsingUtilities()
		{
			Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_TextParsingUtilities");
			TMP_TextParsingUtilities.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, "s_Instance");
			TMP_TextParsingUtilities.NativeFieldInfoPtr_k_LookupStringL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, "k_LookupStringL");
			TMP_TextParsingUtilities.NativeFieldInfoPtr_k_LookupStringU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, "k_LookupStringU");
			TMP_TextParsingUtilities.NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_TextParsingUtilities_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664824);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664825);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_GetHashCodeCaseSensitive_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664826);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_ToLowerASCIIFast_Public_Static_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664827);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_ToUpperASCIIFast_Public_Static_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664828);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_ToUpperASCIIFast_Public_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664829);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_ToLowerASCIIFast_Public_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664830);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_IsHighSurrogate_Public_Static_Boolean_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664831);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_IsLowSurrogate_Public_Static_Boolean_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664832);
			TMP_TextParsingUtilities.NativeMethodInfoPtr_ConvertToUTF32_Internal_Static_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664833);
			TMP_TextParsingUtilities.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextParsingUtilities>.NativeClassPtr, 100664834);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_TextParsingUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x00047360 File Offset: 0x00045560
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x0004738B File Offset: 0x0004558B
		public unsafe static TMP_TextParsingUtilities s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_TextParsingUtilities.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_TextParsingUtilities>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_TextParsingUtilities.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x000473A0 File Offset: 0x000455A0
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x000473C0 File Offset: 0x000455C0
		public unsafe static string k_LookupStringL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_TextParsingUtilities.NativeFieldInfoPtr_k_LookupStringL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_TextParsingUtilities.NativeFieldInfoPtr_k_LookupStringL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x000473D8 File Offset: 0x000455D8
		// (set) Token: 0x06000F7F RID: 3967 RVA: 0x000473F8 File Offset: 0x000455F8
		public unsafe static string k_LookupStringU
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_TextParsingUtilities.NativeFieldInfoPtr_k_LookupStringU, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_TextParsingUtilities.NativeFieldInfoPtr_k_LookupStringU, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000C07 RID: 3079
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000C08 RID: 3080
		private static readonly IntPtr NativeFieldInfoPtr_k_LookupStringL;

		// Token: 0x04000C09 RID: 3081
		private static readonly IntPtr NativeFieldInfoPtr_k_LookupStringU;

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_TextParsingUtilities_0;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_String_0;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCodeCaseSensitive_Public_Static_Int32_String_0;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeMethodInfoPtr_ToLowerASCIIFast_Public_Static_Char_Char_0;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeMethodInfoPtr_ToUpperASCIIFast_Public_Static_Char_Char_0;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeMethodInfoPtr_ToUpperASCIIFast_Public_Static_UInt32_UInt32_0;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeMethodInfoPtr_ToLowerASCIIFast_Public_Static_UInt32_UInt32_0;

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeMethodInfoPtr_IsHighSurrogate_Public_Static_Boolean_UInt32_0;

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeMethodInfoPtr_IsLowSurrogate_Public_Static_Boolean_UInt32_0;

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToUTF32_Internal_Static_UInt32_UInt32_UInt32_0;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
